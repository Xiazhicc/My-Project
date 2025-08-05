using DBBaseLibrary.MappingUtils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ColposcopeManager.DBService.DBModels.Patients
{
    [Table("user_info_patients")]
    public class PatientModel
    {
        public int Id { get; set; }
        public string Age { get; set; }
        /// <summary>
        /// 患者标识码
        /// </summary>
        [Column("PatientNumber")]
        public string PatientNumber { get; set; }
        /// <summary>
        /// 患者姓名
        /// </summary>
        [Column("Name")]
        public string Name { get; set; }
        /// <summary>
        /// 出生日期
        /// </summary>
        [Column("Birthday")]
        public string Birthday { get; set; }
        /// <summary>
        /// 身份证号
        /// </summary>
        [Column("IDCardNumber")]
        public string IDCardNumber { get; set; }
        /// <summary>
        /// 联系电话
        /// </summary>
        [Column("PhoneNumber")]
        public string PhoneNumber { get; set; }
        /// <summary>
        /// 血型
        /// </summary>
        [Column("BloodType")]
        public string BloodType { get; set; }
        /// <summary>
        /// 地址
        /// </summary>
        [Column("Address")]
        public string Address { get; set; }
        /// <summary>
        /// 职业
        /// </summary>
        [Column("Career")]
        public string Career { get; set; }
        [Column("CreatorId")]
        public string CreatorId { get; set; }
        [Column("CreationTime")]
        public string CreationTime { get; set; }
        /// <summary>
        /// 最后修改ID
        /// </summary>
        [Column("LastModifierId")]
        public string LastModifierId { get; set; }
        /// <summary>
        /// 最后修改时间
        /// </summary>
        [Column("LastModificationTime")]
        public string LastModificationTime { get; set; }
        /// <summary>
        /// 账号状态：1-正常；2-已删除
        /// </summary>
        public int? State { get; set; }
    }
}
