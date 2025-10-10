using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;

namespace ColposcopeManager.ViewModels.Visits
{
    public class PathologyImageVM : BindableBase
    {
        public Guid Id { get; set; }
        private DateTime _DateToken;
        private MediaType _MediaType;
        /// <summary>
        /// 拍摄日期
        /// </summary>
        public DateTime DateToken
        {
            get => _DateToken;
            set => SetProperty(ref _DateToken, value);
        }
        /// <summary>
        /// 媒体类型
        /// </summary>
        public MediaType MediaType
        {
            get => _MediaType;
            set => SetProperty(ref _MediaType, value);
        }
    }
}
