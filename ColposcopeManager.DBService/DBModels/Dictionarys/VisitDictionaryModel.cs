using DBBaseLibrary.MappingUtils;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ColposcopeManager.DBService.DBModels.Dictionarys
{
    [Table("user_info_visitdictionary")]
    public class VisitDictionaryModel : BindableBase
    {
        public int Id { get; set; }
        /// <summary>
        /// 术语名称
        /// </summary>
        [Column("DictionaryName")]
        public string DictionaryName { get; set; }
        /// <summary>
        /// 术语内容
        /// </summary>
        [Column("DictionaryContent")]
        public string DictionaryContent { get; set; }
        /// <summary>
        /// 类型名称
        /// </summary>
        [Column("TypeName")]
        public string TypeName { get; set; }
        /// <summary>
        /// 字典类别 1-术语；2-意见
        /// </summary>
        [Column("Type")]
        public string Type { get; set; }
        /// <summary>
        /// 父级Id
        /// </summary>
        [Column("ParentId")]
        public int ParentId { get; set; }
        /// <summary>
        /// 创建医生Id
        /// </summary>
        [Column("CreatorId")]
        public string CreatorId { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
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

    public class VisitDictionaryViewModel : VisitDictionaryModel
    {
        public string CreatorName { get; set; }
        public string ParentDictionaryName { get; set; }
        private bool _isSelected;
        public bool IsSelected
        {
            get => _isSelected;
            set => SetProperty(ref _isSelected, value);
        }
        public List<VisitDictionaryViewModel> Items { get; set; }
        public List<VisitDictionaryViewModel> ParentItems { get; set; }
    }
}
