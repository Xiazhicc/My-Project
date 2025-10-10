using ColposcopeManager.Configs;
using ColposcopeManager.Core.Dialogs;
using ColposcopeManager.Core.Model;
using ColposcopeManager.Core.Services;
using ColposcopeManager.Core.Utils;
using ColposcopeManager.DBService.DBDals.Case;
using ColposcopeManager.DBService.DBDals.Dictionarys;
using ColposcopeManager.DBService.DBDals.Patients;
using ColposcopeManager.DBService.DBModels.Case;
using ColposcopeManager.DBService.DBModels.Dictionarys;
using ColposcopeManager.DBService.DBModels.Patients;
using Prism.Commands;
using Prism.Mvvm;
using Prism.Services.Dialogs;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace ColposcopeManager.ViewModels.Cases
{
    public class EditVisitReportDialogViewModel : ConfirmDialogViewModel
    {
        #region 定义属性
        public BindObject<PatientModel> CurrentPatient { get; } = new PatientModel();
        public BindObject<VisitResultModel> CurrentVisitResult { get; } = new VisitResultModel();
        public BindObject<CaseModel> CaseModel { get; } = new CaseModel();
        /// <summary>
        /// 检查项目数据集
        /// </summary>
        public BindObject<List<DictionaryModel>> DictionaryList { get; } = new List<DictionaryModel>();
        /// <summary>
        /// 选择的检查项目
        /// </summary>
        public BindObject<IList> SelectedInspectionItems { get; } = new List<DictionaryModel>();
        private List<VisitImagesViewModel> _visitImgItems;
        /// <summary>
        /// 患者病理图片集合
        /// </summary>
        public List<VisitImagesViewModel> VisitImgItems
        {
            get => _visitImgItems;
            set => SetProperty(ref _visitImgItems, value);
        }
        private List<VisitImagesViewModel> _selectVisitImg;
        /// <summary>
        /// 选择的病理图片集合
        /// </summary>
        public List<VisitImagesViewModel> SelectVisitImg
        {
            get => _selectVisitImg;
            set => SetProperty(ref _selectVisitImg, value);
        }
        public BindObject<string> IDType { get; }
        private bool _isEdit;
        public bool isEdit
        {
            get => _isEdit;
            set => SetProperty(ref _isEdit, value);
        }
        public BindObject<bool> IsShowVisitList { get; } = false;
        #endregion
        #region 定义方法
        public ICommand SelectImageCommand { get; }
        public ICommand ShowVisitImgListCommand { get; }
        #endregion
        private readonly ICaseService _caseService;
        private readonly IPatientService _patientService;
        private readonly IUserSessionService _userSession;
        private readonly IDictionaryService _dictionaryService;
        public EditVisitReportDialogViewModel(IDictionaryService dictionaryService, ICaseService caseService, IPatientService patientService, IUserSessionService userSession)
        {
            _caseService = caseService;
            _patientService = patientService;
            _userSession = userSession;
            _dictionaryService = dictionaryService;
            SelectImageCommand = new DelegateCommand<VisitImagesViewModel>(SelectImage);
            ShowVisitImgListCommand = new DelegateCommand(ShowVisitImgList);
        }
        public override void Confirm()
        {
            if (SelectedInspectionItems.Value == null || SelectedInspectionItems.Value.Count <= 0)
            {
                Core.Dialogs.Dialog.Error("请选择检查项目"); return;
            }
            if (string.IsNullOrWhiteSpace(CurrentVisitResult.Value.Diagnosis))
            {
                Core.Dialogs.Dialog.Error("请填写诊断结果"); return;
            }
            if (string.IsNullOrWhiteSpace(CurrentVisitResult.Value.PatientNarration))
            {
                Core.Dialogs.Dialog.Error("请填写患者主述"); return;
            }
            if (SelectVisitImg == null || SelectVisitImg.Count <= 0)
            {
                Core.Dialogs.Dialog.Error("请选择患者病理图片"); return;
            }
            var temps = SelectedInspectionItems.Value.Cast<DictionaryModel>();
            if (temps != null)
            {
                CurrentVisitResult.Value.InspectionItems = string.Join(",", temps.Select(c => c.Name));
            }
            CurrentVisitResult.Value.VisitNumber = CaseModel.Value.VisitNumber;
            CurrentVisitResult.Value.ImageIds = string.Join(",", SelectVisitImg.Select(c => c.Id));
            if (CurrentVisitResult.Value.Id <= 0)
            {
                if (_caseService.AddVisitResult(CurrentVisitResult.Value) != null)
                {
                    Core.Dialogs.Dialog.Info("保存成功", $"{CurrentVisitResult.Value.VisitNumber}检查报告数据添加成功");
                }
            }
            else
            {
                if (_caseService.UpdateVisitResult(CurrentVisitResult.Value) != null)
                {
                    Core.Dialogs.Dialog.Info("保存成功", $"{CurrentVisitResult.Value.VisitNumber}检查报告数据修改成功");
                }
            }
            var result = new DialogResult(ButtonResult.OK);
            OnRequestClose(result);
        }

        public override void InitData(IDialogParameters parameters)
        {
            DictionaryList.Value = _dictionaryService.GetDictionaryList((int)DataType.JCXM);
            if (parameters.TryGetValue("parameter", out Parameter parameter) && parameter != null)
            {
                if (parameter._isEdit)
                {
                    isEdit = true;
                    DialogTitle = "编辑检查报告";
                }
                else
                {
                    isEdit = false;
                    DialogTitle = "检查报告";
                }
                CaseModel.Value = parameter._caseModel;
                CurrentPatient.Value = _caseService.GetPatient(CaseModel.Value.PatientNumber);
                VisitImgItems = _caseService.GetVisitImages(CaseModel.Value.VisitNumber);
                if (VisitImgItems != null && VisitImgItems.Count > 0)
                {
                    VisitImgItems.ForEach(c => { c.ImageUrl = UtilsCommon.BasePath + c.ImageUrl; });
                }
                CurrentVisitResult.Value = _caseService.GetVisitResult(CaseModel.Value.VisitNumber);
                if (CurrentVisitResult.Value == null)
                {
                    CurrentVisitResult.Value = new VisitResultModel();
                }
                else
                {
                    var imgIds = CurrentVisitResult.Value.ImageIds.Split(',');
                    if (SelectVisitImg == null)
                        SelectVisitImg = new List<VisitImagesViewModel>();
                    foreach (var item in imgIds)
                    {
                        var imgItem = VisitImgItems.Find(c => c.Id.ToString() == item);
                        imgItem.IsSelected = true;
                        SelectVisitImg.Add(imgItem);
                    }
                    var inspectionItems = CurrentVisitResult.Value.InspectionItems.Split(',');
                    foreach (var item in inspectionItems)
                    {
                        SelectedInspectionItems.Value.Add(DictionaryList.Value.Find(c => c.Name == item));
                    }
                }
            }
        }
        private void SelectImage(VisitImagesViewModel model)
        {
            if (model != null)
            {
                if (SelectVisitImg == null)
                    SelectVisitImg = new List<VisitImagesViewModel>();
                if (model.IsSelected || SelectVisitImg.Count < 4)
                {
                    model.IsSelected = !model.IsSelected;
                    SelectVisitImg = VisitImgItems.FindAll(c => c.IsSelected).ToList();
                }
                else
                {
                    Core.Dialogs.Dialog.Error("报告图像最多可选择四张"); return;
                }
            }
        }
        private void ShowVisitImgList()
        {
            IsShowVisitList.Value = !IsShowVisitList.Value;
        }
        public class Parameter
        {
            public bool _isEdit = true;
            public CaseModel _caseModel;
            public Parameter(CaseModel caseModel)
            {
                _caseModel = caseModel;
            }
        }
    }
}
