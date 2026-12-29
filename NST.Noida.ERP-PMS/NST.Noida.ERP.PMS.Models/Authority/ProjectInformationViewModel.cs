using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.PMS.Models
{
    public class ProjectInformationViewModel
    {
        public int Id { get; set; }
        public Nullable<int> ProjectId { get; set; }
        public Nullable<int> ProjectTypeId { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public string ProjectName { get; set; }
        public string JobNo { get; set; }
        public string ContractBondNo { get; set; }
        public Nullable<int> WorkCodeId { get; set; }
        public string Description { get; set; }
        public string Duration { get; set; }
        public Nullable<System.DateTime> StartDate { get; set; }
        public Nullable<System.DateTime> EndDate { get; set; }
        public string SrEngineer { get; set; }
        public string JrEngineer { get; set; }
        public string AsstEngineer { get; set; }
        public Nullable<System.DateTime> TenderDate { get; set; }
        public Nullable<System.DateTime> TenderSanctionDate { get; set; }
        public Nullable<decimal> TenderAmount { get; set; }
        public Nullable<decimal> EstimatedCost { get; set; }
        public Nullable<decimal> BondAmount { get; set; }
        public Nullable<decimal> GSTAmount { get; set; }
        public Nullable<decimal> TotalBondAmount { get; set; }
        public Nullable<decimal> RevisedBondAmount { get; set; }
        public Nullable<int> PartyId { get; set; }
        public Nullable<decimal> EMD_Amount { get; set; }
        public Nullable<System.DateTime> EMD_DepositDate { get; set; }
        public string EMD_TransactionNo { get; set; }
        public Nullable<bool> IsSpecialProject { get; set; }
        public Nullable<bool> IsVillageProject { get; set; }
        public string ProjectLocation { get; set; }
        public Nullable<System.DateTime> CompletionExtDate { get; set; }
        public Nullable<System.DateTime> CompletionDate { get; set; }
        public Nullable<decimal> BOQAmount { get; set; }
        public Nullable<decimal> CessRate { get; set; }
        public Nullable<decimal> NIT_Tender_Variance { get; set; }
        public Nullable<decimal> NIT_Amount { get; set; }
        public Nullable<System.DateTime> NIT_SanctionDate { get; set; }
        public Nullable<System.DateTime> NIT_ApprovalDate { get; set; }
        public string NIT_MemberI { get; set; }
        public string NIT_MemberII { get; set; }
        public string NIT_MemberIII { get; set; }
        public string NIT_MemberIV { get; set; }
        public string NIT_MemberV { get; set; }
        public Nullable<System.DateTime> Closure_Date { get; set; }
        public Nullable<System.DateTime> Closure_PojectCompletionDate { get; set; }
        public Nullable<decimal> Closure_Amount { get; set; }
        public Nullable<decimal> Closure_TimeExtPenalty { get; set; }
        public Nullable<decimal> Closure_DefaultMemo { get; set; }
        public Nullable<decimal> Closure_OtherRecovery { get; set; }
        public Nullable<decimal> Closure_WithheldAmount { get; set; }
        public Nullable<decimal> Closure_SecurityAmount { get; set; }
        public string Closure_JrManager { get; set; }
        public string Closure_SrManager { get; set; }
        public string Closure_Manager { get; set; }
        public Nullable<int> Closure_ApproverId { get; set; }
        public Nullable<System.DateTime> Closure_ApprovalDate { get; set; }
        public Nullable<bool> Closure_IsApproved { get; set; }
        public string Closure_ApproverRemark { get; set; }
        public Nullable<int> IsActive { get; set; }
        public Nullable<int> ProjectStatusId { get; set; }
        public Nullable<int> ProjectApproverId { get; set; }
        public Nullable<System.DateTime> ProjectApprovalDate { get; set; }
        public Nullable<int> ProjectAwardTypeId { get; set; }
        public string ProjectRemarks { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public string FinancialYearCode { get; set; }
        public Nullable<int> ApproverStatusId { get; set; }
        public string ApproverRemarks { get; set; }
        public Nullable<bool> IsFinalBillPaid { get; set; }
        public Nullable<bool> IsSecurityRefunded { get; set; }
        public Nullable<bool> IsWithheldRefunded { get; set; }
        public string CBReferenceCode { get; set; }
        public Nullable<int> GISRefId { get; set; }
        public string GISRefCode { get; set; }
        public string GISurl { get; set; }
        public Nullable<int> CBRefNo { get; set; }
        public string SanctionBy { get; set; }
        public string SanctionOfficer { get; set; }
        public string GemsPortalCode { get; set; }
        public Nullable<System.DateTime> GemsContractDate { get; set; }
        public string GemsContractNo { get; set; }
        public Nullable<decimal> TotalPaidAmount { get; set; }
        public Nullable<decimal> BalanceAmount { get; set; }

        public string PartyName { get; set; }
        public string PartyCode { get; set; }
        public string PartyAddress { get; set; }
        public string MobileNo { get; set; }
        public string Email { get; set; }
        public string PAN { get; set; }
        public string GSTNo { get; set; }
        public string BankName { get; set; }
        public string BranchAddress { get; set; }
        public string IFSC { get; set; }
        public string AccountNo { get; set; }
        public string Division { get; set; }
        public string DivisionCode { get; set; }
        public string Department { get; set; }
        public string WorkCode { get; set; }
        public string WorkCodeDescription { get; set; }
        public string ProjectStatus { get; set; }
        public string ProjectType { get; set; }
        public string ProjectTypeCode { get; set; }
        public string ProjectApprover { get; set; }
        public string ApproverStatus { get; set; }
        public string ProjectAwardType { get; set; }
        public string ProjectAwardTypeCode { get; set; }

        public Nullable<int> JobId { get; set; }
        public Nullable<int> BondTypeId { get; set; }
        public string BondType { get; set; }
        public string BondTypeCode { get; set; }

        public string ActionType { get; set; }
        public string ReturnType { get; set; }
        public string FilterType { get; set; }
        public Nullable<int> UserRefId { get; set; }

        public Nullable<bool> IsInvoiceActive { get; set; }

        public Nullable<decimal> VariationAmount { get; set; }
        //public Nullable<decimal> TotalPaidAmount { get; set; }
        public Nullable<decimal> WCProposedBudget { get; set; }
        public Nullable<decimal> WCRevisedBudget { get; set; }
        public Nullable<decimal> WCBudgetAmount { get; set; }
        public Nullable<decimal> WCBudgetBalance { get; set; }
        public Nullable<decimal> WCEstimatedBudgetBalance { get; set; }
    }

    public class ProjectPartyDetailViewModel
    {
        public int Id { get; set; }
        public Nullable<int> ProjectId { get; set; }
        public Nullable<int> ProjectTypeId { get; set; }
        public Nullable<int> PartyId { get; set; }
        public string PartyCode { get; set; }
        public string PartyName { get; set; }
        public string PartyAddress { get; set; }
        public string MobileNo { get; set; }
        public string Email { get; set; }
        public string PAN { get; set; }
        public string GSTNo { get; set; }
        public string BankName { get; set; }
        public string BranchAddress { get; set; }
        public string IFSC { get; set; }
        public string AccountNo { get; set; }
        public string UDF1 { get; set; }
        public string UDF2 { get; set; }
        public string UDF3 { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
    }

    public class ProjectVariationViewModel
    {
        public int VariationId { get; set; }
        public Nullable<int> ProjectId { get; set; }
        public Nullable<int> VariationTypeId { get; set; }
        public string Description { get; set; }
        public Nullable<System.DateTime> StartDate { get; set; }
        public Nullable<System.DateTime> EndDate { get; set; }
        public Nullable<decimal> VariationAmount { get; set; }
        public Nullable<System.DateTime> InitiationDate { get; set; }
        public Nullable<System.DateTime> VariationDate { get; set; }
        public Nullable<int> ApproverId { get; set; }
        public Nullable<System.DateTime> ApprovalDate { get; set; }
        public Nullable<bool> IsApproved { get; set; }
        public string ApproverI { get; set; }
        public string ApproverII { get; set; }
        public string ApproverIII { get; set; }
        public string ApproverIV { get; set; }
        public string ApproverV { get; set; }
        public string Remarks { get; set; }
        public string UDF1 { get; set; }
        public string UDF2 { get; set; }
        public string UDF3 { get; set; }
        public string UDF4 { get; set; }
        public string UDF5 { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<int> StatusId { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public Nullable<int> ModifiedBy { get; set; }

        public string ProjectName { get; set; }
        public string ContractBond { get; set; }
        public string VariationType { get; set; }
        public string Approver { get; set; }
        public string ActionType { get; set; }
        public string ReturnType { get; set; }
        public Nullable<int> UserRefId { get; set; }
    }

    public class ProjectMileStoneViewModel
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public ProjectMileStoneViewModel()
        {
            this.ProjectTaskList = new HashSet<ProjectTaskViewModel>();
        }

        public int mil_Id { get; set; }
        public string mil_Name { get; set; }
        public Nullable<System.DateTime> mil_StartDate { get; set; }
        public Nullable<System.DateTime> mil_EndDate { get; set; }
        public string mil_TotalWorkPercentage { get; set; }
        public Nullable<System.DateTime> mil_InspectedDate { get; set; }
        public Nullable<int> mil_InspectedBy { get; set; }
        public string mil_Remarks { get; set; }
        public Nullable<int> mil_pro_ProjectId { get; set; }
        public Nullable<System.DateTime> mil_SytemCreatedDate { get; set; }
        public Nullable<System.DateTime> mil_LastModifiedDate { get; set; }
        public string mil_AddedBy { get; set; }
        public string mil_UpdatedBy { get; set; }
        public Nullable<int> mil_IsActive { get; set; }
        public Nullable<int> mil_InspectedStatus { get; set; }
        public string mil_CompletionPercentage { get; set; }
        public Nullable<int> mil_ActualWorkPercentage { get; set; }
        public Nullable<int> ApprovedBy { get; set; }
        public Nullable<System.DateTime> ApproveDate { get; set; }
        public Nullable<bool> ApprovedFlag { get; set; }
        public string Remark { get; set; }
        public string TentativeFileName { get; set; }
        public Nullable<decimal> NewCB_TenderAmount { get; set; }
        public Nullable<decimal> NewCBAmount { get; set; }
        public Nullable<decimal> AboveBelowCBAmt { get; set; }
        public Nullable<decimal> WorkPercentAfterVariation { get; set; }
        public Nullable<decimal> mil_OriginalWorkAmt { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ProjectTaskViewModel> ProjectTaskList { get; set; }
    }

    public class ProjectTaskViewModel
    {
        public int tas_Id { get; set; }
        public Nullable<int> tas_pro_ProjectId { get; set; }
        public string tas_Name { get; set; }
        public string tas_AssignedTo { get; set; }
        public Nullable<System.DateTime> tas_PlannedStartDate { get; set; }
        public Nullable<System.DateTime> tas_PlannedEndDate { get; set; }
        public Nullable<System.DateTime> tas_ActualStartDate { get; set; }
        public Nullable<System.DateTime> tas_ActualEndDate { get; set; }
        public Nullable<System.DateTime> tas_SytemCreatedDate { get; set; }
        public Nullable<System.DateTime> tas_LastModifiedDate { get; set; }
        public string tas_AddedBy { get; set; }
        public string tas_UpdatedBy { get; set; }
        public Nullable<int> tas_IsActive { get; set; }
        public Nullable<int> tas_Status { get; set; }
        public Nullable<int> tas_mil_id { get; set; }
        public string tas_Image { get; set; }
        public Nullable<int> tas_InspectedBy { get; set; }
        public Nullable<System.DateTime> tas_InspectionDate { get; set; }
        public string tas_Remarks { get; set; }
        public Nullable<int> tas_Completion { get; set; }

        public virtual ProjectMileStoneViewModel ProjectMileStoneVM { get; set; }
    }

    public class ProjectDocumentViewModel
    {
        public Nullable<int> Id { get; set; }
        public Nullable<int> SNo { get; set; }
        public Nullable<int> ProjectId { get; set; }
        public Nullable<int> FileId { get; set; }
        public Nullable<int> FileTypeId { get; set; }
        public string FileName { get; set; }
        public string FileType { get; set; }
        public string FilePath { get; set; }
        public Nullable<Boolean> IsUploaded { get; set; }
        public Nullable<Boolean> IsSelected { get; set; }
        public string ActionType { get; set; }
        public string ReturnType { get; set; }
    }

    public class ProjectWorkDSRViewModel
    {
        public int Id { get; set; }
        public string FinancialYear { get; set; }
        public string DSRType { get; set; }
        public string DSRCode { get; set; }
        public string Description { get; set; }
        public string Unit { get; set; }
        public Nullable<decimal> DSRRate { get; set; }
        public string WorkType { get; set; }
        public string UDF01 { get; set; }
        public string UDF02 { get; set; }
        public string UDF03 { get; set; }
        public string UDF04 { get; set; }
        public string UDF05 { get; set; }
        public string Remarks { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<int> StatusId { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
    }

    public class ProjectWorkInfoViewModel
    {
        public int Id { get; set; }
        public string FinancialYear { get; set; }
        public Nullable<int> WorkId { get; set; }
        public Nullable<int> ProjectId { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public string ProjectWorkCode { get; set; }
        public Nullable<int> TypeRefId { get; set; }
        public string WorkType { get; set; }
        public string Location { get; set; }
        public string WorkName { get; set; }
        public string Description { get; set; }
        public string WorkArea { get; set; }
        public string UDF01 { get; set; }
        public string UDF02 { get; set; }
        public string UDF03 { get; set; }
        public string UDF04 { get; set; }
        public string UDF05 { get; set; }
        public string Remarks { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<int> StatusId { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public string Division { get; set; }
        public string Status { get; set; }
        public string ProjectType { get; set; }
        public Nullable<int> UserRefId { get; set; }
    }

    public class ProjectWorkSpecificationVM
    {
        public int Id { get; set; }
        public Nullable<int> WorkRefId { get; set; }
        public string WorkRefCode { get; set; }
        public string DSRCode { get; set; }
        public string WorkItem { get; set; }
        public string Description { get; set; }
        public Nullable<int> TotalItem { get; set; }
        public Nullable<decimal> Length { get; set; }
        public Nullable<decimal> Width { get; set; }
        public Nullable<decimal> Height { get; set; }
        public Nullable<decimal> Quantity { get; set; }
        public string Unit { get; set; }
        public string UDF01 { get; set; }
        public string UDF02 { get; set; }
        public string UDF03 { get; set; }
        public string UDF04 { get; set; }
        public string UDF05 { get; set; }
        public string Remarks { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<int> StatusId { get; set; }
        public Nullable<int> ApproverLevelId { get; set; }
        public Nullable<int> ApproverId { get; set; }
        public Nullable<System.DateTime> ApprovalDate { get; set; }
        public string ApproverRemarks { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }

        public string WorkName { get; set; }
        public string Division { get; set; }
        public Nullable<int> DivisionId { get; set; }
    }

    public class ProjectGISLocationVM
    {
        public int Id { get; set; }
        public int ProjectId { get; set; }
        public string GISKey { get; set; }
        public string GISPassword { get; set; }
        public string Description { get; set; }
        public Nullable<System.DateTime> EntryDate { get; set; }
        public string Longitude { get; set; }
        public string Latitude { get; set; }
        public string Altitude { get; set; }
        public string StartingPoint { get; set; }
        public string EndingPoint { get; set; }
        public string GISUrl { get; set; }
        public string RefUrl { get; set; }
        public Nullable<int> StatusId { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<int> ApprovedBy { get; set; }
        public Nullable<System.DateTime> ApprovalDate { get; set; }
        public Nullable<bool> IsApproved { get; set; }
        public string ApproverRemark { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public string UDF01 { get; set; }
        public string UDF02 { get; set; }
        public string UDF03 { get; set; }
        public string UDF04 { get; set; }
        public string UDF05 { get; set; }
        public string UDF06 { get; set; }
        public string UDF07 { get; set; }
        public string UDF08 { get; set; }
        public string UDF09 { get; set; }
        public string UDF10 { get; set; }
        public string ReturnType { get; set; }
        public string Message { get; set; }
    }

    public class ProjectEstimationVM
    {
        public int Id { get; set; }
        public string FinancialYear { get; set; }
        public Nullable<int> ProjectId { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public string JobNo { get; set; }
        public Nullable<int> BondTypeId { get; set; }
        public Nullable<int> WorkTypeId { get; set; }
        public Nullable<int> WorkCodeId { get; set; }
        public string WorkName { get; set; }
        public string Location { get; set; }
        public string Description { get; set; }
        public string WorkArea { get; set; }
        public Nullable<decimal> PR_Amount { get; set; }
        public string PR_ApprovedBy { get; set; }
        public string PR_Approver_Name { get; set; }
        public Nullable<System.DateTime> PR_Approval_Date { get; set; }
        public Nullable<decimal> EST_Amount { get; set; }
        public string EST_Approver_01 { get; set; }
        public string EST_Approver_02 { get; set; }
        public string EST_Approver_03 { get; set; }
        public string EST_Approver_04 { get; set; }
        public string EST_Approver_05 { get; set; }
        public Nullable<System.DateTime> EST_Approval_Date { get; set; }
        public string EST_Remarks { get; set; }
        public Nullable<decimal> NIT_Amount { get; set; }
        public Nullable<decimal> NIT_CessRate { get; set; }
        public Nullable<decimal> NIT_Variance { get; set; }
        public Nullable<decimal> NIT_BOQ_Amount { get; set; }
        public string NIT_ApprovedBy { get; set; }
        public string NIT_Approver_Name { get; set; }
        public Nullable<System.DateTime> NIT_Approval_Date { get; set; }
        public Nullable<decimal> ET_Amount { get; set; }
        public string ET_Approver_01 { get; set; }
        public string ET_Approver_02 { get; set; }
        public string ET_Approver_03 { get; set; }
        public string ET_Approver_04 { get; set; }
        public string ET_Approver_05 { get; set; }
        public Nullable<System.DateTime> ET_Approval_Date { get; set; }
        public Nullable<int> ET_StatusId { get; set; }
        public string ET_Remarks { get; set; }
        public Nullable<System.DateTime> WorkStartDate { get; set; }
        public Nullable<System.DateTime> WorkEndDate { get; set; }
        public Nullable<int> ApproverId { get; set; }
        public Nullable<int> ApproverStatusId { get; set; }
        public Nullable<System.DateTime> ApprovalDate { get; set; }
        public string ApproverRemarks { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<int> StatusId { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public Nullable<bool> Is_ET_Invitation { get; set; }
        public Nullable<int> RegisterSerialNo { get; set; }
        public string JobReferenceCode { get; set; }

        public string Division { get; set; }
        public string DivisionCode { get; set; }
        public string WorkCode { get; set; }
        public string WorkCodeDescription { get; set; }
        public string WorkType { get; set; }
        public string BondType { get; set; }
        public string BondTypeCode { get; set; }
        public string Status { get; set; }
        public string ET_Status { get; set; }
        public string ApproverStatus { get; set; }
        public string ProjectApprover { get; set; }
        public Nullable<int> UserRefId { get; set; }
        public string ActionType { get; set; }
        public string Message { get; set; }
    }

    // to do
    public class ProjectsMilestoneVM
    {
        public int Id { get; set; }
        public Nullable<int> ProjectId { get; set; }
        public string ContractBondNo { get; set; }
        public string Milestone { get; set; }
        public Nullable<System.DateTime> StartDate { get; set; }
        public Nullable<System.DateTime> EndDate { get; set; }
        public string Description { get; set; }
        public Nullable<decimal> WorkPercentage { get; set; }
        public Nullable<decimal> CompletedWork { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<int> StatusId { get; set; }
        public Nullable<System.DateTime> InspectedDate { get; set; }
        public Nullable<int> InspectedBy { get; set; }
        public Nullable<int> ApprovedBy { get; set; }
        public Nullable<System.DateTime> ApprovalDate { get; set; }
        public Nullable<bool> IsApproved { get; set; }
        public string Remarks { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public string ModifiedBy { get; set; }

        public string ProjectName { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public string Division { get; set; }
        public string ApproverName { get; set; }
        public Nullable<int> UserRefId { get; set; }
        public Nullable<int> TotalCount { get; set; }
    }

    public class ProjectsInspectionInfoVM
    {
        public int Id { get; set; }
        public Nullable<int> ProjectId { get; set; }
        public string ContractBondNo { get; set; }
        public Nullable<int> MilestoneId { get; set; }
        public string TaskName { get; set; }
        public string AssignedTo { get; set; }
        public Nullable<System.DateTime> StartDate { get; set; }
        public Nullable<System.DateTime> EndDate { get; set; }
        public string Description { get; set; }
        public Nullable<System.DateTime> CompletionDate { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<int> StatusId { get; set; }
        public Nullable<bool> IsInspected { get; set; }
        public string InspectedBy { get; set; }
        public Nullable<System.DateTime> InspectionDate { get; set; }
        public string Remarks { get; set; }
        public Nullable<decimal> CompletedWork { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }

        public string ProjectName { get; set; }
        public string Milestone { get; set; }
        public string Status { get; set; }
        public string Division { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public string FilePath { get; set; }
        public Nullable<int> UserRefId { get; set; }
    }

    public class ProjectMeasurementBookVM
    {
        public int Id { get; set; }
        public int MBId { get; set; }
        public Nullable<int> ProjectId { get; set; }
        public string ContractBondNo { get; set; }
        public Nullable<int> PartyId { get; set; }
        public string RegisterNo { get; set; }
        public string BillNo { get; set; }
        public Nullable<int> PageNoFrom { get; set; }
        public Nullable<int> PageNoTo { get; set; }

        public Nullable<int> WorkOrderId { get; set; }
        public string AgreementNo { get; set; }
        public string MBNumber { get; set; }
        public string DSRCode { get; set; }
        public string WorkItem { get; set; }
        public string Description { get; set; }
        public string Unit { get; set; }
        public Nullable<int> SerialNo { get; set; }
        public Nullable<int> TotalNo { get; set; }
        public Nullable<decimal> Length { get; set; }
        public Nullable<decimal> Breadth { get; set; }
        public Nullable<decimal> Depth { get; set; }
        public Nullable<decimal> UnitWeight { get; set; }
        public Nullable<decimal> ComulativeQuantity { get; set; }
        public Nullable<decimal> ContractorRate { get; set; }
        public Nullable<decimal> PayableAmount { get; set; }

        public Nullable<System.DateTime> MeasurementDate { get; set; }
        public Nullable<int> CheckMeasuredBy { get; set; }
        public Nullable<System.DateTime> CheckMeasuredDate { get; set; }

        public string MBF01 { get; set; }
        public string MBF02 { get; set; }
        public string MBF03 { get; set; }
        public string MBF04 { get; set; }
        public string MBF05 { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<int> StatusId { get; set; }
        public Nullable<int> RecordedBy { get; set; }
        public Nullable<System.DateTime> RecordedDate { get; set; }
        public Nullable<int> MeasuredBy { get; set; }
        public Nullable<System.DateTime> MeasuredDate { get; set; }
        public Nullable<int> ApproverId { get; set; }
        public Nullable<System.DateTime> ApprovalDate { get; set; }
        public string Remarks { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }

        public int MBItemId { get; set; }
        public Nullable<int> MBItemRefId { get; set; }
        public Nullable<int> MBRefId { get; set; }
        public string BOQItemCode { get; set; }
        public int MeasurementId { get; set; }
        public Nullable<decimal> ContractRate { get; set; }
        public Nullable<decimal> PreviousQuantity { get; set; }
        public Nullable<decimal> CurrentQuantity { get; set; }
        public string ApproverRemarks { get; set; }
        
        public string ExactLocation { get; set; }
        public Nullable<bool> IsDeduction { get; set; }
        public Nullable<decimal> CalculatedQuantity { get; set; }

        public string FinancialYear { get; set; }
    }

    public class WorkMeasurementBookVM
    {
        public int Id { get; set; }
        public Nullable<int> WorkOrderId { get; set; }
        public string AgreementNo { get; set; }
        public string MBNumber { get; set; }
        public string DSRCode { get; set; }
        public string WorkItem { get; set; }
        public string Description { get; set; }
        public string Unit { get; set; }
        public Nullable<int> SerialNo { get; set; }
        public Nullable<int> TotalNo { get; set; }
        public Nullable<decimal> Length { get; set; }
        public Nullable<decimal> Breadth { get; set; }
        public Nullable<decimal> Depth { get; set; }
        public Nullable<decimal> UnitWeight { get; set; }
        public Nullable<decimal> ComulativeQuantity { get; set; }
        public Nullable<decimal> ContractorRate { get; set; }
        public Nullable<decimal> PayableAmount { get; set; }
        public string MBF01 { get; set; }
        public string MBF02 { get; set; }
        public string MBF03 { get; set; }
        public string MBF04 { get; set; }
        public string MBF05 { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<int> StatusId { get; set; }
        public Nullable<int> RecordedBy { get; set; }
        public Nullable<System.DateTime> RecordedDate { get; set; }
        public Nullable<int> MeasuredBy { get; set; }
        public Nullable<System.DateTime> MeasuredDate { get; set; }
        public Nullable<int> ApproverId { get; set; }
        public Nullable<System.DateTime> ApprovalDate { get; set; }
        public string Remarks { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public string FinancialYear { get; set; }
    }

    public class ProjectMBHeaderVM
    {
        public int MBId { get; set; }
        public Nullable<int> ProjectId { get; set; }
        public string ContractBondNo { get; set; }
        public Nullable<int> PartyId { get; set; }
        public string MBNumber { get; set; }
        public string RegisterNo { get; set; }
        public string BillNo { get; set; }
        public Nullable<int> PageNoFrom { get; set; }
        public Nullable<int> PageNoTo { get; set; }
        public string Description { get; set; }
        public Nullable<System.DateTime> MeasurementDate { get; set; }
        public Nullable<int> RecordedBy { get; set; }
        public Nullable<System.DateTime> RecordedDate { get; set; }
        public Nullable<int> CheckMeasuredBy { get; set; }
        public Nullable<System.DateTime> CheckMeasuredDate { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<int> StatusId { get; set; }
        public Nullable<int> ApproverLevelId { get; set; }
        public Nullable<int> ApproverId { get; set; }
        public Nullable<System.DateTime> ApprovalDate { get; set; }
        public string ApproverRemarks { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public string FinancialYear { get; set; }
    }

    public class ProjectMBItemSummaryVM
    {
        public int MBItemId { get; set; }
        public Nullable<int> MBRefId { get; set; }
        public string BOQItemCode { get; set; }
        public string DSRCode { get; set; }
        public string Unit { get; set; }
        public string Description { get; set; }
        public Nullable<decimal> ContractRate { get; set; }
        public Nullable<decimal> PreviousQuantity { get; set; }
        public Nullable<decimal> CurrentQuantity { get; set; }
        public Nullable<decimal> ComulativeQuantity { get; set; }
        public Nullable<decimal> PayableAmount { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<int> StatusId { get; set; }
        public Nullable<int> ApproverId { get; set; }
        public Nullable<System.DateTime> ApprovalDate { get; set; }
        public string ApproverRemarks { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public string FinancialYear { get; set; }
    }

    public class ProjectMBMeasurementVM
    {
        public int MeasurementId { get; set; }
        public Nullable<int> MBItemRefId { get; set; }
        public Nullable<int> SerialNo { get; set; }
        public string ExactLocation { get; set; }
        public Nullable<bool> IsDeduction { get; set; }
        public string Unit { get; set; }
        public Nullable<int> TotalNo { get; set; }
        public Nullable<decimal> Length { get; set; }
        public Nullable<decimal> Breadth { get; set; }
        public Nullable<decimal> Depth { get; set; }
        public Nullable<decimal> UnitWeight { get; set; }
        public Nullable<decimal> CalculatedQuantity { get; set; }
        public string Description { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<int> StatusId { get; set; }
        public Nullable<int> ApproverId { get; set; }
        public Nullable<System.DateTime> ApprovalDate { get; set; }
        public string Remarks { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public string FinancialYear { get; set; }
    }
}
