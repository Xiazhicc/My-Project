using ColposcopeManager.Configs;
using ColposcopeManager.Core.Dialogs;
using ColposcopeManager.Core.Model;
using ColposcopeManager.Core.Services;
using ColposcopeManager.Core.Utils;
using ColposcopeManager.DBService.DBDals.Case;
using ColposcopeManager.DBService.DBDals.Patients;
using ColposcopeManager.DBService.DBModels.Case;
using ColposcopeManager.DBService.DBModels.Patients;
using Prism.Commands;
using Prism.Services.Dialogs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace ColposcopeManager.ViewModels.Cases.TodayInspect
{
    public class EditFollowUpCaseDialogViewModel : ConfirmDialogViewModel
    {
        #region 定义属性
        public BindObject<PatientModel> CurrentPatient { get; } = new PatientModel();
        public BindObject<CaseModel> CaseModel { get; } = new CaseModel();
        private string _visitdateString;
        public DateTime? Visitdate
        {
            get => DateTime.TryParse(_visitdateString, out var date) ? date : (DateTime?)null;
            set => SetProperty(ref _visitdateString, value.ToString());
        }
        private string _lmpdate;
        public DateTime? LmpDate
        {
            get => DateTime.TryParse(_lmpdate, out var date) ? date : (DateTime?)null;
            set => SetProperty(ref _lmpdate, value.ToString());
        }
        private bool _isEdit;
        public bool isEdit
        {
            get => _isEdit;
            set => SetProperty(ref _isEdit, value);
        }
        #endregion
        #region 定义方法
        #endregion
        private readonly ICaseService _caseService;
        private readonly IPatientService _patientService;
        private readonly IDialogService _dialogService;
        private readonly IUserSessionService _userSession;
        public EditFollowUpCaseDialogViewModel(ICaseService caseService, IPatientService patientService, IDialogService dialogService, IUserSessionService userSession)
        {
            _dialogService = dialogService;
            _patientService = patientService;
            _caseService = caseService;
            _userSession = userSession;
        }
        public override void Confirm()
        {
            if (CurrentPatient.Value == null || string.IsNullOrWhiteSpace(CurrentPatient.Value.PatientNumber))
            {
                Core.Dialogs.Dialog.Error("请先选择患者或添加患者");
                return;
            }
            CaseModel.Value.LastMenstrualPeriod = LmpDate?.ToString("yyyy/MM/dd");
            CaseModel.Value.VisitDate = Visitdate?.ToString("yyyy/MM/dd");
            if (isEdit)
            {
                CaseModel.Value.LastModifierId = _userSession.CurrentUser.UserName;
                _caseService.UpdateCase(CaseModel.Value);
                Core.Dialogs.Dialog.Info("保存成功", $"病例{CaseModel.Value.VisitNumber}修改成功");
            }
            else
            {
                CaseModel.Value.VisitType = 2;
                CaseModel.Value.Age = AgeCalculator.GetAge(CurrentPatient.Value.Birthday).ToString();
                CaseModel.Value.PatientNumber = CurrentPatient.Value.PatientNumber;
                _caseService.AddPatientCase(CaseModel.Value);
                Core.Dialogs.Dialog.Info("保存成功", $"病例{CaseModel.Value.VisitNumber}修改成功");
            }
            var result = new DialogResult(ButtonResult.OK);
            OnRequestClose(result);
        }

        public string GetVisitNumber()
        {
            string code = DateTime.Now.ToString("yyyyMMdd") + UtilsCommon.GenerateRandomCode(6);
            if (_caseService.IsExit("VisitNumber", code))
                return GetVisitNumber();
            else
                return code;
        }
        public override void InitData(IDialogParameters parameters)
        {
            if (parameters.TryGetValue("parameter", out Parameter parameter))
            {
                if (parameter._caseModel != null)
                {
                    isEdit = true;
                    DialogTitle = "编辑复诊病例";
                    CaseModel.Value = parameter._caseModel;
                    CurrentPatient.Value = parameter._patientModel;
                    CaseModel.Value.Age = AgeCalculator.GetAge(CurrentPatient.Value.Birthday).ToString();
                    Visitdate = DateTime.Parse(CaseModel.Value.VisitDate);
                }
                else
                {
                    isEdit = false;
                    DialogTitle = "添加复诊病例";
                    CurrentPatient.Value = parameter._patientModel;
                    CaseModel.Value.VisitNumber = GetVisitNumber();
                    CaseModel.Value.CaseNumber = parameter._prevCase.CaseNumber;
                    CaseModel.Value.PreviousNumber = parameter._prevCase.VisitNumber;
                    Visitdate = DateTime.Now;
                }
            }
        }
        public class Parameter
        {
            public bool _isEdit = true;
            public PatientModel _patientModel;
            public CaseModel _prevCase;
            public CaseModel _caseModel;
            public Parameter(PatientModel patientModel, CaseModel caseModel, CaseModel prevNumber)
            {
                _patientModel = patientModel;
                _caseModel = caseModel;
                _prevCase = prevNumber;
            }
        }
    }
}
