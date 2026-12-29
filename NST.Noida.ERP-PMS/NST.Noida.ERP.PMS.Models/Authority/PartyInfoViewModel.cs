using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.PMS.Models
{
    public class PartyInfoViewModel
    {
        public int PartyId { get; set; }
        public Nullable<int> PartyRefId { get; set; }
        public string PartyName { get; set; }
        public string PartyCode { get; set; }
        public Nullable<int> PartyTypeId { get; set; }
        public Nullable<int> PartyEntityId { get; set; }
        public string PhoneNo { get; set; }
        public string MobileNo { get; set; }
        public string Email { get; set; }
        public string PermanentAddress { get; set; }
        public string CorrespondAddress { get; set; }
        public string PAN { get; set; }
        public string GSTNo { get; set; }
        public string TinTanNo { get; set; }
        public string ServiceTaxNo { get; set; }
        public string FaxNumber { get; set; }
        public string AccountNo { get; set; }
        public string IFSC { get; set; }
        public Nullable<int> BankId { get; set; }
        public string BankName { get; set; }
        public Nullable<int> BranchId { get; set; }
        public string BranchAddress { get; set; }
        public Nullable<int> LedgerId { get; set; }
        public string AuthorizedSignatory { get; set; }
        public Nullable<long> AnnualIncome { get; set; }
        public Nullable<long> YearlyTurnover { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<int> StatusId { get; set; }
        public Nullable<System.DateTime> DateOfBirth { get; set; }
        public Nullable<int> GenderTypeId { get; set; }
        public string FatherName { get; set; }
        public string MotherName { get; set; }
        public Nullable<int> MaritalStatusId { get; set; }
        public string AadharNo { get; set; }
        public string Religion { get; set; }
        public Nullable<int> OrganizationId { get; set; }
        public Nullable<int> OccupationId { get; set; }
        public Nullable<int> CategoryId { get; set; }
        public Nullable<int> ControlId { get; set; }
        public Nullable<int> ReferenceId { get; set; }
        public Nullable<int> EmployeeId { get; set; }
        public string EmployeeCode { get; set; }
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
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }

        public string PartyType { get; set; }
        public string PartyEntity { get; set; }
        public string Message { get; set; }
        public Nullable<int> UserRefId { get; set; }
        public string PartyNameWithCode { get; set; }
    }
}
