using ColposcopeManager.Core.Model;
using Dongle;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;
namespace ColposcopeManager.Core.Utils.Dongle
{
    public static class DongleService
    {
        /// <summary>
        /// Dongle更新事件，true为验证成功，false为验证失败
        /// </summary>
        public delegate void DongleUpdatedArgs(bool success, string message);

        public static event DongleUpdatedArgs DongleUpdated;

        public static BindObject<bool> IsLoading { get; } = false;

        private static readonly DispatcherTimer timer = new DispatcherTimer();

        private static IUsbEventWatcher UsbEventWatcher { get; }

        static DongleService()
        {
            timer.Interval = TimeSpan.FromMinutes(1);
            timer.Tick += Timer_Tick;
            timer.Start();


            UsbEventWatcher = new UsbEventWatcher();
            UsbEventWatcher.UsbDeviceRemoved += UsbEventWatcher_UsbDeviceRemoved;
            UsbEventWatcher.UsbDeviceAdded += UsbEventWatcher_UsbDeviceAdded;
        }


        private static void UsbEventWatcher_UsbDeviceAdded(object sender, UsbDevice e)
        {
            HandleUSB(USBKeyChangedType.Insert);
        }

        private static void UsbEventWatcher_UsbDeviceRemoved(object sender, UsbDevice e)
        {
            HandleUSB(USBKeyChangedType.Remove);
        }

        private static async void HandleUSB(USBKeyChangedType type)
        {
            if (IsLoading)
            {
                return;
            }
            IsLoading.Value = true;

            await Task.Delay(100);

            switch (type)
            {
                case USBKeyChangedType.Insert:
                    await HandleUSBInsert();
                    break;
                case USBKeyChangedType.Remove:
                    await HandleUSERemove();
                    break;
                default:
                    throw new NotImplementedException();
            }

            IsLoading.Value = false;
        }


        private static async Task HandleUSBInsert()
        {
            await Refresh();
        }

        private static async Task HandleUSERemove()
        {
            await Refresh();
        }

        private enum USBKeyChangedType
        {
            Insert, Remove
        }

        private static async void Timer_Tick(object sender, EventArgs e)
        {
            await Refresh();
        }

        public static async Task<(bool success, string message)> Refresh()
        {
            string message = string.Empty;
            bool success = false;

#if DEBUG
            success = true;
#else
			try
			{
				DongleValidateResult r = Validate(out message) ?? new DongleValidateResult();
				success = r.Success;
			}
			catch (Exception ex)
			{
				success = false;
				message = ex.Message;
				IsLoading.Value = false;
            }
#endif
            if (success)
            {
                DongleUpdated?.Invoke(true, string.Empty);
            }
            else
            {
                DongleUpdated?.Invoke(false, message);
            }
            return (success, message);
        }

        private static DongleValidateResult Validate(out string message)
        {
            try
            {

                IsLoading.Value = true;

                string id = SystemInfoHelper.HardwareID().Trim();

                List<DongleInfo> all = DongleHelper.GetAllDongles();
                if (all.Count == 0)
                {
                    message = "请插入加密狗，无加密狗或加密狗损坏请联系软件提供商";
                    IsLoading.Value = false;
                    return null;
                }
                if (all.Count != 1)
                {
                    message = "检测到多个加密狗，请拔出多余的加密狗";
                    IsLoading.Value = false;
                    return null;
                }

                DongleHelper dongle = DongleHelper.OpenDongle(all.First());

                byte[] bytes = dongle.ReadDeveloperData();

                bool ai = BitConverter.ToBoolean(bytes.Take(1).ToArray(), 0);

                byte[] data = bytes.Skip(16).Take(16 * 4).ToArray();

                string text = Encoding.UTF8.GetString(data).Trim().TrimEnd('\0');

                IsLoading.Value = false;
                if (text == id)
                {
                    message = string.Empty;
                    return new DongleValidateResult(true, ai);
                }
                else
                {
                    message = "加密狗信息不匹配";
                    return null;
                }

            }
            catch (Exception ex)
            {
                //   NLogger.Instance.Error($"加密狗出现未知异常{ex}");
                message = "加密狗出现未知异常";
                return null;
            }
        }

    }

    public class DongleValidateResult
    {
        public bool Success { get; }
        public bool EnableAI { get; }

        public DongleValidateResult()
        {
            Success = false;
            EnableAI = false;
        }

        public DongleValidateResult(bool success, bool enableAI)
        {
            Success = success;
            EnableAI = enableAI;
        }
    }
}
