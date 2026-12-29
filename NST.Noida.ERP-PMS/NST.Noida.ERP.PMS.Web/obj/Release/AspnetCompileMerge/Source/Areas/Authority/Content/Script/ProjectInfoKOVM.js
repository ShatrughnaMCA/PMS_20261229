var ProjectInfoPrototype = function () {
    var self = this;
    self.pro_ProjectId = ko.observable();
    self.pro_Name = ko.observable();
    self.pro_Desc = ko.observable();
    self.pro_Job = ko.observable();
    self.pro_Duration = ko.observable();
    self.pro_StartDate = ko.observable();
    self.pro_EndDate = ko.observable();
    self.pro_ApprovalDate = ko.observable();
    self.pro_TenderDate = ko.observable();
    self.pro_EstimatedCost = ko.observable();
    self.pro_ContractorCode = ko.observable();
    self.pro_SytemCreatedDate = ko.observable();
    self.pro_LastModifiedDate = ko.observable();
    self.pro_AddedBy = ko.observable();
    self.pro_UpdatedBy = ko.observable();
    self.pro_IsActive = ko.observable();
    self.pro_Stackholder = ko.observable();
    self.pro_Department = ko.observable();
    self.pro_Remarks = ko.observable();
    self.pro_VariationAmount = ko.observable();
    self.pro_CBAmount = ko.observable();
    self.pro_ClosureDate = ko.observable();
    self.pro_ClosureAmount = ko.observable();
    self.pro_Closure_ApprovedBy = ko.observable();
    self.pro_Closure_ApproveDate = ko.observable();
    self.pro_Closure_ApprovedFlag = ko.observable();
    self.pro_Closure_ApproverRemark = ko.observable();
    self.pro_status = ko.observable();
    self.pro_Type = ko.observable();
    self.pro_Category = ko.observable();
    self.pro_SubCategory = ko.observable();
    self.EngineeringDepartment = ko.observable(26);
    self.pro_VillageName = ko.observable();
    self.pro_FinancialYear = ko.observable();
    self.ProjectEr = ko.observable();
    self.ProjectAsstEr = ko.observable();
    self.ProjectJuniorEr = ko.observable();
    self.ProjectCME = ko.observable();
    self.ProjectDriven = ko.observable();
    self.pro_DetailedProjectReportPath = ko.observable();
    self.Is_Draft = ko.observable();
    self.pro_ParentProjectId = ko.observable();
    self.pro_Village_Sector_Id = ko.observable();
    self.pro_Is_Village = ko.observable("0");
    self.pro_Extended_Date_Completion = ko.observable();
    self.pro_Variation_Approved_By = ko.observable();
    self.pro_Variation_Approval_Date = ko.observable();
    self.pro_Variation_Remark = ko.observable();
    self.pro_Variation_Initiation_Date = ko.observable();
    self.pro_Variation_Approved_Flag = ko.observable();
    self.pro_Nit_Rate = ko.observable();
    self.pro_Sanction_Estimation_Date = ko.observable();
    self.pro_Tender_Below_Nit_Amount = ko.observable();
    self.pro_Tender_Below_Justification_Amount = ko.observable();
    self.pro_Revised_Contractor_Bond_Amount = ko.observable();
    self.pro_Nit_Amount = ko.observable();
    self.pro_Nit_Approval_Date = ko.observable();
    self.pro_Justification_Amount = ko.observable();
    self.pro_Tentative = ko.observable();
    self.pro_SpecialProject = ko.observable();
    self.Is_SubmitCount = ko.observable();
    self.Address = ko.observable();
    self.CircleCodeUID = ko.observable();
    self.ProjectErName = ko.observable();
    self.ProjectAsstErName = ko.observable();
    self.ProjectJuniorErName = ko.observable();
    self.ApprovedBy = ko.observable();
    self.ApproveDate = ko.observable();
    self.ApprovedFlag = ko.observable();
    self.Remark = ko.observable();
    self.BOQAmount = ko.observable();
    self.CessRate = ko.observable();
    self.pro_JustificationRate = ko.observable();
    self.WorkCodeId = ko.observable();
    self.NITApproveCommitteeFirstMember = ko.observable();
    self.NITApproveCommitteeSecondMember = ko.observable();
    self.NITApproveCommitteeThirdMember = ko.observable();
    self.NITApproveCommitteeFourthMember = ko.observable();
    self.NITApproveCommitteeFifthMember = ko.observable();
    self.pro_Closure_ActualCompletionDate = ko.observable();
    self.pro_Closure_PanaltyTimeExtention = ko.observable();
    self.pro_Closure_DefaultMemo = ko.observable();
    self.pro_Closure_AnyOtherRecovery = ko.observable();
    self.pro_Closure_JuniorManager = ko.observable();
    self.pro_Closure_Manager = ko.observable();
    self.pro_Closure_SeniorManager = ko.observable();
    self.pro_Closure_SecurityWithHeldAmount = ko.observable();
    self.pro_VendorName = ko.observable();
    self.pro_EstimatedCostNegotiated = ko.observable();
   
    self.Bond_ClosureDate = ko.observable();
    self.pro_Hurdle_Extension_Date = ko.observable();
    self.pro_Hurdle_Approved_By = ko.observable();
    self.pro_Hurdle_Approval_Date = ko.observable();
    self.Pro_Hurdle_Reason = ko.observable();
    self.pro_Hurdle_Remark = ko.observable();
    self.pro_Hurdle_Initiation_Date = ko.observable();
    self.pro_Hurdle_Approved_Flag = ko.observable();
    self.pro_Hurdle_Extention_Date = ko.observable();
    self.pro_Work_Awarded_Through = ko.observable();

    self.WorkCodeDescription = ko.observable();
}

var NitRate = function () {
    var self = this;

    self.SlNo = ko.observable();
    self.TranNit_Id = ko.observable();
    self.TranNit_pro_ProjectId = ko.observable();
    self.TranNit_ItemCode = ko.observable();
    self.TranNit_Description = ko.observable();
    self.TranNit_Units = ko.observable();
    self.TranNit_Quantity = ko.observable('');
    self.TranNit_Amount = ko.observable('');
    self.Nit_IsDone = ko.observable(true);
    self.Nit_IsVisible = ko.observable(true);
    self.Nit_IsEdited = ko.observable(false);
    self.TranNit_Grandtotal = ko.computed(function () {

        return (parseFloat(self.TranNit_Quantity()) * parseFloat(self.TranNit_Amount()));
    });
}

var ProjectInfoVVM = function () {
    var self = this;
    self.ProjectInfoVM = ko.observable(new ProjectInfoPrototype());

    self.LabelSectorVillage = ko.observable('Sector');

    self.ContractorRateDiff = ko.observable();
    self.ContractorRateText = ko.observable();

    self.WorkAreaDropDownList = ko.observableArray([
        { Text: "Village", Value: 0 },
        { Text: "Sector", Value: 1 }
    ]);

    self.SpecialProjectDropDownList = ko.observableArray([
        { Text: "Yes", Value: "1" },
        { Text: "No", Value: "0" }
    ]);

    self.ProjectStatusOptionDropDownList = ko.observableArray([
        { Text: "APPROVED", Value: 1 },
        { Text: "REJECTED", Value: 2 }
    ]);

    self.FinancialYearDropDownList = ko.observableArray([]);
    self.DepartmentDropDownList = ko.observableArray([]);
    self.DivisionDropDownList = ko.observableArray([]);
    self.WorkCodeDropDownList = ko.observableArray([]);
    self.SectorDropDownList = ko.observableArray([]);
    self.VillageDropDownList = ko.observableArray([]);
    self.ProjectTypeDropDownList = ko.observableArray([]);
    self.AwardTypeDropDownList = ko.observableArray([]);
    //self.EngineeringDepartmentDropDownList = ko.observableArray([]);
    self.ProjectApproverDropDownList = ko.observableArray([]);
    self.VariationApproverDropDownList = ko.observableArray([]);

    self.UserRefId = ko.observable();
    self.AfterSaveFlag = ko.observable(false);
    self.IsEditProjectInfo = ko.observable(false);
    self.ActivePage = ko.observable();

    self.InitializeNewProject = function () {
        self.ActivePage("NewProject");
        self.BindFinancialYearDropDownList();
        self.BindDepartmentDropDownList();
        self.BindDivisionDropDownList();
        self.BindWorkCodeDropDownList();
        self.BindSectorDropDownList();

        //self.BindProjectCategoryDropDownList();
        self.BindProjectTypeDropDownList();
        self.BindAwardTypeDropDownList();
        //self.BindEngineeringDepartmentDropDownList();
        self.BindProjectApproverDropDownList(107);
       
        self.BindVariationApproverDropDownList();

        //self.loadVillSectorDropDownList();

        //self.BindApproverDropDownList(107);
    }

    self.InitializeProjectToEdit = function (_projectId) {
        self.ActivePage("EditProject");
        self.IsEditProjectInfo(true);
        self.GetProjectInfoData(_projectId);

    }

    self.BindFinancialYearDropDownList = function () {
        $.ajax({
            type: "GET",
            dataType: "Json",
            contentType: 'application/json;',
            url: '/Authority/Project/GetFinancialYearAsDataSource',
            success: function (response) {
                ko.mapping.fromJS(response, {}, self.FinancialYearDropDownList);
            }
        });
    }

    self.BindProjectApproverDropDownList = function () {
        var aa = 'Engineer';
        $.ajax({
            type: "GET",
            dataType: "Json",
            contentType: 'application/json;',
            url: '/Authority/Project/GetApproverListAsDataSource?RefId=107',
            success: function (response) {
                ko.mapping.fromJS(response.Data, {}, self.ProjectApproverDropDownList);
            }
        });
    }

    self.BindDepartmentDropDownList = function () {
        $.ajax({
            type: "GET",
            dataType: "Json",
            contentType: 'application/json;',
            url: '/Authority/Project/GetDepartmentListAsDataSource',
            success: function (response) {
                ko.mapping.fromJS(response.Data, {}, self.DepartmentDropDownList);
                // ko.mapping.fromJS(response.Data, {}, selfProjectInfoVM().ProjectCatList);
            }
        });
    }

    self.BindDivisionDropDownList = function () {
        jQuery("#CircleCodeUID").kendoDropDownList({
            "change": self.DivisionDropDownListChangeEvent,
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

    self.DivisionDropDownListChangeEvent = function (e) {
        _divisionId = e.sender._old;
        if (_divisionId != undefined && _divisionId != '') {
            var dvzn = jQuery("#CircleCodeUID").data("kendoDropDownList").dataSource.data().find(f => f.Id == _divisionId);
            self.ProjectInfoVM().pro_SubCategory(_divisionId);
            self.ProjectInfoVM().pro_Category(dvzn.RefId);
            self.ProjectInfoVM().pro_Department(dvzn.RefId);
        }
        else {
            self.ProjectInfoVM().pro_SubCategory('');
            self.ProjectInfoVM().pro_Category('');
            self.ProjectInfoVM().pro_Department('');
        }
    }

    self.BindWorkCodeDropDownList = function () {
        jQuery("#WorkCodeId").kendoDropDownList({
            "change": self.WorkCodeDropDownChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": '/Authority/Project/GetWorkCodeIdAsDataSource'
                    }
                },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Text", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---",
            "cascadeFrom": "CircleCodeUID",
            "cascadeFromField": "RefId",
        });
    }

    self.WorkCodeDropDownChangeEvent = function (e) {
        if (e.sender._old != undefined && e.sender._old != "") {
            var wc = jQuery("#WorkCodeId").data("kendoDropDownList").dataSource.data().find(f => f.Id == e.sender._old);
            self.ProjectInfoVM().WorkCodeDescription(wc.RefName);
        }
        else {
            self.ProjectInfoVM().WorkCodeDescription('');
        }
    }
    
    //self.BindApproverDropDownList = function (_appId) {
    //    $.ajax({
    //        type: "GET",
    //        dataType: "Json",
    //        url: '/Authority/Project/GetApproverListAsDataSource?RefId=' + _appId,
    //        success: function (response) {
    //            ko.mapping.fromJS(response.Data, {}, self.ProjectApproverDropDownList);
    //        }
    //    });
    //}

   
    self.BindSectorDropDownList = function (data) {
        $.ajax({
            type: "GET",
            dataType: "Json",
            url: '/Authority/Project/GetSectorListAsDataSource',
            success: function (response) {
                if (response.Data.length > 0) {
                    ko.mapping.fromJS(response.Data, {}, self.SectorDropDownList);
                }
                else {
                    alertify.error("Sector Not Found.");
                }
            }
        });
    }
    
    self.ButtonCancelAction = function () {
        //history.back(-1);
        window.location.href = "/Authority/Project/ManageProjects";
    }

    self.BindProjectTypeDropDownList = function () {
        $.ajax({
            type: "GET",
            dataType: "Json",
            data: { "FilterType": "ProjectType" },
            url: '/Authority/Project/GetMasterDataConfigValueByTypeAsDataSource',
            success: function (response) {
                if (response.Data.length > 0) {
                    ko.mapping.fromJS(response.Data, {}, _pvvm.ProjectTypeDropDownList);
                }
                else {
                    _pvvm.ProjectTypeDropDownList.removeAll();
                }
            }
        });
    }

    self.BindAwardTypeDropDownList = function () {
        $.ajax({
            type: "GET",
            dataType: "Json",
            //url: APIUrl + 'Project/GetProjectAwardedThroughList',
            data: { "FilterType": "Work_Award_Through" },
            url: '/Authority/Project/GetMasterDataConfigValueByTypeAsDataSource',
            success: function (response) {
                if (response.Data.length > 0) {
                    ko.mapping.fromJS(response.Data, {}, _pvvm.AwardTypeDropDownList);

                }
                else {
                    _pvvm.AwardTypeDropDownList.removeAll();
                }
            }
        });
    }
    
    self.BindVariationApproverDropDownList = function () {
        var aa = 'Variation_Approved_By';
        $.ajax({
            type: "GET",
            dataType: "Json",
            contentType: 'application/json;',
            url: '/Authority/Project/GetMasterDataConfigValueByTypeAsDataSource?Filtertype=' + aa,
            success: function (response) {
                ko.mapping.fromJS(response, {}, self.VariationApproverDropDownList);
            }
        });
    }

    //Work Code DropDown

    //selfProjectInfoVM().pro_Type.subscribe(function (item) { // fill sector or village when project type change

    //    _pvvm.ProjectInfoVM().pro_Type(item);

    //    var ProjectTypeValue = _pvvm.ProjectInfoVM().pro_Type();
    //    if (ProjectTypeValue != undefined && ProjectTypeValue == '2103') { //Tentative Project
    //        $("#lblName").text("Tentative Name of Work");
    //        $("#lblTendNo").text("Tentative Job/Tender Number");
    //        $("#lblAddress").text("Tentative Address");
    //        $("#lblTendDate").text("Tentative Tender Date");
    //        $("#lblStartDate").text("Tentative Date of Start");
    //        $("#lblTendAmount").text("Tentative Tender Amount(Rs.)");
    //        $("#lblNegoTendAmount").text("Tentative Negotiated Tender Amount(Rs.)");
    //        $("#lblSanEstimDate").text("Tentative Date of Sancation Estimation");
    //    }
    //    else {
    //        $("#lblName").text("Name of Work");
    //        $("#lblTendNo").text("Job/Tender Number");
    //        $("#lblAddress").text("Address");
    //        $("#lblTendDate").text("Tender Date");
    //        $("#lblStartDate").text("Date of Start");
    //        $("#lblTendAmount").text("Tender Amount(Rs.)");
    //        $("#lblNegoTendAmount").text("Negotiated Tender Amount(Rs.)");
    //        $("#lblSanEstimDate").text("Date of Sancation Estimation");
    //    }

    //});

    //selfProjectInfoVM().pro_Work_Awarded_Through.subscribe(function (item) { // contractor page label change
    //    var order = item == "2107" ? "Supply Order" : (item == "2108" ? 'Bond' : (item == "2109" ? 'Work Order' : (item == "2110" ? 'Expression of Interest' : item == "2111" ? 'MOU' : "Bond")));
    //    if (order != "") {
    //        $("#lbl_bond_number").text("Contractor " + order + " Number");
    //        $("#lbl_bond_amount").text("Contractor " + order + " Amount");
    //        $("#lbl_bond_document").text("Upload Contractor " + order + " Document");
    //        $("#hd_bond_document").text("Upload Contractor " + order + " Document");
    //    }
    //    else {
    //        $("#lblName").text("Contractor Bond Number");
    //        $("#lblName").text("Contractor Bond Amount");
    //        $("#lblName").text("Upload Contractor Bond Document");
    //        $("#hd_bond_document").text("Upload Contractor Bond Document");
    //    }

    //});

    //selfProjectInfoVM().pro_Category.subscribe(function (item) { // fill projectype on category change

    //    if (item != undefined) {
    //        self.ClearAllDropdownlist('C');
    //        self.CategoryValue(item);
    //        var CategoryValue = self.CategoryValue();
    //        var CategoryValue = _pvvm.ProjectInfoVM().pro_Category();
    //        if (CategoryValue != undefined) {
    //            self.loadVillSectorDropDownList(CategoryValue);
    //            //self.BindWorkCodeDropDownList(CategoryValue);
    //        }
    //    }

    //});


    self.ClearAllDropdownlist = function (Type) {
        // Project Category
        if (Type == 'C') {
            //selfProjectInfoVM().ProjectTypeList('');
            selfProjectInfoVM().pro_Village_Sectors('');
            //projectVM.SectorArray([]);
            //projectVM.VillageArray([]);
            selfProjectInfoVM().WorkCircleDropDownlist([]);
        }

        // Project Type
        if (Type == 'PT') {
            selfProjectInfoVM().pro_Village_Sectors('');
            //projectVM.SectorArray([]);
            //projectVM.VillageArray([]);
            selfProjectInfoVM().WorkCircleDropDownlist([]);
        }

        //Sector or Village
        if (Type == 'SV') {
            selfProjectInfoVM().WorkCircleDropDownlist([]);
        }
    }


    self.ProjectInfoCancelAction = function () {
        history.back(-1);
    }

    self.SaveProjectInfoAsDraft = function () {
        $("#loader").show();
        self.ProjectInfoVM().Is_Draft(true);
        //if (self.ProjectInfoVM().pro_Type() == '2103') {
        //    self.ProjectInfoVM().pro_status(4);
        //}
        //else {
        //    self.ProjectInfoVM().pro_status(projectStatus_Active);
        //}
        self.SaveProjectInfoDetail();
    }

    self.SubmitProjectInfo = function () {
        var _tran_Id = $('#TranPro_Id').val();
        if (_tran_Id == undefined || _tran_Id == '' || _tran_Id == 0) {
            alertify.error("Create project and fill contract bond data to proceed.");
            return false;
        }
        var _inProjectId = $('#NewProjectId').val();
        if (_inProjectId != undefined && _inProjectId != '' && _inProjectId > 0) {

            if (self.UserRefId() != undefined && self.UserRefId() != '') {
                self.ProjectInfoVM().pro_ProjectId();
                self.ProjectInfoVM().ApprovedBy(self.UserRefId());
                $.ajax({
                    url: "/Authority/Project/SubmitProjectInfoDetail",
                    type: "post",
                    data: ko.toJSON(self.ProjectInfoVM),
                    contentType: "application/json",
                    beforeSend: function () {
                        $('#loader').show();
                    },
                    complete: function () {
                        $("#loader").hide();
                    },
                    success: function (response) {
                        if (response.ReturnType == "SUCCESS") {
                            $('#projectinfo-submit-popup-window').modal('hide');
                            //alertify.alert('Project Info', 'Data saved successfully!', function () { window.location.href = "/Authority/Project/Manage"; });
                            alertify.success('Project Info Data saved successfully!');
                        }
                    },
                    error: function (jqXHR, textStatus, errorThrown) {
                        alertify.error("Provider failed to save data, try again later..");
                        $("#loader").hide();
                    }
                });
            }
            else {
                alertify.error("select Approver for submission.");
            }
        }
        else {
            alertify.error("Create Project to proceed.");
        }
    }

    //self.SubmitProjectInfo = function () {
    //    $("#loader").show();
    //    self.ProjectInfoVM().Is_Draft(false);
    //    if ($(".ApproverListApprove").validationEngine("validate", { validateNonVisibleFields: false })) {
    //        SaveData();
    //        $('#SelectProDetailsApproverPopUp').modal('toggle');
    //    }
    //    else {
    //        $(".ApproverListApprove").validationEngine({});
    //        $("#loader").hide();
    //    }
    //    //window.location.href = "/Project/Project/ManageProjects";
    //}

    //self.SubmitProjectInfoByAdmin = function () {
    //    $("#loader").show();
    //    self.ProjectInfoVM().Is_Draft(false);
    //    //_pvvm.ProjectInfoVM().ApprovedBy($("#hdnLoginUserId").val());
    //    //_pvvm.ProjectInfoVM().pro_AddedBy($("#hdnLoginUserId").val());
    //    self.SaveProjectInfoDetail();
    //}


    self.btnApprovedProDetails = function () {
        self.ProjectInfoVM().ApprovedFlag(true);
        self.ProjectInfoVM().Remark('');
    }

    self.btnRejectProDetails = function () {
        self.ProjectInfoVM().ApprovedFlag(false);
        self.ProjectInfoVM().Remark('');
    }

    self.SaveProjectInfoRemark = function () {
        //$("loader").show();
        //SaveProDetailsRemark();
        var approverData = {
            ApprovedBy: self.UserRefId(),
            pro_ProjectId: _pvvm.ProjectInfoVM().pro_ProjectId(),
            //TabMenuId: ProjectDetails,
            Remark: _pvvm.ProjectInfoVM().Remark(),
            ApprovedFlag: _pvvm.ProjectInfoVM().ApprovedFlag()
        };

        $.ajax({
            url: "/Authority/Project/SaveProjectInfoStatusDetail",
            type: "post",
            data: approverData,
            contentType: "application/json",
            beforeSend: function () {
                $('#loader').show();
            },
            complete: function () {
                $("#loader").hide();
                $('#projectinfo-remarks-popup-window').modal('toggle');
            },
            success: function (response) {
                if (response.ReturnType > 0) {
                    alertify.alert('Project Info', 'Data saved successfully!', function () { window.location.href = "/Authority/Project/Manage"; });
                }
            },
            error: function (jqXHR, textStatus, errorThrown) {
                alertify.error("Provider failed to save data, try again later..");
                $("#loader").hide();
                $('#projectinfo-remarks-popup-window').modal('toggle');
            }
        });

        //$('#projectinfo-remarks-popup-window').modal('toggle');
    }

    self.GetProjectInfoData = function (projectId) {
        if (projectId != undefined && projectId > 0) {
            $.ajax({
                type: "GET",
                cache: false,
                dataType: "Json",
                //url: APIUrl + 'project/GetAllProjectDetailsByProjectId?projectId=' + projectId,
                url: "/Authority/Project/GetProjectInfoDetailById?pro_projectId=" + projectId,
                beforeSend: function () {
                    $("#loader").show();
                },
                complete: function () {
                    $("#loader").hide();
                },
                success: function (response) {
                    //ko.mapping.fromJS(response.pro_Tran_NIT, {}, self.proTranOldNit);
                    ko.mapping.fromJS(response, {}, self.ProjectInfoVM);

                    self.BindDivisionDropDownList();
                    self.BindSectorDropDownList();
                    self.BindVillageDropDownList();
                    self.BindProjectTypeDropDownList();
                    self.BindAwardTypeDropDownList();
                    self.BindProjectApproverDropDownList(107);
                    self.BindFinancialYearDropDownList();
                    self.BindVariationApproverDropDownList();

                    //if (_pvvm.ProjectInfoVM().pro_EstimatedCostNegotiated() != null && _pvvm.ProjectInfoVM().pro_EstimatedCostNegotiated() > 0)
                    //    nITRatesKOVM.NITRateData().TenderAmount(parseFloat(_pvvm.ProjectInfoVM().pro_EstimatedCostNegotiated()));
                    //else
                    //    nITRatesKOVM.NITRateData().TenderAmount(parseFloat(_pvvm.ProjectInfoVM().pro_EstimatedCost()));
                    //nITRatesKOVM.NITRateData().BOQAmount(parseFloat(_pvvm.ProjectInfoVM().BOQAmount()));
                    //nITRatesKOVM.NITRateData().CessRate(parseFloat(_pvvm.ProjectInfoVM().CessRate()));
                    //nITRatesKOVM.NITRateData().pro_JustificationRate(parseFloat(_pvvm.ProjectInfoVM().pro_JustificationRate()));
                    //nITRatesKOVM.NITRateData().pro_Justification_Amount(parseFloat(_pvvm.ProjectInfoVM().pro_Justification_Amount()));
                    //nITRatesKOVM.NITRateData().pro_Justification_BelowAbove(parseFloat(_pvvm.ProjectInfoVM().pro_Justification_BelowAbove()));
                    //nITRatesKOVM.NITRateData().pro_VendorName(_pvvm.ProjectInfoVM().pro_VendorName());
                    //nITRatesKOVM.NITRateData().pro_Nit_Rate(_pvvm.ProjectInfoVM().pro_Nit_Rate());

                    //nITRatesKOVM.NITRateData().pro_Nit_Amount(parseFloat(_pvvm.ProjectInfoVM().pro_Nit_Amount()));
                    //nITRatesKOVM.NITRateData().pro_Nit_BelowAbove(parseFloat(_pvvm.ProjectInfoVM().pro_Nit_BelowAbove()));

                    //if (_pvvm.ProjectInfoVM().pro_Is_Village() != null) {
                    //    if (_pvvm.ProjectInfoVM().pro_Is_Village() == true) {
                    //        _pvvm.ProjectInfoVM().pro_Is_VillageValue("1");
                    //    }
                    //    else {
                    //        _pvvm.ProjectInfoVM().pro_Is_VillageValue("0");
                    //    }
                    //}

                    ////$.each(self.ProjectInfoVM()ProjectTypeList(), function (index, val) {
                    ////    if (val.Value() == parseInt(_pvvm.ProjectInfoVM().pro_Type())) {
                    ////        self.ProjectInfoVM()pro_Type(val.Value());
                    ////        return false;
                    ////    }
                    ////})
                    //projectClosureKOVM.ClosureUpdate.pro_Closure_ActualCompletionDate(_pvvm.ProjectInfoVM().pro_Closure_ActualCompletionDate());
                    //projectClosureKOVM.ClosureUpdate.pro_Closure_PanaltyTimeExtention(_pvvm.ProjectInfoVM().pro_Closure_PanaltyTimeExtention());;
                    //projectClosureKOVM.ClosureUpdate.pro_Closure_DefaultMemo(_pvvm.ProjectInfoVM().pro_Closure_DefaultMemo());;
                    //projectClosureKOVM.ClosureUpdate.pro_Closure_AnyOtherRecovery(_pvvm.ProjectInfoVM().pro_Closure_AnyOtherRecovery());;
                    //projectClosureKOVM.ClosureUpdate.pro_Closure_JuniorManager(_pvvm.ProjectInfoVM().pro_Closure_JuniorManager());;
                    //projectClosureKOVM.ClosureUpdate.pro_Closure_Manager(_pvvm.ProjectInfoVM().pro_Closure_Manager());;
                    //projectClosureKOVM.ClosureUpdate.pro_Closure_SeniorManager(_pvvm.ProjectInfoVM().pro_Closure_SeniorManager());;
                    //projectClosureKOVM.ClosureUpdate.pro_Closure_SecurityWithHeldAmount(_pvvm.ProjectInfoVM().pro_Closure_SecurityWithHeldAmount());;



                    //variationKOVM.projectID(_pvvm.ProjectInfoVM().pro_ProjectId());
                    //if (_pvvm.ProjectInfoVM().pro_VariationAmount() != '0')
                    //    variationKOVM.TentativeVariationData().pro_VariationAmount(_pvvm.ProjectInfoVM().pro_VariationAmount());

                    //variationKOVM.TentativeVariationData().pro_Variation_Approved_By(_pvvm.ProjectInfoVM().pro_Variation_Approved_By());
                    //variationKOVM.TentativeVariationData().pro_Variation_Approval_Date(_pvvm.ProjectInfoVM().pro_Variation_Approval_Date());
                    //variationKOVM.TentativeVariationData().pro_Variation_Approved_Flag(_pvvm.ProjectInfoVM().pro_Variation_Approved_Flag());


                    //if (_pvvm.ProjectInfoVM().pro_Extended_Date_Completion() != '1970-01-01T05:30:00' && _pvvm.ProjectInfoVM().pro_Extended_Date_Completion() != '1970-01-01T05:30:00.000Z')
                    //    variationKOVM.TentativeVariationData().pro_Extended_Date_Completion(_pvvm.ProjectInfoVM().pro_Extended_Date_Completion());
                    //if (_pvvm.ProjectInfoVM().pro_Variation_Initiation_Date() != '1970-01-01T05:30:00.000Z' && _pvvm.ProjectInfoVM().pro_Variation_Initiation_Date() != '1970-01-01T05:30:00')
                    //    variationKOVM.TentativeVariationData().pro_Variation_Initiation_Date(_pvvm.ProjectInfoVM().pro_Variation_Initiation_Date());

                    //negotiationRateKOVM.projectID(_pvvm.ProjectInfoVM().pro_ProjectId());

                    //$("#hdnNegotaionApprovedRejectFlag").val(_pvvm.ProjectInfoVM().ApprovedFlagNegotation());
                    //$("#hdnNegotaionApprovedBy").val(_pvvm.ProjectInfoVM().ApprovedByNegotation());

                    //$("#hdnProjectDetailsapprovedby").val(_pvvm.ProjectInfoVM().ApprovedBy());
                    //$("#hdnProjectDetailsApprovedFlag").val(_pvvm.ProjectInfoVM().ApprovedFlag());

                    //globalCreateBy = _pvvm.ProjectInfoVM().pro_AddedBy();
                    //propertyidglobal = $("#hdnProjectDetailsapprovedby").val();
                    //globallApprovedRejectFlag = $("#hdnProjectDetailsApprovedFlag").val();


                    //if (_pvvm.ProjectInfoVM().pro_Village_Sector_Id() != null && _pvvm.ProjectInfoVM().pro_Village_Sector_Id().length > 0) {
                    //    _pvvm.ProjectInfoVM().pro_Village_Sector_Id((_pvvm.ProjectInfoVM().pro_Village_Sector_Id()).split(',').map(Number));
                    //}

                    //// projectClosureKOVM.ClosureUpdate().

                    ////projectTeamKOVM.ProjectTeamData().pro_ProjectId(projectVM.projTeamDetailsVM().pro_ProjectId());
                    //projectTeamKOVM.projectID(_pvvm.ProjectInfoVM().pro_ProjectId());

                    //addImageArray();

                    //milestoneVM.projectId(_pvvm.ProjectInfoVM().pro_ProjectId());

                    //if (_pvvm.ProjectInfoVM().pro_SpecialProject() != null) {
                    //    if (_pvvm.ProjectInfoVM().pro_SpecialProject() == true) {
                    //        //_pvvm.ProjectInfoVM().pro_SpecialProject("1");
                    //        _pvvm.ProjectInfoVM().pro_SpecialProjectValue("1");
                    //    }
                    //    else {
                    //        //_pvvm.ProjectInfoVM().pro_SpecialProject("0");
                    //        _pvvm.ProjectInfoVM().pro_SpecialProjectValue("0");
                    //    }
                    //}//

                    //EnabledControlsProjectCommon();
                },
                error: function (textStatus, errorThrown) {
                    alertify.error("Something went wrong. Please contact ADMIN.").dismissOthers();
                    $("#loader").hide();
                }
            });
        }
        else {

        }
    }

    self.GetProjectUserActionInfo = function (projectId) {
        $.ajax({
            type: "GET",
            cache: false,
            dataType: "Json",
            url: '/Authority/Project/GetUserInfoForProjectAction?pro_ProjectId=' + projectId,
            contentType: "application/json",
            beforeSend: function () {
                $("#loader").show();
            },
            complete: function () {
                $("#loader").hide();
            },
            success: function (response) {
                if (response != null) {
                    //ko.mapping.fromJS(response, {}, _pvvm.ProjectInfoVM());
                    _pvvm.ProjectInfoVM().Is_Draft(response.Is_Draft);
                    _pvvm.ProjectInfoVM().ApprovedFlag(response.ApprovedFlag);
                    _pvvm.ProjectInfoVM().pro_AddedBy(response.pro_AddedBy);
                    _pvvm.ProjectInfoVM().ApprovedBy(response.ApprovedBy);
                }
            },
            error: function (jqXHR, textStatus, errorThrown) {
                alertify.error("Network Error! Try again later...");
                $("#loader").hide();
            }
        });
    }

    // This function calculates Contractor rate Difference.
    self.EvaluateContractorRate = function (ContractRate, EstimatCost) {
        var contractorRate = parseFloat(ContractRate);
        var estimatedCost = parseFloat(EstimatCost);
        var rateDiiference = parseFloat(100 - ((contractorRate / estimatedCost) * 100)).toFixed(2);
        if (rateDiiference < 0) {
            self.ContractorRateDiff(rateDiiference);
            self.ContractorRateText("Contractor Rate Difference Above NIT rate");
        }
        else if (isNaN(rateDiiference)) {
            self.ContractorRateDiff(0);
            self.ContractorRateText("Contractor Rate Difference");
        }
        else {
            self.ContractorRateDiff(rateDiiference);
            self.ContractorRateText("Contractor Rate Difference Below NIT rate");
        }
    }

    self.ProjectInfoVM().pro_Tentative.subscribe(function (data) {
        //if (data == false) {
        //    self.pro_Tran_Project().TranPro_Variance('');
        //    self.ProjectInfoVM().pro_Variation_Approved_By('');
        //    selfProjectInfoVM().pro_Variation_Approval_Date('');
        //    selfProjectInfoVM().pro_Extended_Date_Completion('');
        //}
    });

    //self.ChangeValueOfID = function () {
    //    selfProjectInfoVM().pro_Village_Sector_Id(null);
    //}

    self.SaveProjectInfoDetail = function () {
        var valid = $(".projectFirst").validationEngine("validate", { validateNonVisibleFields: true });

        //_pvvm.ProjectInfoVM().TabMenuId(ProjectDetails);

        //if (_pvvm.ProjectInfoVM().pro_ProjectId() > 0) {
        //    _pvvm.ProjectInfoVM().pro_UpdatedBy($("#hdnLoginUserId").val());
        //}
        //else {
        //    _pvvm.ProjectInfoVM().pro_AddedBy($("#hdnLoginUserId").val());
        //}

        $.ajax({
            url: "/Authority/Project/SaveProjectInfoDetail",
            type: "post",
            data: ko.toJSON(self.ProjectInfoVM),
            contentType: "application/json",
            success: function (response) {
                if (response.pro_ProjectId > 0) {
                    _pvvm.ProjectInfoVM().pro_ProjectId(response.pro_ProjectId);
                    $('#NewProjectId').val(response.pro_ProjectId);
                    $('#pro_ProjectId').val(response.pro_ProjectId);
                    ShowSumbitButton();
                    alertify.success("Project Info saved successfully.");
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
}

var ProjectVVM = function () {
    var self = this;
    self.ProjectInfoVM = ko.observable(new ProjectInfoPrototype());

    self.LabelSectorVillage = ko.observable('Sector');

    self.ContractorRateDiff = ko.observable();
    self.ContractorRateText = ko.observable();
    
    self.WorkAreaDropDownList = ko.observableArray([
        { Text: "Village", Value: 0 },
        { Text: "Sector", Value: 1 }
    ]);

    self.SpecialProjectDropDownList = ko.observableArray([
        { Text: "Yes", Value: "1" },
        { Text: "No", Value: "0" }
    ]);

    self.ProjectStatusOptionDropDownList = ko.observableArray([
        { Text: "APPROVED", Value: 1 },
        { Text: "REJECTED", Value: 2 }
    ]);

    self.FinancialYearDropDownList = ko.observableArray([]);
    self.DepartmentDropDownList = ko.observableArray([]);
    self.DivisionDropDownList = ko.observableArray([]);
    self.WorkCodeDropDownList = ko.observableArray([]);
    self.SectorDropDownList = ko.observableArray([]);
    self.VillageDropDownList = ko.observableArray([]);
    self.ProjectTypeDropDownList = ko.observableArray([]);
    self.AwardTypeDropDownList = ko.observableArray([]);
    //self.EngineeringDepartmentDropDownList = ko.observableArray([]);
    self.ProjectApproverDropDownList = ko.observableArray([]);
    self.VariationApproverDropDownList = ko.observableArray([]);

    self.UserRefId = ko.observable();
    self.AfterSaveFlag = ko.observable(false);
    self.IsEditProjectInfo = ko.observable(false);
    self.ActivePage = ko.observable();

    self.InitializeNewProject = function () {
        self.ActivePage("NewProject");
        self.BindDepartmentDropDownList();
        self.BindDivisionDropDownList();
        self.BindSectorDropDownList();
        self.BindVillageDropDownList();
       
        //self.BindProjectCategoryDropDownList();
        self.BindProjectTypeDropDownList();
        self.BindAwardTypeDropDownList();
        //self.BindEngineeringDepartmentDropDownList();
        self.BindProjectApproverDropDownList(107);
        self.BindFinancialYearDropDownList();
        self.BindVariationApproverDropDownList();
       
        //self.loadVillSectorDropDownList();
      
        //self.BindApproverDropDownList(107);
    }

    self.InitializeProjectToEdit = function (_projectId) {
        self.ActivePage("EditProject");
        self.IsEditProjectInfo(true);
        self.GetProjectInfoData(_projectId);

        //self.BindDivisionDropDownList();
        //self.BindSectorDropDownList();
        //self.BindVillageDropDownList();
        //self.BindProjectTypeDropDownList();
        //self.BindAwardTypeDropDownList();
        //self.BindProjectApproverDropDownList(107);
        //self.BindFinancialYearDropDownList();
        //self.BindVariationApproverDropDownList();
        //self.BindApproverDropDownList(107);
    }

    self.BindDepartmentDropDownList = function () {
        $.ajax({
            type: "GET",
            dataType: "Json",
            contentType: 'application/json;',
            url: '/Authority/Project/GetDepartmentListAsDataSource',
            success: function (response) {
                ko.mapping.fromJS(response.Data, {}, self.DepartmentDropDownList);
                // ko.mapping.fromJS(response.Data, {}, selfProjectInfoVM().ProjectCatList);
            }
        });
    }

    self.BindDivisionDropDownList = function () {
        $.ajax({
            type: "Post",
            dataType: "Json",
            contentType: 'application/json',
            data: self.FilterDivisionById,
            url: '/Authority/Project/GetDivisionListAsDataSource',
            success: function (response) {
                ko.mapping.fromJS(response.Data, {}, self.DivisionDropDownList);
                self.ProjectInfoVM().pro_Category(response.Data[0].RefId);
            }
        });
    }

    self.FilterDivisionById = function () {
        return { Id: self.ProjectInfoVM().CircleCodeUID()};
    }

    self.ProjectInfoVM().CircleCodeUID.subscribe(function (item) {
        var _divisionId = parseInt(item);
        var CategorValue = "";
        if (_divisionId != null && _divisionId != undefined && !isNaN(_divisionId)) {
            self.BindWorkCodeDropDownList(CategorValue, _divisionId)
            if (self.IsEditProjectInfo() == true) {
                self.ProjectInfoVM().CircleCodeUID(_divisionId);
                self.BindDivisionDropDownList();
            }
        }
    });

    self.BindWorkCodeDropDownList = function (CategorValue, WorkCircleId) {
        $.ajax({
            type: "GET",
            dataType: "Json",
            data: self.FilterWorkcodeById,
            //url: '/Authority/Project/GetWorkCodeIdAsDataSource/?RefId=' + _pvvm.ProjectInfoVM().CircleCodeUID(),
            url: '/Authority/Project/GetWorkCodeIdAsDataSource',
            success: function (response) {
                if (response.Data.length > 0) {
                    ko.mapping.fromJS(response.Data, {}, _pvvm.WorkCodeDropDownList);
                }
                else {
                    _pvvm.WorkCodeDropDownList.removeAll();
                    alertify.error("Work Code Not Found.");
                }
            }
        });
    }

    self.FilterWorkcodeById = function () {
        return {
            Id: self.ProjectInfoVM().WorkCodeId(),
            RefId: self.ProjectInfoVM().CircleCodeUID()
        };
    }

    self.ProjectInfoVM().WorkCodeId.subscribe(function (item) {
        if (self.IsEditProjectInfo() == true) {
            self.BindWorkCodeDropDownList('', self.ProjectInfoVM().CircleCodeUID());
        }
    })
    
    //self.BindApproverDropDownList = function (_appId) {
    //    $.ajax({
    //        type: "GET",
    //        dataType: "Json",
    //        url: '/Authority/Project/GetApproverListAsDataSource?RefId=' + _appId,
    //        success: function (response) {
    //            ko.mapping.fromJS(response.Data, {}, self.ProjectApproverDropDownList);
    //        }
    //    });
    //}


    // New Code on 15 Nov 2019
    self.BindSectorDropDownList = function (data) {
        $.ajax({
            type: "GET",
            dataType: "Json",
            url: '/Authority/Project/GetSectorListAsDataSource',
            success: function (response) {
                if (response.Data.length > 0) {
                    ko.mapping.fromJS(response.Data, {}, self.SectorDropDownList);
                }
                else {
                    alertify.error("Sector/Village Not Found.");
                }
            }
        });
    }

    self.BindVillageDropDownList = function (data) {       
        var _URL = '/Authority/Project/GetSectorListAsDataSource';
        if (data == "1") {
            self.LabelSectorVillage("Village");
            _URL = '/Authority/Project/GetVillageListAsDataSource';
        }
        else {
            self.LabelSectorVillage("Sector");
        }
        $.ajax({
            type: "GET",
            dataType: "Json",
            contentType: 'application/json;',
            beforeSend: function () {
                $("#loader").show();
            },
            complete: function () {
                $("#loader").hide();
            },
            url: _URL,
            success: function (response) {
                ko.mapping.fromJS(response.Data, {}, self.VillageDropDownList);
            }
        });
    }

    self.ButtonCancelAction = function () {
        //history.back(-1);
        window.location.href = "/Authority/Project/ManageProjects";
    }
    
    self.BindProjectTypeDropDownList = function () {
        $.ajax({
            type: "GET",
            dataType: "Json",
            //url: APIUrl + 'Project/GetProjectTypeByCategoryId',
            data: { "FilterType": "ProjectType" },
            url: '/Authority/Project/GetMasterDataConfigValueByTypeAsDataSource',
            success: function (response) {
                if (response.Data.length > 0) {
                    ko.mapping.fromJS(response.Data, {}, _pvvm.ProjectTypeDropDownList);
                }
                else {
                    _pvvm.ProjectTypeDropDownList.removeAll();
                }
            }
        });
    }
    
    self.BindAwardTypeDropDownList = function () {
        $.ajax({
            type: "GET",
            dataType: "Json",
            //url: APIUrl + 'Project/GetProjectAwardedThroughList',
            data: { "FilterType": "Work_Award_Through" },
            url: '/Authority/Project/GetMasterDataConfigValueByTypeAsDataSource',
            success: function (response) {
                if (response.Data.length > 0) {
                    ko.mapping.fromJS(response.Data, {}, _pvvm.AwardTypeDropDownList);

                }
                else {
                    _pvvm.AwardTypeDropDownList.removeAll();
                }
            }
        });
    }

    self.ProjectInfoVM().pro_Is_Village.subscribe(function (item) {
        if (item != null && item != undefined) {
            self.BindVillageDropDownList(item);
        }
        else {
            self.BindVillageDropDownList(0);
        }
    });


    self.BindFinancialYearDropDownList = function () {
        $.ajax({
            type: "GET",
            dataType: "Json",
            contentType: 'application/json;',
            url: '/Authority/Project/GetFinancialYearAsDataSource',
            success: function (response) {
                ko.mapping.fromJS(response, {}, self.FinancialYearDropDownList);
            }
        });
    }

    self.BindProjectApproverDropDownList = function () {
        var aa = 'Engineer';
        $.ajax({
            type: "GET",
            dataType: "Json",
            contentType: 'application/json;',
            url: '/Authority/Project/GetApproverListAsDataSource?RefId=107',
            success: function (response) {
                ko.mapping.fromJS(response.Data, {}, self.ProjectApproverDropDownList);
            }
        });
    }

    self.BindVariationApproverDropDownList = function () {
        var aa = 'Variation_Approved_By';
        $.ajax({
            type: "GET",
            dataType: "Json",
            contentType: 'application/json;',
            url: '/Authority/Project/GetMasterDataConfigValueByTypeAsDataSource?Filtertype=' + aa,
            success: function (response) {
                ko.mapping.fromJS(response, {}, self.VariationApproverDropDownList);
            }
        });
    }

    //Work Code DropDown

    //selfProjectInfoVM().pro_Type.subscribe(function (item) { // fill sector or village when project type change

    //    _pvvm.ProjectInfoVM().pro_Type(item);

    //    var ProjectTypeValue = _pvvm.ProjectInfoVM().pro_Type();
    //    if (ProjectTypeValue != undefined && ProjectTypeValue == '2103') { //Tentative Project
    //        $("#lblName").text("Tentative Name of Work");
    //        $("#lblTendNo").text("Tentative Job/Tender Number");
    //        $("#lblAddress").text("Tentative Address");
    //        $("#lblTendDate").text("Tentative Tender Date");
    //        $("#lblStartDate").text("Tentative Date of Start");
    //        $("#lblTendAmount").text("Tentative Tender Amount(Rs.)");
    //        $("#lblNegoTendAmount").text("Tentative Negotiated Tender Amount(Rs.)");
    //        $("#lblSanEstimDate").text("Tentative Date of Sancation Estimation");
    //    }
    //    else {
    //        $("#lblName").text("Name of Work");
    //        $("#lblTendNo").text("Job/Tender Number");
    //        $("#lblAddress").text("Address");
    //        $("#lblTendDate").text("Tender Date");
    //        $("#lblStartDate").text("Date of Start");
    //        $("#lblTendAmount").text("Tender Amount(Rs.)");
    //        $("#lblNegoTendAmount").text("Negotiated Tender Amount(Rs.)");
    //        $("#lblSanEstimDate").text("Date of Sancation Estimation");
    //    }

    //});

    //selfProjectInfoVM().pro_Work_Awarded_Through.subscribe(function (item) { // contractor page label change
    //    var order = item == "2107" ? "Supply Order" : (item == "2108" ? 'Bond' : (item == "2109" ? 'Work Order' : (item == "2110" ? 'Expression of Interest' : item == "2111" ? 'MOU' : "Bond")));
    //    if (order != "") {
    //        $("#lbl_bond_number").text("Contractor " + order + " Number");
    //        $("#lbl_bond_amount").text("Contractor " + order + " Amount");
    //        $("#lbl_bond_document").text("Upload Contractor " + order + " Document");
    //        $("#hd_bond_document").text("Upload Contractor " + order + " Document");
    //    }
    //    else {
    //        $("#lblName").text("Contractor Bond Number");
    //        $("#lblName").text("Contractor Bond Amount");
    //        $("#lblName").text("Upload Contractor Bond Document");
    //        $("#hd_bond_document").text("Upload Contractor Bond Document");
    //    }

    //});

    //selfProjectInfoVM().pro_Category.subscribe(function (item) { // fill projectype on category change

    //    if (item != undefined) {
    //        self.ClearAllDropdownlist('C');
    //        self.CategoryValue(item);
    //        var CategoryValue = self.CategoryValue();
    //        var CategoryValue = _pvvm.ProjectInfoVM().pro_Category();
    //        if (CategoryValue != undefined) {
    //            self.loadVillSectorDropDownList(CategoryValue);
    //            //self.BindWorkCodeDropDownList(CategoryValue);
    //        }
    //    }

    //});


    self.ClearAllDropdownlist = function (Type) {

        // Project Category
        if (Type == 'C') {
            //selfProjectInfoVM().ProjectTypeList('');
            selfProjectInfoVM().pro_Village_Sectors('');
            //projectVM.SectorArray([]);
            //projectVM.VillageArray([]);
            selfProjectInfoVM().WorkCircleDropDownlist([]);
        }

        // Project Type
        if (Type == 'PT') {
            selfProjectInfoVM().pro_Village_Sectors('');
            //projectVM.SectorArray([]);
            //projectVM.VillageArray([]);
            selfProjectInfoVM().WorkCircleDropDownlist([]);
        }

        //Sector or Village
        if (Type == 'SV') {
            selfProjectInfoVM().WorkCircleDropDownlist([]);
        }
    }


    self.ProjectInfoCancelAction = function () {
        history.back(-1);
    }

    self.SaveProjectInfoAsDraft = function () {
        $("#loader").show();
        self.ProjectInfoVM().Is_Draft(true);
        //if (self.ProjectInfoVM().pro_Type() == '2103') {
        //    self.ProjectInfoVM().pro_status(4);
        //}
        //else {
        //    self.ProjectInfoVM().pro_status(projectStatus_Active);
        //}
        self.SaveProjectInfoDetail();
    }

    self.SubmitProjectInfo = function () {
        var _inProjectId = $('#NewProjectId').val();
        if (_inProjectId != undefined && _inProjectId != '' && _inProjectId > 0) {
            if (self.UserRefId() != undefined && self.UserRefId() != '') {
                self.ProjectInfoVM().pro_ProjectId();
                self.ProjectInfoVM().ApprovedBy(self.UserRefId());
                $.ajax({
                    url: "/Authority/Project/SubmitProjectInfoDetail",
                    type: "post",
                    data: ko.toJSON(self.ProjectInfoVM),
                    contentType: "application/json",
                    beforeSend: function () {
                        $('#loader').show();
                    },
                    complete: function () {
                        $("#loader").hide();
                    },
                    success: function (response) {
                        if (response.ReturnType == "SUCCESS") {
                            alertify.alert('Project Info', 'Data saved successfully!', function () { window.location.href = "/Authority/Project/Manage"; });
                        }
                    },
                    error: function (jqXHR, textStatus, errorThrown) {
                        alertify.error("Provider failed to save data, try again later..");
                        $("#loader").hide();
                    }
                });
            }
            else {
                alertify.error("select Approver for submission.");
            }
        }
        else {
            alertify.error("Create Project to proceed.");
        }
        //$("#loader").show();
        //self.ProjectInfoVM().Is_Draft(false);
        //if ($(".ApproverListApprove").validationEngine("validate", { validateNonVisibleFields: false })) {
        //    SaveData();
        //    $('#SelectProDetailsApproverPopUp').modal('toggle');
        //}
        //else {
        //    $(".ApproverListApprove").validationEngine({});
        //    $("#loader").hide();
        //}
        ////window.location.href = "/Project/Project/ManageProjects";
    }

    self.SubmitProjectInfoByAdmin = function () {
        $("#loader").show();
        self.ProjectInfoVM().Is_Draft(false);
        //_pvvm.ProjectInfoVM().ApprovedBy($("#hdnLoginUserId").val());
        //_pvvm.ProjectInfoVM().pro_AddedBy($("#hdnLoginUserId").val());
        self.SaveProjectInfoDetail();
    }


    self.btnApprovedProDetails = function () {
        self.ProjectInfoVM().ApprovedFlag(true);
        self.ProjectInfoVM().Remark('');
    }

    self.btnRejectProDetails = function () {
        self.ProjectInfoVM().ApprovedFlag(false);
        self.ProjectInfoVM().Remark('');
    }

    self.SaveProjectInfoRemark = function () {
        //$("loader").show();
        //SaveProDetailsRemark();
        var approverData = {
            ApprovedBy: self.UserRefId(),
            pro_ProjectId: _pvvm.ProjectInfoVM().pro_ProjectId(),
            //TabMenuId: ProjectDetails,
            Remark: _pvvm.ProjectInfoVM().Remark(),
            ApprovedFlag: _pvvm.ProjectInfoVM().ApprovedFlag()
        };

        $.ajax({
            url: "/Authority/Project/SaveProjectInfoStatusDetail",
            type: "post",
            data: approverData,
            contentType: "application/json",
            beforeSend: function () {
                $('#loader').show();
            },
            complete: function () {
                $("#loader").hide();
                $('#projectinfo-remarks-popup-window').modal('toggle');
            },
            success: function (response) {
                if (response != null) {
                    alertify.alert('Project Info', 'Data saved successfully!', function () { window.location.href = "/Authority/Project/Manage"; });                   
                }
            },
            error: function (jqXHR, textStatus, errorThrown) {
                alertify.error("Provider failed to save data, try again later..");
                $("#loader").hide();
                $('#projectinfo-remarks-popup-window').modal('toggle');
            }
        });

        //$('#projectinfo-remarks-popup-window').modal('toggle');
    }

    self.GetProjectInfoData = function (projectId) {
        if (projectId != undefined && projectId > 0) {
            $.ajax({
                type: "GET",
                cache: false,
                dataType: "Json",
                //url: APIUrl + 'project/GetAllProjectDetailsByProjectId?projectId=' + projectId,
                url: "/Authority/Project/GetProjectInfoDetailById?pro_projectId=" + projectId,
                beforeSend: function () {
                    $("#loader").show();
                },
                complete: function () {
                    $("#loader").hide();
                },
                success: function (response) {
                    //ko.mapping.fromJS(response.pro_Tran_NIT, {}, self.proTranOldNit);
                    ko.mapping.fromJS(response, {}, self.ProjectInfoVM);

                    self.BindDivisionDropDownList();
                    self.BindSectorDropDownList();
                    self.BindVillageDropDownList();
                    self.BindProjectTypeDropDownList();
                    self.BindAwardTypeDropDownList();
                    self.BindProjectApproverDropDownList(107);
                    self.BindFinancialYearDropDownList();
                    self.BindVariationApproverDropDownList();

                    //if (_pvvm.ProjectInfoVM().pro_EstimatedCostNegotiated() != null && _pvvm.ProjectInfoVM().pro_EstimatedCostNegotiated() > 0)
                    //    nITRatesKOVM.NITRateData().TenderAmount(parseFloat(_pvvm.ProjectInfoVM().pro_EstimatedCostNegotiated()));
                    //else
                    //    nITRatesKOVM.NITRateData().TenderAmount(parseFloat(_pvvm.ProjectInfoVM().pro_EstimatedCost()));
                    //nITRatesKOVM.NITRateData().BOQAmount(parseFloat(_pvvm.ProjectInfoVM().BOQAmount()));
                    //nITRatesKOVM.NITRateData().CessRate(parseFloat(_pvvm.ProjectInfoVM().CessRate()));
                    //nITRatesKOVM.NITRateData().pro_JustificationRate(parseFloat(_pvvm.ProjectInfoVM().pro_JustificationRate()));
                    //nITRatesKOVM.NITRateData().pro_Justification_Amount(parseFloat(_pvvm.ProjectInfoVM().pro_Justification_Amount()));
                    //nITRatesKOVM.NITRateData().pro_Justification_BelowAbove(parseFloat(_pvvm.ProjectInfoVM().pro_Justification_BelowAbove()));
                    //nITRatesKOVM.NITRateData().pro_VendorName(_pvvm.ProjectInfoVM().pro_VendorName());
                    //nITRatesKOVM.NITRateData().pro_Nit_Rate(_pvvm.ProjectInfoVM().pro_Nit_Rate());

                    //nITRatesKOVM.NITRateData().pro_Nit_Amount(parseFloat(_pvvm.ProjectInfoVM().pro_Nit_Amount()));
                    //nITRatesKOVM.NITRateData().pro_Nit_BelowAbove(parseFloat(_pvvm.ProjectInfoVM().pro_Nit_BelowAbove()));

                    //if (_pvvm.ProjectInfoVM().pro_Is_Village() != null) {
                    //    if (_pvvm.ProjectInfoVM().pro_Is_Village() == true) {
                    //        _pvvm.ProjectInfoVM().pro_Is_VillageValue("1");
                    //    }
                    //    else {
                    //        _pvvm.ProjectInfoVM().pro_Is_VillageValue("0");
                    //    }
                    //}

                    ////$.each(self.ProjectInfoVM()ProjectTypeList(), function (index, val) {
                    ////    if (val.Value() == parseInt(_pvvm.ProjectInfoVM().pro_Type())) {
                    ////        self.ProjectInfoVM()pro_Type(val.Value());
                    ////        return false;
                    ////    }
                    ////})
                    //projectClosureKOVM.ClosureUpdate.pro_Closure_ActualCompletionDate(_pvvm.ProjectInfoVM().pro_Closure_ActualCompletionDate());
                    //projectClosureKOVM.ClosureUpdate.pro_Closure_PanaltyTimeExtention(_pvvm.ProjectInfoVM().pro_Closure_PanaltyTimeExtention());;
                    //projectClosureKOVM.ClosureUpdate.pro_Closure_DefaultMemo(_pvvm.ProjectInfoVM().pro_Closure_DefaultMemo());;
                    //projectClosureKOVM.ClosureUpdate.pro_Closure_AnyOtherRecovery(_pvvm.ProjectInfoVM().pro_Closure_AnyOtherRecovery());;
                    //projectClosureKOVM.ClosureUpdate.pro_Closure_JuniorManager(_pvvm.ProjectInfoVM().pro_Closure_JuniorManager());;
                    //projectClosureKOVM.ClosureUpdate.pro_Closure_Manager(_pvvm.ProjectInfoVM().pro_Closure_Manager());;
                    //projectClosureKOVM.ClosureUpdate.pro_Closure_SeniorManager(_pvvm.ProjectInfoVM().pro_Closure_SeniorManager());;
                    //projectClosureKOVM.ClosureUpdate.pro_Closure_SecurityWithHeldAmount(_pvvm.ProjectInfoVM().pro_Closure_SecurityWithHeldAmount());;



                    //variationKOVM.projectID(_pvvm.ProjectInfoVM().pro_ProjectId());
                    //if (_pvvm.ProjectInfoVM().pro_VariationAmount() != '0')
                    //    variationKOVM.TentativeVariationData().pro_VariationAmount(_pvvm.ProjectInfoVM().pro_VariationAmount());

                    //variationKOVM.TentativeVariationData().pro_Variation_Approved_By(_pvvm.ProjectInfoVM().pro_Variation_Approved_By());
                    //variationKOVM.TentativeVariationData().pro_Variation_Approval_Date(_pvvm.ProjectInfoVM().pro_Variation_Approval_Date());
                    //variationKOVM.TentativeVariationData().pro_Variation_Approved_Flag(_pvvm.ProjectInfoVM().pro_Variation_Approved_Flag());


                    //if (_pvvm.ProjectInfoVM().pro_Extended_Date_Completion() != '1970-01-01T05:30:00' && _pvvm.ProjectInfoVM().pro_Extended_Date_Completion() != '1970-01-01T05:30:00.000Z')
                    //    variationKOVM.TentativeVariationData().pro_Extended_Date_Completion(_pvvm.ProjectInfoVM().pro_Extended_Date_Completion());
                    //if (_pvvm.ProjectInfoVM().pro_Variation_Initiation_Date() != '1970-01-01T05:30:00.000Z' && _pvvm.ProjectInfoVM().pro_Variation_Initiation_Date() != '1970-01-01T05:30:00')
                    //    variationKOVM.TentativeVariationData().pro_Variation_Initiation_Date(_pvvm.ProjectInfoVM().pro_Variation_Initiation_Date());

                    //negotiationRateKOVM.projectID(_pvvm.ProjectInfoVM().pro_ProjectId());

                    //$("#hdnNegotaionApprovedRejectFlag").val(_pvvm.ProjectInfoVM().ApprovedFlagNegotation());
                    //$("#hdnNegotaionApprovedBy").val(_pvvm.ProjectInfoVM().ApprovedByNegotation());

                    //$("#hdnProjectDetailsapprovedby").val(_pvvm.ProjectInfoVM().ApprovedBy());
                    //$("#hdnProjectDetailsApprovedFlag").val(_pvvm.ProjectInfoVM().ApprovedFlag());

                    //globalCreateBy = _pvvm.ProjectInfoVM().pro_AddedBy();
                    //propertyidglobal = $("#hdnProjectDetailsapprovedby").val();
                    //globallApprovedRejectFlag = $("#hdnProjectDetailsApprovedFlag").val();


                    //if (_pvvm.ProjectInfoVM().pro_Village_Sector_Id() != null && _pvvm.ProjectInfoVM().pro_Village_Sector_Id().length > 0) {
                    //    _pvvm.ProjectInfoVM().pro_Village_Sector_Id((_pvvm.ProjectInfoVM().pro_Village_Sector_Id()).split(',').map(Number));
                    //}

                    //// projectClosureKOVM.ClosureUpdate().

                    ////projectTeamKOVM.ProjectTeamData().pro_ProjectId(projectVM.projTeamDetailsVM().pro_ProjectId());
                    //projectTeamKOVM.projectID(_pvvm.ProjectInfoVM().pro_ProjectId());

                    //addImageArray();

                    //milestoneVM.projectId(_pvvm.ProjectInfoVM().pro_ProjectId());

                    //if (_pvvm.ProjectInfoVM().pro_SpecialProject() != null) {
                    //    if (_pvvm.ProjectInfoVM().pro_SpecialProject() == true) {
                    //        //_pvvm.ProjectInfoVM().pro_SpecialProject("1");
                    //        _pvvm.ProjectInfoVM().pro_SpecialProjectValue("1");
                    //    }
                    //    else {
                    //        //_pvvm.ProjectInfoVM().pro_SpecialProject("0");
                    //        _pvvm.ProjectInfoVM().pro_SpecialProjectValue("0");
                    //    }
                    //}//

                    //EnabledControlsProjectCommon();
                },
                error: function (textStatus, errorThrown) {
                    alertify.error("Something went wrong. Please contact ADMIN.").dismissOthers();
                    $("#loader").hide();
                }
            });
        }
        else {

        }
    }

    self.GetProjectUserActionInfo = function (projectId) {
        $.ajax({
            type: "GET",
            cache: false,
            dataType: "Json",
            url: '/Authority/Project/GetUserInfoForProjectAction?pro_ProjectId=' + projectId,
            contentType: "application/json",
            beforeSend: function () {
                $("#loader").show();
            },
            complete: function () {
                $("#loader").hide();
            },
            success: function (response) {
                if (response != null) {
                    //ko.mapping.fromJS(response, {}, _pvvm.ProjectInfoVM());
                    _pvvm.ProjectInfoVM().Is_Draft(response.Is_Draft);
                    _pvvm.ProjectInfoVM().ApprovedFlag(response.ApprovedFlag);
                    _pvvm.ProjectInfoVM().pro_AddedBy(response.pro_AddedBy);
                    _pvvm.ProjectInfoVM().ApprovedBy(response.ApprovedBy);
                }
            },
            error: function (jqXHR, textStatus, errorThrown) {
                alertify.error("Network Error! Try again later...");
                $("#loader").hide();
            }
        });
    }

    // This function calculates Contractor rate Difference.
    self.EvaluateContractorRate = function (ContractRate, EstimatCost) {
        var contractorRate = parseFloat(ContractRate);
        var estimatedCost = parseFloat(EstimatCost);
        var rateDiiference = parseFloat(100 - ((contractorRate / estimatedCost) * 100)).toFixed(2);
        if (rateDiiference < 0) {
            self.ContractorRateDiff(rateDiiference);
            self.ContractorRateText("Contractor Rate Difference Above NIT rate");
        }
        else if (isNaN(rateDiiference)) {
            self.ContractorRateDiff(0);
            self.ContractorRateText("Contractor Rate Difference");
        }
        else {
            self.ContractorRateDiff(rateDiiference);
            self.ContractorRateText("Contractor Rate Difference Below NIT rate");
        }
    }

    self.ProjectInfoVM().pro_Tentative.subscribe(function (data) {
        //if (data == false) {
        //    self.pro_Tran_Project().TranPro_Variance('');
        //    self.ProjectInfoVM().pro_Variation_Approved_By('');
        //    selfProjectInfoVM().pro_Variation_Approval_Date('');
        //    selfProjectInfoVM().pro_Extended_Date_Completion('');
        //}
    });

    //self.ChangeValueOfID = function () {
    //    selfProjectInfoVM().pro_Village_Sector_Id(null);
    //}

    self.SaveProjectInfoDetail = function () {
        var valid = $(".projectFirst").validationEngine("validate", { validateNonVisibleFields: true });

        //_pvvm.ProjectInfoVM().TabMenuId(ProjectDetails);

        //if (_pvvm.ProjectInfoVM().pro_ProjectId() > 0) {
        //    _pvvm.ProjectInfoVM().pro_UpdatedBy($("#hdnLoginUserId").val());
        //}
        //else {
        //    _pvvm.ProjectInfoVM().pro_AddedBy($("#hdnLoginUserId").val());
        //}

        $.ajax({
            url: "/Authority/Project/SaveProjectInfoDetail",
            type: "post",
            data: ko.toJSON(self.ProjectInfoVM),
            contentType: "application/json",
            success: function (response) {
                if (response.pro_ProjectId > 0) {
                    _pvvm.ProjectInfoVM().pro_ProjectId(response.pro_ProjectId);
                    alertify.success("Project Info saved successfully.");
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
}

//ko.observableArray.fn.pushAll = function (valuesToPush) {
//    var underlyingArray = this();
//    this.valueWillMutate();
//    ko.utils.arrayPushAll(underlyingArray, valuesToPush);
//    this.valueHasMutated();
//    return this;
//};

//function SaveData() {
//    var valid = false;
//    valid = $(".projectFirst").validationEngine("validate", { validateNonVisibleFields: true });

//    //valid = true;
//    //if (valid == true) {

//    //    var str = '';


//    //    //if (_pvvm.ProjectInfoVM().pro_Village_Sector_Id() != null && _pvvm.ProjectInfoVM().pro_Village_Sector_Id().length > 0) {
//    //    //    for (var i = 0; i < _pvvm.ProjectInfoVM().pro_Village_Sector_Id().length; i++) {
//    //    //        if (str == '') {
//    //    //            str = _pvvm.ProjectInfoVM().pro_Village_Sector_Id()[i];
//    //    //        }
//    //    //        else {
//    //    //            str = str + "," + _pvvm.ProjectInfoVM().pro_Village_Sector_Id()[i];
//    //    //        }
//    //    //    }
//    //    //    _pvvm.ProjectInfoVM().pro_Village_Sector_Id(str);
//    //    //}

//    //    var sectorLst = _pvvm.ProjectInfoVM().pro_Village_Sector_Id()
//    //    _pvvm.ProjectInfoVM().proVillageSectorIdLst(sectorLst);

//    //    //var fileProjectReport = $("#UploadFileProject")[0].files;

//    //    //var fileTenderReport = $("#UploadFileTender")[0].files;

//    //    //var fileExtAppDocReport = $("#UploadFileExtAppDoc")[0].files;

//    //    //var fileBOQDocument = $("#UploadFileBOQ")[0].files;

//    //    //projectVM.projectImageVM.removeAll();

//    //    //if (fileProjectReport.length > 0) {

//    //    //    $.each(fileProjectReport, function (index, data) {
//    //    //        projectVM.projectImageVM.push({ 'proImage_Name': data.name, 'proImage_Type': projectImage, 'proImage_ProjectId': 0, 'proImage_IsActive': 0 });
//    //    //    });
//    //    //}

//    //    //if (fileTenderReport.length > 0) {

//    //    //    $.each(fileTenderReport, function (index, data) {
//    //    //        projectVM.projectImageVM.push({ 'proImage_Name': data.name, 'proImage_Type': tenderImage, 'proImage_ProjectId': 0, 'proImage_IsActive': 0 });
//    //    //    });
//    //    //}

//    //    //if (fileExtAppDocReport.length > 0) {

//    //    //    $.each(fileExtAppDocReport, function (index, data) {
//    //    //        projectVM.projectImageVM.push({ 'proImage_Name': data.name, 'proImage_Type': extAppDocImage, 'proImage_ProjectId': 0, 'proImage_IsActive': 0 });
//    //    //    });
//    //    //}

//    //    //if (fileBOQDocument.length > 0) {

//    //    //    $.each(fileBOQDocument, function (index, data) {
//    //    //        projectVM.projectImageVM.push({ 'proImage_Name': data.name, 'proImage_Type': BOQImage, 'proImage_ProjectId': 0, 'proImage_IsActive': 0 });
//    //    //    });
//    //    //}

//    //    if (_pvvm.ProjectInfoVM().pro_StartDate() != null) {
//    //        //_pvvm.ProjectInfoVM().pro_StartDate = new Date(_pvvm.ProjectInfoVM().pro_StartDate()).toISOString();
//    //        _pvvm.ProjectInfoVM().pro_StartDate = ko.observable(moment(_pvvm.ProjectInfoVM().pro_StartDate()).format("MM/DD/YYYY"));
//    //        //_pvvm.ProjectInfoVM().pro_StartDate = ko.observable(CorrectDate(_pvvm.ProjectInfoVM().pro_StartDate()));

//    //    }
//    //    if (_pvvm.ProjectInfoVM().pro_EndDate() != null) {
//    //        //_pvvm.ProjectInfoVM().pro_StartDate = new Date(_pvvm.ProjectInfoVM().pro_StartDate()).toISOString();
//    //        //_pvvm.ProjectInfoVM().pro_EndDate = ko.observable(CorrectDate(_pvvm.ProjectInfoVM().pro_EndDate()));
//    //        _pvvm.ProjectInfoVM().pro_EndDate = ko.observable(moment(_pvvm.ProjectInfoVM().pro_EndDate()).format("MM/DD/YYYY"));
//    //    }
//    //    if (_pvvm.ProjectInfoVM().pro_ApprovalDate() != null) {
//    //        _pvvm.ProjectInfoVM().pro_ApprovalDate = ko.observable(CorrectDate(_pvvm.ProjectInfoVM().pro_ApprovalDate()));
//    //    }
//    //    if (_pvvm.ProjectInfoVM().pro_TenderDate() != null) {
//    //        _pvvm.ProjectInfoVM().pro_TenderDate = ko.observable(moment(_pvvm.ProjectInfoVM().pro_TenderDate()).format("MM/DD/YYYY"));
//    //        //_pvvm.ProjectInfoVM().pro_TenderDate = ko.observable(CorrectDate(_pvvm.ProjectInfoVM().pro_TenderDate()));
//    //    }
//    //    if (_pvvm.ProjectInfoVM().pro_Variation_Approval_Date() != null) { _pvvm.ProjectInfoVM().pro_Variation_Approval_Date = ko.observable(CorrectDate(_pvvm.ProjectInfoVM().pro_Variation_Approval_Date())); }
//    //    if (_pvvm.ProjectInfoVM().pro_Extended_Date_Completion() != null) {
//    //        _pvvm.ProjectInfoVM().pro_Extended_Date_Completion = ko.observable(moment(_pvvm.ProjectInfoVM().pro_Extended_Date_Completion()).format("MM/DD/YYYY"));
//    //        //_pvvm.ProjectInfoVM().pro_Extended_Date_Completion = ko.observable(CorrectDate(_pvvm.ProjectInfoVM().pro_Extended_Date_Completion()));
//    //    }
//    //    if (projectVM.pro_Tran_Project().TranPro_DepositDate() != null) {
//    //        projectVM.pro_Tran_Project().TranPro_DepositDate = ko.observable(CorrectDate(projectVM.pro_Tran_Project().TranPro_DepositDate()));
//    //    }
//    //    if (_pvvm.ProjectInfoVM().pro_Sanction_Estimation_Date() != null) {
//    //        _pvvm.ProjectInfoVM().pro_Sanction_Estimation_Date = ko.observable(moment(_pvvm.ProjectInfoVM().pro_Sanction_Estimation_Date()).format("MM/DD/YYYY"));
//    //        // _pvvm.ProjectInfoVM().pro_Sanction_Estimation_Date = ko.observable(CorrectDate(_pvvm.ProjectInfoVM().pro_Sanction_Estimation_Date()));

//    //    }
//    //    if (_pvvm.ProjectInfoVM().pro_Nit_Approval_Date() != null) {
//    //        _pvvm.ProjectInfoVM().pro_Nit_Approval_Date = ko.observable(CorrectDate(_pvvm.ProjectInfoVM().pro_Nit_Approval_Date()));
//    //    }

//    //    var idToDeleteEA = [];
//    //    var idToDeleteP = [];
//    //    var idToDeleteT = [];
//    //    var idToDeleteB = [];

//    //    $.each(projectVM.ExtendedApprovedImageGet(), function (index, val) {
//    //        if (val.proImage_IsActive() == 1) {
//    //            var value = parseInt(val.proImage_Id());
//    //            idToDeleteEA.push(value);
//    //        }
//    //    });

//    //    $.each(projectVM.BOQImageGet(), function (index, val) {
//    //        if (val.proImage_IsActive() == 1) {
//    //            var value = parseInt(val.proImage_Id());
//    //            idToDeleteB.push(value);
//    //        }
//    //    });

//    //    $.each(projectVM.tenderImageGet(), function (index, val) {
//    //        if (val.proImage_IsActive() == 1) {
//    //            var value = parseInt(val.proImage_Id());
//    //            idToDeleteT.push(value);
//    //        }
//    //    });
//    //    $.each(projectVM.projectImageGet(), function (index, val) {
//    //        if (val.proImage_IsActive() == 1) {
//    //            var value = parseInt(val.proImage_Id());
//    //            idToDeleteP.push(value);
//    //        }
//    //    });

//    //    if (idToDeleteEA != null) {
//    //        $.ajax({
//    //            type: "POST",
//    //            dataType: "Json",
//    //            url: APIUrl + 'Project/DeleteAllImagesById',
//    //            data: JSON.stringify(idToDeleteEA),
//    //            contentType: 'application/json; charset=utf-8',
//    //            success: function (items) {
//    //                DeleteFileFromServer(items);
//    //            },
//    //            error: function (textStatus, errorThrown) {
//    //                alertify.error("Something went wrong. Please contact ADMIN.").dismissOthers();
//    //            }
//    //        });
//    //    }

//    //    if (idToDeleteB != null) {
//    //        $.ajax({
//    //            type: "POST",
//    //            dataType: "Json",
//    //            url: APIUrl + 'Project/DeleteAllImagesById',
//    //            data: JSON.stringify(idToDeleteB),
//    //            contentType: 'application/json; charset=utf-8',
//    //            success: function (items) {
//    //                DeleteFileFromServer(items);
//    //            },
//    //            error: function (textStatus, errorThrown) {
//    //                alertify.error("Something went wrong. Please contact ADMIN.").dismissOthers();
//    //            }
//    //        });
//    //    }

//    //    if (idToDeleteT != null) {
//    //        $.ajax({
//    //            type: "POST",
//    //            dataType: "Json",
//    //            url: APIUrl + 'Project/DeleteAllImagesById',
//    //            data: JSON.stringify(idToDeleteT),
//    //            contentType: 'application/json; charset=utf-8',
//    //            success: function (items) {
//    //                DeleteFileFromServer(items);
//    //            },
//    //            error: function (textStatus, errorThrown) {
//    //                alertify.error("Something went wrong. Please contact ADMIN.").dismissOthers();
//    //            }
//    //        });
//    //    }

//    //    if (idToDeleteP != null) {
//    //        $.ajax({
//    //            type: "POST",
//    //            dataType: "Json",
//    //            url: APIUrl + 'Project/DeleteAllImagesById',
//    //            data: JSON.stringify(idToDeleteP),
//    //            contentType: 'application/json; charset=utf-8',
//    //            success: function (items) {
//    //                DeleteFileFromServer(items);
//    //            },
//    //            error: function (textStatus, errorThrown) {
//    //                alertify.error("Something went wrong. Please contact ADMIN.").dismissOthers();
//    //            }
//    //        });
//    //    }

//    //    // If admin submit request.
//    //    //if (_pvvm.ProjectInfoVM().Is_Draft() == false) {
//    //    //    if (_pvvm.ProjectInfoVM().ApprovedBy() != _pvvm.ProjectInfoVM().pro_AddedBy()) 
//    //    //    {
//    //    //        _pvvm.ProjectInfoVM().ApprovedBy(projectVM.UserRefId());
//    //    //    }
//    //    //}

//    //    if (_pvvm.ProjectInfoVM().Is_Draft() == false) {
//    //        if (_pvvm.ProjectInfoVM().ApprovedBy() != _pvvm.ProjectInfoVM().pro_AddedBy()) {
//    //            _pvvm.ProjectInfoVM().ApprovedBy(projectVM.UserRefId());
//    //            _pvvm.ProjectInfoVM().ApprovedFlag(null);
//    //        }
//    //        else {
//    //            _pvvm.ProjectInfoVM().ApprovedFlag(true);
//    //        }
//    //    }
//    //    else {
//    //        _pvvm.ProjectInfoVM().ApprovedFlag(null);
//    //        _pvvm.ProjectInfoVM().ApprovedBy(null);
//    //    }

//    //    ///// rajat code
//    //    //_pvvm.ProjectInfoVM().ApprovedBy(projectVM.UserRefId());
//    //    ///// rajat code


//    //    /// Value get clear on autosave.. Here assing values for team and nit rates
//    //    _pvvm.ProjectInfoVM().ProjectAsstErName(projectTeamKOVM.ProjectTeamData().ProjectAsstErName());
//    //    _pvvm.ProjectInfoVM().ProjectJuniorErName(projectTeamKOVM.ProjectTeamData().ProjectJuniorErName());
//    //    _pvvm.ProjectInfoVM().ProjectErName(projectTeamKOVM.ProjectTeamData().ProjectErName());


//    //    _pvvm.ProjectInfoVM().NITApproveCommitteeFirstMember(projectTeamKOVM.ProjectTeamData().NITApproveCommitteeFirstMember());
//    //    _pvvm.ProjectInfoVM().NITApproveCommitteeSecondMember(projectTeamKOVM.ProjectTeamData().NITApproveCommitteeSecondMember());
//    //    _pvvm.ProjectInfoVM().NITApproveCommitteeThirdMember(projectTeamKOVM.ProjectTeamData().NITApproveCommitteeThirdMember());
//    //    _pvvm.ProjectInfoVM().NITApproveCommitteeFourthMember(projectTeamKOVM.ProjectTeamData().NITApproveCommitteeFourthMember());
//    //    _pvvm.ProjectInfoVM().NITApproveCommitteeFifthMember(projectTeamKOVM.ProjectTeamData().NITApproveCommitteeFifthMember());


//    //    _pvvm.ProjectInfoVM().pro_Justification_Amount(nITRatesKOVM.NITRateData().pro_Justification_Amount());
//    //    _pvvm.ProjectInfoVM().pro_Nit_Approval_Date(nITRatesKOVM.NITRateData().pro_Nit_Approval_Date());
//    //    _pvvm.ProjectInfoVM().pro_Nit_Amount(nITRatesKOVM.NITRateData().pro_Nit_Amount());

//    //    _pvvm.ProjectInfoVM().pro_Tender_Below_Nit_Amount(nITRatesKOVM.NITRateData().pro_Nit_BelowAbove());
//    //    _pvvm.ProjectInfoVM().pro_Tender_Below_Justification_Amount(nITRatesKOVM.NITRateData().pro_Justification_BelowAbove());
//    //    _pvvm.ProjectInfoVM().BOQAmount(nITRatesKOVM.NITRateData().BOQAmount());
//    //    _pvvm.ProjectInfoVM().CessRate(nITRatesKOVM.NITRateData().CessRate());
//    //    _pvvm.ProjectInfoVM().pro_JustificationRate(nITRatesKOVM.NITRateData().pro_JustificationRate());
//    //    _pvvm.ProjectInfoVM().pro_VendorName(nITRatesKOVM.NITRateData().pro_VendorName());
//    //    _pvvm.ProjectInfoVM().pro_Nit_Rate(nITRatesKOVM.NITRateData().pro_Nit_Rate());

//    //    if (variationKOVM.TentativeVariationData().pro_Extended_Date_Completion() != null)// && variationKOVM.TentativeVariationData().pro_Extended_Date_Completion() != '') {
//    //        _pvvm.ProjectInfoVM().pro_Extended_Date_Completion(variationKOVM.TentativeVariationData().pro_Extended_Date_Completion());

//    //    if (variationKOVM.TentativeVariationData().pro_Variation_Initiation_Date() != null)// && variationKOVM.TentativeVariationData().pro_Variation_Initiation_Date() != "") {
//    //        _pvvm.ProjectInfoVM().pro_Variation_Initiation_Date(variationKOVM.TentativeVariationData().pro_Variation_Initiation_Date());

//    //    if (variationKOVM.TentativeVariationData().pro_VariationAmount() != "" && variationKOVM.TentativeVariationData().pro_VariationAmount()!=0)
//    //    _pvvm.ProjectInfoVM().pro_VariationAmount(variationKOVM.TentativeVariationData().pro_VariationAmount());

//    //    _pvvm.ProjectInfoVM().pro_ContractorCode(contractorDetailsKOVM.pro_Tran_Project().TranPro_con_ContractorId());


//    //    /// Value get clear on autosave.. Here assing values for team and nit rates


//    //    _pvvm.ProjectInfoVM().TabMenuId(ProjectDetails);

//    //    if (_pvvm.ProjectInfoVM().pro_ProjectId() > 0) {
//    //        _pvvm.ProjectInfoVM().pro_UpdatedBy($("#hdnLoginUserId").val());
//    //    }
//    //    else {
//    //        _pvvm.ProjectInfoVM().pro_AddedBy($("#hdnLoginUserId").val());
//    //    }

//    //    $.ajax({
//    //        url: APIUrl + "project/AddNewProject",
//    //        type: "post",
//    //        data: ko.toJSON(projectVM),
//    //        contentType: "application/json",
//    //        success: function (data) {
//    //            if (data != -1 && data != -2) {
//    //                _pvvm.ProjectInfoVM().pro_ProjectId(data);

//    //                //projectVM.GetData(data);
//    //                if (parseFloat($("#txtTenderAmtNegotiated").val()) != null && parseFloat($("#txtTenderAmtNegotiated").val()) > 0) {
//    //                    nITRatesKOVM.NITRateData().TenderAmount($("#txtTenderAmtNegotiated").val());
//    //                    var valuePercent = (((parseFloat($("#txtTenderAmt").val()) - parseFloat($("#txtTenderAmtNegotiated").val())) / parseFloat($("#txtTenderAmt").val())) * 100);
//    //                    negotiationRateKOVM.NegotiationRateModalData().TranPro_NegotiationRate(parseFloat(valuePercent).toFixed(2));
//    //                }
//    //                else {
//    //                    nITRatesKOVM.NITRateData().TenderAmount($("#txtTenderAmt").val());
//    //                }
//    //                $("#ParentIDProject").val(data);
//    //                $("#ParentIDContractor").val(data);
//    //                $("#ParentIDTender").val(data);
//    //                $("#ParentIDExtAppDoc").val(data);
//    //                $("#ParentIDBOQ").val(data);
//    //                projectTeamKOVM.projectID(data);
//    //                nITRatesKOVM.projectID(data);
//    //                //workCodeDetailsKOVM.projectID(data);
//    //                contractorDetailsKOVM.projectID(data);
//    //                milestoneVM.projectId(data);

//    //                milestoneVM.load_ProjectMilestoneData(data);  // new line

//    //                variationKOVM.projectID(data);
//    //                negotiationRateKOVM.projectID(data);
//    //                paymentVM.pro_ProjectId(data);
//    //                $("#hdnProjectId").val(data);
//    //                projectClosureKOVM.pro_ProjectId($("#hdnProjectId").val());
//    //                //projectPMSPartialKOVM.pro_ProjectId(data);
//    //                //projectPMSPartialKOVM.GetPartialHeaderData(data);
//    //                $(".projectFirst").submit();
//    //                $("#uploadDocTender").submit();
//    //                $("#uploadDocExtAppDoc").submit();
//    //                $("#uploadDocBOQ").submit();
//    //                var projectid = $("#hdnProjectId").val();
//    //                if (projectid != undefined && projectid != 0 && projectid != "" && projectid != null) {
//    //                    projectPMSPartialKOVM.GetProjectDetailsByProjectId(projectid); // For Getting Partial view Data
//    //                }
//    //                //if (projectid != undefined && projectid != 0 && projectid != "" && projectid !=null) {
//    //                //    taskPartialViewKOVM.GetProjectDetailsByProjectId(projectid); // For Getting Task Partial view Data
//    //                //}
//    //                if (projectid != undefined && projectid != 0 && projectid != "" && projectid != null) {
//    //                    paymentDetailsPartialViewKOVM.GetProjectDetailsByProjectId(projectid); // For Getting Payment Partial view Data
//    //                }
//    //                if (projectid != undefined && projectid != 0 && projectid != "" && projectid != null) {
//    //                    projectClosurePartialViewKOVM.GetProjectDetailsByProjectId(projectid); // For Getting Closure Partial view Data
//    //                }

//    //                if (projectid != undefined && projectid != 0 && projectid != "" && projectid != null) {
//    //                    projectVM.GetProjectUserActionInfo(data);
//    //                }

//    //                EnabledControlsProjectCommon();
//    //                // Added For Milestone Page
//    //                // Changes Added By Rajat Kumar Sangal as on 07/12/2018
//    //                //if (projectid != undefined && projectid != 0 && projectid != null && projectid != "") {
//    //                //    milestoneVM.load_ProjectMilestoneData(projectid);
//    //                //}
//    //                //else {
//    //                //    milestoneVM.projectMilestones([]);
//    //                //}
//    //                // Changes Ended By Rajat Kumar Sangal as on 07/12/2018
//    //                MoveToFirstPage('grid');
//    //                // Ended For Milestone Page

//    //                // Added For Project Task Page
//    //                //projectTaskKOVM.task_projectId(projectid);
//    //                //projectTaskKOVM.tas_pro_ProjectId_selected(projectid);
//    //                //if (projectTaskKOVM.task_projectId()) {
//    //                //    $("#ParentIDTask").val(projectid);
//    //                //    projectTaskKOVM.load_ProjectTaskData(projectid);
//    //                //    projectTaskKOVM.ProjectTaskList_deleted.removeAll();
//    //                //}
//    //                //else {
//    //                //    projectTaskKOVM.load_ProjectTaskData('');
//    //                //}

//    //                // Ended For Project Task Page

//    //                // Added For Project Payment
//    //                if (projectid != undefined && projectid != 0 && projectid != null && projectid != "") {
//    //                    $("#loader").show();
//    //                    paymentVM.InvoiceDetailsList_deleted([]);
//    //                    paymentVM.InvoiceDetailsList([]);
//    //                    paymentVM.oldInvoiceDetailsList([]);
//    //                    paymentVM.InvoiceDetailsHeaderList([]);
//    //                    $("#ParentIDPayment").val(projectid);// set it for document upload
//    //                    paymentVM.loadProjectPayment(projectid);
//    //                }
//    //                else {
//    //                    paymentVM.InvoiceDetailsList_deleted([]);
//    //                    paymentVM.pro_ProjectId(0);
//    //                    $("#ParentIDPayment").val(0);// set it for document upload
//    //                    paymentVM.InvoiceDetailsList([]);
//    //                    paymentVM.oldInvoiceDetailsList([]);
//    //                    paymentVM.visible(false);
//    //                    projectPaymentHeadKOVM.visible(false);
//    //                    paymentVM.InvoiceDetailsHeaderList([]);
//    //                }
//    //                // Ended For Project Payment

//    //                $("#loader").hide();
//    //                //return false;
//    //                $('.projectFirst').validationEngine('hideAll');
//    //                EnableDisableSumbitButton(data);
//    //                alertify.success("Project details saved successfully."); //Data saved successfully

//    //                //projectVM.AfterSaveFlag(true); // Insert Save return flag for Auto Save Functionality

//    //                if (_pvvm.ProjectInfoVM().Is_Draft() == false) {
//    //                    window.location.href = "/Project/Project/ManageProjects";
//    //                }
//    //            }
//    //            else {
//    //                if (_pvvm.ProjectInfoVM().pro_Village_Sector_Id() != null && _pvvm.ProjectInfoVM().pro_Village_Sector_Id().length > 0) {
//    //                    _pvvm.ProjectInfoVM().pro_Village_Sector_Id((_pvvm.ProjectInfoVM().pro_Village_Sector_Id()).split(',').map(Number));
//    //                }

//    //                if (data == -1) {
//    //                    alertify.error("The Entered Contractor Bond Number already Exist.").dismissOthers();
//    //                    $("#loader").hide();
//    //                } else if (data == -2) {
//    //                    alertify.error("The Entered Job/Tender Number already Exist.").dismissOthers();
//    //                    $("#loader").hide();
//    //                }
//    //            }

//    //        },
//    //        error: function (jqXHR, textStatus, errorThrown) {
//    //            alertify.error("Failure in saving Project");
//    //            $("#loader").hide();
//    //        }
//    //    });
//    //}
//    //else {
//    //    $(".projectFirst").validationEngine();
//    //    $("#loader").hide();

//    //}


//}
