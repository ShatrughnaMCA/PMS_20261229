var DSRPrototype = function () {
    var self = this;
    self.Id = ko.observable();
    self.FinancialYear = ko.observable();
    self.DSRType = ko.observable();
    self.DSRCode = ko.observable();
    self.Description = ko.observable();
    self.Unit = ko.observable();
    self.DSRRate = ko.observable();
    self.WorkType = ko.observable();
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

var ProjectDSRVVM = function () {
    var self = this;
    self.DSRVM = ko.observable(new DSRPrototype());

    self.DSRTypeDropDownList = ko.observableArray([
        { Text: "DSR", Value: "DSR" },
        { Text: "AOR", Value: "AOR" }
    ]);

    self.UnitDropDownList = ko.observableArray([
        { Text: "SQM", Value: "SQM" },
        { Text: "CUM", Value: "CUM" }
    ]);

    self.WorkTypeDropDownList = ko.observableArray([
        { Text: "CIVIL", Value: "CIVIL" },
        { Text: "HORTICULTURE", Value: "HORT" },
        { Text: "NTC", Value: "NTC" }
    ]);

    self.ActivePage = ko.observable();

    self.InitializeWorkDSRPage = function () {
        self.ActivePage("WorkDSR");
        self.BindFinancialYearDropDownList();

    }

    self.InitializeManageDSRPage = function () {
        self.ActivePage("ManageDSR");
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

    self.SaveProjectWorkDSR = function () {
        var _Isvalid = $("#dsr-container").validationEngine("validate", { validateNonVisibleFields: true });
        if (_Isvalid) {
            $("loader").show();
            $.ajax({
                url: "/Authority/Project/SaveProjectDSR",
                type: "post",
                data: ko.toJSON(self.DSRVM),
                contentType: "application/json",
                success: function (response) {
                    if (response.Id > 0) {
                        alertify.success("DSR saved successfully.");
                        $("#loader").hide();
                    }
                    else {
                        alertify.error("Provider failed to save data. Try again later..");
                        $("#loader").hide();
                    }
                },
                error: function (jqXHR, textStatus, errorThrown) {
                    alertify.error("Network Error! Try again later...");
                    $("#loader").hide();
                }
            });
        }
        else {
            alertify.error("Please see required fields!");
        }
    }

    //self.SaveProjectBasicInfo = function () {
    //    var _Isvalid = $("#project-info-container").validationEngine("validate", { validateNonVisibleFields: true });
    //    if (_Isvalid) {
    //        self.ProjectVM().ActionType("PROJECTINFORMATION");
    //        var _fycode = self.ProjectVM().FinancialYearCode();
    //        if (_fycode != undefined && _fycode != "" && _fycode != null) {
    //            var _startDate = self.ProjectVM().StartDate();
    //            var _endDate = self.ProjectVM().EndDate();
    //            var _tenderDate = self.ProjectVM().TenderDate();
    //            var _sanctionDate = self.ProjectVM().TenderSanctionDate();
    //            if (_startDate != undefined && _startDate != '' && _startDate != null && typeof (_startDate) == 'string') {
    //                self.ProjectVM().StartDate(new Date(parseInt(_startDate.replace('/Date(', ''))));
    //            }
    //            if (_endDate != undefined && _endDate != '' && _endDate != null && typeof (_endDate) == 'string') {
    //                self.ProjectVM().EndDate(new Date(parseInt(_endDate.replace('/Date(', ''))));
    //            }
    //            if (_tenderDate != undefined && _tenderDate != '' && _tenderDate != null && typeof (_tenderDate) == 'string') {
    //                self.ProjectVM().TenderDate(new Date(parseInt(_tenderDate.replace('/Date(', ''))));
    //            }
    //            if (_sanctionDate != undefined && _sanctionDate != '' && _sanctionDate != null && typeof (_sanctionDate) == 'string') {
    //                self.ProjectVM().TenderSanctionDate(new Date(parseInt(_sanctionDate.replace('/Date(', ''))));
    //            }

    //            self.SaveProjectInformationDetail();
    //        }
    //        else {
    //            alertify.error("Please select Financial Year.");
    //        }
    //    }
    //}
}