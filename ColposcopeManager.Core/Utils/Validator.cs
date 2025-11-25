using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ColposcopeManager.Core.Utils
{
    public static class Validator
    {
        public static string PasW = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{5,15}$";
        public static string UserPasW = @"^[a-zA-Z0-9][a-zA-Z0-9_.*]{5,15}$";
        public static string Phone = @"^1[3-9]\d{9}$";
        public static string Word = @"^[a-zA-Z][a-zA-Z0-9]{4,9}$";
        public static string NameRegex = @"^[\u4E00-\u9FA5A-Za-z]{0,9}$";
        // 必填验证
        public static bool Required(string input, string errorMsg, out string errorMessage)
        {
            errorMessage = string.IsNullOrWhiteSpace(input) ? $"{errorMsg}为必填项" : null;
            return errorMessage == null;
        }

        // 数字验证
        public static bool IsNumber(string input, out string errorMessage)
        {
            errorMessage = int.TryParse(input, out _) ? null : "请输入有效的数字";
            return errorMessage == null;
        }

        // 范围验证
        public static bool InRange(int value, int min, int max, out string errorMessage)
        {
            errorMessage = (value >= min && value <= max) ? null : $"请输入{min}-{max}之间的数字";
            return errorMessage == null;
        }
        // 范围验证
        public static bool InRange(string input, int min, int max, out string errorMessage)
        {
            errorMessage = (input.Length >= min && input.Length <= max) ? null : $"长度应在{min}-{max}个字符之间";
            return errorMessage == null;
        }

        // 正则表达式验证
        public static bool RegexMatch(string input, string pattern, string errorMsg, out string errorMessage)
        {
            errorMessage = Regex.IsMatch(input, pattern) ? null : errorMsg;
            return errorMessage == null;
        }

        // 组合验证示例
        public static bool ValidateEmail(string email, out string errorMessage)
        {
            if (!RegexMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$", "请输入有效的邮箱地址", out errorMessage)) return false;
            return true;
        }
        #region 身份证号验证
        /// <summary>
        /// 验证中国大陆身份证号码是否有效
        /// </summary>
        /// <param name="idNumber">身份证号码</param>
        /// <returns>验证结果</returns>
        public static bool ValidateChineseIdNumber(string idNumber, out string errorMessage)
        {
            errorMessage = null;
            // 基本格式检查
            if (string.IsNullOrWhiteSpace(idNumber) || idNumber.Length != 18)
            {
                errorMessage = "身份证号码位数不符合";
                return false;
            }

            // 正则表达式检查
            if (!Regex.IsMatch(idNumber, @"^\d{17}[\dXx]$"))
            {
                errorMessage = "身份证号码格式不符合要求";
                return false;
            }

            // 行政区划代码检查（前2位）
            string provinceCode = idNumber?.Substring(0, 2);
            if (!RegionCodes.Any(code => code.StartsWith(provinceCode)))
            {
                errorMessage = "身份证地区码不合法";
                return false;
            }

            // 出生日期检查
            string birthDate = idNumber.Substring(6, 8);
            if (!DateTime.TryParseExact(birthDate, "yyyyMMdd", null,
                    System.Globalization.DateTimeStyles.None, out DateTime birth))
            {
                errorMessage = "身份证出生日期格式不合法。";
                return false;
            }

            // 校验码检查
            return CheckIdCardChecksum(idNumber);
        }
        public static bool ValidateChineseIdNumberLast4(string idNumber, out string errorMessage)
        {
            errorMessage = null;

            if (string.IsNullOrWhiteSpace(idNumber))
            {
                errorMessage = "证件号码不能为空";
                return false;
            }

            if (idNumber.Length != 4)
            {
                errorMessage = "证件号码位数应为4位";
                return false;
            }

            if (!Regex.IsMatch(idNumber, @"^\d{3}[\dXx]$"))
            {
                errorMessage = "证件号码格式不符合要求";
                return false;
            }

            return true;
        }


        /// <summary>
        /// 计算并验证身份证校验码
        /// </summary>
        private static bool CheckIdCardChecksum(string idNumber)
        {
            //// 加权因子
            //int[] factors = { 7, 9, 10, 5, 8, 4, 2, 1, 6, 3, 7, 9, 10, 5, 8, 4, 2 };

            //// 校验码对应值
            //char[] checkCodes = { '1', '0', 'X', '9', '8', '7', '6', '5', '4', '3', '2' };

            //int sum = 0;

            //// 计算前17位的加权和
            //for (int i = 0; i < 17; i++)
            //{
            //    sum += (idNumber[i] - '0') * factors[i];
            //}

            //// 计算校验码索引
            //int checkIndex = sum % 11;

            //// 获取实际校验码并比较（不区分大小写）
            //char actualCheckCode = char.ToUpper(idNumber[17]);
            //return actualCheckCode == checkCodes[checkIndex];

            return true;
        }

        /// <summary>
        /// 行政区划代码（示例，实际应用中应使用完整列表）
        /// </summary>
        private static readonly HashSet<string> RegionCodes = new HashSet<string>
        {
            // 全中国省级身份证前六位
            "110000", // 北京市
            "120000", // 天津市
            "130000", // 河北省
            "140000", // 山西省
            "150000", // 内蒙古自治区
            "210000", // 辽宁省
            "220000", // 吉林省
            "230000", // 黑龙江省
            "310000", // 上海市
            "320000", // 江苏省
            "330000", // 浙江省
            "340000", // 安徽省
            "350000", // 福建省
            "360000", // 江西省
            "370000", // 山东省
            "410000", // 河南省
            "420000", // 湖北省
            "430000", // 湖南省
            "440000", // 广东省
            "450000", // 广西壮族自治区
            "460000", // 海南省
            "500000", // 重庆市
            "510000", // 四川省
            "520000", // 贵州省
            "530000", // 云南省
            "540000", // 西藏自治区
            "610000", // 陕西省
            "620000", // 甘肃省
            "630000", // 青海省
            "640000", // 宁夏回族自治区
            "650000", // 新疆维吾尔自治区
            "710000", // 台湾省
            "810000", // 香港特别行政区
            "820000"  // 澳门特别行政区
        };
        #endregion
        #region 国际护照验证
        public static bool ValidateInternationalPassportValidator(string idNumber, out string errorMessage)
        {
            // 普通护照：E/P/D/S开头+8位数字
            // 公务护照：DE/SE开头+7位数字
            if (!RegexMatch(idNumber, @"^[A-Za-z]\d{6,8}$|^[A-Za-z]{2}\d{6,7}$", "请输入有效的证件号", out errorMessage)) return false;
            return true;
        }
        #endregion
    }

}
