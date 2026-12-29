using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Kendo.Mvc.UI;
using Kendo.Mvc.Extensions;
using NST.Noida.ERP.PMS.Common;
using NST.Noida.ERP.PMS.Common.Constants;
using NST.Noida.ERP.PMS.Entities;
using NST.Noida.ERP.PMS.Models.BusinessModels;
using NST.Noida.ERP.PMS.Models.Common;
using System.Web;
using System.IO;
using System.Configuration;
using static NST.Noida.ERP.PMS.Models.Common.DNSModuleNames;

namespace NST.Noida.ERP.PMS.DataAccess.ProjectPaymentAccessors
{
    public class ProjectPaymentAccessor : IProjectPaymentAccessor
    {
        public List<InvoiceDetailVM> GetAllPayments(int projectId)
        {
            try
            {
                var payments = new List<InvoiceDetailVM>();
                using (var dbContext = new NoidaPMSEntities())
                {
                    var paymentList = dbContext.InvoiceDetails.Where(i => i.inv_pro_ProjectId == projectId && i.inv_IsActive == PMSConstant.STATUS_ACTIVE_ID).ToList();

                    var historyPayment = dbContext.pro_ApprovedLogHistory.Where(y => y.pro_ProjectId == projectId && y.TabMenuId == Common.Constants.MenuMaster.PaymentDetails).OrderByDescending(y => y.ApproveLog_Id).FirstOrDefault();


                    var paymentListVM = MapperService.AutoMapperGenericsHelper<InvoiceDetail, InvoiceDetailVM>.ConvertToListViewEntity(paymentList);

                    if (historyPayment != null)
                    {
                        foreach (var x in paymentListVM)
                        {
                            x.ApprovedByPayment = historyPayment.ApprovedBy;
                            x.ApproveDatePayment = historyPayment.ApproveDate;
                            x.ApprovedFlagPayment = historyPayment.Status;
                        }
                    }
                    return paymentListVM;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public List<InvoiceDetailVM> GetAllPayments()
        {
            try
            {
                var payments = new List<InvoiceDetailVM>();
                using (var dbContext = new NoidaPMSEntities())
                {
                    var paymentList = dbContext.InvoiceDetails.Where(i => i.inv_IsActive == PMSConstant.STATUS_ACTIVE_ID).ToList();
                    var paymentListVM = MapperService.AutoMapperGenericsHelper<InvoiceDetail, InvoiceDetailVM>.ConvertToListViewEntity(paymentList);
                    return paymentListVM;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public InvoiceDetailVM GetPaymentByInvoiceNo(string invoiceNo)
        {
            var paymentVM = new InvoiceDetailVM();
            try
            {
                using (var dbContext = new NoidaPMSEntities())
                {
                    var payment = dbContext.InvoiceDetails.Where(i => i.inv_InvoiceNo == invoiceNo).FirstOrDefault();
                    if (payment != null)
                    {
                        paymentVM = MapperService.AutoMapperGenericsHelper<InvoiceDetail, InvoiceDetailVM>.ConvertToSingleViewEntity(payment);
                    }
                    return paymentVM;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public bool UpdatePayment(InvoiceDetailVM invoiceDetailVM)
        {
            bool isUpdated = false;
            try
            {
                using (var dbContext = new NoidaPMSEntities())
                {
                    var invoiceDetail = dbContext.InvoiceDetails.Where(i => i.inv_Id == invoiceDetailVM.inv_Id).FirstOrDefault();
                    if (invoiceDetail != null)
                    {
                        MapInvoiceDetail(invoiceDetailVM, invoiceDetail);

                        var DbProjectInfo = new ProjectInfo();
                        DbProjectInfo = dbContext.ProjectInfoes.Where(x => x.pro_ProjectId == invoiceDetailVM.inv_pro_ProjectId).FirstOrDefault();
                        if (DbProjectInfo != null)
                        {
                            //DbProjectInfo.ApprovedFlag = null;
                            //DbProjectInfo.ApprovedFlag = invoiceDetailVM.ApprovedFlag;
                            //DbProjectInfo.Is_Draft = invoiceDetailVM.Is_Draft;
                            //DbProjectInfo.ApprovedBy = invoiceDetailVM.ApprovedBy;

                            if (invoiceDetailVM.ApprovedBy.ToString() == DbProjectInfo.pro_AddedBy.ToString())
                            {
                                DbProjectInfo.ApprovedBy = invoiceDetailVM.ApprovedBy;
                                DbProjectInfo.ApprovedFlag = true;
                                DbProjectInfo.ApproveDate = DateTime.Now;
                                DbProjectInfo.Remark = "Admin Request Approved";
                            }
                            else
                            {
                                DbProjectInfo.ApprovedFlag = null;
                                DbProjectInfo.ApproveDate = null;
                                DbProjectInfo.Remark = null;
                                DbProjectInfo.ApprovedBy = invoiceDetailVM.ApprovedBy;
                            }
                            DbProjectInfo.Is_Draft = invoiceDetailVM.Is_Draft;

                        }

                        var HistoryLog = new pro_ApprovedLogHistory();


                        //if (invoiceDetailVM.Is_Draft == true)
                        //{
                        //    HistoryLog.Status = ApproveStatusHistory.Draft;
                        //}
                        //else if (invoiceDetailVM.Is_Draft == false)
                        //{
                        //    HistoryLog.Status = ApproveStatusHistory.Submit;
                        //}

                        if (invoiceDetailVM.Is_Draft == true && invoiceDetailVM.ApprovedFlag == null)
                        {
                            HistoryLog.Status = PMSConstant.STATUS_DRAFT_ID;
                        }
                        else if (invoiceDetailVM.Is_Draft == false && invoiceDetailVM.ApprovedFlag == null)
                        {
                            HistoryLog.Status = PMSConstant.STATUS_SUBMIT_ID;
                        }
                        else if (invoiceDetailVM.Is_Draft == false && invoiceDetailVM.ApprovedFlag != null)
                        {
                            HistoryLog.Status = PMSConstant.STATUS_APPROVED_ID;
                        }

                        HistoryLog.ApprovedBy = invoiceDetailVM.ApprovedBy;
                        HistoryLog.CreatedDate = DateTime.Now;
                        HistoryLog.pro_ProjectId = invoiceDetailVM.inv_pro_ProjectId;
                        HistoryLog.TabMenuId = invoiceDetailVM.TabMenuId;

                        dbContext.pro_ApprovedLogHistory.Add(HistoryLog);

                        if (dbContext.SaveChanges() > 0)
                            isUpdated = true;
                    }
                }
                return isUpdated;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public bool AddPayment(List<InvoiceDetailVM> invoiceDetailVM)
        {
            var flag = false;

            using (var dbContext = new NoidaPMSEntities())
            {
                if (invoiceDetailVM.Count > 0)
                {
                    var projectid = invoiceDetailVM[0].inv_pro_ProjectId;
                    var projectInfo = dbContext.ProjectInfoes.Where(x => x.pro_ProjectId == projectid).FirstOrDefault();
                    var contractorData = dbContext.PartyMasters.Where(x => x.PartyId == projectInfo.pro_ContractorCode).FirstOrDefault();
                    var invoiceDetail = MapperService.AutoMapperGenericsHelper<InvoiceDetailVM, InvoiceDetail>.ConvertToListViewEntity((List<InvoiceDetailVM>)invoiceDetailVM);
                    foreach (var invoice in invoiceDetail)
                    {
                        invoice.WorkCodeID = projectInfo.WorkCodeId;
                        invoice.CategoryID = projectInfo.pro_Category;

                        if (contractorData.EntityTypeId == PMSConstant.ENTITY_TYPE_INDIVIDUAL)
                            invoice.TDSSectionId = PMSConstant.TDS_INDIVIDUAL;
                        else if (contractorData.EntityTypeId == PMSConstant.ENTITY_TYPE_COMPANY)
                            invoice.TDSSectionId = PMSConstant.TDS_COMPANY;
                        else
                            invoice.TDSSectionId = PMSConstant.TDS_INDIVIDUAL;
                    }
                    dbContext.InvoiceDetails.AddRange(invoiceDetail);

                    //var ProjectInfo = new ProjectInfo();
                    var projectinfo = dbContext.ProjectInfoes.Where(x => x.pro_ProjectId == projectid).FirstOrDefault();
                    if (projectinfo != null)
                    {
                        projectinfo.ApproveDate = invoiceDetailVM[0].ApproveDate;
                        projectinfo.ApprovedBy = invoiceDetailVM[0].ApprovedBy;
                        projectinfo.ApprovedFlag = invoiceDetailVM[0].ApprovedFlag;
                        projectinfo.Is_Draft = invoiceDetailVM[0].Is_Draft;
                    }


                    var HistoryLog = new pro_ApprovedLogHistory();

                    //if (invoiceDetailVM[0].Is_Draft == true)
                    //{
                    //    HistoryLog.Status = ApproveStatusHistory.Draft;
                    //}
                    //else if (invoiceDetailVM[0].Is_Draft == false)
                    //{
                    //    HistoryLog.Status = ApproveStatusHistory.Submit;
                    //}
                    if (invoiceDetailVM[0].Is_Draft == true && invoiceDetailVM[0].ApprovedFlag == null)
                    {
                        HistoryLog.Status = PMSConstant.STATUS_DRAFT_ID;
                    }
                    else if (invoiceDetailVM[0].Is_Draft == false && invoiceDetailVM[0].ApprovedFlag == null)
                    {
                        HistoryLog.Status = PMSConstant.STATUS_SUBMIT_ID;
                    }
                    else if (invoiceDetailVM[0].Is_Draft == false && invoiceDetailVM[0].ApprovedFlag != null)
                    {
                        HistoryLog.Status = PMSConstant.STATUS_APPROVED_ID;
                    }

                    HistoryLog.ApprovedBy = invoiceDetailVM[0].ApprovedBy;
                    HistoryLog.CreatedDate = DateTime.Now;
                    HistoryLog.pro_ProjectId = invoiceDetailVM[0].inv_pro_ProjectId;
                    HistoryLog.TabMenuId = invoiceDetailVM[0].TabMenuId;

                    dbContext.pro_ApprovedLogHistory.Add(HistoryLog);

                    if (dbContext.SaveChanges() > 0)
                        flag = true;
                }
            }
            return flag;
        }

        public bool DeletePayment(List<InvoiceDetailVM> invoiceVM)
        {
            bool isDeleted = false;
            using (var dbContext = new NoidaPMSEntities())
            {
                try
                {
                    foreach (var item in invoiceVM)
                    {
                        var invoiceDetail = dbContext.InvoiceDetails.Where(i => i.inv_Id == item.inv_Id).FirstOrDefault();
                        invoiceDetail.inv_IsActive = PMSConstant.STATUS_INACTIVE_ID;
                        invoiceDetail.inv_LastModifiedDate = DateTime.Now;
                        if (dbContext.SaveChanges() > 0)
                            isDeleted = true;
                    }
                }
                catch (Exception)
                {
                    throw;
                }
                return isDeleted;
            }
        }

        #region Private Methods

        private void MapInvoiceDetail(InvoiceDetailVM invoiceDetailVM, InvoiceDetail invoiceDetail)
        {
            invoiceDetail.inv_Id = invoiceDetailVM.inv_Id;
            invoiceDetail.inv_pro_ProjectId = invoiceDetailVM.inv_pro_ProjectId;
            invoiceDetail.inv_InvoiceNo = invoiceDetailVM.inv_InvoiceNo;
            invoiceDetail.inv_InvoiceDate = invoiceDetailVM.inv_InvoiceDate;
            invoiceDetail.inv_InvoiceAmount = invoiceDetailVM.inv_InvoiceAmount;
            invoiceDetail.inv_CGST = invoiceDetailVM.inv_CGST;
            invoiceDetail.inv_SGST = invoiceDetailVM.inv_SGST;
            invoiceDetail.inv_IGST = invoiceDetailVM.inv_IGST;
            invoiceDetail.inv_TotalAmount = invoiceDetailVM.inv_TotalAmount;
            invoiceDetail.inv_AmountPaid = invoiceDetailVM.inv_AmountPaid;
            invoiceDetail.inv_InvoicePath = invoiceDetailVM.inv_InvoicePath;
            invoiceDetail.inv_AmountPaidDate = invoiceDetailVM.inv_AmountPaidDate;
            invoiceDetail.inv_Process = invoiceDetailVM.inv_Process;
            invoiceDetail.inv_SystemCreatedDate = invoiceDetailVM.inv_SystemCreatedDate;
            invoiceDetail.inv_LastModifiedDate = invoiceDetailVM.inv_LastModifiedDate;
            invoiceDetail.inv_AddedBy = invoiceDetailVM.inv_AddedBy;
            invoiceDetail.inv_UpdatedBy = invoiceDetailVM.inv_UpdatedBy;
            invoiceDetail.inv_IsActive = invoiceDetailVM.inv_IsActive;
            invoiceDetail.ApproveDate = invoiceDetailVM.ApproveDate;
            invoiceDetail.ApprovedBy = invoiceDetailVM.ApprovedBy;
            invoiceDetail.ApprovedFlag = invoiceDetailVM.ApprovedFlag;
            invoiceDetail.Remark = invoiceDetailVM.Remark;

            invoiceDetail.inv_CGST_out = invoiceDetailVM.inv_CGST_out;
            invoiceDetail.inv_SGST_out = invoiceDetailVM.inv_SGST_out;
            invoiceDetail.inv_IGST_out = invoiceDetailVM.inv_IGST_out;
        }



        #endregion

        public DataSourceResult GetInvoiceDataListAsDataSource(DataSourceRequest request, InvoiceViewModel invoice)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var list = (from booking in dbContext.Bookings
                            join project in dbContext.ProjectInfoes on booking.ProjectId equals project.pro_ProjectId
                            join party in dbContext.PartyMasters on booking.VendorId equals party.PartyId
                            from wcircle in dbContext.DivisionMasters.Where(c => c.DivisionId == booking.WorkDepartmentId).DefaultIfEmpty()
                            where (invoice.BookingId == null || booking.BookingId == invoice.BookingId)
                            orderby booking.BookingId descending
                            select new InvoiceViewModel
                            {
                                BookingId = booking.BookingId,
                                BookingNo = booking.BookingNo,
                                DepartmentId = booking.DepartmentId,
                                WorkDepartmentId = booking.WorkDepartmentId,
                                WorkDepartment = wcircle.DivisionName,
                                WorkCircle = wcircle.DivisionName,
                                ProjectName = project.pro_Name,
                                ProjectId = booking.ProjectId,
                                PartyId = booking.VendorId,
                                VendorName = party.PartyName,
                                VendorCode = party.PartyCode,
                                BookingDate = booking.CreatedOn,
                                StatusId = booking.StatusId
                            });

                return list?.ToDataSourceResult(request);
            }
        }

        public DataSourceResult GetWrockCircleDropDownListAsDataSource(DataSourceRequest request, DropDownViewModel ddvm)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                List<int?> DepartmentList = new List<int?>() { 93, 95, 96 };
                var list = (from wcircle in dbContext.DivisionMasters
                            where wcircle.IsActive == true && DepartmentList.Contains(wcircle.DivisionId)
                            select new DropDownViewModel
                            {
                                Id = wcircle.DivisionId,
                                Text = wcircle.DivisionName,
                                RefId = wcircle.DivisionId
                            });
                return list?.ToDataSourceResult(request);
            }
        }

        public DataSourceResult GetProjectDropDownListAsDataSource(DataSourceRequest request, DropDownViewModel ddvm)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var list = (from project in dbContext.ProjectInfoes
                            where project.CircleCodeUID == ddvm.RefId
                            select new DropDownViewModel
                            {
                                Id = project.pro_ProjectId,
                                Text = project.pro_Name,
                                RefId = ddvm.RefId
                            });
                return list?.ToDataSourceResult(request);
            }
        }

        public DataSourceResult GetPartyDropDownListAsDataSource(DataSourceRequest request, DropDownViewModel ddvm)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var list = (from party in dbContext.PartyMasters
                            where party.PartyName != null && party.PartyCode != null
                            select new DropDownViewModel
                            {
                                Id = party.PartyId,
                                Text = party.PartyName + (party.PartyCode != null ? ("[" + party.PartyCode + "]") : string.Empty),
                                Value = party.PartyCode
                            });
                return list?.ToDataSourceResult(request);
            }
        }

        public DataSourceResult GetWorkCodeDropDownListAsDataSource(DataSourceRequest request, DropDownViewModel ddvm)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var wclist = (from wc in dbContext.WorkCodes
                              where wc.IsActive == true && wc.LedgerId != null
                              select new DropDownViewModel
                              {
                                  Id = wc.WorkId,
                                  Value = wc.WorkId.ToString(),
                                  Text = wc.WorkCodeId
                              });
                return wclist?.ToDataSourceResult(request);
            }
        }

        public VendorViewModel GetPartyDetailById(VendorViewModel party)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var _Project = (from project in dbContext.ProjectInfoes
                                join wcode in dbContext.WorkCodes on project.WorkCodeId equals wcode.WorkId
                                join wcircle in dbContext.DivisionMasters on project.CircleCodeUID equals wcircle.DivisionId
                                from partyinfo in dbContext.PartyMasters.Where(p => p.PartyId == party.PartyId && p.IsActive == true).DefaultIfEmpty()
                                where project.pro_ProjectId == party.ProjectId
                                select new VendorViewModel
                                {
                                    Id = partyinfo.PartyId,
                                    PartyId = party.PartyId,
                                    PartyTypeId = partyinfo.PartyTypeId,
                                    PartyName = partyinfo.PartyName,
                                    MobileNo = partyinfo.MobileNo,
                                    EmailId = partyinfo.EmailId,
                                    PartyAddress = partyinfo.PartyAddress,
                                    CorrespondAddress = partyinfo.CorrespondenceAddress,
                                    AuthorizedSignatory = partyinfo.AuthorizedSignatory,
                                    BankId = partyinfo.BankId,
                                    BankName = partyinfo.BankName,
                                    BranchId = partyinfo.BranchId,
                                    BranchName = partyinfo.BranchName,
                                    PartyAccountNo = partyinfo.PartyAcno,
                                    IFSCode = partyinfo.IFSCode,
                                    PanNo = partyinfo.PanNo,
                                    TinTanNo = partyinfo.TinTanNo,
                                    ServiceTaxNo = partyinfo.ServiceTaxNo,
                                    AadhaarNumber = partyinfo.AadhaarNumber,
                                    GenderId = partyinfo.Gender,
                                    GSTNo = partyinfo.GSTNo,
                                    PartyCode = partyinfo.PartyCode,
                                    ProjectId = project.pro_ProjectId,
                                    ProjectName = project.pro_Name,
                                    WorkCodeId = wcode.WorkCodeId,
                                    WorkDepartmentId = wcircle.DivisionId,
                                    DepartmentId = wcircle.DivisionId
                                }).FirstOrDefault();

                return _Project;
            }
        }

        public List<InvoiceChargeViewModel> GetInvoiceChargeDetail(InvoiceChargeViewModel invoice)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                //var flag = invoice.IsAdd == true ? true : false;
                var list = (from charge in dbContext.InvoiceChargeMasters
                            where charge.IsAdd == true
                            select new InvoiceChargeViewModel
                            {
                                ChargeId = charge.ChargeId,
                                ChargeDescription = charge.ChargeDescription,
                                IsAdd = charge.IsAdd,
                                IsDescription = charge.IsDescription,
                                IsPercentage = charge.IsPercentage,
                                LedgerId = charge.LedgerId,
                                SequenceNo = charge.SequenceNo
                            }).ToList();
                int i = 1;
                list.ForEach(x => x.SNo = i++);
                return list;
            }
        }

        public List<DocumentViewModel> GetDocumentTypeList(DocumentViewModel model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var list = (from docs in dbContext.InvoiceRequiredDocuments
                            where docs.IsActive == true
                            select new DocumentViewModel
                            {
                                Id = docs.Id,
                                DocumentId = docs.DocId,
                                DocumentName = docs.DocumentName,
                                DocumentType = docs.DocumentType
                            }).ToList();
                int i = 1;
                list.ForEach(c => c.SNo = i++);
                return list;
            }
        }

        public List<InvoiceChargeViewModel> GeDeductionTypeList(InvoiceChargeViewModel invoice)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var list = (from charge in dbContext.InvoiceChargeMasters
                            where charge.IsAdd == false
                            select new InvoiceChargeViewModel
                            {
                                ChargeId = charge.ChargeId,
                                ChargeDescription = charge.ChargeDescription,
                                IsAdd = charge.IsAdd,
                                IsDescription = charge.IsDescription,
                                IsPercentage = charge.IsPercentage,
                                LedgerId = charge.LedgerId,
                                SequenceNo = charge.SequenceNo
                            }).ToList();
                int i = 1;
                list.ForEach(x => x.SNo = i++);
                return list;
            }
        }

        private InvoiceViewModel SaveInvoiceDocument(InvoiceViewModel invoice, IEnumerable<HttpPostedFileBase> invfiles, IEnumerable<HttpPostedFileBase> billfiles)
        {
            return invoice;
        }

        public Boolean IsInvoiceNoExistsByVendorCode(InvoiceParameter invoiceParameter)
        {
            var result = false;
            using (var dbContext = new NoidaPMSEntities())
            {
                var booking = (from books in dbContext.Bookings
                               join bookInvoice in dbContext.BookingInvoices on books.BookingId equals bookInvoice.BookingId
                               where bookInvoice.InvoiceNo == invoiceParameter.InvoiceNo
                               && books.VendorId == invoiceParameter.VendorId
                               select new InvoiceParameter
                               {
                                   InvoiceNo = bookInvoice.InvoiceNo
                               }).ToList();

                if (booking.Count > 0)
                {
                    result = true;
                }

            }

            return result;
        }

        public DataSourceResult GetBookingInvoiceListAsDataSource(DataSourceRequest request, InvoiceViewModel invoice)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var list = (from booking in dbContext.Bookings
                            join inv in dbContext.BookingInvoices on booking.BookingId equals invoice.BookingId
                            from docs in dbContext.InvoiceDocuments.Where(d => d.BookingNo == booking.BookingNo && d.InvoiceNo == inv.InvoiceNo).DefaultIfEmpty()
                            where inv.BookingId == invoice.BookingId
                            select new GeneratedInvoiceVM
                            {
                                SNo = booking.BookingId,
                                InvoiceId = inv.InvoiceId,
                                InvoiceNo = inv.InvoiceNo,
                                BookingNo = booking.BookingNo,
                                InvoiceDate = inv.InvoiceDate,
                                InvoiceBillAmount = inv.InvoiceAmount,
                                InvoiceDocPath = docs.DocumentPath
                            });
                return list?.ToDataSourceResult(request);
            }
        }

        public DataSourceResult GetInvoiceItemListAsDataSource(DataSourceRequest request, InvoiceViewModel invoice)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var list = (from booking in dbContext.Bookings
                            join inv in dbContext.BookingInvoices on booking.BookingId equals inv.BookingId
                            join item in dbContext.BookingInvoiceDetails on inv.InvoiceId equals item.InvoiceId
                            where item.InvoiceId == invoice.InvoiceId
                            select new InvoiceGridVM
                            {
                                BookingInvoiceDetail = item.BookingInvoiceDetailId,
                                ServiceName = item.ServiceDescription,
                                NetAmount = item.NetAmount,
                                CGST = item.CGST,
                                SGST = item.SGST,
                                IGST = item.IGST,
                                EducationCess = item.EducationCess,
                                LabourCess = item.LabourCess,
                                OtherCess = item.OtherCess
                            });
                return list?.ToDataSourceResult(request);
            }
        }

        //private int ReadInovoiceDocument()
        //{
        //    if (Directory.Exists(System.Web.HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["ApplicationDetailsPath"] + "/" + form.ApplicationFormId + "/Pictures/")))
        //    {
        //        var filepath = System.Web.HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["ApplicationDetailsPath"] + "/" + form.ApplicationFormId + "/Pictures/");
        //        string[] files = Directory.GetFiles(filepath);
        //        if (files != null)
        //        {
        //            if (files.Count() > 0)
        //            {
        //                if (files.Count() == 2)
        //                {
        //                    if (files[0] != null)
        //                    {
        //                        var uplod = files[0].Split('\\');
        //                        form.SignImage = "/UploadFiles/" + form.ApplicationFormId + "/Pictures/" + uplod[uplod.Length - 1];
        //                    }
        //                    if (files[1] != null)
        //                    {
        //                        var uplod = files[1].Split('\\');
        //                        form.UserImage = "/UploadFiles/" + form.ApplicationFormId + "/Pictures/" + uplod[uplod.Length - 1];
        //                    }
        //                }
        //            }
        //        }
        //    }
        //}

        #region Book invoice functions

        public InvoiceViewModel GetInvoiceDetailById(InvoiceViewModel invoice)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var booking = (from books in dbContext.Bookings
                               join party in dbContext.PartyMasters on books.VendorId equals party.PartyId
                               join prjct in dbContext.ProjectInfoes on books.ProjectId equals prjct.pro_ProjectId
                               from wcicle in dbContext.DivisionMasters.Where(c => c.DivisionId == books.WorkDepartmentId).DefaultIfEmpty()
                               from wcode in dbContext.WorkCodes.Where(w => w.WorkId == prjct.WorkCodeId).DefaultIfEmpty()
                               where books.BookingId == invoice.BookingId
                               select new InvoiceViewModel
                               {
                                   BookingId = books.BookingId,
                                   BookingNo = books.BookingNo,
                                   ProjectId = prjct.pro_ProjectId,
                                   ProjectName = prjct.pro_Name,
                                   PartyId = books.VendorId,
                                   VendorCode = party.PartyCode,
                                   VendorName = party.PartyName,
                                   WorkDepartmentId = books.WorkDepartmentId,
                                   DepartmentId = books.DepartmentId,
                                   AccountNo = party.PartyAcno,
                                   BankName = party.BankName,
                                   WorkCircle = wcicle.DivisionName,
                                   WorkCode = wcode.WorkCodeId,
                                   StatusId = books.StatusId,
                                   BondNo = books.BondNo
                               }).FirstOrDefault();

                if (booking != null)
                {
                    var binvoice = (from inv in dbContext.BookingInvoices
                                    join doc in dbContext.InvoiceDocuments
                                    on new { A = inv.InvoiceNo, B = booking.BookingNo }
                                    equals new { A = doc.InvoiceNo, B = doc.BookingNo } into invoiceDoc
                                    from docs in invoiceDoc.DefaultIfEmpty()
                                    where inv.BookingId == booking.BookingId
                                    select new GeneratedInvoiceVM
                                    {
                                        InvoiceId = inv.InvoiceId,
                                        InvoiceNo = inv.InvoiceNo,
                                        InvoiceDate = inv.InvoiceDate,
                                        InvoiceBillAmount = inv.InvoiceAmount,
                                        Status = booking.StatusId == 1 ? "Draft" :
                                                (booking.StatusId == 2 ? "Submit" :
                                                (booking.StatusId == 3 ? "Approved" : string.Empty)),
                                        InvoiceDocumentPath = docs.DocumentPath
                                    }).ToList();

                    booking.PartyInvoiceList = binvoice;

                    if (booking.PartyInvoiceList != null && booking.PartyInvoiceList.Count > 0)
                    {
                        foreach (var inv in booking.PartyInvoiceList)
                        {
                            var itemList = (from item in dbContext.BookingInvoiceDetails
                                            where item.InvoiceId == inv.InvoiceId
                                            select new InvoiceGridVM
                                            {
                                                Id = item.BookingInvoiceDetailId,
                                                ServiceName = item.ServiceDescription,
                                                NetAmount = item.NetAmount,
                                                CGST = item.CGST,
                                                SGST = item.SGST,
                                                IGST = item.IGST,
                                                EducationCess = item.EducationCess,
                                                LabourCess = item.LabourCess,
                                                OtherCess = item.OtherCess,
                                                CgstInPercent = item.CGST != null && item.CGST > 0 ? (item.CGST * 100 / item.NetAmount) : 0,
                                                SgstInPercent = item.SGST != null && item.SGST > 0 ? (item.SGST * 100 / item.NetAmount) : 0,
                                                IgstInPercent = item.IGST != null && item.IGST > 0 ? (item.IGST * 100 / item.NetAmount) : 0,
                                                WorkCodeId = item.WorkCodeId
                                            }).ToList();

                            if (itemList != null && itemList.Count > 0)
                            {
                                var ntamt = itemList.Sum(x => x.NetAmount);
                                var tx = itemList.Sum(x => x.CGST) + itemList.Sum(x => x.SGST) + itemList.Sum(x => x.IGST);

                                inv.BookingNo = booking.BookingNo;
                                inv.NetAmount = ntamt;
                                inv.Tax = tx;
                                inv.GrossAmount = ntamt + tx;
                                inv.PartyCode = booking.VendorCode;
                            }

                            inv.InvoiceItemList = itemList;
                        }
                    }

                    var invdoclist = (from docs in dbContext.InvoiceDocuments
                                      where docs.BookingNo == booking.BookingNo && docs.DocumentType != "Invoice"
                                      select new InvoiceDocumentVM
                                      {
                                          DocumentId = docs.DocumentId,
                                          DocumentName = docs.DocumentName,
                                          DocumentType = docs.DocumentType,
                                          DocumentPath = docs.DocumentPath
                                      }).ToList();

                    booking.InvoiceBillList = invdoclist;

                    var alltachlist = (from docs in dbContext.InvoiceDocuments
                                       where docs.BookingNo == booking.BookingNo && docs.DocumentType == "Attachment"
                                       select new InvoiceDocumentVM
                                       {
                                           DocumentId = docs.DocumentId,
                                           DocumentName = docs.DocumentName,
                                           DocumentType = docs.DocumentType,
                                           DocumentPath = docs.DocumentPath
                                       }).ToList();

                    booking.AttachmentList = alltachlist;

                    var bookingInvoiceDeductions = new List<BookingInvoiceDeductionVM>();

                    foreach (var bookInvoice in booking.PartyInvoiceList)
                    {
                        var ids = bookInvoice.InvoiceItemList.Select(x => x.Id).ToList();
                        if (bookInvoice.InvoiceItemList.Count() > 0)
                        {
                            var bookingInvoiceDeduction = (from deduction in dbContext.BookingInvoiceDeductions
                                                           where ids.Contains(deduction.BookingInvoiceDetailId)
                                                           select new BookingInvoiceDeductionVM
                                                           {
                                                               InvoiceId = deduction.InvoiceId,
                                                               BookingInvoiceDetailId = deduction.BookingInvoiceDetailId,
                                                               CGST = deduction.CGST,
                                                               SGST = deduction.SGST,
                                                               IGST = deduction.IGST,
                                                               IncomeTax = deduction.IncomeTax,
                                                               LabourCess = deduction.LabourCess,
                                                               OtherCess = deduction.OtherCess
                                                           }).ToList();

                            if (bookingInvoiceDeduction.Count() > 0)
                                bookingInvoiceDeductions.AddRange(bookingInvoiceDeduction);
                        }
                    }

                    if (bookingInvoiceDeductions.Count() > 0)
                        booking.BookingInvoiceDeductionList = bookingInvoiceDeductions;
                }

                return booking;
            }
        }

        public InvoiceViewModel SaveBooking(InvoiceViewModel invoiceViewModel)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                if (invoiceViewModel.WorkDepartmentId == null || invoiceViewModel.WorkDepartmentId <= 0)
                {
                    invoiceViewModel.StatusMessage = "Please select department.";
                    invoiceViewModel.IsSuccess = false;
                    return invoiceViewModel;
                }

                if (invoiceViewModel.ProjectId == null || invoiceViewModel.ProjectId <= 0)
                {
                    invoiceViewModel.StatusMessage = "Please select project.";
                    invoiceViewModel.IsSuccess = false;
                    return invoiceViewModel;
                }

                if (invoiceViewModel.PartyId == null || invoiceViewModel.PartyId <= 0)
                {
                    invoiceViewModel.StatusMessage = "Please select party.";
                    invoiceViewModel.IsSuccess = false;
                    return invoiceViewModel;
                }

                if (string.IsNullOrEmpty(invoiceViewModel.BookingNo))
                {
                    if (invoiceViewModel.BookingId == 0 || invoiceViewModel.BookingId == null)
                    {
                        invoiceViewModel.BookingNo = GetDocumentNumber(DocumentModules.BookingInvoiceCode);
                    }
                }

                var bookedInvoice = dbContext.Bookings.Where(b => b.BookingNo == invoiceViewModel.BookingNo).FirstOrDefault();
                if (bookedInvoice == null)
                {
                    var dept = dbContext.DivisionMasters.FirstOrDefault(x => x.DivisionId == invoiceViewModel.WorkDepartmentId);
                    if (dept != null)
                    {
                        invoiceViewModel.DepartmentId = dept.DepartmentId;
                    }

                    var booking = new Booking
                    {
                        BookingNo = invoiceViewModel.BookingNo,
                        ProjectId = invoiceViewModel.ProjectId,
                        VendorId = invoiceViewModel.PartyId,
                        BondNo = invoiceViewModel.BondNo,
                        DepartmentId = invoiceViewModel.DepartmentId,
                        WorkDepartmentId = invoiceViewModel.WorkDepartmentId,
                        IsActive = true,
                        CreatedOn = DateTime.Now,
                        CreatedBy = invoiceViewModel.LoginUserId,
                        StatusId = 1 // Draft 2098
                    };

                    dbContext.Bookings.Add(booking);
                    dbContext.SaveChanges();
                    invoiceViewModel.BookingId = booking.BookingId;
                }
            }
            return invoiceViewModel;
        }

        public InvoiceViewModel SaveInvoiceDetail(InvoiceViewModel invoiceViewModel)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var isInvoiceExists = false;

                if (string.IsNullOrEmpty(invoiceViewModel.BookingNo))
                {
                    if (invoiceViewModel.BookingId == 0 || invoiceViewModel.BookingId == null)
                    {
                        invoiceViewModel.BookingNo = GetDocumentNumber(DocumentModules.BookingInvoiceCode);
                    }
                    else
                    {
                        invoiceViewModel.StatusMessage = "booking no. not generated.";
                        invoiceViewModel.IsSuccess = false;
                        return invoiceViewModel;
                    }
                }

                if (string.IsNullOrEmpty(invoiceViewModel.InvoiceNo))
                {
                    invoiceViewModel.StatusMessage = "Please enter invoice no.";
                    invoiceViewModel.IsSuccess = false;
                    return invoiceViewModel;
                }

                if (string.IsNullOrEmpty(invoiceViewModel.InvoiceDate))
                {
                    invoiceViewModel.StatusMessage = "Please enter invoice date.";
                    invoiceViewModel.IsSuccess = false;
                    return invoiceViewModel;
                }

                var finalYear = dbContext.FinancialYears.FirstOrDefault(x => x.Id == 2);

                if (invoiceViewModel.InvoiceId > 0)
                {
                    isInvoiceExists = (from book in dbContext.Bookings
                                       join bookInv in dbContext.BookingInvoices on book.BookingId equals bookInv.BookingId
                                       where bookInv.InvoiceDate >= finalYear.FYStartDate && bookInv.InvoiceDate <= finalYear.FYEndDate
                                             && book.VendorId == invoiceViewModel.PartyId
                                             && bookInv.InvoiceId != invoiceViewModel.InvoiceId
                                             && bookInv.InvoiceNo == invoiceViewModel.InvoiceNo
                                       select book).Any();
                    if (isInvoiceExists)
                    {
                        invoiceViewModel.StatusMessage = "Invoice no. already exists.";
                        invoiceViewModel.IsSuccess = false;
                        return invoiceViewModel;
                    }
                }
                else
                {
                    isInvoiceExists = (from book in dbContext.Bookings
                                       join bookInv in dbContext.BookingInvoices on book.BookingId equals bookInv.BookingId
                                       where bookInv.InvoiceDate >= finalYear.FYStartDate && bookInv.InvoiceDate <= finalYear.FYEndDate
                                             && book.VendorId == invoiceViewModel.PartyId
                                             && bookInv.InvoiceNo == invoiceViewModel.InvoiceNo
                                       select book).Any();
                    if (isInvoiceExists)
                    {
                        invoiceViewModel.StatusMessage = "Invoice no. already exists.";
                        invoiceViewModel.IsSuccess = false;
                        return invoiceViewModel;
                    }
                }

                if(invoiceViewModel.DepartmentId == null)
                {
                    var dept = dbContext.DivisionMasters.FirstOrDefault(x => x.DivisionId == invoiceViewModel.WorkDepartmentId);
                    if (dept != null)
                    {
                        invoiceViewModel.DepartmentId = dept.DepartmentId;
                    }
                }
                
                var bookedInvoice = dbContext.Bookings.Where(b => b.BookingNo == invoiceViewModel.BookingNo).FirstOrDefault();
                if (bookedInvoice == null)
                {
                    //var dept = dbContext.WorkCircleMaster_PMS.FirstOrDefault(x => x.WorkCircleCode == invoiceViewModel.WorkDepartmentId);
                    //if (dept != null)
                    //{
                    //    invoiceViewModel.DepartmentId = dept.ProjectCategory;
                    //}

                    var booking = new Booking
                    {
                        BookingNo = invoiceViewModel.BookingNo,
                        ProjectId = invoiceViewModel.ProjectId,
                        VendorId = invoiceViewModel.PartyId,
                        BondNo = invoiceViewModel.BondNo,
                        DepartmentId = invoiceViewModel.DepartmentId,
                        WorkDepartmentId = invoiceViewModel.WorkDepartmentId,
                        IsActive = true,
                        CreatedOn = DateTime.Now,
                        CreatedBy = invoiceViewModel.LoginUserId,
                        StatusId = 1 // Draft 2098
                    };

                    dbContext.Bookings.Add(booking);
                    dbContext.SaveChanges();
                    invoiceViewModel.BookingId = booking.BookingId;
                }
                else
                {
                    invoiceViewModel.BookingId = bookedInvoice.BookingId;
                }

                invoiceViewModel = SaveBookingInvoice(invoiceViewModel);
            }

            if (invoiceViewModel.StatusMessage == "1")
            {
                invoiceViewModel.StatusMessage = "Booking invoice submitted sucessfully.";
                invoiceViewModel.IsSuccess = true;
                invoiceViewModel.ReturnTypeId = 1;
                return invoiceViewModel;
            }
            else
            {
                invoiceViewModel.StatusMessage = "Booking invoice submitted sucessfully.";
                invoiceViewModel.IsSuccess = true;
                invoiceViewModel.ReturnTypeId = 1;
                return invoiceViewModel;
            }
        }

        public InvoiceViewModel SubmitInvoiceDetail(InvoiceViewModel invoiceViewModel)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var exBooking = dbContext.Bookings.Where(b => b.BookingNo == invoiceViewModel.BookingNo).FirstOrDefault();
                if (exBooking == null)
                {
                    var dept = dbContext.DivisionMasters.FirstOrDefault(x => x.DivisionId == invoiceViewModel.WorkDepartmentId);
                    if (dept != null)
                    {
                        invoiceViewModel.DepartmentId = dept.DepartmentId;
                    }

                    var booking = new Booking
                    {
                        BookingNo = invoiceViewModel.BookingNo,
                        ProjectId = invoiceViewModel.ProjectId,
                        VendorId = invoiceViewModel.PartyId,
                        BondNo = invoiceViewModel.BondNo,
                        DepartmentId = invoiceViewModel.DepartmentId,
                        WorkDepartmentId = invoiceViewModel.WorkDepartmentId,
                        IsActive = true,
                        CreatedOn = DateTime.Now,
                        CreatedBy = invoiceViewModel.LoginUserId,
                        StatusId = 2 //Submit 2099
                    };

                    dbContext.Bookings.Add(booking);
                    dbContext.SaveChanges();

                    invoiceViewModel.BookingId = booking.BookingId;
                }
                else
                {
                    exBooking.ProjectId = invoiceViewModel.ProjectId;
                    exBooking.VendorId = invoiceViewModel.PartyId;
                    exBooking.BondNo = invoiceViewModel.BondNo;
                    exBooking.DepartmentId = invoiceViewModel.DepartmentId;
                    exBooking.WorkDepartmentId = invoiceViewModel.WorkDepartmentId;
                    exBooking.IsActive = true;
                    exBooking.StatusId = 2; //Submit 2099
                    //exBooking.ModifiedOn = DateTime.Now;
                    exBooking.ModifiedBy = invoiceViewModel.LoginUserId;

                    dbContext.SaveChanges();

                    invoiceViewModel.BookingId = exBooking.BookingId;
                }

                invoiceViewModel = SaveBookingInvoice(invoiceViewModel);
            }

            if (invoiceViewModel.StatusMessage == "1")
            {
                invoiceViewModel.StatusMessage = "Booking invoice submitted sucessfully.";
                invoiceViewModel.IsSuccess = true;
                invoiceViewModel.ReturnTypeId = 1;
                return invoiceViewModel;
            }
            else
            {
                invoiceViewModel.StatusMessage = "Booking invoice submitted sucessfully.";
                invoiceViewModel.IsSuccess = true;
                invoiceViewModel.ReturnTypeId = 1;
                return invoiceViewModel;
            }
        }

        public bool UploadBookingDocument(InvoiceViewModel invoiceViewModel, HttpPostedFileBase UploadInvoiceParentDoc)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                if (UploadInvoiceParentDoc != null)
                {
                    var bookingNo = invoiceViewModel.BookingNo.Replace("/", "-");
                    var projectId = invoiceViewModel.ProjectId;
                    var typeId = invoiceViewModel.InvoiceId;

                    var exDoc = dbContext.InvoiceDocuments
                                .Where(d => d.BookingNo == invoiceViewModel.BookingNo
                                            && d.DocumentTypeId == typeId).FirstOrDefault();

                    string extension = Path.GetExtension(UploadInvoiceParentDoc.FileName);
                    if (exDoc == null && UploadInvoiceParentDoc != null && UploadInvoiceParentDoc.ContentLength > 0)
                    {
                        var documentTypeName = dbContext.InvoiceRequiredDocuments.FirstOrDefault(x => x.Id == typeId)?.DocumentName;

                        var document = new InvoiceDocument
                        {
                            DocumentType = documentTypeName,
                            DocumentName = bookingNo.ToString() + projectId.ToString() + extension,
                            BookingNo = invoiceViewModel.BookingNo,
                            DocumentPath = ("/" + bookingNo + "/" + projectId + "/" + bookingNo + "-" + projectId + "-" + typeId + extension),
                            CreatedOn = DateTime.Now,
                            CreatedBy = invoiceViewModel.LoginUserId,
                            DocumentTypeId = typeId
                        };

                        dbContext.InvoiceDocuments.Add(document);
                        dbContext.SaveChanges();
                    }

                    if (UploadInvoiceParentDoc != null && UploadInvoiceParentDoc.ContentLength > 0)
                    {

                        if (!Directory.Exists(System.Web.HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["InvoiceDocumentPath"] + "/" + bookingNo)))
                        {
                            Directory.CreateDirectory(System.Web.HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["InvoiceDocumentPath"] + "/" + bookingNo));
                        }

                        if (!Directory.Exists(System.Web.HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["InvoiceDocumentPath"] + "/" + bookingNo + "/" + projectId)))
                        {
                            Directory.CreateDirectory(System.Web.HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["InvoiceDocumentPath"] + "/" + bookingNo + "/" + projectId));
                        }
                        else
                        {
                            var dirpath = System.Web.HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["InvoiceDocumentPath"] + "/" + bookingNo + "/" + projectId);
                            string[] fils = Directory.GetFiles(dirpath);
                            if (fils != null && fils.Count() > 0)
                            {
                                foreach (var fl in fils)
                                {
                                    string path1 = dirpath + "\\" + bookingNo + "-" + projectId + "-" + typeId + extension;
                                    if (fl == path1) { File.Delete(fl); }
                                }
                            }
                        }

                        var fileSavePath = System.Web.HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["InvoiceDocumentPath"] + "/" + bookingNo + "/" + projectId + "/" + bookingNo + "-" + projectId + "-" + typeId + extension);
                        UploadInvoiceParentDoc.SaveAs(fileSavePath);
                    }
                }
            }
            return true;
        }

        public bool UploadInvoiceDocument(InvoiceViewModel invoiceViewModel, HttpPostedFileBase UploadInvoiceDoc)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var bookingNo = invoiceViewModel.BookingNo.Replace("/", "-");
                var invoiceNo = invoiceViewModel.InvoiceNo;

                if (UploadInvoiceDoc != null)
                {
                    var exDoc = dbContext.InvoiceDocuments.Where(d => d.BookingNo == invoiceViewModel.BookingNo
                    && d.InvoiceNo == invoiceViewModel.InvoiceNo && d.DocumentType == "Invoice").FirstOrDefault();

                    if (exDoc == null && UploadInvoiceDoc != null && UploadInvoiceDoc.ContentLength > 0)
                    {
                        string extension = Path.GetExtension(UploadInvoiceDoc.FileName);
                        var document = new InvoiceDocument
                        {
                            DocumentType = "Invoice",
                            DocumentName = bookingNo.ToString() + invoiceNo.ToString() + extension,
                            BookingNo = invoiceViewModel.BookingNo,
                            InvoiceNo = invoiceNo,
                            DocumentPath = ("/" + bookingNo + "/" + invoiceNo + "/" + bookingNo + "-" + invoiceNo + extension),
                            CreatedOn = DateTime.Now,
                            CreatedBy = invoiceViewModel.LoginUserId
                        };

                        dbContext.InvoiceDocuments.Add(document);
                        dbContext.SaveChanges();
                    }

                    //save invoice document;
                    if (!Directory.Exists(System.Web.HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["InvoiceDocumentPath"] + "/" + bookingNo)))
                    {
                        Directory.CreateDirectory(System.Web.HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["InvoiceDocumentPath"] + "/" + bookingNo));
                    }

                    if (UploadInvoiceDoc != null && UploadInvoiceDoc.ContentLength > 0)
                    {
                        string extension = Path.GetExtension(UploadInvoiceDoc.FileName);

                        if (!Directory.Exists(System.Web.HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["InvoiceDocumentPath"] + "/" + bookingNo + "/" + invoiceNo)))
                        {
                            Directory.CreateDirectory(System.Web.HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["InvoiceDocumentPath"] + "/" + bookingNo + "/" + invoiceNo));
                        }
                        else
                        {
                            var dirpath = System.Web.HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["InvoiceDocumentPath"] + "/" + bookingNo + "/" + invoiceNo);
                            string[] fils = Directory.GetFiles(dirpath);
                            if (fils != null && fils.Count() > 0)
                            {
                                foreach (var fl in fils)
                                {
                                    string path1 = dirpath + "\\" + bookingNo + "-" + invoiceNo + extension;
                                    if (fl == path1) { File.Delete(fl); }
                                }
                            }
                        }

                        var fileSavePath = System.Web.HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["InvoiceDocumentPath"] + "/" + bookingNo + "/" + invoiceNo + "/" + bookingNo + "-" + invoiceNo + extension);
                        UploadInvoiceDoc.SaveAs(fileSavePath);
                    }
                }
            }
            return true;
        }

        public List<DropDownViewModel> GetWorkCodeDropDownList()
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                return (from wc in dbContext.WorkCodes
                        where wc.IsActive == true && wc.LedgerId != null
                        select new DropDownViewModel
                        {
                            Value = wc.WorkId.ToString(),
                            Text = wc.WorkCodeId
                        }).ToList();
            }
        }

        public List<DropDownViewModel> GetWorkCircleDropDownList()
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                List<int?> DepartmentList = new List<int?>() { 93, 95, 96 };
                return (from wcircle in dbContext.DivisionMasters
                        where wcircle.IsActive == true && DepartmentList.Contains(wcircle.DivisionId)
                        select new DropDownViewModel
                        {
                            Value = wcircle.DivisionId.ToString(),
                            Text = wcircle.DivisionName,
                        }).ToList();
            }
        }

        public List<DropDownViewModel> GetProjectDropDownList(int? circleCodeUID)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                return (from project in dbContext.ProjectInfoes
                        where project.CircleCodeUID == circleCodeUID
                        select new DropDownViewModel
                        {
                            Value = project.pro_ProjectId.ToString(),
                            Text = project.pro_Name,
                        }).ToList();
            }
        }

        public List<DropDownViewModel> GetPartyDropDownList(int? projectId)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                return (from party in dbContext.PartyMasters
                        join project in dbContext.ProjectInfoes on party.PartyId equals project.pro_ContractorCode
                        where party.PartyName != null && party.PartyCode != null
                        && project.pro_ProjectId == projectId
                        select new DropDownViewModel
                        {
                            Value = party.PartyId.ToString(),
                            Text = party.PartyName + (party.PartyCode != null ? ("[" + party.PartyCode + "]") : string.Empty),
                        }).ToList();
            }
        }

        public bool CheckInvoiceExists(string invoiceNo)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                return dbContext.BookingInvoices.Any(x => x.InvoiceNo == invoiceNo);
            }
        }

        public bool DeleteBookingInvoice(string invoiceNo, string bookingNo)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var bookingId = dbContext.Bookings.FirstOrDefault(x => x.BookingNo == bookingNo)?.BookingId;
                if (bookingId != null)
                {
                    var booking = dbContext.BookingInvoices.Where(x => x.BookingId == bookingId && x.InvoiceNo == invoiceNo).FirstOrDefault();
                    if (booking != null)
                    {
                        var bookingInvoice = dbContext.BookingInvoiceDetails.Where(x => x.InvoiceId == booking.InvoiceId);
                        if (bookingInvoice != null && bookingInvoice.Count() > 0)
                        {
                            dbContext.BookingInvoices.Remove(booking);
                            dbContext.BookingInvoiceDetails.RemoveRange(bookingInvoice);
                            dbContext.SaveChanges();

                            return true;
                        }
                    }
                }
            }
            return false;
        }

        #region Private functions

        private InvoiceViewModel SaveBookingInvoice(InvoiceViewModel invoiceViewModel)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                if (invoiceViewModel.PartyInvoiceList.Count > 0)
                {
                    List<BookingInvoice> _InvoiceList = new List<BookingInvoice>();
                    foreach (var inv in invoiceViewModel.PartyInvoiceList)
                    {
                        var exInvoice = dbContext.BookingInvoices.Where(b => b.BookingId == invoiceViewModel.BookingId
                        && b.InvoiceNo == inv.InvoiceNo).FirstOrDefault();

                        if (exInvoice == null)
                        {
                            var _Invoice = new BookingInvoice
                            {
                                BookingId = invoiceViewModel.BookingId,
                                InvoiceNo = inv.InvoiceNo,
                                InvoiceDate = inv.InvoiceDate,
                                InvoiceAmount = inv.InvoiceBillAmount,
                                IsActive = true,
                                CreatedOn = DateTime.Now,
                                CreatedBy = invoiceViewModel.LoginUserId
                            };

                            dbContext.BookingInvoices.Add(_Invoice);
                            dbContext.SaveChanges();

                            inv.InvoiceId = _Invoice.InvoiceId;
                            var _ItemList = new List<BookingInvoiceDetail>();
                            foreach (var item in inv.InvoiceItemList)
                            {
                                var invoiceItem = new BookingInvoiceDetail
                                {
                                    InvoiceId = inv.InvoiceId,
                                    ServiceDescription = item.ServiceName,
                                    NetAmount = item.NetAmount,
                                    CGST = item.CGST,
                                    SGST = item.SGST,
                                    IGST = item.IGST,
                                    EducationCess = item.EducationCess,
                                    LabourCess = item.LabourCess,
                                    OtherCess = item.OtherCess,
                                    WorkCodeId = item.WorkCodeId,
                                    IsActive = true,
                                    CreatedOn = DateTime.Now,
                                    CreatedBy = invoiceViewModel.LoginUserId
                                };

                                _ItemList.Add(invoiceItem);
                            }

                            dbContext.BookingInvoiceDetails.AddRange(_ItemList);
                            dbContext.SaveChanges();

                            invoiceViewModel.StatusMessage = "1";
                        }
                        else
                        {
                            exInvoice.InvoiceDate = inv.InvoiceDate;
                            exInvoice.InvoiceAmount = inv.InvoiceBillAmount;
                            exInvoice.IsActive = true;
                            exInvoice.ModifiedBy = invoiceViewModel.LoginUserId;

                            dbContext.SaveChanges();

                            var exItemList = dbContext.BookingInvoiceDetails.Where(b => b.InvoiceId == exInvoice.InvoiceId).ToList();
                            dbContext.BookingInvoiceDetails.RemoveRange(exItemList);

                            inv.InvoiceId = exInvoice.InvoiceId;
                            var _ItemList = new List<BookingInvoiceDetail>();
                            foreach (var item in inv.InvoiceItemList)
                            {
                                var invoiceItem = new BookingInvoiceDetail
                                {
                                    InvoiceId = inv.InvoiceId,
                                    ServiceDescription = item.ServiceName,
                                    NetAmount = item.NetAmount,
                                    CGST = item.CGST,
                                    SGST = item.SGST,
                                    IGST = item.IGST,
                                    EducationCess = item.EducationCess,
                                    LabourCess = item.LabourCess,
                                    OtherCess = item.OtherCess,
                                    WorkCodeId = item.WorkCodeId,
                                    IsActive = true,
                                    CreatedOn = DateTime.Now,
                                    CreatedBy = invoiceViewModel.LoginUserId
                                };

                                _ItemList.Add(invoiceItem);
                            }

                            dbContext.BookingInvoiceDetails.AddRange(_ItemList);
                            dbContext.SaveChanges();

                            invoiceViewModel.StatusMessage = "2";

                        }
                    }

                    invoiceViewModel.ReturnTypeId = 1;
                }
                return invoiceViewModel;
            }
        }

        #endregion

        #endregion

        #region Document numbering scheme

        public string GetDocumentNumber(string documentRefrenceCode)
        {
            string voucherNumber = string.Empty;
            var documentNumberingScheme = GetDocumentNumberByModuleName(documentRefrenceCode);
            if (documentNumberingScheme != null && !string.IsNullOrEmpty(documentNumberingScheme.DocumentNumber))
            {
                using (var dbContext = new NoidaPMSEntities())
                {
                    var dns = dbContext.DocumentNumberingSchemes.FirstOrDefault(x => x.Id == documentNumberingScheme.Id);
                    if (dns != null)
                    {
                        voucherNumber = documentNumberingScheme.DocumentNumber;

                        dns.DocCurrNo++;
                        dbContext.SaveChanges();
                    }
                }
            }
            return voucherNumber;
        }

        public DocumentNumberingSchemeVM GetDocumentNumberByModuleName(string ModuleName)
        {
            var documentNumbering = new DocumentNumberingSchemeVM();
            if (!string.IsNullOrEmpty(ModuleName))
            {
                using (var dbContext = new NoidaPMSEntities())
                {
                    documentNumbering = (from dns in dbContext.DocumentNumberingSchemes
                                        .Where(x => x.ModuleName == ModuleName && x.FinancialYear1.FYStartDate.Year == DateTime.Now.Year)
                                         select new DocumentNumberingSchemeVM
                                         {
                                             Id = dns.Id,
                                             DocEndNo = dns.DocEndNo,
                                             DocCurrNo = dns.DocCurrNo,
                                             DocPrefix = dns.DocPrefix,
                                             DocNumFill = dns.DocNumFill,
                                             DocCharFill = dns.DocCharFill,
                                             DocBodyLen = dns.DocBodyLen,
                                             DocSuffix = dns.DocSuffix
                                         }).FirstOrDefault();

                    if (documentNumbering != null)
                    {
                        if ((documentNumbering.DocCurrNo) == documentNumbering.DocEndNo)
                        {
                            documentNumbering.status = 1; // current number is equal to end number
                            return documentNumbering;
                        }

                        if (documentNumbering != null)
                            documentNumbering.DocumentNumber = GetDocumentNumber(documentNumbering);
                        else
                            documentNumbering.status = 1; // no data found
                    }
                }
            }
            return documentNumbering;
        }

        private string GetDocumentNumber(DocumentNumberingSchemeVM documentNumberingSchemeVM)
        {
            var documentNumbering = documentNumberingSchemeVM;

            var number = string.Empty;
            if (!string.IsNullOrEmpty(documentNumbering.DocPrefix))
                number = documentNumbering.DocPrefix;
            var currentNo = documentNumbering.DocCurrNo.ToString();
            if (!documentNumbering.DocNumFill)
            {
                if (documentNumbering.DocCharFill != null)
                {
                    currentNo = currentNo.PadLeft(documentNumbering.DocBodyLen,
                        Convert.ToChar(documentNumbering.DocCharFill));
                }
            }
            number += currentNo;
            if (!string.IsNullOrEmpty(documentNumbering.DocSuffix))
                number += documentNumbering.DocSuffix;

            return number;
        }

        private string GetModuleNameCode(string ModuleName)
        {
            var moduleNameCode = string.Empty;
            switch (ModuleName)
            {
                case DocumentModules.sReceiptIncome:
                    moduleNameCode = DocumentModules.ReceiptIncomeCode;
                    break;
                case DocumentModules.sExpenseVoucher:
                    moduleNameCode = DocumentModules.ExpenseVoucherCode;
                    break;
                case DocumentModules.sJournalVoucher:
                    moduleNameCode = DocumentModules.JournalVoucherCode;
                    break;
                case DocumentModules.sReceiptDue:
                    moduleNameCode = DocumentModules.ReceiptDueCode;
                    break;
                case DocumentModules.sPayment:
                    moduleNameCode = DocumentModules.PaymentCode;
                    break;
                case DocumentModules.sChequeIssueRTGS:
                    moduleNameCode = DocumentModules.ChequeIssueRTGSCode;
                    break;
                case DocumentModules.sWorkCodeBudgetTransfer:
                    moduleNameCode = DocumentModules.WorkCodeBudgetTransferCode;
                    break;
            }
            return moduleNameCode;
        }


        #endregion
    }
}
