using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.PMS.Models
{
    public class ProjectReportDepartmentVM
    {
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public int DepartmentCount { get; set; }
        public List<ProjectReportWorkCircleVM> LstWorkcircleData;

    }
    public class ProjectReportLocationVM
    {
        public int LocationId { get; set; }
        public string LocationName { get; set; }
        public int LocationCount { get; set; }
    }

    public class ProjectReportWorkCircleVM
    {
        public int WorkCircleId { get; set; }
        public string WorkCircleName { get; set; }
        public int WorkCircleCount { get; set; }
    }
    public class ProjectReportParameterVM
    {
        public int ReportTypeId { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public int DepartmentId { get; set; }
        public int CategoryId { get; set; }
        public int WorkCircleId { get; set; }
        public int LastInspectionDays { get; set; }
        public int LocationId { get; set; }
        public string Location { get; set; }
    }
    public class ProjectDetailsReportVM
    {
        public string ProjectName { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public string TenderDate { get; set; }
        public decimal EstimationCost { get; set; }
        public string Location { get; set; }
        public string VendorName { get; set; }
        public int pro_ProjectId { get; set; }
    }

    public class WebAppProjectReportVM
    {
        public int ReportTypeId { get; set; }
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public int DepartmentCount { get; set; }
        public int WorkCircleId { get; set; }
        public string WorkCircleName { get; set; }
        public int WorkCircleCount { get; set; }
        public int DelayedProject { get; set; }
        public int LatestInspection { get; set; }
        public int NonInspectedProjects { get; set; }
        public int PendingStatus { get; set; }
        public int projectOnHold { get; set; }
        public int projectOnClosed { get; set; }
        public int slno { get; set; }

        //public List<WebAppProjectReportVM> LstWorkcircleData;
    }

    public class PaymentReportVM
    {
        public int? Id { get; set; }
        public int? DepartmentId { get; set; }
        public int? DivisionId { get; set; }
        public int? TaxTypeId { get; set; }
        public int? PartyId { get; set; }
        public int? BankId { get; set; }
        public int? BranchId { get; set; }
        public int? ExVoucherCode { get; set; }
        public int? PyVoucherCode { get; set; }
        public int? LockId { get; set; }
        public int? LedgerId { get; set; }
        public int? ProjectId { get; set; }

        public string Department { get; set; }
        public string Division { get; set; }
        public string TaxTypeName { get; set; }
        public string PartyCode { get; set; }
        public string PartyName { get; set; }
        public string PartyAccountNo { get; set; }
        public string MobileNo { get; set; }
        public string GSTNo { get; set; }
        public string GSTRate { get; set; }
        public string PAN { get; set; }
        public string TINNo { get; set; }
        public string Description { get; set; }
        public string StateCode { get; set; }
        public string State { get; set; }
        public string ExVoucherNo { get; set; }
        public string PyVoucherNo { get; set; }
        public string RTGSLockId { get; set; }
        public string ChequeNo { get; set; }
        public string Workcode { get; set; }
        public string WorkcodeDescription { get; set; }
        public string BankName { get; set; }
        public string BranchAddress { get; set; }
        public string BankBranchCode { get; set; }
        public string BankAccountNo { get; set; }
        public string IFSCCode { get; set; }
        public string FinancialYearCode { get; set; }
        public string LedgerName { get; set; }
        public string PaymentMode { get; set; }
        public string FilterType { get; set; }
        public string ContractBondNo { get; set; }
        public string ContractWorkName { get; set; }

        public decimal? GrossAmount { get; set; }
        public decimal? TaxableAmount { get; set; }
        public decimal? NetPayable { get; set; }
        public decimal? PaidAmount { get; set; }
        public decimal? CGSTAmount { get; set; }
        public decimal? SGSTAmount { get; set; }
        public decimal? IGSTAmount { get; set; }
        public decimal? TotalAmount { get; set; }
        public decimal? TaxAmount { get; set; }
        public decimal? TDSAmount { get; set; }
        public decimal? TDSI { get; set; }
        public decimal? TDSII { get; set; }
        public decimal? DeductionAmount { get; set; }

        public bool? IsActive { get; set; }
        public bool? IsDispatched { get; set; }

        //Deductions
        public decimal? OtherDeduction { get; set; }
        public decimal? WithheldAmount { get; set; }//133
        public decimal? PermanentDeduction { get; set; }//134
        public decimal? RecoveryOfMobilization { get; set; }//135
        public decimal? InterestOnMobilization { get; set; }//136
        public decimal? RecoveryOfSecuredAdvance { get; set; }//137
        public decimal? MescellaneousDeduction { get; set; }//138
        public decimal? CGSTTDS { get; set; }//139
        public decimal? SGSTTDS { get; set; }//140
        public decimal? IGSTTDS { get; set; }//141
        public decimal? LabourCess { get; set; }//142
        public decimal? SecurityAmount { get; set; }//143
        public decimal? PenaltyAmount { get; set; }//144
        public decimal? TEReportDeduction { get; set; }//145
        public decimal? BondPenalty { get; set; }//146
        public decimal? VariationPenalty { get; set; }//147
        public decimal? Royalty { get; set; }//148
        public decimal? LIC { get; set; }//149
        public decimal? CPF { get; set; }//150
        public decimal? VCPF { get; set; }//151
        public decimal? HRR { get; set; }//152
        public decimal? GPF { get; set; }//153
        public decimal? TRANS { get; set; }//154
        public decimal? DACPF { get; set; }//155
        public decimal? BENOVALENT { get; set; }//156
        public decimal? ADACPF { get; set; }//157
        public decimal? OutstandingSalary { get; set; }//158
        public decimal? GLIS { get; set; }//159
        public decimal? UnionFund { get; set; }//160
        public decimal? FoodGrainAdvance { get; set; }//161
        public decimal? CoSOCAdvance { get; set; }//162
        public decimal? VerificationFee { get; set; }//163
        public decimal? ReliefFund { get; set; }//164
        public decimal? CycleAdvance { get; set; }//165
        public decimal? MedAdvance { get; set; }//166
        public decimal? HBAAdvance { get; set; }//167
        public decimal? InterestOnHBA { get; set; }//168
        public decimal? VehicleAdvance { get; set; }//169 MOPPED/SCOOTER/CAR ADV.
        public decimal? InterestOnVehicleAdvance { get; set; }//170 INT. ON MOPPED/SCOOTER/CAR ADV.
        public decimal? CPFAdvance { get; set; }//171
        public decimal? ChargeToWork { get; set; }//172
        public decimal? AdvanceDeduction { get; set; }//173
        public decimal? GovernmentVehicleRent { get; set; }//174
        public decimal? NPS { get; set; }//175

        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public DateTime? ExVoucherDate { get; set; }
        public DateTime? PyVoucherDate { get; set; }
        public DateTime? DispatchDate { get; set; }
    }
}
