using System;
using System.Web;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NST.Noida.ERP.PMS.Entities;
using System.Data.SqlClient;
using System.Data;
using NST.Noida.ERP.PMS.Common;
using NST.Noida.ERP.PMS.Models.BusinessModels;
using NST.Noida.ERP.PMS.Common.Constants;

namespace NST.Noida.ERP.PMS.DataAccess.ProjectClosure
{
    public class ProjectClosure : IProjectClosure
    {

        public List<ProjectInfoVM> GetProjectClosureByProjectName(string projectName)
        {
            List<ProjectInfoVM> projectInfoVMs = new List<ProjectInfoVM>();

            try
            {
                using (var dbcontext = new NoidaPMSEntities())
                {

                    var getprojectclosureresult = (from info in dbcontext.ProjectInfoes
                                                   select info).ToList();
                    projectInfoVMs = MapperService.AutoMapperGenericsHelper<ProjectInfo, ProjectInfoVM>.ConvertToListViewEntity(getprojectclosureresult);

                }

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);

            }
            return projectInfoVMs;
        }

        public bool UpdateProjectClosure(ProjectInfoVM objUpdateprojclosure)
        {
            bool isUpdated = false;

            try
            {
                using (var dbcontext = new NoidaPMSEntities())
                {
                    var Updateprojclosure = dbcontext.ProjectInfoes.Where(x => x.pro_ProjectId == objUpdateprojclosure.pro_ProjectId).FirstOrDefault();
                    if (Updateprojclosure != null)
                    {
                        Updateprojclosure.pro_status = objUpdateprojclosure.pro_status;
                        Updateprojclosure.pro_ClosureAmount = objUpdateprojclosure.pro_ClosureAmount;
                        Updateprojclosure.pro_ClosureDate = objUpdateprojclosure.pro_ClosureDate;
                        Updateprojclosure.Bond_ClosureDate = objUpdateprojclosure.Bond_ClosureDate;
                        Updateprojclosure.pro_CBAmount = objUpdateprojclosure.pro_CBAmount;
                        Updateprojclosure.pro_VariationAmount = objUpdateprojclosure.pro_VariationAmount;
                        Updateprojclosure.pro_Remarks = objUpdateprojclosure.pro_Remarks;

                        Updateprojclosure.pro_Closure_ActualCompletionDate = objUpdateprojclosure.pro_Closure_ActualCompletionDate;
                        Updateprojclosure.pro_Closure_PanaltyTimeExtention = objUpdateprojclosure.pro_Closure_PanaltyTimeExtention;
                        Updateprojclosure.pro_Closure_DefaultMemo = objUpdateprojclosure.pro_Closure_DefaultMemo;
                        Updateprojclosure.pro_Closure_AnyOtherRecovery = objUpdateprojclosure.pro_Closure_AnyOtherRecovery;
                        Updateprojclosure.pro_Closure_JuniorManager = objUpdateprojclosure.pro_Closure_JuniorManager;
                        Updateprojclosure.pro_Closure_Manager = objUpdateprojclosure.pro_Closure_Manager;
                        Updateprojclosure.pro_Closure_SeniorManager = objUpdateprojclosure.pro_Closure_SeniorManager;
                        Updateprojclosure.pro_Closure_SecurityWithHeldAmount = objUpdateprojclosure.pro_Closure_SecurityWithHeldAmount;



                        Updateprojclosure.Is_Draft = objUpdateprojclosure.Is_Draft;
                        Updateprojclosure.ApprovedBy = objUpdateprojclosure.ApprovedBy;
                        Updateprojclosure.ApprovedFlag = null;
                        Updateprojclosure.ApprovedFlag = objUpdateprojclosure.ApprovedFlag;

                        var HistoryLog = new pro_ApprovedLogHistory();

                        //if (objUpdateprojclosure.Is_Draft == true)
                        //{
                        //    HistoryLog.Status = ApproveStatusHistory.Draft;
                        //}
                        //else if (objUpdateprojclosure.Is_Draft == false)
                        //{
                        //    HistoryLog.Status = ApproveStatusHistory.Submit;
                        //}
                        if (objUpdateprojclosure.Is_Draft == true && objUpdateprojclosure.ApprovedFlag == null)
                        {
                            HistoryLog.Status = PMSConstant.STATUS_DRAFT_ID;
                        }
                        else if (objUpdateprojclosure.Is_Draft == false && objUpdateprojclosure.ApprovedFlag == null)
                        {
                            HistoryLog.Status = PMSConstant.STATUS_SUBMIT_ID;
                        }
                        else if (objUpdateprojclosure.Is_Draft == false && objUpdateprojclosure.ApprovedFlag != null)
                        {
                            HistoryLog.Status = PMSConstant.STATUS_APPROVED_ID;
                        }


                        HistoryLog.ApprovedBy = objUpdateprojclosure.ApprovedBy;
                        HistoryLog.CreatedDate = DateTime.Now;
                        HistoryLog.pro_ProjectId = objUpdateprojclosure.pro_ProjectId;
                        HistoryLog.TabMenuId = objUpdateprojclosure.TabMenuId;

                        dbcontext.pro_ApprovedLogHistory.Add(HistoryLog);

                        dbcontext.SaveChanges();
                        isUpdated = true;
                    }
                }
                return isUpdated;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public bool UpdateProjectClosureRemark(ProjectInfoVM objUpdateprojclosure)
        {
            bool isUpdated = false;

            try
            {
                using (var dbcontext = new NoidaPMSEntities())
                {
                    var Updateprojclosure = dbcontext.ProjectInfoes.Where(x => x.pro_ProjectId == objUpdateprojclosure.pro_ProjectId).FirstOrDefault();
                    if (Updateprojclosure != null)
                    {
                        Updateprojclosure.pro_Closure_ApprovedFlag = objUpdateprojclosure.pro_Closure_ApprovedFlag;
                        Updateprojclosure.pro_Closure_ApproverRemark = objUpdateprojclosure.pro_Closure_ApproverRemark;
                        dbcontext.SaveChanges();
                        isUpdated = true;
                    }
                }
                return isUpdated;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }

}
