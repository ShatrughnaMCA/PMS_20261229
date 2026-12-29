using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.PMS.Models.BusinessModels
{
    public  class PartyMasterVM
    {
        public PartyMasterVM()
        {
            this.BankList = new List<BankMasterVM>();
            this.BranchList = new List<BranchMasterVM>();
            this.PartyTypeList = new List<ConfigurationVM>();
            this.AccountHeadList = new List<COALedgerDetailVM>();
            this.PrimaryAccountList = new List<COALedgerDetailVM>();
            this.GenderList = new List<ConfigurationVM>();
            this.EntityTypeList = new List<ConfigurationVM>();
            this.COALedgerDetail = new COALedgerDetailVM();
        }

        public int PartyId { get; set; }
        public string PartyName { get; set; }
        public bool? IsActive { get; set; }
        public int? PartyTypeId { get; set; }
        public string IFSCode { get; set; }
        public string PartyAcno { get; set; }
        public string BankName { get; set; }
        public string BranchName { get; set; }
        public string PanNo { get; set; }
        public string TinTanNo { get; set; }
        public string ServiceTaxNo { get; set; }
        public string PhoneNo { get; set; }
        public string MobileNo { get; set; }
        public string EmailId { get; set; }
        public string GSTNo { get; set; }
        public int? LedgerId { get; set; }
        public int EntityTypeId { get; set; }
        public string PartyAddress { get; set; }
        public string CorrespondenceAddress { get; set; }
        public string AuthorizedSignatory { get; set; }
        public System.DateTime? DateofBirth { get; set; }
        public int? Gender { get; set; }
        public string FatherName { get; set; }
        public string MotherName { get; set; }
        public int? MaritalStatus { get; set; }
        public string AadhaarNumber { get; set; }
        public int? CreatedBy { get; set; }
        public System.DateTime? CreatedOn { get; set; }
        public int? ModifiedBy { get; set; }
        public System.DateTime? ModifiedOn { get; set; }

        public int? BankId { get; set; }
        public int? BranchId { get; set; }
        public string LedgerName { get; set; }

        public int? AccountCategoryId { get; set; }
        public int? AccountHeadId { get; set; }
        public int? PrimaryAccountId { get; set; }

        public List<ConfigurationVM> PartyTypeList;
        public List<BankMasterVM> BankList;
        public List<BranchMasterVM> BranchList;
        public List<ConfigurationVM> GenderList;
        public List<ConfigurationVM> EntityTypeList;
        public List<COALedgerDetailVM> AccountHeadList;
        public List<COALedgerDetailVM> PrimaryAccountList;
        public COALedgerDetailVM COALedgerDetail;

        public int SelectedPartyId { get; set; }
        public int Status { get; set; }
        public string ErrorMsg { get; set; }

        public string PartyTypeName { get; set; }
        public string EmployeeId { get; set; }
        public bool IsLedgerId { get; set; }

        public string TypeName { get; set; }
        public string PartyNameWithGST { get; set; }
        public string PartyNameWithCode { get; set; }
        public string PartyCode { get; set; }

        public Nullable<bool> IsBeneficiary { get; set; }
        public string BeneficiaryName { get; set; }
        public string BeneficiaryMobileNo { get; set; }
        public string BeneficiaryEmail { get; set; }
        public string BeneficiaryAddress { get; set; }
        public string BeneficiaryPAN { get; set; }
        public string BeneficiaryGSTNo { get; set; }
        public string BeneficiaryAccountNo { get; set; }
        public string BeneficiaryIFSC { get; set; }
        public string BeneficiaryBank { get; set; }
        public string BeneficiaryBankBranch { get; set; }

    }

    public class VendorViewModel
    {
        public Nullable<int> Id { get; set; }
        public Nullable<int> PartyId { get; set; }
        public Nullable<int> RefId { get; set; }
        public Nullable<int> ProjectId { get; set; }
        public string PartyName { get; set; }
        public bool? IsActive { get; set; }
        public int? PartyTypeId { get; set; }
        public string IFSCode { get; set; }
        public string PartyAcno { get; set; }
        public string PartyAccountNo { get; set; }
        public string BankName { get; set; }
        public string BranchName { get; set; }
        public string PanNo { get; set; }
        public string TinTanNo { get; set; }
        public string ServiceTaxNo { get; set; }
        public string PhoneNo { get; set; }
        public string MobileNo { get; set; }
        public string EmailId { get; set; }
        public string GSTNo { get; set; }
        public int? LedgerId { get; set; }
        public int EntityTypeId { get; set; }
        public string PartyAddress { get; set; }
        public string CorrespondAddress { get; set; }
        public string CorrespondenceAddress { get; set; }
        public string AuthorizedSignatory { get; set; }
        public System.DateTime? DateofBirth { get; set; }
        public int? GenderId { get; set; }
        public string FatherName { get; set; }
        public string MotherName { get; set; }
        public int? MaritalStatus { get; set; }
        public string AadhaarNumber { get; set; }
        public int? CreatedBy { get; set; }
        public System.DateTime? CreatedOn { get; set; }
        public int? ModifiedBy { get; set; }
        public System.DateTime? ModifiedOn { get; set; }

        public int? BankId { get; set; }
        public int? BranchId { get; set; }
        public string LedgerName { get; set; }

        public int? AccountCategoryId { get; set; }
        public int? AccountHeadId { get; set; }
        public int? PrimaryAccountId { get; set; }

        public int SelectedPartyId { get; set; }
        public int Status { get; set; }
        public string ErrorMsg { get; set; }

        public string PartyTypeName { get; set; }
        public string EmployeeId { get; set; }
        public bool IsLedgerId { get; set; }

        public string TypeName { get; set; }
        public string PartyNameWithGST { get; set; }

        public string ProjectName { get; set; }
        public string WorkCodeId { get; set; }
        public string PartyCode { get; set; }
        public Nullable<int> WorkDepartmentId { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public string Department { get; set; }
        public Nullable<int> UserRefId { get; set; }

        public Nullable<bool> IsBeneficiary { get; set; }
        public string BeneficiaryName { get; set; }
        public string BeneficiaryMobileNo { get; set; }
        public string BeneficiaryEmail { get; set; }
        public string BeneficiaryAddress { get; set; }
        public string BeneficiaryPAN { get; set; }
        public string BeneficiaryGSTNo { get; set; }
        public string BeneficiaryAccountNo { get; set; }
        public string BeneficiaryIFSC { get; set; }
        public string BeneficiaryBank { get; set; }
        public string BeneficiaryBankBranch { get; set; }
    }

    public class InvoiceChargeViewModel
    {
        public int Id { get; set; }
        public int SNo { get; set; }
        public int ChargeId { get; set; }
        public string ChargeDescription { get; set; }
        public Nullable<bool> IsAdd { get; set; }
        public Nullable<bool> IsPercentage { get; set; }
        public Nullable<bool> IsDescription { get; set; }
        public Nullable<int> LedgerId { get; set; }
        public Nullable<int> SequenceNo { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<DateTime> CreatedOn { get; set; }
        public Nullable<decimal> ChargeAmount { get; set; }
    }

    public class DocumentViewModel
    {
        public Nullable<int> Id { get; set; }
        public Nullable<int> DocumentId { get; set; }
        public Nullable<int> DocumentTypeId { get; set; }
        public string DocumentName { get; set; }
        public string DocumentType { get; set; }
        public string DocumentPath { get; set; }
        public Nullable<int> SNo { get; set; }
        public Nullable<Boolean> IsUploaded { get; set; }
        public Nullable<Boolean> IsSelected { get; set; }
    }
}
