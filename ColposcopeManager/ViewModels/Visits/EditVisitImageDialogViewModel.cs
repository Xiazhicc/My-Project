using ColposcopeManager.Core.CustomerControl.PictureEditor.DrawTools;
using ColposcopeManager.Core.Dialogs;
using ColposcopeManager.Core.Model;
using ColposcopeManager.Core.Services;
using ColposcopeManager.Core.Utils;
using ColposcopeManager.DBService.DBDals.Case;
using ColposcopeManager.DBService.DBModels.Case;
using ColposcopeManager.DBService.DBModels.Patients;
using ColposcopeManager.Views.Visits;
using Prism.Commands;
using Prism.Events;
using Prism.Regions;
using Prism.Services.Dialogs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace ColposcopeManager.ViewModels.Visits
{
    public class EditVisitImageDialogViewModel : ConfirmDialogViewModel
    {
        #region 定义属性
        public BindObject<PatientModel> CurrentPatient { get; } = new PatientModel();
        public BindObject<CaseViewModel> CurrentCase { get; } = new CaseViewModel();
        public BindObject<BitmapSource> CurrentImage { get; } = new BindObject<BitmapSource>();
        private List<VisitImagesViewModel> _visitImgItems;
        public List<VisitImagesViewModel> VisitImgItems
        {
            get => _visitImgItems;
            set => SetProperty(ref _visitImgItems, value);
        }
        private List<ToolBoxItem> _toolBoxItems;
        public List<ToolBoxItem> ToolBoxItems
        {
            get => _toolBoxItems;
            set => SetProperty(ref _toolBoxItems, value);
        }
        public BindObject<string> ToolType { get; set; } = "";
        public BindObject<SolidColorBrush> Brush { get; set; } = Brushes.Red;
        public BindObject<int> FontSize { get; set; } = 12;
        public BindObject<UInt32> StrokeThickness { get; set; } = 2;
        public BindObject<ToolBoxItem> SelectedDrawTool { get; } = new BindObject<ToolBoxItem>();
        #endregion
        #region 定义方法
        public ICommand SelectDrawToolCommand { get; }
        public ICommand EditImageCommand { get; }
        #endregion
        private readonly ICaseService _caseService;
        private readonly IRegionManager _regionManager;
        public EditVisitImageDialogViewModel(IUserSessionService userSession, ICaseService caseService, IEventAggregator eventAggregator, IRegionManager regionManager)
        {
            _regionManager = regionManager;
            _caseService = caseService;
            SelectDrawToolCommand = new DelegateCommand<ToolBoxItem>(SelectDrawTool);
            EditImageCommand = new DelegateCommand<string>(EditImage);
            ToolBoxItems = new List<ToolBoxItem>
            {
                 new ToolBoxItem("指针", "", null),
                 new ToolBoxItem("画笔", "", typeof(PenDrawTool)),
                 new ToolBoxItem("直尺", null, typeof(RangingDrawTool)),
                 new ToolBoxItem("直线", "", typeof(LineDrawTool)),
                 new ToolBoxItem("箭头", "", typeof(ArrowDrawTool)),
                 new ToolBoxItem("1", "","1", typeof(TextDrawTool)),
                 new ToolBoxItem("2", "","2", typeof(TextDrawTool)),
                 new ToolBoxItem("3", "","3", typeof(TextDrawTool)),
                 new ToolBoxItem("4", "","4", typeof(TextDrawTool)),
                 new ToolBoxItem("X1", "","X1", typeof(TextDrawTool)),
                 new ToolBoxItem("X2", "","X2", typeof(TextDrawTool)),
                 new ToolBoxItem("X3", "","X3", typeof(TextDrawTool)),
                 new ToolBoxItem("X4", "","X4", typeof(TextDrawTool)),
                 new ToolBoxItem("A", "","A", typeof(TextDrawTool)),
                 new ToolBoxItem("B", "","B", typeof(TextDrawTool)),
                 new ToolBoxItem("C", "","C", typeof(TextDrawTool)),
                 new ToolBoxItem("D", "","D", typeof(TextDrawTool)),
                 new ToolBoxItem("橡皮擦", "", typeof(EraseDrawTool)),
            };
        }
        public override void InitData(IDialogParameters parameters)
        {
            if (editVisitImageView != null)
            {
                editVisitImageView.DrawCanvas.Clear();
            }
            if (parameters.TryGetValue("parameter", out Parameter parameter))
            {
                CurrentImage.Value = parameter._imgUrl;
                //进入页面时加载数据 
            }
        }
        public EditVisitImageDialog editVisitImageView;
        public void Loaded(UserControl content)
        {
            if (content is EditVisitImageDialog view)
            {
                editVisitImageView = view;
            }
        }
        private void SelectDrawTool(ToolBoxItem drawTool)
        {
            ToolBoxItems.ForEach(a => a.IsSelected = false);
            SelectedDrawTool.Value = drawTool;
            SelectedDrawTool.Value.IsSelected = true;
        }
        private void EditImage(string type)
        {
            switch (type)
            {
                case "1":
                    CurrentImage.Value = ImageHelper.RotateImage(CurrentImage, 90);
                    break;
                case "2":
                    CurrentImage.Value = ImageHelper.InvertImage(CurrentImage);
                    break;
                case "3":
                    CurrentImage.Value = ImageHelper.MirrorImage(CurrentImage);
                    break;
            }
        }
        public override void Confirm()
        {
            var scale = CurrentImage.Value.PixelWidth / editVisitImageView.DrawViewer.ActualWidth;
            var bitmap = UtilsCommon.RenderControlToBitmap(editVisitImageView.DrawViewer, scale);
            var parameter = new DialogParameters() { { "parameter", bitmap } };
            var result = new DialogResult(ButtonResult.OK, parameter);
            OnRequestClose(result);
        }
        public class Parameter
        {
            public BitmapSource _imgUrl;
            public Parameter(BitmapSource imgUrl)
            {
                _imgUrl = imgUrl;
            }
        }
    }
}
