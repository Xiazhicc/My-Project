using ColposcopeManager.Core.Model;
using ColposcopeManager.Core.ViewModels;
using ColposcopeManager.DBService.DBDals.Dictionarys;
using ColposcopeManager.DBService.DBModels.Case;
using ColposcopeManager.DBService.DBModels.Dictionarys;
using ColposcopeManager.DBService.DBModels.Patients;
using Prism.Commands;
using Prism.Events;
using Prism.Regions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace ColposcopeManager.ViewModels.Settings
{
    public class SettingIndexViewModel : DockViewModel
    {
        #region 定义属性
        public BindObject<List<DictionaryViewModel>> DictionaryList { get; } = new List<DictionaryViewModel>();
        public BindObject<int> PageIndex { get; } = 1;
        public BindObject<int> MaxPage { get; } = 1;
        private int PageSize = 32;
        #endregion
        #region 定义方法
        #endregion
        private readonly IDictionaryService _dictionaryService;
        public SettingIndexViewModel(IDictionaryService dictionaryService, IEventAggregator eventAggregator) : base(eventAggregator)
        {
            _dictionaryService = dictionaryService;
        }
        public override void OnNavigatedTo(NavigationContext navigationContext)
        {
            base.OnNavigatedTo(navigationContext);
            //进入页面时加载数据 
            InitDate();
        }
        private void InitDate()
        {
            PageIndex.Value = 1;
            var total = _dictionaryService.GetDictionaryListTotal(0);
            MaxPage.Value = (total / PageSize) + (total % PageSize > 0 ? 1 : 0);
            DictionaryList.Value = _dictionaryService.GetDictionaryList(PageIndex.Value, PageSize, 0);
        }
    }
}
