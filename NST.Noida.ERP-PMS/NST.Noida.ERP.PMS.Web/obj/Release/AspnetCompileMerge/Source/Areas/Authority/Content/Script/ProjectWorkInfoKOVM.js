var WorkInfoPrototype = function () {
    var self = this;
    self.Id = ko.observable();
    self.FinancialYear = ko.observable();
    self.WorkId = ko.observable();
    self.ProjectId = ko.observable();
    self.DivisionId = ko.observable();
    self.ProjectWorkCode = ko.observable();
    self.TypeRefId = ko.observable();
    self.WorkType = ko.observable();
    self.Location = ko.observable();
    self.WorkName = ko.observable();
    self.Description = ko.observable();
    self.WorkArea = ko.observable();
    self.UDF01 = ko.observable();
    self.UDF02 = ko.observable();
    self.UDF03 = ko.observable();
    self.UDF04 = ko.observable();
    self.UDF05 = ko.observable();
    self.Remarks = ko.observable();
    self.IsActive = ko.observable();
    self.StatusId = ko.observable();
    self.CreatedBy = ko.observable();
    self.CreatedDate = ko.observable();
    self.ModifiedBy = ko.observable();
    self.ModifiedDate = ko.observable();
}

var ProjectWorkInfoVVM = function () {
    var self = this;
    self.WorkInfoVM = ko.observable(new WorkInfoPrototype());

    self.WorkTypeDropDownList = ko.observableArray([
        { Text: "DEVELOPMENT", Value: "DEVELOPMENT" },
        { Text: "CONSTRUCTION", Value: "CONSTRUCTION" },
        { Text: "MAINTENANCE", Value: "MAINTENANCE" }
    ]);

    self.StatusDropDownList = ko.observableArray([
        { Text: "INITIATED", Value: 4 },
        { Text: "ACTIVE", Value: 1 },
        { Text: "DRAFT", Value: 0 },
        { Text: "WAITING FOR APPROVAL", Value: 2 },
        { Text: "CLOSED", Value: 3 }
    ]);

    self.ActivePage = ko.observable();

    self.InitializeWorkInfoPage = function () {
        self.ActivePage("WorkInfo");
        self.BindFinancialYearDropDownList();
        self.BindDivisionDropDownList();
    }

    self.InitializeManageWorkInfoPage = function () {
        self.ActivePage("ManageWorkInfo");
        self.BindFinancialYearDropDownList();
        self.BindDivisionDropDownList();
        self.BindProjectTypeDropDownList();
        self.BindWorkStatusDropDownList();
    }

    self.BindFinancialYearDropDownList = function () {
        jQuery("#FinancialYearDropDownList").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": '/Authority/Project/GetFinancialYearDropDownAsDataSource'
                    }
                },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Text", "dataValueField": "Value", "filter": "contains", "optionLabel": "---select---"
        });
    }

    self.BindDivisionDropDownList = function () {
        jQuery("#DivisionId").kendoDropDownList({
            //"change": self.DivisionDropDownListChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": '/Authority/Project/GetDivisionListAsDataSource'
                    }
                },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Text", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---"
        });
    }

    self.BindProjectTypeDropDownList = function () {
        jQuery("#ProjectTypeId").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": '/Authority/Project/GetMasterDataConfigValueByTypeAsDataSource?FilterType=ProjectType',
                    }
                },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Text", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---"
        });
    }

    self.BindWorkStatusDropDownList = function () {
        jQuery("#StatusId").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": '/Authority/Project/GetMasterDataConfigValueByTypeAsDataSource?FilterType=Work_Status',
                    }
                },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Text", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---"
        });
    }

    self.SaveProjectWorkInfo = function () {

    }

    self.SearchProjectWorkInfo = function () {
        $('#ProjectWorkInfoKendoGrid').data("kendoGrid").dataSource.read();
    }
}