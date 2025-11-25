using ColposcopeManager.Core.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ColposcopeManager.Configs
{
    public class PopupConfigs
    {
        /// <summary>
        /// 证件类型
        /// </summary>
        public static List<string> IDTypes = new List<string> { "居民身份证", "居民户口簿", "护照", "军官证/士兵证", "驾驶证", "港澳居民来往内地通行证", "台湾居民来往大陆通行证", "出生医学证明", "港澳居民居住证", "外国人永久居留身份证", "其他法定有效证件", "无证件儿童自编码" };
        /// <summary>
        /// 血型
        /// "O-" => "万能供血者(可输给所有血型)",
        /// "O+" => "可输给所有Rh阳性血型",
        /// "A-" => "含A抗原，Rh阴性",
        /// "A+" => "含A抗原，Rh阳性",
        /// "B-" => "含B抗原，Rh阴性",
        /// "B+" => "含B抗原，Rh阳性",
        /// "AB-" => "万能受血者(可接受所有Rh阴性血)",
        /// "AB+" => "万能受血者(可接受所有血型)",
        /// </summary>
        public static List<string> BloodTypes = new List<string> { "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-", "未知" };
        /// <summary>
        /// HCG
        /// </summary>
        public static List<string> HCGTypes = new List<string> { "外向型", "正常", "内向型" };
        /// <summary>
        /// 婚姻状况
        /// </summary>
        public static List<string> MaritalStatusTypes = new List<string> { "未婚", "已婚", "离异", "丧偶" };
        /// <summary>
        /// 避孕方式
        /// </summary>
        public static List<string> ContraceptionMethodTypes = new List<string> { "避孕套", "口服避孕药", "节育环", "结扎", "计算安全期", "体外射精", "其他" };
        /// <summary>
        /// 次数
        /// </summary>
        public static List<string> NumberTypes = new List<string> { "无", "1次", "2次", "3次", "4次" };
        /// <summary>
        /// 个数
        /// </summary>
        public static List<string> CountTypes = new List<string> { "无", "1个", "2个", "3个", "4个" };
        /// <summary>
        /// 吸烟史
        /// </summary>
        public static List<string> SmokingHistoryTypes = new List<string> { "无", "有" };
        /// <summary>
        /// HCG
        /// </summary>
        public static List<string> DateSearchTypes = new List<string> { "当天", "本月", "本年" };

        public static List<string> TerminologyTypes = new List<string> { "检查项目", "本月", "本年" };
        public static List<string> RoleTypes = new List<string> { "管理员", "医生" };
        //public static int GetAge(DateTime? Birthday)
        //{
        //    int age = (int)(DateTime.Now.Year - Birthday?.Year);
        //    if (Birthday?.Month < DateTime.Now.Month || Birthday?.Day > DateTime.Now.Day)
        //        age--;
        //    if (age < 0)
        //        age = 0;
        //    return age;
        //}
        public static List<string> BackupTimeItems = new List<string> { "7天", "30天", "180天" };
        /// <summary>
        /// 检查身体部位
        /// </summary>
        public static List<string> BodyPartTypes = new List<string> { "宫颈", "阴道", "外阴" };
        /// <summary>
        /// 检查身体部位
        /// </summary>
        public static List<string> ReportTypes = new List<string> { "单幅", "双幅", "四幅" };
        public static List<string> BJTypes = new List<string> { "湿疣状微乳头边界", "模糊醋酸白色上皮", "凝絮状或羽毛状边缘", "成角状,粗糙的病变", "卫星状病变与醋酸白色上皮延伸超过移行带",
            "病变规则伴光滑,挺直的边缘", "成卷的削皮样边缘" , "不同外表的区域间有内部分界" , "溃疡" };
        public static List<string> YSTypes = new List<string> { "发亮的雪白色,醋酸白色化模糊(半透明)", "中等阴暗色(亮灰色)", "阴暗,砺白色或黄色(非透明)" };
        public static List<string> XGTypes = new List<string> { "细小管径点状或细小镶嵌状,形态不清晰", "无血管见及", "粗糙点状或镶嵌状,非典型血管" };
        public static List<string> DFYTypes = new List<string> { "整个宫颈为暗棕色(阳性染色)", "部分区域染成浅棕色或黄色(阴性染色)", "无染色呈现" };
        public static List<string> ScoreTypes = new List<string> { "0", "1", "2" };
        public static string[] Print_Diagnose_Templates { get; set; } = { $"{UtilsCommon.BasePath}Resources/PrintTemplates/Diagnose1.frx", $"{UtilsCommon.BasePath}Resources/PrintTemplates/Diagnose2.frx", $"{UtilsCommon.BasePath}Resources/PrintTemplates/Diagnose3.frx" };
        public static List<string> VisitMenuTypes = new List<string> { "描述", "意见" };
    }
    public class AgeCalculator
    {
        /// <summary>
        /// 获取年龄
        /// </summary>
        public static int GetAge(string birthday)
        {
            if (string.IsNullOrWhiteSpace(birthday))
                return 0;
            DateTime birthDate = DateTime.Parse(birthday);
            var today = DateTime.Today;
            int age = today.Year - birthDate.Year;
            if (birthDate.Date > today.AddYears(-age)) age--;
            return age < 0 ? 0 : age;
        }
    }
}
