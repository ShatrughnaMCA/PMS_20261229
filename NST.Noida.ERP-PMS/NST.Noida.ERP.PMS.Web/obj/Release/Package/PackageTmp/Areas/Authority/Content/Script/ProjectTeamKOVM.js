var ProjectTeamModal = function () {
    var self = this;
    self.pro_ProjectId = ko.observable();
    self.ProjectEr = ko.observable();
    self.ProjectAsstEr = ko.observable();
    self.ProjectJuniorEr = ko.observable();
    self.ProjectErName = ko.observable();
    self.ProjectAsstErName = ko.observable();
    self.ProjectJuniorErName = ko.observable();



    self.NITApproveCommitteeFirstMember = ko.observable();
    self.NITApproveCommitteeSecondMember = ko.observable();
    self.NITApproveCommitteeThirdMember = ko.observable();
    self.NITApproveCommitteeFourthMember = ko.observable();
    self.NITApproveCommitteeFifthMember = ko.observable();
    

    self.ApprovedBy = ko.observable();
    self.ApproveDate = ko.observable();
    self.ApprovedFlag = ko.observable();
    self.Remark = ko.observable();
    self.TabMenuId = ko.observable();
    self.Is_Draft = ko.observable(false);
}

var ProjectTeamKOVM = function () {
    var self = this;
    self.projectID = ko.observable();
    self.ProjectErList = ko.observableArray([]);
    self.ProjectAsstErList = ko.observableArray([]);
    self.ProjectJuniorErList = ko.observableArray([]);
    self.ifValueChanged = ko.observable(false);
    self.ProjectTeamData = ko.observable(new ProjectTeamModal());
    self.pimsUsers = ko.observableArray([]);
    self.pimsUserId = ko.observable();
    self.AfterSaveFlag = ko.observable(false);

    //Bind PIMS Users DropDown
    //self.getPimsUsersData = function () {
    //    //APIURL
    //    // var userName = self.UserName();
    //    $.ajax({
    //        type: "Get",
    //        dataType: "Json",
    //        //url: 'http://localhost:8081/api/ManageApplications/GetAllUser?UserName=' + userName, 
    //        url: APIUrl + 'General/GetPIMSUsers',
    //        //url: PMISAPIurl+'ManageApplications/GetAllUser?UserName=' + userName, 
    //        success: function (response) {
    //            ko.mapping.fromJS(response, {}, projectTeamKOVM.pimsUsers);
    //        }
    //    });
    //}
    //self.getPimsUsersData();
    self.getPimsUsersData = function (userid, _appId) {
        $.ajax({
            type: "GET",
            dataType: "Json",
            url: APIUrl + 'General/GetApproversListByApplicationId?logedInUserId=' + userid + '&applicationId=' + _appId,
            success: function (response) {
                ko.mapping.fromJS(response, {}, self.pimsUsers);
            }
        });
    }
    if (LoggedIn_userId != null && _appid != null) {
        self.getPimsUsersData(LoggedIn_userId, _appid);
    }

    self.loadProjectErList = function () {
        var aa = 'Engineer';
        $.ajax({
            type: "GET",
            dataType: "Json",
            contentType: 'application/json;',
            url: APIUrl + 'General/GetConfigValuesListByTypeName?masterDataType=' + aa,
            success: function (response) {
                ko.mapping.fromJS(response, {}, self.ProjectErList);
            }
        });
    }
    self.loadProjectErList();

    self.loadProjectAsstErList = function () {
        var aa = 'Engineer';
        $.ajax({
            type: "GET",
            dataType: "Json",
            contentType: 'application/json;',
            url: APIUrl + 'General/GetConfigValuesListByTypeName?masterDataType=' + aa,
            success: function (response) {
                ko.mapping.fromJS(response, {}, self.ProjectAsstErList);
            }
        });
    }
    self.loadProjectAsstErList();

    self.loadProjectJuniorErList = function () {
        var aa = 'Engineer';
        $.ajax({
            type: "GET",
            dataType: "Json",
            contentType: 'application/json;',
            url: APIUrl + 'General/GetConfigValuesListByTypeName?masterDataType=' + aa,
            success: function (response) {
                ko.mapping.fromJS(response, {}, self.ProjectJuniorErList);
            }
        });
    }
    self.loadProjectJuniorErList();

    self.SaveAsDraft = function () {
        $("#loader").show();
        self.ProjectTeamData().Is_Draft(true);
        SaveData();
    }

    self.Submit = function () {
        $("#loader").show();
        self.ProjectTeamData().Is_Draft(false);
        if ($(".ApproverListApprove").validationEngine("validate", { validateNonVisibleFields: false })) {
            SaveData();
            $('#SelectProTeamApproverPopUp').modal('hide');
            window.location.href = "/Project/Project/ManageProjects";
        }
        else {
            $(".ApproverListApprove").validationEngine({});
            $("#loader").hide();
        }
     
    }
    self.SubmitByAdmin = function () {
        $("#loader").show();
        self.ProjectTeamData().Is_Draft(false);
       
        SaveData();
        EnabledControlsProjectCommon();
    }
    self.btnCancel = function () {
        //history.back(-1);
        window.location.href = "/Project/Project/ManageProjects";
    }


    function SaveData() {
        if (self.projectID() != 0 && self.projectID() != undefined && self.projectID() != null) {
            if ($("#projectTeamForm").validationEngine("validate", { validateNonVisibleFields: true })) {
                self.ProjectTeamData().pro_ProjectId(self.projectID());

                self.ProjectTeamData().ApprovedBy(self.pimsUserId());
                // If admin submit request.
                if (self.ProjectTeamData().Is_Draft() == false) {
                    if (self.ProjectTeamData().ApprovedBy() != projectVM.projectInfo.pro_AddedBy()) {
                        self.ProjectTeamData().ApprovedBy(self.pimsUserId());
                        self.ProjectTeamData().ApprovedFlag(null);

                    }
                    else {
                        self.ProjectTeamData().ApprovedBy(self.pimsUserId());
                        self.ProjectTeamData().ApprovedFlag(true);
                    }
                }
                else {
                    self.ProjectTeamData().ApprovedFlag(null);
                    self.ProjectTeamData().ApprovedBy(null);
                }

                self.ProjectTeamData().TabMenuId(ProjectTeam);
                var dataVal = self.ProjectTeamData();
                //if (self.ProjectTeamData().ProjectErName() != undefined && self.ProjectTeamData().ProjectAsstErName() != undefined && self.ProjectTeamData().ProjectJuniorErName() != undefined)
                //{
                    $.ajax({
                        url: APIUrl + "project/AddProjectTeam",
                        type: "post",
                        data: ko.toJSON(dataVal),
                        contentType: "application/json",
                        success: function (data) {
                            if (self.projectID() != undefined && self.projectID() != 0 && self.projectID() != "" && self.projectID() != null) {
                                projectVM.GetDataForButton(self.projectID());
                            }
                            alertify.success("Project Team saved successfully"); //Data saved successfully
                            $("#loader").hide();
                            //EnableDisableSumbitButton(self.projectID());
                            //self.AfterSaveFlag(true);
                        },
                        error: function (jqXHR, textStatus, errorThrown) {
                            alertify.error("Failure in saving Project");
                            $("#loader").hide();
                        }
                    });
                //}
                //else {

                //    //alertify.error("The Input fields are blank.");
                //    $("#loader").hide();
                //}
            }
            else {
                $("#projectTeamForm").validationEngine();
                $("#loader").hide();
            }
        }
        else {
            //alertify.error("Create a Project to Proceed");
            $("#loader").hide();
        }
    }

    self.ApprovedTeam = function () {
        projectTeamKOVM.ProjectTeamData().ApprovedFlag(true);
        projectTeamKOVM.ProjectTeamData().Remark('');
    }

    self.RejectedTeam = function () {
        projectTeamKOVM.ProjectTeamData().ApprovedFlag(false);
        projectTeamKOVM.ProjectTeamData().Remark('');
    }

    self.CloseModal = function () {
        $("#SelectProTeamApproverPopUp").toggle();
    }

    self.saveProTeamRemark = function () {
        $("loader").show();
        SaveProTeamRemark();
        //window.location.href = "/Project/Project/ManageProjects";
    }

    function SaveProTeamRemark() {
        if (projectTeamKOVM.ProjectTeamData().pro_ProjectId() != 0 && projectTeamKOVM.ProjectTeamData().pro_ProjectId() != undefined && projectTeamKOVM.ProjectTeamData().pro_ProjectId() != null) {
            if ($("#projectTeamForm").validationEngine("validate", { validateNonVisibleFields: true })) {
                //self.projectInfo().pro_ProjectId(self.projectID());
                projectTeamKOVM.ProjectTeamData().ApprovedBy(self.pimsUserId());

                var ApprovedBy = self.pimsUserId();
                var pro_ProjectId = projectTeamKOVM.ProjectTeamData().pro_ProjectId();
                var TabMenuId = ProjectTeam;
                var Remark = projectTeamKOVM.ProjectTeamData().Remark();
                var ApprovedFlag = projectTeamKOVM.ProjectTeamData().ApprovedFlag();

                var dataVal = projectTeamKOVM.ProjectTeamData;

                $.ajax({
                    url: APIUrl + "Project/AddUpdateProjectRemark",
                    type: "post",
                    //data: ko.toJSON(dataVal),
                    data: "{ ApprovedBy: '" + ApprovedBy + "',pro_ProjectId:'" + pro_ProjectId + "',TabMenuId:'" + TabMenuId + "',Remark:'" + Remark + "',ApprovedFlag:'" + ApprovedFlag + "' }",
                    contentType: "application/json",
                    beforeSend: function () {
                        $('#loader').show();
                    },
                    complete: function () {
                        $("#loader").hide();
                    },
                    success: function (data) {
                        if (data > 0) {
                            alertify.success("Data saved successfully");
                            $("#loader").hide();
                            EnableDisableSumbitButton(data);
                            $('#ApprovedPopUpTeam').modal('toggle');
                            window.location.href = "/Project/Project/ManageProjects";
                        }

                    },
                    error: function (jqXHR, textStatus, errorThrown) {
                        alertify.error("Failure in saving");
                        $("#loader").hide();
                    }
                });
            }
            else {
                $("#projectTeamForm").validationEngine();
                $("#loader").hide();
            }
        }
        else {
            alertify.error("Problem in Data Loading.");
            $("#loader").hide();
        }
    }

    //ko.computed(function () {
    //    return ko.toJSON(self.ProjectTeamData());
    //}).subscribe(function () {
    //    $("#btnTeamSave").removeAttr("disabled");
    //    $("#btnTeamSubmit").attr("disabled", "disabled");
    //});

    //ko.computed(function () {
    //    return ko.toJSON(self.ProjectTeamData());
    //}).subscribe(function () {
    //    self.AfterSaveFlag(false);
    //});
}