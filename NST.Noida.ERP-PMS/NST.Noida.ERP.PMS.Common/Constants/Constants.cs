using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.PMS.Common.Constants
{
    public static class MenuMaster
    {
        public const int ProjectOverView = 178;   //192
        //public const int ProjectOverView = 180;  // 52 server
        public const int VIEWPROJECTDETAILS = 179;
        public const int ProjectDetails = 181;
        public const int ProjectTeam = 182;
        public const int NITRates = 183;
        public const int WorkcodeDetails = 184;

        public const int ContractorDetails = 185;
        public const int ProjectMilestone = 186;
        public const int ProjectTask = 187;
        public const int PaymentDetails = 188;
        public const int TentativeVariation = 189;
        public const int NegotiationRate = 190;
        public const int ProjectClosure = 191;
        public const int AddContractor = 192;
        public const int MasterDataManagement = 193;

    }
    public static class PMSConstant
    {
        public const int APPLICATION_PROPERTY_INFORMATION = 101;
        public const int APPLICATION_USER_MANAGEMENT = 105;
        public const int APPLICATION_GENERAL_ADMINISTRATION = 106;
        public const int APPLICATION_PROJECT_MANAGEMENT = 107;
        public const int APPLICATION_FINANCIAL_MANAGEMENT = 108;

        public const int PMS_APPLICATION_ID = 107;
        public const string ADMIN_ROLE = "A"; 
        public const string USER_ROLE = "U";

        public const string PMS_CONFIGURATION = "PMS_CONFIGURATION";

        public const bool IS_ACTIVE = true;
        public const bool IS_INACTIVE = false;

        public const string VILLAGE = "Village";
        public const string SECTOR = "Sector";

        public const int TDS_INDIVIDUAL = 4;
        public const int TDS_COMPANY = 5;

        public const string STATUS_ACTIVE = "active";
        public const string STATUS_MONITORED = "monitored";
        public const string STATUS_CLOSED = "closed";
        public const string STATUS_DRAFT = "draft";
        public const string STATUS_TENDER_PROCESS = "Under Tender Process";
        public const string STATUS_APPROVED = "Approved";
        public const string STATUS_REJECTED = "Rejected";
        public const string STATUS_AWAITING = "Waiting for Approval";
        public const string STATUS_CREATED = "created";
        public const string STATUS_UPDATED = "updated";
        public const string STATUS_DELETED = "deleted";
        //public const string s_underTenderProcess = "Under Tender Process";
        
        public const int STATUS_ACTIVE_ID = 1;
        public const int STATUS_MONITORED_ID = 2;
        public const int STATUS_INACTIVE_ID = 2;
        public const int STATUS_DELETED_ID = 3;
        public const int STATUS_CLOSED_ID = 3;
        public const int STATUS_EXIST_ID = 3;
        public const int STATUS_TENDER_PROCESS_ID = 4;
        public const int STATUS_APPROVED_ID = 12;
        public const int STATUS_REJECTED_ID = 13;
        public const int STATUS_DRAFT_ID = 14;
        public const int STATUS_SUBMIT_ID = 15;
        public const int STATUS_MILESTONE_COMPLETED = 41;

        public const int PARTY_TYPE_CONTRACTOR = 27;
        public const int PARTY_TYPE_EMPLOYEE = 28;
        public const int PARTY_TYPE_ALLOTTEE = 32;
        public const int PARTY_TYPE_VENDOR = 71;

        public const int ENTITY_TYPE_VENDOR = 71;
        public const int ENTITY_TYPE_INDIVIDUAL = 75;
        public const int ENTITY_TYPE_COMPANY = 76;
        public const int ENTITY_TYPE_AUTHORITY_STAFF = 79;
        public const int ENTITY_TYPE_NON_AUTHORITY_STAFF = 80;
        public const int ENTITY_TYPE_BANK = 83;
        public const int ENTITY_TYPE_ORGANIZATION = 84;

        public const int ACCOUNT_TYPE_ASSETS = 1;
        public const int ACCOUNT_TYPE_LIABILITY = 2;
        public const int ACCOUNT_TYPE_RETAINED = 3;
        public const int ACCOUNT_TYPE_REVENUE = 4;
        public const int ACCOUNT_TYPE_EXPENSE = 5;

        //public const int ACCOUNT_TYPE_ID = 2;
        public const int ACCOUNT_CATEGORY_ID = 1;
        public const int ACCOUNT_HEAD_ID = 2;
        public const int ACCOUNT_PRIMARY_ID = 3;
        public const int ACCOUNT_INTERMEDIATE_ID = 4;
        public const int ACCOUNT_DIVISIONAL_ID = 5;

        public const int INVOICE_PAID = 1082;
        public const int INVOICE_NOT_PAID = 1083;

        public const string CONFIG_PROJECT_TYPE = "PROJECT_TYPE";
        public const string CONFIG_CATEGORY = "CATEGORY";
        public const string CONFIG_PARTY_TYPE = "PARTY_TYPE";
        public const string CONFIG_ENTITY_TYPE = "ENTITY_TYPE";
        public const string CONFIG_GENDER_TYPE = "GENDER";
        public const string CONFIG_CONTRACTOR_TYPE = "CONTRACTOR_TYPE";
        public const string CONFIG_SANCTION_OFFICER = "SANCTION_OFFICER";
        public const string CONFIG_STATUS_MASTER = "APPROVER_STATUS";
        public const string CONFIG_APPROVER_STATUS = "APPROVER_STATUS";//Task_Status
        public const string CONFIG_WORK_STATUS = "WORK_STATUS";
        public const string CONFIG_PROJECT_STATUS = "PROJECT_STATUS";
        public const string CONFIG_OVERVIEW_STATUS = "OVERVIEW_STATUS";
        public const string CONFIG_TASK_STATUS = "TASK_STATUS";
        public const string CONFIG_INVOICE_STATUS = "INVOICE_STATUS";
        public const string CONFIG_BOND_TYPE = "BOND_TYPE";
        public const string CONFIG_ORDER_TYPE = "ORDER_TYPE";
        public const string CONFIG_ASSIGNEDTO = "ASSIGNEDTO";
        public const string CONFIG_WORK_AWARD_THROUGH = "Work_Award_Through";
        public const string CONFIG_MILESTONE_COMPLETION = "MIL_Completion_Percentage";

        public const string IMAGE_PROJECT = "P";
        public const string IMAGE_CONTRACTOR = "C";
        public const string IMAGE_TENDER = "T";
        public const string IMAGE_EXTENSION = "EXT";//EA
        public const string IMAGE_PROJECT_OVERVIEW = "PO";
        public const string IMAGE_BOQ = "BOQ";
    }
}
