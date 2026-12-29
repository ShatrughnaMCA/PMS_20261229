var MilestonePrototype = function () {
    var self = this;
    self.mil_Id = ko.observable();
    self.mil_Name = ko.observable();
    self.mil_EndDate = ko.observable();
    self.mil_StartDate = ko.observable();
    self.mil_InspectedDate = ko.observable();
    self.mil_InspectedBy = ko.observable();
    self.mil_Remarks = ko.observable();
    self.mil_pro_ProjectId = ko.observable();
    self.mil_SytemCreatedDate = ko.observable();
    self.mil_LastModifiedDate = ko.observable();
    self.mil_AddedBy = ko.observable();
    self.mil_UpdatedBy = ko.observable();
    self.mil_IsActive = ko.observable(1);
    self.mil_InspectedStatus = ko.observable();
    self.mil_TotalWorkPercentage = ko.observable();
    self.mil_CompletionPercentage = ko.observable();
    self.mil_ActualWorkPercentage = ko.observable();
    self.ApprovedBy = ko.observable();
    self.ApproveDate = ko.observable();
    self.ApprovedFlag = ko.observable();
    self.Remark = ko.observable();
    self.TentativeFileName = ko.observable();
    self.NewCB_TenderAmount = ko.observable();
    self.NewCBAmount = ko.observable();
    self.AboveBelowCBAmt = ko.observable();
    self.WorkPercentAfterVariation = ko.observable();
    self.mil_OriginalWorkAmt = ko.observable();

    self.ContractBondNo = ko.observable();
    self.mil_Project_Name = ko.observable();
    self.pro_StartDate = ko.observable();
    self.pro_EndDate = ko.observable();
    self.DivisionId = ko.observable();
    self.Division = ko.observable();

    self.mil_index = ko.observable();
    self.mil_IsDone = ko.observable(true);
    self.mil_IsEdited = ko.observable(true);
    self.IsVisible = ko.observable(false);
    self.ProjectTasks = ko.observableArray([]);
    self.TabMenuId = ko.observable();
    self.Is_Draft = ko.observable(false);
    self.IsTaskCollapsable = ko.observable(false);
    self.ApprovedByMileStone = ko.observable();
    self.ApproveDateMileStone = ko.observable();
    self.ApprovedFlagMileStone = ko.observable();
};

var ProjectsMilestonePrototype = function () {
    var self = this;
    self.Id = ko.observable();
    self.ProjectId = ko.observable();
    self.ContractBondNo = ko.observable();
    self.Milestone = ko.observable();
    self.StartDate = ko.observable();
    self.EndDate = ko.observable();
    self.Description = ko.observable();
    self.WorkPercentage = ko.observable();
    self.CompletedWork = ko.observable();
    self.IsActive = ko.observable();
    self.StatusId = ko.observable();
    self.InspectedDate = ko.observable();
    self.InspectedBy = ko.observable();
    self.ApprovedBy = ko.observable();
    self.ApprovalDate = ko.observable();
    self.IsApproved = ko.observable();
    self.Remarks = ko.observable();
    self.CreatedDate = ko.observable();
    self.CreatedBy = ko.observable();
    self.ModifiedDate = ko.observable();
    self.ModifiedBy = ko.observable();

    self.ProjectName = ko.observable();
    self.DivisionId = ko.observable();
    self.Division = ko.observable();
    self.ApproverName = ko.observable();
    self.UserRefId = ko.observable();

    self.ProjectStartDate = ko.observable();
    self.ProjectEndDate = ko.observable();
};

function ProjectMilestoneVVM() {
    var self = this;
    //self.MilestoneVM = ko.observable(new MilestonePrototype());
    self.MilestoneVM = ko.observable(new ProjectsMilestonePrototype());

    self.MilestoneApproverDropDownList = ko.observableArray([]);
    self.ProjectMilestonesKendoGridData = ko.observableArray([]);

    self.MilestoneDropDownList = ko.observableArray([
        { 'Text': 'Milestone1', 'Value': "Milestone1" },
        { 'Text': 'Milestone2', 'Value': "Milestone2" }
    ]);

    self.MilestoneStatusDropDownList = ko.observableArray([
        { 'Text': 'In Progress', 'Value': 1 },
        { 'Text': 'Monitored', 'Value': 2 },
        { 'Text': 'Closed', 'Value': 3 }
    ]);

    self.MilestoneActiveDropDownList = ko.observableArray([
        { 'Text': 'Active', 'Value': 1 },
        { 'Text': 'InActive', 'Value': 0 },
    ]);

    self.ProjectId = ko.observable();
    self.MilestoneActionType = ko.observable("ADD");
    self.ActivePage = ko.observable();

    self.InitializeMileStone = function () {
        self.ActivePage("Project");
        //2462
        //self.GetProjectMilestoneData(2462);
        self.BindMilestoneApproverDropDownList(1231, 107);
        self.BindMilestoneInspectorDropDownList();
    };

    self.InitializeMilestonePage = function (id) {
        self.ActivePage("Milestone");
        self.BindMilestoneInspectorDropDownList();
        self.BindMilestoneApproverDropDownList();
        self.BindMilestoneApproverDropDownList(1231, 107);

        if (id != undefined && id != '') {
            self.MilestoneActionType("EDIT");
            self.BindProjectMilestoneById(id);
        }
        else {
            self.MilestoneActionType("ADD");
            self.BindDivisionDropDownList();
            self.BindContractBondDropDownList();
        }
    };

    self.BindDivisionDropDownList = function () {
        jQuery("#DivisionDropDownList").kendoDropDownList({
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
    };

    self.BindContractBondDropDownList = function () {
        jQuery("#ContractBondDropDownList").kendoDropDownList({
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
            "cascadeFrom": "DivisionDropDownList",
            "cascadeFromField": "RefId"
        });
    };

    self.ContractBondDropDownListChangeEvent = function (e) {
        if (self.ActivePage() != "Project") {
            var id = e.sender._old;
            if (id != undefined && id != '') {
                var data = e.sender.dataSource.data().find(f => f.Id == id);
                self.MilestoneVM().ProjectName(data.RefName);
                self.MilestoneVM().ProjectStartDate(data.StartDate);
                self.MilestoneVM().ProjectEndDate(data.EndDate);
                self.ProjectId(data.FilterTypeId);
            }
            else {
                self.MilestoneVM().mil_Project_Name('');
            }
        }
    };

    //self.MilestoneVM().mil_pro_ProjectId.subscribe(function (id) {
    //    if (self.ActivePage() != "Project") {
    //        if (id != "" && id != undefined) {
    //            var cbno = jQuery("#ContractBondDropDownList").data("kendoDropDownList").dataSource._data.find(x => x.Id == id);
    //            self.MilestoneVM().ProjectName(cbno.RefName);
    //        }
    //        else {
    //            self.MilestoneVM().ProjectName('');
    //        }
    //    }
    //    else {

    //    }
    //});

    self.BindMilestoneApproverDropDownList = function (userid, _appId) {
        $.ajax({
            type: "GET",
            dataType: "Json",
            url: '/Authority/Project/GetApproverListAsDataSource?RefId=107',
            success: function (response) {
                ko.mapping.fromJS(response.Data, {}, self.MilestoneApproverDropDownList);
            }
        });
    };

    self.BindMilestoneInspectorDropDownList = function () {
        jQuery("#MilestoneInspectorDropDownList").kendoDropDownList({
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
    };
    
    
    self.EditMilestone = function (milestone) {
        var _proMil = new MilestonePrototype();
        ko.mapping.fromJS(milestone, {}, _proMil);
        self.ProjectId(_proMil.mil_pro_ProjectId());
        _proMil.mil_StartDate(new Date(parseInt(_proMil.mil_StartDate().replace('/Date(', ''))));
        _proMil.mil_EndDate(new Date(parseInt(_proMil.mil_EndDate().replace('/Date(', ''))));
        var isInspDateNull = (_proMil.mil_InspectedDate() != "" && _proMil.mil_InspectedDate() != undefined) ? true : false;
        if (isInspDateNull) {
            _proMil.mil_InspectedDate(new Date(parseInt(_proMil.mil_InspectedDate().replace('/Date(', ''))));
        }
        ko.mapping.fromJS(_proMil, {}, _msvvm.MilestoneVM);
        jQuery("#MilestoneInspectorDropDownList").data("kendoDropDownList").dataSource.read();
    };

    self.CancelMilestoneAction = function () {
        //window.location.href = "/";
        window.location.href = "/Authority/Project/ManageProject";
    };
    
    self.DeleteMilestone = function (milestone) {
        alertify.confirm('Information!', 'Are you sure, you want to delete this milestone?', function () {
            self.ProjectMilestonesKendoGridData.remove(milestone);
        }
            , function () {
                // no
            });
    };

    self.BindProjectMilestoneById = function (id) {
        if (id != undefined && id != '') {
            $.ajax({
                type: "GET",
                dataType: "Json",
                //url: '/Authority/Project/GetProjectMilestoneDetailById/?mil_Id=' + id,
                url: '/Authority/Project/GetMilestonesAsDataSource/?mil_Id=' + id,
                beforeSend: function () {
                    $("#loader").show();
                },
                complete: function () {
                    $("#loader").hide();
                },
                success: function (response) {
                    //ko.mapping.fromJS(response.Data[0], {}, self.MilestoneVM);
                    ko.mapping.fromJS(response.Data[0], {}, self.MilestoneVM);
                    self.ProjectId(response.Data[0].mil_pro_ProjectId);
                    $("#loader").hide();
                },
                error: function (textStatus, errorThrown) {
                    alertify.error("Provider failed to get data. try again later..").dismissOthers();
                }
            });
        }
    };

    self.GetProjectMilestoneData = function (projectId) {
        $("#loader").show();
        $.ajax({
            type: "GET",
            dataType: "Json",
            url: '/Authority/Project/GetProjectMilestoneListAsDataSource/?mil_pro_ProjectId=' + projectId,
            beforeSend: function () {
                $("#loader").show();
            },
            complete: function () {
                $("#loader").hide();
            },
            success: function (response) {
                ko.mapping.fromJS(response.Data, {}, self.ProjectMilestonesKendoGridData);
                $("#loader").hide();
            },
            error: function (textStatus, errorThrown) {
                //alertify.error("Something went wrong. Please contact ADMIN.").dismissOthers();
            }
        });
    };

    //function checkValidation() {
    //    for (var i = 0; i < self.ProjectMilestonesKendoGridData().length; i++) {
    //        var milestone = self.ProjectMilestonesKendoGridData()[i];
    //        if (milestone.mil_Name() == undefined || milestone.mil_StartDate() == undefined || milestone.mil_EndDate() == undefined) {
    //            var gridR = $("#grid").data("kendoGrid");
    //            var dataSource = gridR.dataSource;
    //            var items = dataSource.data().length;
    //            var pageSize = dataSource.pageSize();
    //            var pageNum = parseInt((i + 1) / pageSize) + 1;
    //            dataSource.page(pageNum);
    //            return true;
    //        }
    //    }
    //    return false;
    //}

    self.SaveProjectMilestoneI = function () {
        var _milProjectId = $('#NewProjectId').val();
        if (_milProjectId != 0 && _milProjectId != undefined && _milProjectId != '') {
            if ($("#milestone-container").validationEngine("validate", { validateNonVisibleFields: true })) {
                self.MilestoneVM().mil_pro_ProjectId(_milProjectId);
                $.ajax({
                    url: "/Authority/Project/SaveProjectMilteStone",
                    type: "post",
                    data: ko.toJSON(self.MilestoneVM),
                    contentType: "application/json",
                    beforeSend: function () {
                        $('#loader').show();
                    },
                    complete: function () {
                        $("#loader").hide();
                    },
                    success: function (response) {
                        if (response.ReturnType != "" && response.ReturnType != null) {
                            $('#mil_Id').val(response.mil_Id);
                            var msg = "Milestone " + response.ReturnType + " successfull!";
                            ShowSumbitButton();
                            alertify.success(msg);
                            self.GetProjectMilestoneData(self.ProjectId());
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
                $("#milestone-container").validationEngine();
                $("#loader").hide();
            }
        }
        else {
            alertify.error("Problem in Data Loading.");
            $("#loader").hide();
        }
    };

    self.SaveProjectMilestone = function () {
        //if (self.ProjectId() != 0 && self.ProjectId() != undefined && self.ProjectId() != null) {
            if ($("#milestone-container").validationEngine("validate", { validateNonVisibleFields: true })) {
                var _mil_startDate = self.MilestoneVM().StartDate();
                var _mil_endDate = self.MilestoneVM().EndDate();
                var _mil_inspectionDate = self.MilestoneVM().InspectedDate();
                var _mil_approvalDate = self.MilestoneVM().ApprovalDate();
                if (_mil_startDate != undefined && _mil_startDate != '' && _mil_startDate != null && typeof (_mil_startDate) == 'string') {
                    self.MilestoneVM().mil_StartDate(new Date(parseInt(_mil_startDate.replace('/Date(', ''))));
                }
                if (_mil_endDate != undefined && _mil_endDate != '' && _mil_endDate != null && typeof (_mil_endDate) == 'string') {
                    self.MilestoneVM().mil_EndDate(new Date(parseInt(_mil_endDate.replace('/Date(', ''))));
                }
                if (_mil_inspectionDate != undefined && _mil_inspectionDate != '' && _mil_inspectionDate != null && typeof (_mil_inspectionDate) == 'string') {
                    self.MilestoneVM().mil_InspectedDate(new Date(parseInt(_mil_inspectionDate.replace('/Date(', ''))));
                }
                if (_mil_approvalDate != undefined && _mil_approvalDate != '' && _mil_approvalDate != null && typeof (_mil_approvalDate) == 'string') {
                    self.MilestoneVM().ApproveDate(new Date(parseInt(_mil_approvalDate.replace('/Date(', ''))));
                }
                $.ajax({
                    url: "/Authority/Project/SaveProjectMilteStone",
                    type: "post",
                    data: ko.toJSON(self.MilestoneVM),
                    contentType: "application/json",
                    beforeSend: function () {
                        $('#loader').show();
                    },
                    complete: function () {
                        $("#loader").hide();
                    },
                    success: function (response) {
                        if (response.ReturnType != "" && response.ReturnType != null) {
                            var msg = "Milestone " + response.ReturnType + " successfull!";

                            if (self.ActivePage() == "Milestone") {
                                alertify.alert("Milestone Info", msg, function () { window.location.href = '/Authority/Project/ManageMilestone' });
                            }
                            else {
                                alertify.success(msg);
                                self.GetProjectMilestoneData(self.ProjectId());
                            }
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
                $("#milestone-container").validationEngine();
                $("#loader").hide();
            }
        //}
        //else {
        //    alertify.error("Problem in Data Loading.");
        //    $("#loader").hide();
        //}
    };

    self.JsonToJSDate = function (OldDate) {
        // DD- MM --YYYY
        var pattern = new RegExp(/^(0?[1-9]|[12][0-9]|3[01])[\/\-\.](0?[1-9]|1[012])[\/\-\.](\d{4})$/);
        var match = pattern.exec(OldDate);
        if (match == null)
            return false;

        var year = match[3];
        var month = match[2] * 1;
        var day = match[1] * 1;
        var date = new Date(year, month - 1, day); // because months starts from 0.
        return date;
    };
    
}

