using ColposcopeManager.Configs;
using ColposcopeManager.Core.Dialogs;
using ColposcopeManager.Core.Model;
using ColposcopeManager.Core.Services;
using ColposcopeManager.Core.Utils;
using ColposcopeManager.DBService.DBDals.Patients;
using ColposcopeManager.DBService.DBModels.Case;
using ColposcopeManager.DBService.DBModels.Patients;
using MySqlX.XDevAPI.Common;
using Prism.Commands;
using Prism.Services.Dialogs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace ColposcopeManager.ViewModels.PatientManage
{
    public class EditPatientDialogViewModel : ConfirmDialogViewModel
    {
        #region 定义属性
        public BindObject<PatientModel> CurrentPatient { get; } = new PatientModel();
        private string _birthdayString;
        public DateTime? Birthday
        {
            get => DateTime.TryParse(_birthdayString, out var date) ? date : (DateTime?)null;
            set => SetProperty(ref _birthdayString, value.ToString());
        }
        public BindObject<string> IDType { get; }
        public bool IsEdit = false;
        #endregion
        #region 定义方法
        #endregion
        private readonly IPatientService _patientService;
        private readonly IUserSessionService _userSession;
        public EditPatientDialogViewModel(IPatientService patientService, IUserSessionService userSession)
        {
            _patientService = patientService;
            _userSession = userSession;
        }
        public bool ValidatePatient(PatientModel patient, out string errorMessage)
        {
            if (!Validator.Required(patient.Name, "患者名称", out errorMessage) || !Validator.RegexMatch(patient.Name, Validator.NameRegex, "姓名只能包含汉字,英文,长度在1-10之间", out errorMessage))
            {
                return false;
            }
            if (!string.IsNullOrWhiteSpace(patient.PhoneNumber) && !Validator.RegexMatch(patient.PhoneNumber, Validator.Phone, "不是合格的手机号", out errorMessage))
            {
                return false;
            }
            if (!string.IsNullOrWhiteSpace(patient.IDCardNumber))
            {
                if (patient.IDCardNumber.Length < 5)
                {
                    if (!Validator.ValidateChineseIdNumberLast4(patient.IDCardNumber, out errorMessage))
                        return false;
                }
                else if (!Validator.ValidateChineseIdNumber(patient.IDCardNumber, out errorMessage))
                    return false;
            }
            return true;
        }
        public override void Confirm()
        {
            string errorMsg = "";
            if (CurrentPatient.Value != null)
            {
                if (Birthday == null)
                {
                    Core.Dialogs.Dialog.Error("请选择患者的出生日期");
                    return;
                }
                CurrentPatient.Value.Birthday = Birthday?.ToString("yyyy/MM/dd");
                if (!ValidatePatient(CurrentPatient.Value, out errorMsg))
                {
                    Core.Dialogs.Dialog.Error(errorMsg);
                    return;
                }
                if (string.IsNullOrWhiteSpace(CurrentPatient.Value.PatientNumber))
                {
                    var msg = _patientService.AddPatient(CurrentPatient.Value);
                    if (msg == "ok")
                        Core.Dialogs.Dialog.Info("保存成功", $"患者{CurrentPatient.Value.Name}添加成功");
                    else
                        Core.Dialogs.Dialog.Info("保存失败", $"患者{CurrentPatient.Value.Name}添加失败");
                }
                else
                {
                    var msg = _patientService.UpdatePatient(CurrentPatient.Value);
                    if (msg == "ok")
                        Core.Dialogs.Dialog.Info("保存成功", $"患者{CurrentPatient.Value.Name}修改成功");
                    else
                        Core.Dialogs.Dialog.Info("保存失败", $"患者{CurrentPatient.Value.Name}修改失败");
                }
                var result = new DialogResult(ButtonResult.OK);
                OnRequestClose(result);
            }
        }

        public override void InitData(IDialogParameters parameters)
        {
            if (parameters.TryGetValue("parameter", out Parameter parameter))
            {
                //IsEdit = parameter._isEdit;
                if (!parameter._isEdit)
                {
                    DialogTitle = "患者信息";
                    CurrentPatient.Value = parameter._patientModel;
                }
                else if (null != parameter._patientModel)
                {
                    DialogTitle = "编辑患者信息";
                    CurrentPatient.Value = parameter._patientModel;
                    Birthday = DateTime.Parse(CurrentPatient.Value.Birthday);
                }
            }
            else
            {
                DialogTitle = "新增患者";
                CurrentPatient.Value = new PatientModel();
            }
        }
        public class Parameter
        {
            public bool _isEdit = true;
            public PatientModel _patientModel;
            public Parameter(PatientModel patientModel)
            {
                _patientModel = patientModel;
            }
        }
    }
}
