using ColposcopeManager.Core.Configs;
using ColposcopeManager.Core.Logger;
using ColposcopeManager.Core.Model;
using ColposcopeManager.Core.Utils;
using ColposcopeManager.DBService.DBModels.Case;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Printing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Imaging;

namespace ColposcopeManager.Utils
{
    public class PrinterUtils
    {
        public static PrintDiagnoseModel VisitResultToPrinterModel(VisitResultModel visitResult, CaseViewModel caseViewModel, List<VisitImagesViewModel> visitImgs)
        {
            PrintDiagnoseModel printDiagnose = new PrintDiagnoseModel();
            if (visitResult != null && !string.IsNullOrWhiteSpace(visitResult.ImageIds))
            {
                printDiagnose.HospitalLogo = UtilsCommon.ConvertBitmapImageToBytes(Application.Current.FindResource("hospital") as BitmapImage);
                printDiagnose.HospitalName = AppConfig.HospitalName;
                printDiagnose.VisitNumber = caseViewModel.VisitNumber;
                printDiagnose.VisitDate = caseViewModel.VisitDate;
                printDiagnose.DoctorName = caseViewModel.DoctorName;
                printDiagnose.Patient_Name = caseViewModel.PatientName;
                printDiagnose.Patient_Age = caseViewModel.Age;
                printDiagnose.Patient_Sex = "女";
                printDiagnose.InspectionBodyPart = visitResult.InspectionBodyPart;
                printDiagnose.VisitType = caseViewModel.VisitType != 1 ? "复诊" : "初诊";
                printDiagnose.Patient_LastMenstrualPeriod = caseViewModel.LastMenstrualPeriod;
                printDiagnose.Patient_MaritalStatus = caseViewModel.MaritalStatus;
                printDiagnose.PatientNarration = visitResult.PatientNarration;
                printDiagnose.Diagnosis = visitResult.Diagnosis;
                printDiagnose.PI_ObserveAnalysis = visitResult.ObserveAnalysis;
                printDiagnose.PI_Suggestion = visitResult.Recommend;
                var type = printDiagnose.GetType();
                for (int i = 0; i < visitImgs.Count; i++)
                {
                    var item = visitImgs[i];
                    PropertyInfo propertyInfo = type.GetProperty($"VisitImage{i + 1}", BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);
                    if (propertyInfo != null)
                    {
                        object dynmicValue = UtilsCommon.ConvertBitmapImageToBytes(item.ImageUrl);
                        propertyInfo.SetValue(printDiagnose, dynmicValue, null);
                    }
                }
                var rciUrls = visitResult.RCI_ImageUrl.Split(';');
                for (int i = 0; i < rciUrls.Length; i++)
                {
                    var item = rciUrls[i];
                    PropertyInfo propertyInfo = type.GetProperty($"RCIImage{i + 1}", BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);
                    if (propertyInfo != null)
                    {
                        object dynmicValue = UtilsCommon.ConvertBitmapImageToBytes(AppConfig.ImageSavePath + item);
                        propertyInfo.SetValue(printDiagnose, dynmicValue, null);
                    }
                }
                printDiagnose.RCI_BJ = visitResult.RCI_BJ;
                printDiagnose.RCI_YS = visitResult.RCI_YS;
                printDiagnose.RCI_XG = visitResult.RCI_XG;
                printDiagnose.RCI_DFY = visitResult.RCI_DFY;
                printDiagnose.RCI_BJF = "" + visitResult.RCI_BJF;
                printDiagnose.RCI_YSF = "" + visitResult.RCI_YSF;
                printDiagnose.RCI_XGF = "" + visitResult.RCI_XGF;
                printDiagnose.RCI_DFYF = "" + visitResult.RCI_DFYF;
                printDiagnose.RCI_TotalScore = "" + visitResult.RCI_TotalScore;
            }
            return printDiagnose;
        }
    }
}
