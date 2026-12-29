var TaskPrototype = function () {
    var self = this;
    self.tas_Id = ko.observable();
    self.tas_pro_ProjectId = ko.observable();
    self.tas_Name = ko.observable();
    self.tas_AssignedTo = ko.observable();
    self.tas_PlannedStartDate = ko.observable();
    self.tas_PlannedEndDate = ko.observable();
    self.tas_ActualStartDate = ko.observable();
    self.tas_ActualEndDate = ko.observable();
    self.tas_SytemCreatedDate = ko.observable();
    self.tas_LastModifiedDate = ko.observable();
    self.tas_AddedBy = ko.observable();
    self.tas_UpdatedBy = ko.observable();
    self.tas_IsActive = ko.observable(1);
    self.tas_Status = ko.observable();
    self.tas_mil_id = ko.observable();
    self.tas_Image = ko.observable();
    self.tas_InspectionDate = ko.observable();
    self.tas_InspectedBy = ko.observable();
    self.tas_Remarks = ko.observable();
    self.tas_Completion = ko.observable();

    self.IsVisible = ko.observable();
    self.Status_Id = ko.observable();
    self.data_Type = ko.observable();
    self.tas_index = ko.observable();

    self.tas_mil_name = ko.observable();
    self.tas_status_name = ko.observable();
    self.tas_assignedTo_name = ko.observable();
    self.tas_InspectedBy_name = ko.observable();
    self.tas_Project_Name = ko.observable();
    self.tas_pro_StartDate = ko.observable();
    self.tas_pro_EndDate = ko.observable();
    self.DivisionId = ko.observable();
    self.Division = ko.observable();
    self.ContractBondNo = ko.observable();
    self.tas_FilePath = ko.observable();
}

var ProjectTaskVVM = function () {
    var self = this;
    self.TaskVM = ko.observable(new TaskPrototype());

    self.MilestoneDropDownList = ko.observableArray([]);
    self.TaskApproverDropDownList = ko.observableArray([]);
    self.TaskStatusDropDownList = ko.observableArray([
        { 'Text': 'Work In Progress', 'Id': 1 },
        { 'Text': 'Pending', 'Id': 2 },
        { 'Text': 'Completed', 'Id': 3 }
    ]);

    self.TaskActiveDropDownList = ko.observableArray([
        { 'Text': 'Active', 'Value': 1 },
        { 'Text': 'InActive', 'Value': 2 },
    ]);


    self.ActivePage = ko.observable();
    self.ActionType = ko.observable();
    self.InitializeTaskPage = function (id) {
        self.ActivePage("Task");
        self.BindDivisionDropDownList();
        self.BindContractBondDropDownList();
        self.BindProjectTaskApproverDropDownList();
        self.BindProjectTaskInspectorDropDownList();

        if (id != undefined && id != null && id != '' && id > 0) {
            self.ActionType("EDIT");
            self.GetProjectTaskDetailById(id);
        }
        else {
            self.ActionType("ADD");
        }
    }


    self.BindDivisionDropDownList = function () {
        jQuery("#DivisionId").kendoDropDownList({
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

    self.BindContractBondDropDownList = function () {
        jQuery("#tas_pro_ProjectId").kendoDropDownList({
            "change": self.ContractBondDropDownListChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": '/Authority/Project/GetContractBondDropDownAsDataSource'
                    }
                },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Text", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---",
            "cascadeFrom": "DivisionId",
            "cascadeFromField": "RefId"
        });
    }

    self.ContractBondDropDownListChangeEvent = function (e) {
        var _project_Id = e.sender._old;
        if (self.ActionType() == "ADD") {
            var _proId = parseInt(_project_Id);
            var cbno = e.sender.dataSource.data().find(x => x.Id == _proId);
            if (cbno != undefined && cbno != null) {
                self.TaskVM().tas_Project_Name(cbno.RefName);
                self.TaskVM().tas_pro_StartDate(cbno.StartDate);
                self.TaskVM().tas_pro_EndDate(cbno.EndDate);
                self.BindMilestoneDropDownList(_proId);
            }
            else {
                self.TaskVM().tas_Project_Name('');
                self.TaskVM().tas_ProjectStartDate('');
                self.TaskVM().tas_ProjectEndDate('');
            }
        }
    }

    //self.TaskVM().tas_pro_ProjectId.subscribe(function (id) {
    //    if (id != "" && id != undefined) {
    //        var cbno = jQuery("#ContractBondDropDownList").data("kendoDropDownList").dataSource._data.find(x => x.Id == id);
    //        self.TaskVM().ProjectName(cbno.RefName);
    //        self.BindMilestoneDropDownList(id);
    //    }
    //    else {
    //        self.MilestoneVM().ProjectName('');
    //        self.BindMilestoneDropDownList.removeAll();
    //    }
    //});

    self.BindMilestoneDropDownList = function (_ProjectId) {
        //$("#ParentIDOverview").val(_ProjectId);
        $.ajax({
            type: "GET",
            dataType: "json",
            contentType: 'application/json; charset=UTF-8',
            url: '/Authority/Project/GetProjectMilestoneListAsDataSource?mil_pro_ProjectId=' + _ProjectId,
            success: function (response) {
                if (response != null && response.Data.length > 0) {
                    ko.mapping.fromJS(response.Data, {}, self.MilestoneDropDownList);
                } else {
                    self.TaskDropDownList.removeAll();
                    alertify.error("please add project milestone for this project").dismissOthers();
                }
                $("#loader").hide();
            }
        });
    }

    self.BindProjectTaskApproverDropDownList = function (userid, _appId) {
        $.ajax({
            type: "GET",
            dataType: "Json",
            url: '/Authority/Project/GetApproverListAsDataSource?RefId=107',
            success: function (response) {
                ko.mapping.fromJS(response.Data, {}, self.TaskApproverDropDownList);
            }
        });
    }

    self.BindProjectTaskInspectorDropDownList = function () {
        jQuery("#tas_InspectedBy").kendoDropDownList({
            "change": self.TaskInspectorDropDownListChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Authority/Project/GetApproverListAsDataSource?RefId=107" } },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true,
                "filter": [], "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "RefName",
            "filter": "contains",
            "dataValueField": "Id",
            "optionLabel": "--select--"
        });
    }

    self.TaskInspectorDropDownListChangeEvent = function (e) {
        var _userRefId = e.sender._old;
        if (_userRefId != undefined && _userRefId != '' && _userRefId > 0) {
            var _user = e.sender.dataItem();
            //alert(_user.RefName);
            self.TaskVM().tas_AssignedTo(_user.RefName);
        }
        else {
            self.TaskVM().tas_AssignedTo('');
        }
    }

    self.SaveMilestoneTask = function () {
        var data = self.TaskVM();
        $.ajax({
            dataType: 'json',
            type: 'POST',
            contentType: 'application/json',
            data: ko.toJSON(data),
            url: "/Authority/Project/SaveProjectMilestonesTasks",
            success: function (response) {
                if (response.tas_Id > 0) {
                    alertify.success("Data saved successfully.").dismissOthers();
                    $("#loader").hide();
                }
            },
            error: function (ajaxRequest, strError) {
                var respText = ajaxRequest.responseText;
                $("#loader").hide();
            }
        });
    }

    self.GetProjectTaskDetailById = function (id) {
        if (id != undefined && id != '') {
            $.ajax({
                type: "GET",
                dataType: "Json",
                url: '/Authority/Project/GetProjectTaskDetailById?tas_Id='+id,
                success: function (response) {
                    ko.mapping.fromJS(response, {}, self.TaskVM);
                }
            });
        }
    }
}
