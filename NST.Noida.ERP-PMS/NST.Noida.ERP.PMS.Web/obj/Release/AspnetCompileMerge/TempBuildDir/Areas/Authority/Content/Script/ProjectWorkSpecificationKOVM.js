var WorkSpecificationPrototype = function () {
    var self = this;
    self.Id = ko.observable();
    self.WorkRefId = ko.observable();
    self.WorkRefCode = ko.observable();
    self.DSRCode = ko.observable();
    self.WorkItem = ko.observable();
    self.Description = ko.observable();
    self.TotalItem = ko.observable();
    self.Length = ko.observable();
    self.Width = ko.observable();
    self.Height = ko.observable();
    self.Quantity = ko.observable();
    self.Unit = ko.observable();
    self.UDF01 = ko.observable();
    self.UDF02 = ko.observable();
    self.UDF03 = ko.observable();
    self.UDF04 = ko.observable();
    self.UDF05 = ko.observable();
    self.Remarks = ko.observable();
    self.IsActive = ko.observable();
    self.StatusId = ko.observable();
    self.ApproverLevelId = ko.observable();
    self.ApproverId = ko.observable();
    self.ApprovalDate = ko.observable();
    self.ApproverRemarks = ko.observable();
    self.CreatedBy = ko.observable();
    self.CreatedDate = ko.observable();
    self.ModifiedBy = ko.observable();
    self.ModifiedDate = ko.observable();
}

var WorkSpecificationVVM = function () {
    var self = this;
    self.SpecificationVM = ko.observable(new WorkSpecificationPrototype);

    self.SpecificationList = ko.observableArray([]);

    self.ActivePage = ko.observable();
    self.ActionType = ko.observable();

    self.InitializeSpecificationPage = function (id) {
        self.ActivePage("SPECIFICATION");

        self.BindFinancialYearDropDownList();
        self.BindDivisionDropDownList();
        //self.BindProjectWorkDropDownList();
        self.BindProjectEstimationDropDownList();
        self.BindProjectDSRDropDownList();
        

        if (id != undefined && id != '' && id != null) {
            self.ActionType("EDIT");
        }
        else {
            self.ActionType("ADD");
        }
    }

    self.UnitDropDownList = ko.observableArray([
        { Text: "SQM", Value: "SQM" },
        { Text: "CUM", Value: "CUM" }
    ]);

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
        jQuery("#DivisionDropDownList").kendoDropDownList({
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
    };

    //self.BindProjectWorkDropDownList = function () {
    //    jQuery("#ProjectWorkDropDownList").kendoDropDownList({
    //        "dataSource": {
    //            "type": "aspnetmvc-ajax",
    //            "transport": {
    //                "read": {
    //                    "url": '/Authority/Project/GetProjectWorkInfoListAsDataSource'
    //                }
    //            },
    //            "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
    //            "schema": { "data": "Data", "total": "Total" }
    //        },
    //        "dataTextField": "WorkName", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---",
    //        "cascadeFrom": "DivisionDropDownList",
    //        "cascadeFromField": "DivisionId"
    //    });
    //};

    self.BindProjectEstimationDropDownList = function () {
        jQuery("#ProjectWorkDropDownList").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": '/Authority/Project/GetProjectEstimationDetailAsDataSource'
                    }
                },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "WorkName", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---",
            "cascadeFrom": "DivisionDropDownList",
            "cascadeFromField": "DivisionId"
        });
    }

    self.BindProjectDSRDropDownList = function () {
        jQuery("#DSRDropDownList").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": '/Authority/Project/GetProjectDSRListAsDataSource'
                    }
                },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "DSRCode", "dataValueField": "DSRCode", "filter": "contains", "optionLabel": "---select---"
        });
    }

    self.AddWorkItem = function () {
        var _work = new WorkSpecificationPrototype();
        ko.mapping.fromJS(self.SpecificationVM(), {}, _work);
        self.SpecificationList.push(_work);
    }
    self.RemoveWorkItem = function (item) {
        self.SpecificationList.remove(item);
    }

    self.SaveWorkItemList = function () {
        if (self.SpecificationList().length > 0) {
            $.ajax({
                url: '/Authority/Project/SaveProjectWorkSpecification',
                type: "POST",
                data: ko.toJSON(self.SpecificationList()),
                contentType: "application/json",
                success: function (response) {
                    if (response != null && response != '') {
                        alertify.alert('Work Specification(Measurement)', 'Data saved successfully!', function () { window.location.reload(true); });
                    }
                }
            });
        }
        else {
            alertify.error("Please add specification");
        }
    }
}