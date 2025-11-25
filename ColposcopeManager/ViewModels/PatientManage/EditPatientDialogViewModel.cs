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
        public BindObject<string> IDType { get; } = new BindObject<string>();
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
            errorMessage = string.Empty;

            if (patient == null)
            {
                errorMessage = "患者信息为空，请重新输入。";
                return false;
            }

            if (string.IsNullOrWhiteSpace(patient.Name))
            {
                errorMessage = "患者姓名不能为空。";
                return false;
            }
            if (!Validator.RegexMatch(patient.Name, Validator.NameRegex, "姓名只能包含汉字或英文，长度1~10个字符。", out errorMessage))
                return false;

            if (string.IsNullOrWhiteSpace(patient.PhoneNumber))
            {
                errorMessage = "联系电话不能为空。";
                return false;
            }
            if (!Validator.RegexMatch(patient.PhoneNumber.Trim(), Validator.Phone, "联系电话格式不正确，应为11位手机号。", out errorMessage))
                return false;

            if (string.IsNullOrWhiteSpace(IDType.Value))
            {
                errorMessage = "证件类型不能为空。";
                return false;
            }

            if (string.IsNullOrWhiteSpace(patient.IDCardNumber))
            {
                errorMessage = "证件号码不能为空。";
                return false;
            }

            // ====== 新增生日验证 ======
            if (string.IsNullOrWhiteSpace(patient.Birthday))
            {
                errorMessage = "出生日期不能为空。";
                return false;
            }

            if (!DateTime.TryParse(patient.Birthday, out DateTime birthDate))
            {
                errorMessage = "出生日期格式不正确。";
                return false;
            }

            if (birthDate > DateTime.Today)
            {
                errorMessage = "出生日期不能晚于今天。";
                return false;
            }

            int age = DateTime.Today.Year - birthDate.Year;
            if (birthDate > DateTime.Today.AddYears(-age)) age--;
            if (age < 14)
            {
                errorMessage = "患者年龄不能小于14周岁。";
                return false;
            }
            // ====== 生日验证结束 ======

            switch (IDType.Value.Trim())
            {
                case "居民身份证":
                    if (!Validator.ValidateChineseIdNumber(patient.IDCardNumber.Trim(), out errorMessage))
                    {
                        if (string.IsNullOrWhiteSpace(errorMessage))
                            errorMessage = "身份证号码格式或地区码不正确。";
                        return false;
                    }
                    string idBirthPart = patient.IDCardNumber.Substring(6, 8); // 从身份证取出 yyyyMMdd
                    if (DateTime.TryParseExact(idBirthPart, "yyyyMMdd", null, System.Globalization.DateTimeStyles.None, out DateTime idBirth)
                        && DateTime.TryParse(patient.Birthday, out DateTime formBirth))
                    {
                        if (idBirth.Date != formBirth.Date)
                        {
                            errorMessage = "身份证号码不合法:出生日期与填写的出生日期不一致。";
                            return false;
                        }
                    }
                    break;

                case "护照":
                case "港澳居民来往内地通行证":
                case "台湾居民来往大陆通行证":
                    if (!Validator.ValidateInternationalPassportValidator(patient.IDCardNumber.Trim(), out errorMessage))
                    {
                        if (string.IsNullOrWhiteSpace(errorMessage))
                            errorMessage = "护照或通行证号码格式不正确。";
                        return false;
                    }
                    break;
                default:
                    break;
            }

            if (string.IsNullOrWhiteSpace(patient.BloodType))
            {
                errorMessage = "血型不能为空。";
                return false;
            }

            errorMessage = string.Empty;
            return true;
        }



        public override void Confirm()
        {
            if (CurrentPatient.Value == null)
            {
                Core.Dialogs.Dialog.Error("患者信息为空，请重新输入");
                return;
            }

            List<string> missingFields = new List<string>();

            if (Birthday == null)
                missingFields.Add("出生日期");

            if (string.IsNullOrWhiteSpace(CurrentPatient.Value.PhoneNumber))
                missingFields.Add("联系电话");

            if (string.IsNullOrEmpty(IDType.Value))
                missingFields.Add("证件类型");

            if (string.IsNullOrWhiteSpace(CurrentPatient.Value.IDCardNumber))
                missingFields.Add("证件号码");

            if (string.IsNullOrEmpty(CurrentPatient.Value.BloodType))
                missingFields.Add("血型");

            if (missingFields.Count > 0)
            {
                string message = "以下必填项未填写：\n" + string.Join("\n", missingFields);
                Core.Dialogs.Dialog.Error(message);
                return;
            }

            CurrentPatient.Value.Birthday = Birthday?.ToString("yyyy/MM/dd");

            if (!ValidatePatient(CurrentPatient.Value, out string errorMsg))
            {
                Core.Dialogs.Dialog.Error(errorMsg);
                return;
            }
            string msg;
            if (string.IsNullOrWhiteSpace(CurrentPatient.Value.PatientNumber))
            {
                msg = _patientService.AddPatient(CurrentPatient.Value);
                if (msg == "ok")
                    Core.Dialogs.Dialog.Info("保存成功", $"患者 {CurrentPatient.Value.Name} 添加成功");
                else
                    Core.Dialogs.Dialog.Error("保存失败", $"患者 {CurrentPatient.Value.Name} 添加失败");
            }
            else
            {
                msg = _patientService.UpdatePatient(CurrentPatient.Value);
                if (msg == "ok")
                    Core.Dialogs.Dialog.Info("保存成功", $"患者 {CurrentPatient.Value.Name} 修改成功");
                else
                    Core.Dialogs.Dialog.Error("保存失败", $"患者 {CurrentPatient.Value.Name} 修改失败");
            }
            var result = new DialogResult(ButtonResult.OK);
            OnRequestClose(result);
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
