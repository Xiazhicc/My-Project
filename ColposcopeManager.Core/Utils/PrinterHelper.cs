using ColposcopeManager.Core.Configs;
using ColposcopeManager.Core.Logger;
using ColposcopeManager.Core.Model;
using FastReport;
using Spire.Pdf;
using Spire.Pdf.Graphics;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ColposcopeManager.Core.Utils
{
    public class PrinterHelper
    {
        public static bool PrinterExists(string printerName)
        {
            foreach (string availablePrinter in PrinterSettings.InstalledPrinters)
            {
                if (availablePrinter.Equals(printerName, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }
        #region 诊断报告
        #region 诊断
        /// <summary>
        ///  打印诊断报告
        /// </summary>
        /// <param name="datas"></param>
        public static void Print_DiagnoseReport(PrintDiagnoseModel data)
        {
            data.HospitalName = AppConfig.HospitalName;
            Print_DiagnoseReport(new List<PrintDiagnoseModel> { data });
        }
        /// <summary>
        /// 打印诊断报告
        /// </summary>
        public static void Print_DiagnoseReport(IEnumerable<PrintDiagnoseModel> datas)
        {
            PrintReport(AppConfig.Print_Diagnose_Template, AppConfig.Print_IsShowPreview, "诊断报告", AppConfig.Print_PrinterName, datas);
        }
        //private static PrintDiagnoseModel BuildPrintDiagnose(MedicalRecordVM medicalRecord)
        //{

        //    var pd = new PrintDiagnoseModel()
        //    {
        //        Patient_Code = medicalRecord.Patient_Code,
        //        Patient_Name = medicalRecord.Patient?.Name ?? "",
        //        Patient_Age = medicalRecord.Patient?.Age.ToString() ?? "",
        //        Patient_Sex = EnumHelper.GetDescription(typeof(Genders), medicalRecord.Patient?.Gender),
        //        Inspection_BodyPart = EnumHelper.GetDescription(typeof(BodyParts), medicalRecord.Patient?.Inspection_BodyPart),
        //        Doctor = medicalRecord.Treatment_Doctor?.Name,
        //        Department = medicalRecord.Submitting_Department?.Name,
        //        InspectionDate = medicalRecord.Inspection_Date,
        //        Diagnosis = medicalRecord.Diagnosis,
        //        PI_Analysis = medicalRecord.PI_Analysis,
        //        PI_Diagnosis = medicalRecord.PI_Diagnosis,
        //        PI_Suggestion = medicalRecord.PI_Suggestion,

        //    };
        //    for (int i = 0; i < medicalRecord.PI_SelectedPathologyImages.Count; i++)
        //    {
        //        var item = medicalRecord.PI_SelectedPathologyImages[i];
        //        if (null == item || item.PreviewImage == null)
        //        {
        //            continue;
        //        }
        //        if (i == 0)
        //        {
        //            pd.Image1 = ImageConverterHelper.ConvertBitmapImageToBytes(item.PreviewImage);
        //            pd.Image1_Name = item.Name;
        //        }
        //        if (i == 1)
        //        {
        //            pd.Image2 = ImageConverterHelper.ConvertBitmapImageToBytes(item.PreviewImage);
        //            pd.Image2_Name = item.Name;
        //        }
        //        if (i == 2)
        //        {
        //            pd.Image3 = ImageConverterHelper.ConvertBitmapImageToBytes(item.PreviewImage);
        //            pd.Image3_Name = item.Name;
        //        }
        //        if (i == 3)
        //        {
        //            pd.Image4 = ImageConverterHelper.ConvertBitmapImageToBytes(item.PreviewImage);
        //            pd.Image4_Name = item.Name;
        //        }
        //    }
        //    return pd;
        //}
        #endregion
        #endregion

        /// <summary>
        /// 打印
        /// </summary>
        /// <param name="templateFile">模板文件</param>
        /// <param name="isShowPreview">是否预览</param>
        /// <param name="printerName">打印机</param>
        /// <param name="previevTitle">预览标题</param>
        /// <param name="datas">数据</param>
        public static void PrintReport(string templateFile, bool isShowPreview, string previevTitle, string printerName, IEnumerable datas)
        {
            try
            {

                using (var report = new Report())
                {
                    report.Load(templateFile);
                    report.DoublePass = true;
                    report.RegisterData(datas, "Datas");
                    report.PrintSettings.ShowDialog = false;
                    report.FileName = "pdf";
                    FastReport.EnvironmentSettings envSettings = new EnvironmentSettings();
                    envSettings.ReportSettings.ShowProgress = false;

                    // 渲染报表
                    report.Prepare();
                    FastReport.Utils.Config.PreviewSettings.Buttons = PreviewButtons.Print | PreviewButtons.Save | PreviewButtons.Close;
                    FastReport.Utils.Config.PreviewSettings.ShowInTaskbar = true;
                    FastReport.Utils.Config.PreviewSettings.Icon = Properties.Resources.app;
                    //获取当前程序的ico
                    FastReport.Utils.Config.PreviewSettings.ShowInTaskbar = false;
                    FastReport.Utils.Config.PreviewSettings.Text = previevTitle + "-预览";
                    FastReport.Utils.Config.UIStyle = FastReport.Utils.UIStyle.VisualStudio2005;
                    if (isShowPreview)
                    {
                        report.ShowPrepared();
                    }
                    else
                    {
                        report.PrintSettings.ShowDialog = false;
                        report.PrintSettings.Printer = printerName;
                        report.Print();
                    }
                }
            }
            catch (Exception ex)
            {
                NLogger.Instance.Error(ex, "报告打印");
                throw;
            }
        }
        /// <summary>
        ///  创建pdf文件
        /// </summary>
        /// <param name="datas"></param>
        public static void CreateReportPdfImage(PrintDiagnoseModel data, string id)
        {
            CreateReportPdfImage(new List<PrintDiagnoseModel> { data }, id);
        }
        /// <summary>
        /// 创建pdf文件
        /// </summary>
        public static void CreateReportPdfImage(IEnumerable<PrintDiagnoseModel> datas, string id)
        {
            CreateReportPdfImage(AppConfig.Print_Diagnose_Template, AppConfig.Print_IsShowPreview, "诊断报告", AppConfig.Print_PrinterName, datas, id);
        }
        public static void CreateReportPdfImage(string templateFile, bool isShowPreview, string previevTitle, string printerName, IEnumerable datas, string id)
        {
            try
            {

                using (var report = new Report())
                {

                    report.Load(templateFile);
                    report.DoublePass = true;
                    report.RegisterData(datas, "Datas");
                    report.PrintSettings.ShowDialog = false;
                    report.FileName = "pdf";
                    FastReport.EnvironmentSettings envSettings = new EnvironmentSettings();
                    envSettings.ReportSettings.ShowProgress = false;
                    // 渲染报表
                    report.Prepare();
                    FastReport.Utils.Config.PreviewSettings.Buttons = PreviewButtons.Print | PreviewButtons.Save | PreviewButtons.Close;
                    FastReport.Utils.Config.PreviewSettings.ShowInTaskbar = true;
                    FastReport.Utils.Config.PreviewSettings.Icon = Properties.Resources.app;
                    //获取当前程序的ico
                    FastReport.Utils.Config.PreviewSettings.ShowInTaskbar = false;
                    FastReport.Utils.Config.PreviewSettings.Text = previevTitle + "-预览";
                    FastReport.Utils.Config.UIStyle = FastReport.Utils.UIStyle.VisualStudio2005;
                    FastReport.Export.Pdf.PDFExport export = new FastReport.Export.Pdf.PDFExport();
                    string pdfPath = $"{UtilsCommon.BasePath}\\{id}.pdf";
                    report.Export(export, pdfPath);

                    using (PdfDocument pdfDoc = new PdfDocument())
                    {
                        pdfDoc.LoadFromFile(pdfPath);
                        using (Image image = pdfDoc.SaveAsImage(0, PdfImageType.Bitmap))
                        {
                            using (Bitmap scaleImage = new Bitmap(image, 3508, (int)(2080 / ((float)image.Width / (float)image.Height))))
                            {
                                scaleImage.Save(pdfPath.Replace("pdf", "jpg"), ImageFormat.Jpeg);
                            }
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                NLogger.Instance.Error(ex, "报告打印");
                throw;
            }
        }
    }
}
