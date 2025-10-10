using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ColposcopeManager.Camera.Util
{
    public class SerialPortUtil : IDisposable
    {
        /// <summary>
        /// 接受指令
        /// </summary>
        // 指令接收事件
        public event Action<string> CommandReceived;
        private SerialPort _serialPort;
        #region 串口配置
        // 串口配置
        public string PortName { get; set; } = "COM3";
        public int BaudRate { get; set; } = 38400;
        public Parity Parity { get; set; } = Parity.None;
        public int DataBits { get; set; } = 8;
        public StopBits StopBits { get; set; } = StopBits.One;
        #endregion
        // 指令完成事件
        public event Action<byte> CommandCompleted;
        public SerialPortUtil(string portName, int baudRate)
        {
          
            // 配置串口参数
            this.PortName = portName; // 根据实际情况修改
            this.BaudRate = baudRate;
        }
        private void SerialPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                // 读取所有可用数据
                string receivedData = _serialPort.ReadExisting();
                string hexString = string.Join(" ",receivedData.Select(c => ((int)c).ToString("X2")));
                CommandReceived?.Invoke(hexString);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// 二维数组，第一层是发送多个指令
        /// 第二层是一个指令有多个数据
        /// </summary>
        /// <param name="commands"></param>
        public void SendMessage(params byte[][] commands)
        {
            try
            {
                foreach (var item in commands)
                {
                    // 打开串口
                    this.Open();
                    // 发送指令 0x10
                    this.SendCommand(item);
                }
            }
            catch (Exception)
            {
                throw ;
            }
        }
        // 打开串口
        public void Open()
        {

            _serialPort = new SerialPort();
            _serialPort.DataReceived += SerialPort_DataReceived;
            _serialPort.Encoding = Encoding.UTF8;

            if (_serialPort.IsOpen) return;
            _serialPort.PortName = PortName;
            _serialPort.BaudRate = BaudRate;
            _serialPort.Parity = Parity;
            _serialPort.DataBits = DataBits;
            _serialPort.StopBits = StopBits;
            _serialPort.Handshake = Handshake.None;
            // 设置超时
            _serialPort.ReadTimeout = 1000;
            _serialPort.WriteTimeout = 1000;

            try
            {
                _serialPort.Open();
            }
            catch (Exception)
            {
                this.Dispose();
                throw;
            }
        }

        // 关闭串口
        public void Close()
        {
            if (_serialPort == null) return;
            if (!_serialPort.IsOpen) return;

            _serialPort.DataReceived -= DataReceivedHandler;
            _serialPort.Close();
        }

        // 发送指令
        public void SendCommand(byte[] commandBytes)
        {
            if (!_serialPort.IsOpen)
            {
                return;
            }
            try
            {
                _serialPort.Write(commandBytes, 0, commandBytes.Length);
            }
            catch (Exception)
            {
                throw;
            }
        }

        // 数据接收处理
        private void DataReceivedHandler(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                string receivedData = _serialPort.ReadExisting();
                // 读取所有可用字节
                int bytesToRead = _serialPort.BytesToRead;
                if (bytesToRead < 1) return;

                byte[] buffer = new byte[bytesToRead];
                _serialPort.Read(buffer, 0, bytesToRead);
                // 假设设备只返回控制指令字节
                if (bytesToRead >= 1)
                {
                    byte response = buffer[0];
                    CommandCompleted?.Invoke(response);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        // 释放资源
        public void Dispose()
        {
            Close();
            _serialPort?.Dispose();
        }
    }
}
