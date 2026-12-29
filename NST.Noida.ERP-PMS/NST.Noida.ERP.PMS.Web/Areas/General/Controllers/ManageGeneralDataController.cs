using System;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net.Mime;
using System.Text;
using System.Web;
using System.Web.Mvc;
using NST.Noida.ERP.PMS.Models.Common;
using NST.Noida.ERP.PMS.Models.BusinessModels;
using System.Collections.Generic;
using System.Threading;
using System.Data;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using System.Dynamic;
using NST.Noida.ERP.PMS.BusinessLogics.GeneralServices;
using NST.Noida.ERP.PMS.BusinessLogics.GeneralService;

namespace NST.Noida.ERP.PMS.Web.Areas.General.Controllers
{
    [SessionCheckConfig]
    public class ManageGeneralDataController : Controller
    {
        private string apiUrl = !string.IsNullOrEmpty(ConfigurationManager.AppSettings["ApiUrl"]) ? ConfigurationManager.AppSettings["ApiUrl"] : string.Empty;

        private IGeneralService _generalService = null;
        // GET: General/ManageGeneralData
        public ActionResult ManageMasterData()
        {
            _generalService = new GeneralService();
            ViewBag.ApiUrl = apiUrl;
            return View();
        }
        public ActionResult NSTPartialView()
        {
            return PartialView("NSTPartialView");
        }

        [HttpPost]
        public JsonResult UploadFile(UploadedFile reqFile)
        {
            string documentPath = string.Empty;
            if (Request.Files.Count > 0)
            {
                if (reqFile.UploadFile != null)
                {
                    foreach (HttpPostedFileBase item in reqFile.UploadFile)
                    {
                        if (item != null)
                        {
                            if (!Directory.Exists(System.Web.HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["UploadedProjectFilesPath"] + "/" + reqFile.FolderName + "/" + reqFile.ParentID)))
                            {
                                Directory.CreateDirectory(System.Web.HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["UploadedProjectFilesPath"] + "/" + reqFile.FolderName + "/" + reqFile.ParentID));
                            }

                            string extension = Path.GetExtension(item.FileName);
                            var fileSavePath = System.Web.HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["UploadedProjectFilesPath"] + "/" + reqFile.FolderName + "/" + reqFile.ParentID + "/" + item.FileName);
                            item.SaveAs(fileSavePath);
                        }
                    }

                }
            }
            return Json(documentPath, JsonRequestBehavior.AllowGet);
        }

        public String CreateDocument(HttpPostedFileBase oHttpPostedFileBase, string folderName, string parentID, string ChildID, byte[] byteArray)
        {
            var documentName = Path.GetFileName(oHttpPostedFileBase.FileName);
            var mimeType = oHttpPostedFileBase.ContentType;

            //check file exist or not
            var fileExist = (bool)CheckDocumentExist(documentName, folderName, parentID, ChildID).Data;
            string directoryPath = string.Empty;
            if (!fileExist)
            {
                // Required file path
                var rootPath = Convert.ToString(ConfigurationManager.AppSettings["UploadedFilesPath"]);
                var basePath = AppDomain.CurrentDomain.BaseDirectory;

                if (ChildID != null)
                    directoryPath = Path.Combine(basePath, rootPath, folderName, parentID); // For Contractor tab document
                else
                    directoryPath = Path.Combine(basePath, rootPath, parentID); // for Project document
                var documentFullPath = Path.Combine(directoryPath, documentName);

                // Save file to destination directory
                using (var stream = new MemoryStream(byteArray, 0, byteArray.Length))
                {
                    stream.Write(byteArray, 0, byteArray.Length);
                    var file = new FileStream(documentFullPath, FileMode.Create, FileAccess.Write);
                    stream.WriteTo(file);
                    file.Close();
                    stream.Close();
                }
            }
            return directoryPath;
        }

        public JsonResult CheckDocumentExist(string documentName, string folderName, string parentID, string childID)
        {
            var rootPath = Convert.ToString(ConfigurationManager.AppSettings["UploadedFilesPath"]);
            var basePath = AppDomain.CurrentDomain.BaseDirectory;
            var fileExist = false;

            if (basePath != null && rootPath != null)
            {
                string directoryPath = string.Empty;
                if (childID != null)
                    directoryPath = Path.Combine(basePath, rootPath, folderName, parentID); // For Contractor tab document
                else
                    directoryPath = Path.Combine(basePath, rootPath, parentID);// for Project document
                if (!(Directory.Exists(directoryPath)))
                {
                    //Create Folder.
                    Directory.CreateDirectory(directoryPath);
                }
                var documentFullPath = Path.Combine(directoryPath, documentName);
                fileExist =
                    Directory.GetFiles(directoryPath)
                        .Any(x => x.Equals(documentFullPath, StringComparison.OrdinalIgnoreCase));
            }

            return Json(fileExist, JsonRequestBehavior.AllowGet);
        }

        public ActionResult DownLoadFile(String path)
        {
            var contentType = MimeMapping.GetMimeMapping(path); // "application/xlsx";
            var fullPath = Server.MapPath(path);
            var strDirectory = Server.MapPath(Path.GetDirectoryName(path));
            return File(path, MediaTypeNames.Application.Octet, Path.GetFileName(path));
        }

        [HttpPost]
        public JsonResult DeleteFile(List<ProjectImageVM> imageVal)
        {
            bool deleted = false;
            if (imageVal != null)
            {
                foreach (var imageData in imageVal)
                {
                    var path = string.Empty;

                    if (imageData.proImage_Type == "EA")
                        path = System.Web.Hosting.HostingEnvironment.MapPath("/UploadedFiles/ExtAppDoc/" + imageData.proImage_ProjectId + '/' + imageData.proImage_Name);
                    else if (imageData.proImage_Type == "T")
                        path = System.Web.Hosting.HostingEnvironment.MapPath("/UploadedFiles/Tender/" + imageData.proImage_ProjectId + '/' + imageData.proImage_Name);
                    else if (imageData.proImage_Type == "P")
                        path = System.Web.Hosting.HostingEnvironment.MapPath("/UploadedFiles/Project/" + imageData.proImage_ProjectId + '/' + imageData.proImage_Name);
                    else if (imageData.proImage_Type == "BOQ")
                        path = System.Web.Hosting.HostingEnvironment.MapPath("/UploadedFiles/Project/" + imageData.proImage_ProjectId + '/' + imageData.proImage_Name);
                    else
                        path = System.Web.Hosting.HostingEnvironment.MapPath("/UploadedFiles/Contractor/" + imageData.proImage_ProjectId + '/' + imageData.proImage_Name);
                    if (path != null || path != string.Empty)
                    {
                        if ((System.IO.File.Exists(path)))
                        {
                            System.IO.File.Delete(path);
                            deleted = true;
                        }
                    }
                }
            }
            return Json(deleted, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult UploadPaymentFiles(int parentId)
        {
            string documentPath = string.Empty;
            var fileSavePath = string.Empty;
            var files = Request.Files;
            for (int i = 0; i < files.Count; i++)
            {
                HttpPostedFileBase file = files[i];
                if (file != null)
                {
                    if (!Directory.Exists(System.Web.HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["UploadedProjectFilesPath"] + "/" + "Payment" + "/" + parentId)))
                    {
                        Directory.CreateDirectory(System.Web.HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["UploadedProjectFilesPath"] + "/" + "Payment" + "/" + parentId));
                    }
                    if (file.FileName != "")
                    {
                        string extension = Path.GetExtension(file.FileName);
                        fileSavePath = System.Web.HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["UploadedProjectFilesPath"] + "/" + "Payment" + "/" + parentId + "/" + file.FileName);
                        file.SaveAs(fileSavePath);
                    }
                }

            }
            //return Json(documentPath, JsonRequestBehavior.AllowGet);
            return Json(fileSavePath, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult UploadDataFiles(int parentId, string folderName)
        {
            string documentPath = string.Empty;
            var files = Request.Files;
            for (int i = 0; i < files.Count; i++)
            {
                HttpPostedFileBase file = files[i];
                if (file.FileName != "")
                {
                    if (!Directory.Exists(System.Web.HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["UploadedProjectFilesPath"] + "/" + folderName + "/" + parentId)))
                    {
                        Directory.CreateDirectory(System.Web.HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["UploadedProjectFilesPath"] + "/" + folderName + "/" + parentId));
                    }
                    else if (folderName == "TentativeVariation")
                    {
                        var dirPath = System.Web.HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["UploadedProjectFilesPath"] + "/" + folderName + "/" + parentId);
                        try
                        {
                            Directory.Delete(dirPath, recursive: true);
                        }
                        catch
                        {
                            Thread.Sleep(2000);
                            Directory.Delete(dirPath, recursive: true);
                        }
                        Directory.CreateDirectory(System.Web.HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["UploadedProjectFilesPath"] + "/" + folderName + "/" + parentId));
                    }

                    string extension = Path.GetExtension(file.FileName);
                    var fileSavePath = System.Web.HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["UploadedProjectFilesPath"] + "/" + folderName + "/" + parentId + "/" + file.FileName);
                    file.SaveAs(fileSavePath);
                }

            }
            return Json(documentPath, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult UploadNITFileAndRead()
        {
            string NITHeads = string.Empty;
            dynamic NITBidderData = new ExpandoObject();
            var files = Request.Files;
            for (int i = 0; i < files.Count; i++)
            {
                HttpPostedFileBase file = files[i];
                if (file.FileName != "")
                {
                    DataTable dt = GetDataTableFromSpreadsheet(file.InputStream, false);
                    NITBidderData.BidderName = dt.Rows[0].ItemArray[1];
                    NITBidderData.TotalAmt = Convert.ToDecimal(dt.Rows[dt.Rows.Count - 1].ItemArray[5]);
                }
                NITHeads = Newtonsoft.Json.JsonConvert.SerializeObject(NITBidderData);
            }
            return Json(NITHeads, JsonRequestBehavior.AllowGet);
        }

        public static DataTable GetDataTableFromSpreadsheet(Stream MyExcelStream, bool ReadOnly)
        {
            DataTable dt = new DataTable();
            using (SpreadsheetDocument sDoc = SpreadsheetDocument.Open(MyExcelStream, ReadOnly))
            {
                WorkbookPart workbookPart = sDoc.WorkbookPart;
                IEnumerable<Sheet> sheets = sDoc.WorkbookPart.Workbook.GetFirstChild<Sheets>().Elements<Sheet>();
                string relationshipId = sheets.First().Id.Value;
                WorksheetPart worksheetPart = (WorksheetPart)sDoc.WorkbookPart.GetPartById(relationshipId);
                Worksheet workSheet = worksheetPart.Worksheet;
                SheetData sheetData = workSheet.GetFirstChild<SheetData>();
                IEnumerable<Row> rows = sheetData.Descendants<Row>();

                foreach (Cell cell in rows.ElementAt(0))
                {
                    dt.Columns.Add(GetCellValue(sDoc, cell));
                }

                foreach (Row row in rows) //this will also include your header row...
                {
                    DataRow tempRow = dt.NewRow();

                    for (int i = 0; i < row.Descendants<Cell>().Count(); i++)
                    {
                        tempRow[i] = GetCellValue(sDoc, row.Descendants<Cell>().ElementAt(i));
                    }

                    dt.Rows.Add(tempRow);
                }
            }
            return dt;
        }

        public static string GetCellValue(SpreadsheetDocument document, Cell cell)
        {
            SharedStringTablePart stringTablePart = document.WorkbookPart.SharedStringTablePart;
            if (cell.CellValue != null)
            {
                string value = cell.CellValue.InnerXml;
                if (cell.DataType != null && cell.DataType.Value == CellValues.SharedString)
                {
                    return stringTablePart.SharedStringTable.ChildElements[Int32.Parse(value)].InnerText;
                }
                else
                {
                    return value;
                }
            }
            else
                return null;
        }

    }
}