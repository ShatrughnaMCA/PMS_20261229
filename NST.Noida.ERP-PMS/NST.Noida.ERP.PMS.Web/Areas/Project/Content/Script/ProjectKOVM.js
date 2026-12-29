var ProjectKOVM = function () {
    var self = this;
    self.WorkCodeId = ko.observable();
    self.pro_ProjectId = ko.observable();
    self.pro_ParentProjectId = ko.observable(0);
    self.pro_Name = ko.observable();
    self.pro_Desc = ko.observable();
    self.pro_Job = ko.observable();
    self.Address = ko.observable();
    self.CircleCodeUID = ko.observable();
    self.pro_StartDate = ko.observable('');
    self.pro_EndDate = ko.observable('');
    self.pro_ApprovalDate = ko.observable();
    self.pro_TenderDate = ko.observable('');
    self.pro_EstimatedCost = ko.observable();
    self.pro_Department = ko.observable();
    self.pro_Duration = ko.observable();
    self.pro_Stackholder = ko.observable();
    self.dep_Name = ko.observable();
    self.ProjectDriven_Name = ko.observable();
    self.FinancialYear_Name = ko.observable();
    self.EngineeringDepartmentName = ko.observable();

    self.pro_Type = ko.observable();
    self.pro_Work_Awarded_Through = ko.observable();
    self.pro_WorkCodeDropdown = ko.observableArray([]);
    self.pro_Category = ko.observable();
    self.pro_SubCategory = ko.observableArray([]);
    self.pro_SubCategoryList = ko.observableArray([]);
    self.EngineeringDepartment = ko.observable();
    self.pro_VillageName = ko.observable();
    self.pro_FinancialYear = ko.observable();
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

    self.ProjectCME = ko.observable();
    self.ProjectDriven = ko.observable();
    self.pro_ContractorCode = ko.observable();
    self.Is_Draft = ko.observable(false);
    self.pro_DetailedProjectReportPath = ko.observable();

    self.pro_Village_Sector_Id = ko.observable();
    self.proVillageSectorIdLst = ko.observableArray([]);
    //self.pro_Is_Village = ko.observable(true);
    self.pro_Is_Village = ko.observable();

    //self.pro_Village_Sectors = ko.observableArray([
    //    { Text: "Sector", Value: "0" },
    //    { Text: "Village", Value: "1" }
    //]);
    self.pro_Village_Sectors = ko.observableArray([]);

    self.pro_Is_VillageValue = ko.observable();

    self.ProjectTypeList = ko.observableArray([]);
    self.ProjectThroughList = ko.observableArray([]);
    self.ProjectCatList = ko.observableArray([]);
    self.ProjectSubCatList = ko.observableArray([]);
    self.DepartmentList = ko.observableArray([]);
    self.DurationList = ko.observableArray([]);
    self.EngineeringDepartmentList = ko.observableArray([]);
    self.WorkCircleDropDownlist = ko.observableArray([]);
    self.ProjectErList = ko.observableArray([]);
    self.ProjectAsstErList = ko.observableArray([]);
    self.ProjectJuniorErList = ko.observableArray([]);
    self.ProjectCMEList = ko.observableArray([]);
    self.ProjectDrivenList = ko.observableArray([]);
    self.ContractorList = ko.observableArray([]);
    self.FinancialYearList = ko.observableArray([]);// Financial Year Dropdown    

    //Added on 5 July 2018
    self.ProjectVariationApprovedByList = ko.observableArray([]);
    self.pro_Extended_Date_Completion = ko.observable('');
    self.pro_Variation_Approved_By = ko.observable();
    self.pro_Variation_Approved_Flag = ko.observable(); // new by kehav
    self.pro_Variation_Approval_Date = ko.observable('');
    self.pro_Variation_Initiation_Date = ko.observable();

    self.pro_status = ko.observable(projectStatus_Active);

    //Added on 27 July 2018
    self.pro_Sanction_Estimation_Date = ko.observable('');
    self.pro_Tender_Below_Justification_Amount = ko.observable();
    self.pro_Revised_Contractor_Bond_Amount = ko.observable();
    self.pro_Nit_Amount = ko.observable();

    self.TenderAmount = ko.observable();
    self.BOQAmount = ko.observable();
    self.CessRate = ko.observable();
    self.pro_Nit_Amount = ko.observable();
    self.pro_Nit_BelowAbove = ko.observable();
    self.pro_Justification_Amount = ko.observable();
    self.pro_Justification_BelowAbove = ko.observable();
    self.pro_VendorName = ko.observable();
    self.pro_JustificationRate = ko.observable();
    self.pro_Nit_Rate = ko.observable();

    self.pro_Nit_Approval_Date = ko.observable('');
    self.pro_Justification_Amount = ko.observable();
    self.pro_Tentative = ko.observable(false);

    //Added on 23 October 2018
    //self.pro_SpecialProject = ko.observable(false);   // comment on 29 Nov 2018

    // New code added on 29 nov 2019 for make dropdownlist for special prokect and save it into db
    self.pro_SpecialProjects = ko.observableArray([
        { Text: "Yes", Value: "1" },
        { Text: "No", Value: "0" }
    ]);
    self.pro_SpecialProject = ko.observable();
    self.pro_SpecialProjectValue = ko.observable();
    // New code added on 29 nov 2019 for make dropdownlist for special prokect and save it into db

    self.pro_Tender_Below_Nit_Amount = ko.observable();

    //added on 16 November 2018
    self.pro_VariationAmount = ko.observable();

    self.ApprovedBy = ko.observable();
    self.ApproveDate = ko.observable();
    self.ApprovedFlag = ko.observable();
    self.Remark = ko.observable();
    self.TabMenuId = ko.observable();

    self.ApprovedByVariation = ko.observable();
    self.ApproveDateVariation = ko.observable();
    self.ApprovedFlagVariation = ko.observable();

    self.ApprovedByClosure = ko.observable();
    self.ApproveDateClosure = ko.observable();
    self.ApprovedFlagClosure = ko.observable();
    self.pro_AddedBy = ko.observable();
    self.pro_UpdatedBy = ko.observable();

    self.pro_EstimatedCostNegotiated = ko.observable();

}

ProjectKOVM.prototype.toJSON = function () {

    var copy = ko.toJS(this); //easy way to get a clean copy   

    //copy.pro_StartDate = CorrectDate(copy.pro_StartDate);
    //copy.pro_EndDate = CorrectDate(copy.pro_EndDate);

    delete copy.ProjectTypeList; //remove an extra property 
    delete copy.ProjectThroughList;
    delete copy.ProjectCatList;
    delete copy.ProjectSubCatList;
    delete copy.DepartmentList;
    delete copy.EngineeringDepartmentList;
    delete copy.ProjectErList;
    delete copy.ProjectAsstErList;
    delete copy.ProjectJuniorErList;
    delete copy.ProjectCMEList;
    delete copy.ProjectDrivenList;
    delete copy.ContractorList;
    delete copy.ProjectVariationApprovedByList;
    delete copy.pro_WorkCodeDropdown;

    return copy; //return the copy to be serialized

};

var workCode = function () {
    this.TranWork_Id = ko.observable();
    this.TranWork_WorkCodeId = ko.observable('');
    this.TranWork_WorkCodeDesc = ko.observable('');
    this.TransWork_AccountCode = ko.observable('');
    this.TranWork_IsDeleted = ko.observable(false);
}

var scopeOfWork = function () {
    this.TranScop_ScopeName = ko.observable('');
    this.TranScop_Id = ko.observable();
    this.TranScop_IsDeleted = ko.observable(false);
}

var uploadFile = function (data) {

    this._proImage_Id = ko.observable(data._proImage_Id);
    this._proImage_ProjectId = ko.observable(data._proImage_ProjectId);
    this._proImage_Name = ko.observable(data._proImage_Name);
    this._proImage_Type = ko.observable(data._proImage_Type);
    this._proImage_IsActive = ko.observable(data._proImage_IsActive);
}

var Contractor = function () {
    this.con_ContractorId = ko.observable();
    this.con_Name = ko.observable();
    this.con_Name_GST = ko.observable();
    this.con_Type = ko.observable();
    this.con_PhNo = ko.observable();
    this.con_Email = ko.observable();
    this.con_Address1 = ko.observable();
    this.con_Address2 = ko.observable();
    this.con_Address3 = ko.observable();
    this.con_City = ko.observable();
    this.StateId = ko.observable();
    this.PinCode = ko.observable();
    this.con_GSTNo = ko.observable();
    this.con_SigningAuthority = ko.observable();
    this.con_BankName = ko.observable();
    this.con_IFSCCode = ko.observable();
    this.con_AccountNo = ko.observable();
    this.con_BranchName = ko.observable();
    this.con_PANno = ko.observable();
    this.con_TANno = ko.observable();
    this.con_ContractorBondDocumentPath = ko.observable();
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

var ContractorTranProject = function () {
    var self = this;
    self.TranPro_con_ContractorId = ko.observable();
    self.TranPro_TANNumber = ko.observable();
    self.TranPro_CBNumber = ko.observable();
    self.TranPro_EMD = ko.observable();
    self.TranPro_TransactionNumber = ko.observable();
    self.TranPro_DepositDate = ko.observable('');
    self.TranPro_AccountsPartyUniqueID = ko.observable();
    self.TranPro_ContractorRate = ko.observable();
    self.TranPro_Variance = ko.observable();
    self.TranPro_Negotiation = ko.observable(false);
    self.TranPro_NegotiationRate = ko.observable();
    self.TranPro_NegotiationInitiatedDate = ko.observable();
    self.TranPro_ContractorBondAmount = ko.observable();
    self.TranPro_DocumentReference = ko.observable();
    self.ApprovedBy = ko.observable();
    self.ApproveDate = ko.observable();
    self.ApprovedFlag = ko.observable();
    self.Remark = ko.observable();
    self.Negotiation_InitiationDate = ko.observable();

}

var ProjectVM = function () {
    var self = this;
    self.IsFinal = ko.observable(false);
    self.IsInEditMode = ko.observable(false);

    self.projectInfo = new ProjectKOVM();

    self.pro_Tran_WorkCode = ko.observableArray([new workCode()]);
    //self.pro_Tran_WorkCode.push(new workCode(90));

    self.projTeamDetailsVM = ko.observableArray([]);

    self.pro_Tran_Project = ko.observable(new ContractorTranProject());
    self.contractorRateDiff = ko.observable();
    self.ContractorRateText = ko.observable();

    self.villageSectorValues = ko.observableArray([]); self.villageSectorValuesTemp = ko.observableArray([]);
    self.textForRadio = ko.observable('Village/Sector');

    self.pro_tran_WorkCode_Deleted = ko.observableArray([]);

    self.projectImageVM = ko.observableArray([]);
    self.projectImageGet = ko.observableArray([]);
    self.tenderImageGet = ko.observableArray([]);
    self.ExtendedApprovedImageGet = ko.observableArray([]);
    self.BOQImageGet = ko.observableArray([]);
    self.pimsUsers = ko.observableArray([]);
    self.pimsUserId = ko.observable();
    self.AfterSaveFlag = ko.observable(false);
    self.projTeamDetailsVM = ko.observableArray([]);
    self.AllProjectRemarks = ko.observableArray([]);
    self.CategoryValue = ko.observable();

    self.SectorArray_temp = ko.observableArray([]);
    self.SectorArray = ko.observableArray([]); self.VillageArray = ko.observableArray([]);

    self.getProjectRemarks = function (projectId) {
        $.ajax({
            type: "GET",
            dataType: "Json",
            url: APIUrl + 'Project/ApproveRejectComments?projectId=' + projectId,
            success: function (response) {
                ko.mapping.fromJS(response, {}, self.AllProjectRemarks);

            }
        });
    }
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
    // self.getPimsUsersData();

    // New Code on 15 Nov 2019
    self.getSectorDropDownData = function (data) {
        $.ajax({
            type: "GET",
            dataType: "Json",
            url: APIUrl + 'General/GetAllSectors',
            success: function (response) {
                ko.mapping.fromJS(response, {}, self.SectorArray);
            }
        });
    }
    self.getSectorDropDownData();

    self.getVillageDropDownData = function (data) {
        var value = 'Project_Village';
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
            url: APIUrl + 'General/GetConfigValuesListByTypeName?masterDataType=' + value,
            success: function (response) {
                ko.mapping.fromJS(response, {}, self.VillageArray);
            }
        });
    }
    self.getVillageDropDownData();
    // New Code on 15 Nov 2019
    self.addWorkCode = function () {
        self.pro_Tran_WorkCode.push(new workCode());
    }

    self.removeWorkCode = function (row) {
        row.TranWork_IsDeleted(true);
        self.pro_Tran_WorkCode.remove(row);
        self.pro_tran_WorkCode_Deleted.push(row);
    }

    // Loading all Dropdowns

    self.btnCancel = function () {
        //history.back(-1);
        window.location.href = "/Project/Project/ManageProjects";
    }



    self.loadDepartments = function () {
        $.ajax({
            type: "GET",
            dataType: "Json",
            url: APIUrl + 'General/GetAllDeparments',
            success: function (response) {
                ko.mapping.fromJS(response, {}, self.projectInfo.DepartmentList);
            }
        });
    }
    self.loadDepartments();

    self.loadProjectCatList = function () {
        //var aa = 'Category';
        $.ajax({
            type: "GET",
            dataType: "Json",
            contentType: 'application/json;',
            //            data: JSON.stringify({ masterDataType: "Category"}),
            url: APIUrl + 'Project/GetPMSCategory',
            success: function (response) {
                ko.mapping.fromJS(response, {}, self.projectInfo.ProjectCatList);
            }
        });
    }
    self.loadProjectCatList();

    //Work Code DropDown
    //self.loadWorkCodeList = function () {
    //    $.ajax({
    //        type: "GET",
    //        dataType: "Json",
    //        url: APIUrl + 'Project/GetWorkCodeCategoryId/?ProjectCategory=' + 0,
    //        success: function (response) {
    //            if (response.length > 0) {
    //                ko.mapping.fromJS(response, {}, projectVM.projectInfo.pro_WorkCodeDropdown);

    //            }
    //            else {

    //                alertify.error("Work Code Not Found.");
    //            }
    //        }
    //    });
    //}
    //self.loadWorkCodeList();

    //self.projectInfo.pro_Category.subscribe(function (item) { // fill projectype on category change

    //    if (item != undefined) {
    //        self.ClearAllDropdownlist('C');
    //        self.loadProjectTypeList(item, 0);
    //        self.CategoryValue(item);
    //        var CategoryValue = self.CategoryValue();
    //    }

    //});

    self.loadProjectTypeList = function () {
        $.ajax({
            type: "GET",
            dataType: "Json",
            url: APIUrl + 'Project/GetProjectTypeByCategoryId',
            success: function (response) {
                if (response.length > 0) {
                    ko.mapping.fromJS(response, {}, projectVM.projectInfo.ProjectTypeList);

                }
                else {
                    projectVM.projectInfo.ProjectTypeList.removeAll();
                }
            }
        });
    }
    self.loadProjectTypeList();

    self.loadProjectThroughList = function () {
        $.ajax({
            type: "GET",
            dataType: "Json",
            url: APIUrl + 'Project/GetProjectAwardedThroughList',
            success: function (response) {
                if (response.length > 0) {
                    ko.mapping.fromJS(response, {}, projectVM.projectInfo.ProjectThroughList);

                }
                else {
                    projectVM.projectInfo.ProjectThroughList.removeAll();
                }
            }
        });
    }
    self.loadProjectThroughList();

    //self.loadProjectTypeList = function (item, CatId) {
    //    if (item != null && item != "" && item != undefined) {
    //        $.ajax({
    //            type: "GET",
    //            dataType: "Json",
    //            url: APIUrl + 'Project/GetProjectTypeByCategoryId/?ProjectCategory=' + item,
    //            success: function (response) {
    //                if (response.length > 0) {
    //                    ko.mapping.fromJS(response, {}, self.projectInfo.ProjectTypeList);
    //                    if (projectVM.projectInfo.pro_Type() != undefined && projectVM.projectInfo.pro_Type() != null) {
    //                        projectVM.projectInfo.pro_Type(projectVM.projectInfo.pro_Type().toString());
    //                    }
    //                }
    //                else {

    //                    alertify.error("Project Type Not Found.");
    //                }
    //            }
    //        });

    //        $.ajax({
    //            type: "GET",
    //            dataType: "Json",
    //            url: APIUrl + 'Project/GetWorkCodeCategoryId/?ProjectCategory=' + item,
    //            success: function (response) {
    //                if (response.length > 0) {
    //                    ko.mapping.fromJS(response, {}, projectVM.projectInfo.pro_WorkCodeDropdown);

    //                }
    //                else {

    //                    alertify.error("Work Code Not Found.");
    //                }
    //            }
    //        });
    //    }
    //}
    //self.loadProjectTypeList();


    //self.projectInfo.pro_Type.subscribe(function (item) { // fill sector or village when project type change
    //    self.ClearAllDropdownlist('PT');
    //    projectVM.projectInfo.pro_Type(item);

    //    var ProjectTypeValue = projectVM.projectInfo.pro_Type();
    //    var CategoryValue = projectVM.projectInfo.pro_Category();
    //    if (ProjectTypeValue != undefined && CategoryValue != undefined) {
    //        self.loadVillSectorDropDownList(item, CategoryValue);
    //    }

    //});

    //Work Code DropDown

    self.projectInfo.pro_Type.subscribe(function (item) { // fill sector or village when project type change
        
        projectVM.projectInfo.pro_Type(item);

        var ProjectTypeValue = projectVM.projectInfo.pro_Type();
        if (ProjectTypeValue != undefined && ProjectTypeValue == '2103') { //Tentative Project
            $("#lblName").text("Tentative Name of Work");
            $("#lblTendNo").text("Tentative Job/Tender Number");
            $("#lblAddress").text("Tentative Address");
            $("#lblTendDate").text("Tentative Tender Date");
            $("#lblStartDate").text("Tentative Date of Start");
            $("#lblTendAmount").text("Tentative Tender Amount(Rs.)");
            $("#lblNegoTendAmount").text("Tentative Negotiated Tender Amount(Rs.)");
            $("#lblSanEstimDate").text("Tentative Date of Sancation Estimation");
        }
        else {
            $("#lblName").text("Name of Work");
            $("#lblTendNo").text("Job/Tender Number");
            $("#lblAddress").text("Address");
            $("#lblTendDate").text("Tender Date");
            $("#lblStartDate").text("Date of Start");
            $("#lblTendAmount").text("Tender Amount(Rs.)");
            $("#lblNegoTendAmount").text("Negotiated Tender Amount(Rs.)");
            $("#lblSanEstimDate").text("Date of Sancation Estimation");
        }

    });

    self.projectInfo.pro_Work_Awarded_Through.subscribe(function (item) { // contractor page label change
        var order = item == "2107" ? "Supply Order" : (item == "2108" ? 'Bond' : (item == "2109" ? 'Work Order' : (item == "2110" ? 'Expression of Interest' : item == "2111" ? 'MOU' : "Bond")));
        if (order != "") {
            $("#lbl_bond_number").text("Contractor " + order + " Number");
            $("#lbl_bond_amount").text("Contractor " + order + " Amount");
            $("#lbl_bond_document").text("Upload Contractor " + order + " Document");
            $("#hd_bond_document").text("Upload Contractor " + order + " Document");
        }
        else {
            $("#lblName").text("Contractor Bond Number");
            $("#lblName").text("Contractor Bond Amount");
            $("#lblName").text("Upload Contractor Bond Document");
            $("#hd_bond_document").text("Upload Contractor Bond Document");
        }

    });

    self.projectInfo.pro_Category.subscribe(function (item) { // fill projectype on category change

        if (item != undefined) {
            self.ClearAllDropdownlist('C');
            self.CategoryValue(item);
            var CategoryValue = self.CategoryValue();
            var CategoryValue = projectVM.projectInfo.pro_Category();
            if (CategoryValue != undefined) {
                self.loadVillSectorDropDownList(CategoryValue);
                //self.LoadWorkCodeList(CategoryValue);
            }
        }

    });


    self.ClearAllDropdownlist = function (Type) {

        // Project Category
        if (Type == 'C') {
            //self.projectInfo.ProjectTypeList('');
            self.projectInfo.pro_Village_Sectors('');
            projectVM.SectorArray([]);
            projectVM.VillageArray([]);
            self.projectInfo.WorkCircleDropDownlist([]);
        }

        // Project Type
        if (Type == 'PT') {
            self.projectInfo.pro_Village_Sectors('');
            projectVM.SectorArray([]);
            projectVM.VillageArray([]);
            self.projectInfo.WorkCircleDropDownlist([]);
        }

        //Sector or Village
        if (Type == 'SV') {
            self.projectInfo.WorkCircleDropDownlist([]);
        }

    }

    self.projectInfo.CircleCodeUID.subscribe(function (item) {
        var WorkCircleId = parseInt(item);
        var CategorValue = projectVM.projectInfo.pro_Category();
        if (WorkCircleId != null && WorkCircleId != undefined && !isNaN(WorkCircleId)) {
            self.LoadWorkCodeList(CategorValue, WorkCircleId)
        }
    });

    self.LoadWorkCodeList = function (CategorValue, WorkCircleId) {
        $.ajax({
            type: "GET",
            dataType: "Json",
            url: APIUrl + 'Project/GetWorkCodeCategoryId/?ProjectCategory=' + CategorValue + '&WorkCircleId=' + projectVM.projectInfo.CircleCodeUID(),
            success: function (response) {
                if (response.length > 0) {
                    ko.mapping.fromJS(response, {}, projectVM.projectInfo.pro_WorkCodeDropdown);
                    if (projectVM.projectInfo.WorkCodeId() != undefined)
                        projectVM.projectInfo.WorkCodeId(projectVM.projectInfo.WorkCodeId().toString());
                }
                else {
                    projectVM.projectInfo.pro_WorkCodeDropdown.removeAll();
                    alertify.error("Work Code Not Found.");
                }
            }
        });
    }

    self.loadVillSectorDropDownList = function (CategoryValue) {
        if (ProjectTypeValue != "") {
            var ProjectTypeValue = 0;
            $.ajax({
                type: "GET",
                dataType: "Json",
                url: APIUrl + 'Project/GetVillSectorFlagForDropDown/?ProjectCategory=' + CategoryValue + '&ProjectType=' + ProjectTypeValue,
                success: function (response) {
                    if (response.length > 0) {
                        ko.mapping.fromJS(response, {}, self.projectInfo.pro_Village_Sectors);
                        if (projectVM.projectInfo.pro_Is_Village() == 'false' || projectVM.projectInfo.pro_Is_Village() == '0') {
                            projectVM.projectInfo.pro_Is_VillageValue(0);
                        }
                        else {
                            projectVM.projectInfo.pro_Is_VillageValue(1);
                        }
                    }
                    else {
                        alertify.error("Sector/Village Not Found.");
                    }
                }
            });
        }
    }

    self.projectInfo.pro_Is_VillageValue.subscribe(function (item) { // fill sector/village when village/sector selection change
        self.ClearAllDropdownlist('SV');
        var CategoryValue = projectVM.projectInfo.pro_Category();
        //var ProjectTypeValue = projectVM.projectInfo.pro_Type();
        var VillSectorValue = projectVM.projectInfo.pro_Is_VillageValue();
        projectVM.projectInfo.pro_Is_VillageValue(item);

        if (VillSectorValue != undefined && CategoryValue != undefined) {
            var ProjectTypeValue = 0;
            self.loadVillages_Sectors(VillSectorValue, CategoryValue, ProjectTypeValue);
        }

    });


    self.loadWorkCircleDropDownlist = function (VillSectorValue, CategoryValue, ProjectTypeValue, item) {

        var _data = {
            VillSectorValue: parseInt(VillSectorValue),
            CategoryValue: parseInt(CategoryValue),
            ProjectTypeValue: parseInt(ProjectTypeValue),
            SectorVillageCode: item,
            LoginId: $("#hdnLoginUserId").val()
        };
        var dataJson = JSON.stringify(_data)
        if (item != null && item != "" && VillSectorValue != undefined && CategoryValue != undefined && ProjectTypeValue != undefined) {
            $.ajax({
                type: "Post",
                dataType: "Json",
                contentType: 'application/json',
                data: dataJson,
                url: APIUrl + 'Project/GetWorkCircleByCategoryId',
                success: function (response) {
                    //self.projectInfo.WorkCircleDropDownlist.removeAll;
                    ko.mapping.fromJS(response, {}, self.projectInfo.WorkCircleDropDownlist);
                    //ko.mapping.fromJS(CatId, {}, self.projectInfo.CircleCodeUID);
                    if (projectVM.projectInfo.CircleCodeUID() != undefined) {
                        // var ProjectworkcircleID = projectVM.projectInfo.CircleCodeUID();//.toString();
                        projectVM.projectInfo.CircleCodeUID(projectVM.projectInfo.CircleCodeUID().toString());
                        //projectVM.projectInfo.CircleCodeUID(parseInt(projectVM.projectInfo.CircleCodeUID()));
                    }

                }
            });
        }
    }

    self.loadProjectCMEList = function () {
        var aa = 'Engineer';
        $.ajax({
            type: "GET",
            dataType: "Json",
            contentType: 'application/json;',
            url: APIUrl + 'General/GetConfigValuesListByTypeName?masterDataType=' + aa,
            success: function (response) {
                ko.mapping.fromJS(response, {}, self.projectInfo.ProjectCMEList);
            }
        });
    }
    self.loadProjectCMEList();

    self.loadProjectErList = function () {
        var aa = 'Engineer';
        $.ajax({
            type: "GET",
            dataType: "Json",
            contentType: 'application/json;',
            url: APIUrl + 'General/GetConfigValuesListByTypeName?masterDataType=' + aa,
            success: function (response) {
                ko.mapping.fromJS(response, {}, self.projectInfo.ProjectErList);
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
                ko.mapping.fromJS(response, {}, self.projectInfo.ProjectAsstErList);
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
                ko.mapping.fromJS(response, {}, self.projectInfo.ProjectJuniorErList);
            }
        });
    }
    self.loadProjectJuniorErList();

    self.loadEngineeringDepartmentList = function () {
        var aa = 'EngineeringDepartment';
        $.ajax({
            type: "GET",
            dataType: "Json",
            contentType: 'application/json;',
            url: APIUrl + 'General/GetConfigValuesListByTypeName?masterDataType=' + aa,
            success: function (response) {
                ko.mapping.fromJS(response, {}, self.projectInfo.EngineeringDepartmentList);
                self.projectInfo.EngineeringDepartment(26);
            }
        });
    }
    self.projectInfo.EngineeringDepartment.subscribe(function (data) {
        $.each(self.projectInfo.EngineeringDepartmentList(), function (index, val) {
            if (val.Value() == parseInt(data)) {
                self.projectInfo.EngineeringDepartmentName(val.Text());
                return false;
            }
        })
    })

    self.loadEngineeringDepartmentList();




    self.loadProjectDrivenList = function () {
        var aa = 'Engineer';
        $.ajax({
            type: "GET",
            dataType: "Json",
            contentType: 'application/json;',
            url: APIUrl + 'General/GetConfigValuesListByTypeName?masterDataType=' + aa,
            success: function (response) {
                ko.mapping.fromJS(response, {}, self.projectInfo.ProjectDrivenList);
            }
        });
    }
    self.loadProjectDrivenList();

    self.loadProjectVariationApprovedByList = function () {
        var aa = 'Variation_Approved_By';
        $.ajax({
            type: "GET",
            dataType: "Json",
            contentType: 'application/json;',
            url: APIUrl + 'General/GetConfigValuesListByTypeName?masterDataType=' + aa,
            success: function (response) {
                ko.mapping.fromJS(response, {}, self.projectInfo.ProjectVariationApprovedByList);
            }
        });
    }
    self.loadProjectVariationApprovedByList();

    self.loadProjectFinancialYear = function () {

        $.ajax({
            type: "GET",
            dataType: "Json",
            contentType: 'application/json;',
            url: APIUrl + 'General/GetConfigValuesListByTypeName?masterDataType=' + 'Project_FinYear',
            success: function (response) {
                ko.mapping.fromJS(response, {}, self.projectInfo.FinancialYearList);
            }
        });
    }
    self.loadProjectFinancialYear();

    self.loadVillages_Sectors = function (VillSectorValue, CategoryValue, ProjectTypeValue) {
        var ProjectID = 0;
        if (projectVM.projectInfo.pro_ProjectId() != undefined || projectVM.projectInfo.pro_ProjectId() != null) { ProjectID = projectVM.projectInfo.pro_ProjectId(); }
        var _data = {
            VillSectorValue: VillSectorValue,
            CategoryValue: CategoryValue,
            ProjectTypeValue: ProjectTypeValue,
            ProjectID: ProjectID
        };
        if (VillSectorValue != undefined && CategoryValue != undefined && ProjectTypeValue != undefined) {
            var radioText;
            var value;
            if (VillSectorValue == "0") {
                //self.SectorArray().removeAll;
                value = 'Project_Sector';
                radioText = 'Sector';
                $.ajax({
                    dataType: "Json",
                    type: "POST",
                    contentType: 'application/json',
                    data: JSON.stringify(_data),
                    url: APIUrl + 'Project/GetAllSectorsFromWorkCircle',
                    success: function (response) {
                        ko.mapping.fromJS(response, {}, self.SectorArray);
                        projectVM.projectInfo.pro_Village_Sector_Id(projectVM.projectInfo.pro_Village_Sector_Id());
                    }
                });
            }
            else {
                value = 'Project_Village';
                radioText = 'Village Name';
                $.ajax({
                    dataType: "Json",
                    type: "POST",
                    contentType: 'application/json',
                    data: JSON.stringify(_data),
                    url: APIUrl + 'Project/GetAllSectorsFromWorkCircle',
                    success: function (response) {
                        ko.mapping.fromJS(response, {}, self.VillageArray);
                        projectVM.projectInfo.pro_Village_Sector_Id(projectVM.projectInfo.pro_Village_Sector_Id());
                    }
                });
            }
            self.textForRadio(radioText);
            // new code
            //self.loadWorkCircleDropDownlist(VillSectorValue, CategoryValue, ProjectTypeValue, self.VillageArray);
        }
    }
    // Rajat code before leaving
    //self.loadVillages_Sectors = function (data) {
    //self.loadVillages_Sectors = function (VillSectorValue, CategoryValue, ProjectTypeValue) {
    //    //var radioText = 'Village Name';
    //    //var value = 'Project_Village';
    //    var radioText;
    //    var value;
    //    if (data != true)
    //    {
    //        value = 'Project_Sector';
    //        radioText = 'Sector';
    //        $.ajax({
    //            type: "GET",
    //            dataType: "Json",
    //            //url: apiUrlLMS + 'General/GetAllSectors',
    //            url: APIUrl + 'Project/GetAllSectorsFromWorkCircle',
    //            success: function (response) {
    //                ko.mapping.fromJS(response, {}, self.villageSectorValues);
    //                projectVM.projectInfo.pro_Village_Sector_Id(projectVM.projectInfo.pro_Village_Sector_Id());
    //            }
    //        });
    //    }
    //    else {
    //        value = 'Project_Village';
    //        radioText = 'Village Name';

    //        $.ajax({
    //            type: "GET",
    //            dataType: "Json",
    //            contentType: 'application/json;',
    //            beforeSend: function () {
    //                $("#loader").show();
    //            },
    //            complete: function () {
    //                $("#loader").hide();
    //            },
    //            url: APIUrl + 'General/GetConfigValuesListByTypeName?masterDataType=' + value,
    //            success: function (response) {
    //                ko.mapping.fromJS(response, {}, self.villageSectorValues);
    //                projectVM.projectInfo.pro_Village_Sector_Id(projectVM.projectInfo.pro_Village_Sector_Id());
    //            }
    //        });
    //    }
    //    self.textForRadio(radioText);



    //    //$.ajax({
    //    //    type: "GET",
    //    //    dataType: "Json",
    //    //    url: apiUrlLMS + 'General/GetAllSectors',
    //    //    success: function (response) {
    //    //        self.getBlockDropDownData(data);
    //    //        ko.mapping.fromJS(response, {}, self.SectorArray);
    //    //    }
    //    //});

    //}
    // Rajat code before leaving
    //self.projectInfo.pro_Is_Village.subscribe(function (newVal) {
    //    self.loadVillages_Sectors(newVal);
    //});

    //VillSectorValue, CategoryValue, ProjectTypeValue

    //self.projectInfo.pro_Is_VillageValue.subscribe(function (newVal) {

    //    self.loadVillages_Sectors(newVal);
    //});

    //self.projectInfo.pro_Is_VillageValue.subscribe(function (VillSectorValue, CategoryValue, ProjectTypeValue) {

    //    self.loadVillages_Sectors(VillSectorValue, CategoryValue, ProjectTypeValue);
    //});

    // New code for fill dropdown list of work circle

    self.projectInfo.pro_Village_Sector_Id.subscribe(function (item) { // get workcircle when chnages sector/villlage
        var CategoryValue = projectVM.projectInfo.pro_Category();
        var ProjectTypeValue = 0;//projectVM.projectInfo.pro_Type();
        var VillSectorValue = projectVM.projectInfo.pro_Is_VillageValue();
        var SectorVillage = item.toString();
        if (VillSectorValue != undefined && CategoryValue != undefined && ProjectTypeValue != undefined) {
            self.loadWorkCircleDropDownlist(VillSectorValue, CategoryValue, ProjectTypeValue, SectorVillage);

        }
    });

    // New code for fill dropdown list of work circle

    //self.loadVillages_Sectors(true);

    self.btnCancel = function () {
        history.back(-1);
    }

    self.SaveAsDraft = function () {
        $("#loader").show();
        self.projectInfo.Is_Draft(true);
        if (self.projectInfo.pro_Type() == '2103') {
            self.projectInfo.pro_status(4);
        }
        else {
            self.projectInfo.pro_status(projectStatus_Active);
        }
        SaveData();
    }

    self.Submit = function () {
        $("#loader").show();
        self.projectInfo.Is_Draft(false);
        if ($(".ApproverListApprove").validationEngine("validate", { validateNonVisibleFields: false })) {
            SaveData();
            $('#SelectProDetailsApproverPopUp').modal('toggle');
        }
        else {
            $(".ApproverListApprove").validationEngine({});
            $("#loader").hide();
        }
        //window.location.href = "/Project/Project/ManageProjects";
    }

    self.SubmitByAdmin = function () {
        $("#loader").show();
        self.projectInfo.Is_Draft(false);
        //projectVM.projectInfo.ApprovedBy($("#hdnLoginUserId").val());
        //projectVM.projectInfo.pro_AddedBy($("#hdnLoginUserId").val());
        SaveData();
    }


    self.btnApprovedProDetails = function () {
        self.projectInfo.ApprovedFlag(true);
        self.projectInfo.Remark('');
    }

    self.btnRejectProDetails = function () {
        self.projectInfo.ApprovedFlag(false);
        self.projectInfo.Remark('');
    }

    self.saveProDetailsRemark = function () {
        $("loader").show();
        SaveProDetailsRemark();
        $('#ApprovedPopUpProDetails').modal('toggle');
        //window.location.href = "/Project/Project/ManageProjects";
    }

    function SaveProDetailsRemark() {
        if (projectVM.projectInfo.pro_ProjectId() != 0 && projectVM.projectInfo.pro_ProjectId() != undefined && projectVM.projectInfo.pro_ProjectId() != null) {
            if ($("#projectFirst").validationEngine("validate", { validateNonVisibleFields: true })) {
                //self.projectInfo().pro_ProjectId(self.projectID());
                self.projectInfo.ApprovedBy(self.pimsUserId());

                var ApprovedBy = self.pimsUserId();
                var pro_ProjectId = projectVM.projectInfo.pro_ProjectId();
                var TabMenuId = ProjectDetails;
                var Remark = projectVM.projectInfo.Remark();
                var ApprovedFlag = projectVM.projectInfo.ApprovedFlag();

                var dataVal = projectVM.projectInfo;
                $.ajax({
                    url: APIUrl + "Project/AddUpdateProjectRemark",
                    type: "post",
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
                            window.location.href = "/Project/Project/ManageProjects";
                        }
                    },
                    error: function (jqXHR, textStatus, errorThrown) {
                        alertify.error("Failure in saving Project");
                        $("#loader").hide();
                    }
                });
            }
            else {
                $("#projectFirst").validationEngine();
                $("#loader").hide();
            }
        }
        else {
            alertify.error("Problem in Data Loading.");
            $("#loader").hide();
        }
    }


    self.fileSelectProject = function (elemet, event) {
        var files = event.target.files;// FileList object
        // Loop through the FileList and render image files as thumbnails.
        for (var i = 0, f; f = files[i]; i++) {

            var reader = new FileReader();

            reader.onload = (function (theFile) {
                var file_name = decodeURIComponent(theFile.name);
                var extension = file_name.replace(/^.*\./, '');

                // Iff there is no dot anywhere in filename, we would have extension == filename,
                // so we account for this possibility now
                if (extension == file_name) {
                    extension = '';
                } else {
                    // if there is an extension, we convert to lower case
                    // (N.B. this conversion will not effect the value of the extension
                    // on the file upload.)
                    extension = extension.toLowerCase();
                }

                switch (extension) {
                    case 'pdf':
                        break;

                    default:
                        // Cancel the form submission
                        // event.preventDefault();
                        $("#UploadProject").val('');
                        alertify.error("only pdf");
                        return false;
                }

                //elemet.pro_DetailedProjectReportPath(decodeURIComponent(theFile.name));
                return function (e) {
                };
            })(f);

        }
    }

    self.fileSelectTender = function (elemet, event) {
        var files = event.target.files;// FileList object
        // Loop through the FileList and render image files as thumbnails.
        for (var i = 0, f; f = files[i]; i++) {

            var reader = new FileReader();

            reader.onload = (function (theFile) {
                var file_name = decodeURIComponent(theFile.name);
                var extension = file_name.replace(/^.*\./, '');

                // Iff there is no dot anywhere in filename, we would have extension == filename,
                // so we account for this possibility now
                if (extension == file_name) {
                    extension = '';
                } else {
                    // if there is an extension, we convert to lower case
                    // (N.B. this conversion will not effect the value of the extension
                    // on the file upload.)
                    extension = extension.toLowerCase();
                }

                switch (extension) {
                    case 'pdf':
                        break;

                    default:
                        // Cancel the form submission
                        // event.preventDefault();
                        $("#UploadTender").val('');
                        alertify.error("only pdf");
                        return false;
                }

                //elemet.pro_DetailedProjectReportPath(decodeURIComponent(theFile.name));
                return function (e) {
                };
            })(f);

        }
    }

    self.fileSelectExtAppDoc = function (elemet, event) {
        var files = event.target.files;// FileList object
        // Loop through the FileList and render image files as thumbnails.
        for (var i = 0, f; f = files[i]; i++) {

            var reader = new FileReader();

            reader.onload = (function (theFile) {
                var file_name = decodeURIComponent(theFile.name);
                var extension = file_name.replace(/^.*\./, '');

                // Iff there is no dot anywhere in filename, we would have extension == filename,
                // so we account for this possibility now
                if (extension == file_name) {
                    extension = '';
                } else {
                    // if there is an extension, we convert to lower case
                    // (N.B. this conversion will not effect the value of the extension
                    // on the file upload.)
                    extension = extension.toLowerCase();
                }

                switch (extension) {
                    case 'pdf':
                        break;

                    default:
                        // Cancel the form submission
                        // event.preventDefault();
                        $("#UploadExtAppDoc").val('');
                        alertify.error("only pdf");
                        return false;
                }

                //elemet.pro_DetailedProjectReportPath(decodeURIComponent(theFile.name));
                return function (e) {
                };
            })(f);

        }
    }

    self.GetData = function (projectId) {
        $.ajax({
            type: "GET",
            cache: false,
            dataType: "Json",
            url: APIUrl + 'project/GetAllProjectDetailsByProjectId?projectId=' + projectId,
            beforeSend: function () {
                $("#loader").show();
            },
            complete: function () {
                $("#loader").hide();
            },
            success: function (response) {
                ko.mapping.fromJS(response.pro_Tran_NIT, {}, self.proTranOldNit);
                ko.mapping.fromJS(response, {}, projectVM);
                if (projectVM.projectInfo.pro_EstimatedCostNegotiated() != null && projectVM.projectInfo.pro_EstimatedCostNegotiated() > 0)
                    nITRatesKOVM.NITRateData().TenderAmount(parseFloat(projectVM.projectInfo.pro_EstimatedCostNegotiated()));
                else
                    nITRatesKOVM.NITRateData().TenderAmount(parseFloat(projectVM.projectInfo.pro_EstimatedCost()));
                nITRatesKOVM.NITRateData().BOQAmount(parseFloat(projectVM.projectInfo.BOQAmount()));
                nITRatesKOVM.NITRateData().CessRate(parseFloat(projectVM.projectInfo.CessRate()));
                nITRatesKOVM.NITRateData().pro_JustificationRate(parseFloat(projectVM.projectInfo.pro_JustificationRate()));
                nITRatesKOVM.NITRateData().pro_Justification_Amount(parseFloat(projectVM.projectInfo.pro_Justification_Amount()));
                nITRatesKOVM.NITRateData().pro_Justification_BelowAbove(parseFloat(projectVM.projectInfo.pro_Justification_BelowAbove()));
                nITRatesKOVM.NITRateData().pro_VendorName(projectVM.projectInfo.pro_VendorName());
                nITRatesKOVM.NITRateData().pro_Nit_Rate(projectVM.projectInfo.pro_Nit_Rate());

                nITRatesKOVM.NITRateData().pro_Nit_Amount(parseFloat(projectVM.projectInfo.pro_Nit_Amount()));
                nITRatesKOVM.NITRateData().pro_Nit_BelowAbove(parseFloat(projectVM.projectInfo.pro_Nit_BelowAbove()));

                if (projectVM.projectInfo.pro_Is_Village() != null) {
                    if (projectVM.projectInfo.pro_Is_Village() == true) {
                        projectVM.projectInfo.pro_Is_VillageValue("1");
                    }
                    else {
                        projectVM.projectInfo.pro_Is_VillageValue("0");
                    }
                }

                //$.each(self.projectInfo.ProjectTypeList(), function (index, val) {
                //    if (val.Value() == parseInt(projectVM.projectInfo.pro_Type())) {
                //        self.projectInfo.pro_Type(val.Value());
                //        return false;
                //    }
                //})
                projectClosureKOVM.ClosureUpdate.pro_Closure_ActualCompletionDate(projectVM.projectInfo.pro_Closure_ActualCompletionDate());
                projectClosureKOVM.ClosureUpdate.pro_Closure_PanaltyTimeExtention(projectVM.projectInfo.pro_Closure_PanaltyTimeExtention());;
                projectClosureKOVM.ClosureUpdate.pro_Closure_DefaultMemo(projectVM.projectInfo.pro_Closure_DefaultMemo());;
                projectClosureKOVM.ClosureUpdate.pro_Closure_AnyOtherRecovery(projectVM.projectInfo.pro_Closure_AnyOtherRecovery());;
                projectClosureKOVM.ClosureUpdate.pro_Closure_JuniorManager(projectVM.projectInfo.pro_Closure_JuniorManager());;
                projectClosureKOVM.ClosureUpdate.pro_Closure_Manager(projectVM.projectInfo.pro_Closure_Manager());;
                projectClosureKOVM.ClosureUpdate.pro_Closure_SeniorManager(projectVM.projectInfo.pro_Closure_SeniorManager());;
                projectClosureKOVM.ClosureUpdate.pro_Closure_SecurityWithHeldAmount(projectVM.projectInfo.pro_Closure_SecurityWithHeldAmount());;



                variationKOVM.projectID(projectVM.projectInfo.pro_ProjectId());
                if (projectVM.projectInfo.pro_VariationAmount() != '0')
                variationKOVM.TentativeVariationData().pro_VariationAmount(projectVM.projectInfo.pro_VariationAmount());

                variationKOVM.TentativeVariationData().pro_Variation_Approved_By(projectVM.projectInfo.pro_Variation_Approved_By());
                variationKOVM.TentativeVariationData().pro_Variation_Approval_Date(projectVM.projectInfo.pro_Variation_Approval_Date());
                variationKOVM.TentativeVariationData().pro_Variation_Approved_Flag(projectVM.projectInfo.pro_Variation_Approved_Flag());


                if (projectVM.projectInfo.pro_Extended_Date_Completion() != '1970-01-01T05:30:00' && projectVM.projectInfo.pro_Extended_Date_Completion() != '1970-01-01T05:30:00.000Z')
                    variationKOVM.TentativeVariationData().pro_Extended_Date_Completion(projectVM.projectInfo.pro_Extended_Date_Completion());
                if (projectVM.projectInfo.pro_Variation_Initiation_Date() != '1970-01-01T05:30:00.000Z' && projectVM.projectInfo.pro_Variation_Initiation_Date() != '1970-01-01T05:30:00')
                    variationKOVM.TentativeVariationData().pro_Variation_Initiation_Date(projectVM.projectInfo.pro_Variation_Initiation_Date());




                negotiationRateKOVM.projectID(projectVM.projectInfo.pro_ProjectId());
                negotiationRateKOVM.NegotiationRateModalData().TranPro_NegotiationRate(projectVM.pro_Tran_Project().TranPro_NegotiationRate());

                if (projectVM.pro_Tran_Project().TranPro_NegotiationRate() > 0)
                {
                    $('.divNeg').show();
                    $('input[type="radio"][name="NegStatus"]').prop("checked", true);
                   
                }

                negotiationRateKOVM.NegotiationRateModalData().ApprovedBy(projectVM.pro_Tran_Project().ApprovedBy());
                negotiationRateKOVM.NegotiationRateModalData().ApproveDate(projectVM.pro_Tran_Project().ApproveDate());
                negotiationRateKOVM.NegotiationRateModalData().ApprovedFlag(projectVM.pro_Tran_Project().ApprovedFlag());
                negotiationRateKOVM.NegotiationRateModalData().Remark(projectVM.pro_Tran_Project().Remark());
                negotiationRateKOVM.NegotiationRateModalData().TranPro_NegotiationInitiatedDate(projectVM.pro_Tran_Project().TranPro_NegotiationInitiatedDate());

                $("#hdnNegotaionApprovedRejectFlag").val(projectVM.projectInfo.ApprovedFlagNegotation());
                $("#hdnNegotaionApprovedBy").val(projectVM.projectInfo.ApprovedByNegotation());

                $("#hdnProjectDetailsapprovedby").val(projectVM.projectInfo.ApprovedBy());
                $("#hdnProjectDetailsApprovedFlag").val(projectVM.projectInfo.ApprovedFlag());

                globalCreateBy = projectVM.projectInfo.pro_AddedBy();
                propertyidglobal = $("#hdnProjectDetailsapprovedby").val();
                globallApprovedRejectFlag = $("#hdnProjectDetailsApprovedFlag").val();


                if (projectVM.projectInfo.pro_Village_Sector_Id() != null && projectVM.projectInfo.pro_Village_Sector_Id().length > 0) {
                    projectVM.projectInfo.pro_Village_Sector_Id((projectVM.projectInfo.pro_Village_Sector_Id()).split(',').map(Number));
                }

                // comment on 4 March2019
                //if (projectVM.pro_Tran_WorkCode().length == 0) {
                //    projectVM.pro_Tran_WorkCode.push(new workCode(99));
                //}

                //ko.mapping.fromJS(projectVM.pro_Tran_WorkCode, {}, workCodeDetailsKOVM.pro_Tran_WorkCode);


                ko.mapping.fromJS(projectVM.projTeamDetailsVM(), {}, projectTeamKOVM.ProjectTeamData());

                projectTeamKOVM.ProjectTeamData().ProjectErName(projectVM.projTeamDetailsVM().ProjectErName());
                projectTeamKOVM.ProjectTeamData().ProjectAsstErName(projectVM.projTeamDetailsVM().ProjectAsstErName());
                projectTeamKOVM.ProjectTeamData().ProjectJuniorErName(projectVM.projTeamDetailsVM().ProjectJuniorErName());


                projectTeamKOVM.ProjectTeamData().NITApproveCommitteeFirstMember(projectVM.projTeamDetailsVM().NITApproveCommitteeFirstMember());
                projectTeamKOVM.ProjectTeamData().NITApproveCommitteeSecondMember(projectVM.projTeamDetailsVM().NITApproveCommitteeSecondMember());
                projectTeamKOVM.ProjectTeamData().NITApproveCommitteeThirdMember(projectVM.projTeamDetailsVM().NITApproveCommitteeThirdMember());
                projectTeamKOVM.ProjectTeamData().NITApproveCommitteeFourthMember(projectVM.projTeamDetailsVM().NITApproveCommitteeFourthMember());
                projectTeamKOVM.ProjectTeamData().NITApproveCommitteeFifthMember(projectVM.projTeamDetailsVM().NITApproveCommitteeFifthMember());

                // projectClosureKOVM.ClosureUpdate().

                projectTeamKOVM.ProjectTeamData().pro_ProjectId(projectVM.projTeamDetailsVM().pro_ProjectId());
                projectTeamKOVM.projectID(projectVM.projectInfo.pro_ProjectId());

                addImageArray();

                milestoneVM.projectId(projectVM.projectInfo.pro_ProjectId());

                if (projectVM.projectInfo.pro_SpecialProject() != null) {
                    if (projectVM.projectInfo.pro_SpecialProject() == true) {
                        //projectVM.projectInfo.pro_SpecialProject("1");
                        projectVM.projectInfo.pro_SpecialProjectValue("1");
                    }
                    else {
                        //projectVM.projectInfo.pro_SpecialProject("0");
                        projectVM.projectInfo.pro_SpecialProjectValue("0");
                    }
                }//

                EnabledControlsProjectCommon();
            },
            error: function (textStatus, errorThrown) {
                alertify.error("Something went wrong. Please contact ADMIN.").dismissOthers();
                $("#loader").hide();
            }
        });
    }

    self.GetDataForButton = function (projectId) {
        $.ajax({
            type: "GET",
            cache: false,
            dataType: "Json",
            url: APIUrl + 'project/GetDataForButtonsByProjectId?projectId=' + projectId,
            contentType: "application/json",
            beforeSend: function () {
                $("#loader").show();
            },
            complete: function () {
                $("#loader").hide();
            },
            success: function (response) {
                if (response != null) {
                    //ko.mapping.fromJS(response, {}, projectVM.projectInfo);
                    projectVM.projectInfo.Is_Draft(response.Is_Draft);
                    projectVM.projectInfo.ApprovedFlag(response.ApprovedFlag);
                    projectVM.projectInfo.pro_AddedBy(response.pro_AddedBy);
                    projectVM.projectInfo.ApprovedBy(response.ApprovedBy);


                }
            },
            error: function (jqXHR, textStatus, errorThrown) {
                alertify.error("Failure in saving Project");
                $("#loader").hide();
            }
        });
    }

    //    self.GetDataForButton = function (projectId) {
    //        //$.ajax({
    //        //    type: "GET",
    //        //    cache: false,
    //        //    dataType: "Json",
    //        //    url: APIUrl + 'project/GetAllProjectDetailsByProjectId?projectId=' + projectId,
    //        //    beforeSend: function () {
    //        //        $("#loader").show();
    //        //    },
    //        //    complete: function () {
    //        //        $("#loader").hide();
    //        //    },
    //        //    success: function (response) {

    //        //        if (response.projectInfo != null) {

    //        //        }
    //        //    }
    //        //},
    //        //    error: function (textStatus, errorThrown) {
    //        //        alertify.error("Something went wrong. Please contact ADMIN.").dismissOthers();
    //        //        $("#loader").hide();
    //        //    }
    //        //});


    //}

    // This function calculates Contractor rate Difference.
    self.calculate = function (ContractRate, EstimatCost) {
        var contractorRate = parseFloat(ContractRate);
        var estimatedCost = parseFloat(EstimatCost);
        var rateDiiference = parseFloat(100 - ((contractorRate / estimatedCost) * 100)).toFixed(2);
        if (rateDiiference < 0) {
            self.contractorRateDiff(rateDiiference);
            self.ContractorRateText("Contractor Rate Difference Above NIT rate");
        }
        else if (isNaN(rateDiiference)) {
            self.contractorRateDiff(0);
            self.ContractorRateText("Contractor Rate Difference");
        }
        else {
            self.contractorRateDiff(rateDiiference);
            self.ContractorRateText("Contractor Rate Difference Below NIT rate");
        }
    }



    self.projectInfo.pro_Tentative.subscribe(function (data) {
        if (data == false) {
            self.pro_Tran_Project().TranPro_Variance('');
            self.projectInfo.pro_Variation_Approved_By('');
            self.projectInfo.pro_Variation_Approval_Date('');
            self.projectInfo.pro_Extended_Date_Completion('');
        }
    });

    self.ChangeValueOfID = function () {
        self.projectInfo.pro_Village_Sector_Id(null);
    }
}

ko.observableArray.fn.pushAll = function (valuesToPush) {
    var underlyingArray = this();
    this.valueWillMutate();
    ko.utils.arrayPushAll(underlyingArray, valuesToPush);
    this.valueHasMutated();
    return this;
};

function SaveData() {
    var valid = false;
    valid = $(".projectFirst").validationEngine("validate", { validateNonVisibleFields: true });

    //valid = true;
    if (valid == true) {

        var str = '';


        //if (projectVM.projectInfo.pro_Village_Sector_Id() != null && projectVM.projectInfo.pro_Village_Sector_Id().length > 0) {
        //    for (var i = 0; i < projectVM.projectInfo.pro_Village_Sector_Id().length; i++) {
        //        if (str == '') {
        //            str = projectVM.projectInfo.pro_Village_Sector_Id()[i];
        //        }
        //        else {
        //            str = str + "," + projectVM.projectInfo.pro_Village_Sector_Id()[i];
        //        }
        //    }
        //    projectVM.projectInfo.pro_Village_Sector_Id(str);
        //}

        var sectorLst = projectVM.projectInfo.pro_Village_Sector_Id()
        projectVM.projectInfo.proVillageSectorIdLst(sectorLst);

        var fileProjectReport = $("#UploadFileProject")[0].files;

        var fileTenderReport = $("#UploadFileTender")[0].files;

        var fileExtAppDocReport = $("#UploadFileExtAppDoc")[0].files;

        var fileBOQDocument = $("#UploadFileBOQ")[0].files;

        projectVM.projectImageVM.removeAll();

        if (fileProjectReport.length > 0) {

            $.each(fileProjectReport, function (index, data) {
                projectVM.projectImageVM.push({ 'proImage_Name': data.name, 'proImage_Type': projectImage, 'proImage_ProjectId': 0, 'proImage_IsActive': 0 });
            });
        }

        if (fileTenderReport.length > 0) {

            $.each(fileTenderReport, function (index, data) {
                projectVM.projectImageVM.push({ 'proImage_Name': data.name, 'proImage_Type': tenderImage, 'proImage_ProjectId': 0, 'proImage_IsActive': 0 });
            });
        }

        if (fileExtAppDocReport.length > 0) {

            $.each(fileExtAppDocReport, function (index, data) {
                projectVM.projectImageVM.push({ 'proImage_Name': data.name, 'proImage_Type': extAppDocImage, 'proImage_ProjectId': 0, 'proImage_IsActive': 0 });
            });
        }

        if (fileBOQDocument.length > 0) {

            $.each(fileBOQDocument, function (index, data) {
                projectVM.projectImageVM.push({ 'proImage_Name': data.name, 'proImage_Type': BOQImage, 'proImage_ProjectId': 0, 'proImage_IsActive': 0 });
            });
        }

        if (projectVM.projectInfo.pro_StartDate() != null) {
            //projectVM.projectInfo.pro_StartDate = new Date(projectVM.projectInfo.pro_StartDate()).toISOString();
            projectVM.projectInfo.pro_StartDate = ko.observable(moment(projectVM.projectInfo.pro_StartDate()).format("MM/DD/YYYY"));
            //projectVM.projectInfo.pro_StartDate = ko.observable(CorrectDate(projectVM.projectInfo.pro_StartDate()));

        }
        if (projectVM.projectInfo.pro_EndDate() != null) {
            //projectVM.projectInfo.pro_StartDate = new Date(projectVM.projectInfo.pro_StartDate()).toISOString();
            //projectVM.projectInfo.pro_EndDate = ko.observable(CorrectDate(projectVM.projectInfo.pro_EndDate()));
            projectVM.projectInfo.pro_EndDate = ko.observable(moment(projectVM.projectInfo.pro_EndDate()).format("MM/DD/YYYY"));
        }
        if (projectVM.projectInfo.pro_ApprovalDate() != null) {
            projectVM.projectInfo.pro_ApprovalDate = ko.observable(CorrectDate(projectVM.projectInfo.pro_ApprovalDate()));
        }
        if (projectVM.projectInfo.pro_TenderDate() != null) {
            projectVM.projectInfo.pro_TenderDate = ko.observable(moment(projectVM.projectInfo.pro_TenderDate()).format("MM/DD/YYYY"));
            //projectVM.projectInfo.pro_TenderDate = ko.observable(CorrectDate(projectVM.projectInfo.pro_TenderDate()));
        }
        if (projectVM.projectInfo.pro_Variation_Approval_Date() != null) { projectVM.projectInfo.pro_Variation_Approval_Date = ko.observable(CorrectDate(projectVM.projectInfo.pro_Variation_Approval_Date())); }
        if (projectVM.projectInfo.pro_Extended_Date_Completion() != null) {
            projectVM.projectInfo.pro_Extended_Date_Completion = ko.observable(moment(projectVM.projectInfo.pro_Extended_Date_Completion()).format("MM/DD/YYYY"));
            //projectVM.projectInfo.pro_Extended_Date_Completion = ko.observable(CorrectDate(projectVM.projectInfo.pro_Extended_Date_Completion()));
        }
        if (projectVM.pro_Tran_Project().TranPro_DepositDate() != null) {
            projectVM.pro_Tran_Project().TranPro_DepositDate = ko.observable(CorrectDate(projectVM.pro_Tran_Project().TranPro_DepositDate()));
        }
        if (projectVM.projectInfo.pro_Sanction_Estimation_Date() != null) {
            projectVM.projectInfo.pro_Sanction_Estimation_Date = ko.observable(moment(projectVM.projectInfo.pro_Sanction_Estimation_Date()).format("MM/DD/YYYY"));
            // projectVM.projectInfo.pro_Sanction_Estimation_Date = ko.observable(CorrectDate(projectVM.projectInfo.pro_Sanction_Estimation_Date()));

        }
        if (projectVM.projectInfo.pro_Nit_Approval_Date() != null) {
            projectVM.projectInfo.pro_Nit_Approval_Date = ko.observable(CorrectDate(projectVM.projectInfo.pro_Nit_Approval_Date()));
        }

        var idToDeleteEA = [];
        var idToDeleteP = [];
        var idToDeleteT = [];
        var idToDeleteB = [];

        $.each(projectVM.ExtendedApprovedImageGet(), function (index, val) {
            if (val.proImage_IsActive() == 1) {
                var value = parseInt(val.proImage_Id());
                idToDeleteEA.push(value);
            }
        });

        $.each(projectVM.BOQImageGet(), function (index, val) {
            if (val.proImage_IsActive() == 1) {
                var value = parseInt(val.proImage_Id());
                idToDeleteB.push(value);
            }
        });

        $.each(projectVM.tenderImageGet(), function (index, val) {
            if (val.proImage_IsActive() == 1) {
                var value = parseInt(val.proImage_Id());
                idToDeleteT.push(value);
            }
        });
        $.each(projectVM.projectImageGet(), function (index, val) {
            if (val.proImage_IsActive() == 1) {
                var value = parseInt(val.proImage_Id());
                idToDeleteP.push(value);
            }
        });

        if (idToDeleteEA != null) {
            $.ajax({
                type: "POST",
                dataType: "Json",
                url: APIUrl + 'Project/DeleteAllImagesById',
                data: JSON.stringify(idToDeleteEA),
                contentType: 'application/json; charset=utf-8',
                success: function (items) {
                    DeleteFileFromServer(items);
                },
                error: function (textStatus, errorThrown) {
                    alertify.error("Something went wrong. Please contact ADMIN.").dismissOthers();
                }
            });
        }

        if (idToDeleteB != null) {
            $.ajax({
                type: "POST",
                dataType: "Json",
                url: APIUrl + 'Project/DeleteAllImagesById',
                data: JSON.stringify(idToDeleteB),
                contentType: 'application/json; charset=utf-8',
                success: function (items) {
                    DeleteFileFromServer(items);
                },
                error: function (textStatus, errorThrown) {
                    alertify.error("Something went wrong. Please contact ADMIN.").dismissOthers();
                }
            });
        }

        if (idToDeleteT != null) {
            $.ajax({
                type: "POST",
                dataType: "Json",
                url: APIUrl + 'Project/DeleteAllImagesById',
                data: JSON.stringify(idToDeleteT),
                contentType: 'application/json; charset=utf-8',
                success: function (items) {
                    DeleteFileFromServer(items);
                },
                error: function (textStatus, errorThrown) {
                    alertify.error("Something went wrong. Please contact ADMIN.").dismissOthers();
                }
            });
        }

        if (idToDeleteP != null) {
            $.ajax({
                type: "POST",
                dataType: "Json",
                url: APIUrl + 'Project/DeleteAllImagesById',
                data: JSON.stringify(idToDeleteP),
                contentType: 'application/json; charset=utf-8',
                success: function (items) {
                    DeleteFileFromServer(items);
                },
                error: function (textStatus, errorThrown) {
                    alertify.error("Something went wrong. Please contact ADMIN.").dismissOthers();
                }
            });
        }

        // If admin submit request.
        //if (projectVM.projectInfo.Is_Draft() == false) {
        //    if (projectVM.projectInfo.ApprovedBy() != projectVM.projectInfo.pro_AddedBy()) 
        //    {
        //        projectVM.projectInfo.ApprovedBy(projectVM.pimsUserId());
        //    }
        //}

        if (projectVM.projectInfo.Is_Draft() == false) {
            if (projectVM.projectInfo.ApprovedBy() != projectVM.projectInfo.pro_AddedBy()) {
                projectVM.projectInfo.ApprovedBy(projectVM.pimsUserId());
                projectVM.projectInfo.ApprovedFlag(null);
            }
            else {
                projectVM.projectInfo.ApprovedFlag(true);
            }
        }
        else {
            projectVM.projectInfo.ApprovedFlag(null);
            projectVM.projectInfo.ApprovedBy(null);
        }

        ///// rajat code
        //projectVM.projectInfo.ApprovedBy(projectVM.pimsUserId());
        ///// rajat code


        /// Value get clear on autosave.. Here assing values for team and nit rates
        projectVM.projectInfo.ProjectAsstErName(projectTeamKOVM.ProjectTeamData().ProjectAsstErName());
        projectVM.projectInfo.ProjectJuniorErName(projectTeamKOVM.ProjectTeamData().ProjectJuniorErName());
        projectVM.projectInfo.ProjectErName(projectTeamKOVM.ProjectTeamData().ProjectErName());


        projectVM.projectInfo.NITApproveCommitteeFirstMember(projectTeamKOVM.ProjectTeamData().NITApproveCommitteeFirstMember());
        projectVM.projectInfo.NITApproveCommitteeSecondMember(projectTeamKOVM.ProjectTeamData().NITApproveCommitteeSecondMember());
        projectVM.projectInfo.NITApproveCommitteeThirdMember(projectTeamKOVM.ProjectTeamData().NITApproveCommitteeThirdMember());
        projectVM.projectInfo.NITApproveCommitteeFourthMember(projectTeamKOVM.ProjectTeamData().NITApproveCommitteeFourthMember());
        projectVM.projectInfo.NITApproveCommitteeFifthMember(projectTeamKOVM.ProjectTeamData().NITApproveCommitteeFifthMember());


        projectVM.projectInfo.pro_Justification_Amount(nITRatesKOVM.NITRateData().pro_Justification_Amount());
        projectVM.projectInfo.pro_Nit_Approval_Date(nITRatesKOVM.NITRateData().pro_Nit_Approval_Date());
        projectVM.projectInfo.pro_Nit_Amount(nITRatesKOVM.NITRateData().pro_Nit_Amount());

        projectVM.projectInfo.pro_Tender_Below_Nit_Amount(nITRatesKOVM.NITRateData().pro_Nit_BelowAbove());
        projectVM.projectInfo.pro_Tender_Below_Justification_Amount(nITRatesKOVM.NITRateData().pro_Justification_BelowAbove());
        projectVM.projectInfo.BOQAmount(nITRatesKOVM.NITRateData().BOQAmount());
        projectVM.projectInfo.CessRate(nITRatesKOVM.NITRateData().CessRate());
        projectVM.projectInfo.pro_JustificationRate(nITRatesKOVM.NITRateData().pro_JustificationRate());
        projectVM.projectInfo.pro_VendorName(nITRatesKOVM.NITRateData().pro_VendorName());
        projectVM.projectInfo.pro_Nit_Rate(nITRatesKOVM.NITRateData().pro_Nit_Rate());

        if (variationKOVM.TentativeVariationData().pro_Extended_Date_Completion() != null)// && variationKOVM.TentativeVariationData().pro_Extended_Date_Completion() != '') {
            projectVM.projectInfo.pro_Extended_Date_Completion(variationKOVM.TentativeVariationData().pro_Extended_Date_Completion());

        if (variationKOVM.TentativeVariationData().pro_Variation_Initiation_Date() != null)// && variationKOVM.TentativeVariationData().pro_Variation_Initiation_Date() != "") {
            projectVM.projectInfo.pro_Variation_Initiation_Date(variationKOVM.TentativeVariationData().pro_Variation_Initiation_Date());

        if (variationKOVM.TentativeVariationData().pro_VariationAmount() != "" && variationKOVM.TentativeVariationData().pro_VariationAmount()!=0)
        projectVM.projectInfo.pro_VariationAmount(variationKOVM.TentativeVariationData().pro_VariationAmount());

        projectVM.projectInfo.pro_ContractorCode(contractorDetailsKOVM.pro_Tran_Project().TranPro_con_ContractorId());


        /// Value get clear on autosave.. Here assing values for team and nit rates


        projectVM.projectInfo.TabMenuId(ProjectDetails);

        if (projectVM.projectInfo.pro_ProjectId() > 0) {
            projectVM.projectInfo.pro_UpdatedBy($("#hdnLoginUserId").val());
        }
        else {
            projectVM.projectInfo.pro_AddedBy($("#hdnLoginUserId").val());
        }

        $.ajax({
            url: APIUrl + "project/AddNewProject",
            type: "post",
            data: ko.toJSON(projectVM),
            contentType: "application/json",
            success: function (data) {
                if (data != -1 && data != -2) {
                    projectVM.projectInfo.pro_ProjectId(data);

                    //projectVM.GetData(data);
                    if (parseFloat($("#txtTenderAmtNegotiated").val()) != null && parseFloat($("#txtTenderAmtNegotiated").val()) > 0) {
                        nITRatesKOVM.NITRateData().TenderAmount($("#txtTenderAmtNegotiated").val());
                        var valuePercent = (((parseFloat($("#txtTenderAmt").val()) - parseFloat($("#txtTenderAmtNegotiated").val())) / parseFloat($("#txtTenderAmt").val())) * 100);
                        negotiationRateKOVM.NegotiationRateModalData().TranPro_NegotiationRate(parseFloat(valuePercent).toFixed(2));
                    }
                    else {
                        nITRatesKOVM.NITRateData().TenderAmount($("#txtTenderAmt").val());
                    }
                    $("#ParentIDProject").val(data);
                    $("#ParentIDContractor").val(data);
                    $("#ParentIDTender").val(data);
                    $("#ParentIDExtAppDoc").val(data);
                    $("#ParentIDBOQ").val(data);
                    projectTeamKOVM.projectID(data);
                    nITRatesKOVM.projectID(data);
                    //workCodeDetailsKOVM.projectID(data);
                    contractorDetailsKOVM.projectID(data);
                    milestoneVM.projectId(data);

                    milestoneVM.load_ProjectMilestoneData(data);  // new line

                    variationKOVM.projectID(data);
                    negotiationRateKOVM.projectID(data);
                    paymentVM.pro_ProjectId(data);
                    $("#hdnProjectId").val(data);
                    projectClosureKOVM.pro_ProjectId($("#hdnProjectId").val());
                    //projectPMSPartialKOVM.pro_ProjectId(data);
                    //projectPMSPartialKOVM.GetPartialHeaderData(data);
                    $(".projectFirst").submit();
                    $("#uploadDocTender").submit();
                    $("#uploadDocExtAppDoc").submit();
                    $("#uploadDocBOQ").submit();
                    var projectid = $("#hdnProjectId").val();
                    if (projectid != undefined && projectid != 0 && projectid != "" && projectid != null) {
                        projectPMSPartialKOVM.GetProjectDetailsByProjectId(projectid); // For Getting Partial view Data
                    }
                    //if (projectid != undefined && projectid != 0 && projectid != "" && projectid !=null) {
                    //    taskPartialViewKOVM.GetProjectDetailsByProjectId(projectid); // For Getting Task Partial view Data
                    //}
                    if (projectid != undefined && projectid != 0 && projectid != "" && projectid != null) {
                        paymentDetailsPartialViewKOVM.GetProjectDetailsByProjectId(projectid); // For Getting Payment Partial view Data
                    }
                    if (projectid != undefined && projectid != 0 && projectid != "" && projectid != null) {
                        projectClosurePartialViewKOVM.GetProjectDetailsByProjectId(projectid); // For Getting Closure Partial view Data
                    }

                    if (projectid != undefined && projectid != 0 && projectid != "" && projectid != null) {
                        projectVM.GetDataForButton(data);
                    }

                    EnabledControlsProjectCommon();
                    // Added For Milestone Page
                    // Changes Added By Rajat Kumar Sangal as on 07/12/2018
                    //if (projectid != undefined && projectid != 0 && projectid != null && projectid != "") {
                    //    milestoneVM.load_ProjectMilestoneData(projectid);
                    //}
                    //else {
                    //    milestoneVM.projectMilestones([]);
                    //}
                    // Changes Ended By Rajat Kumar Sangal as on 07/12/2018
                    MoveToFirstPage('grid');
                    // Ended For Milestone Page

                    // Added For Project Task Page
                    //projectTaskKOVM.task_projectId(projectid);
                    //projectTaskKOVM.tas_pro_ProjectId_selected(projectid);
                    //if (projectTaskKOVM.task_projectId()) {
                    //    $("#ParentIDTask").val(projectid);
                    //    projectTaskKOVM.load_ProjectTaskData(projectid);
                    //    projectTaskKOVM.ProjectTaskList_deleted.removeAll();
                    //}
                    //else {
                    //    projectTaskKOVM.load_ProjectTaskData('');
                    //}

                    // Ended For Project Task Page

                    // Added For Project Payment
                    if (projectid != undefined && projectid != 0 && projectid != null && projectid != "") {
                        $("#loader").show();
                        paymentVM.InvoiceDetailsList_deleted([]);
                        paymentVM.InvoiceDetailsList([]);
                        paymentVM.oldInvoiceDetailsList([]);
                        paymentVM.InvoiceDetailsHeaderList([]);
                        $("#ParentIDPayment").val(projectid);// set it for document upload
                        paymentVM.loadProjectPayment(projectid);
                    }
                    else {
                        paymentVM.InvoiceDetailsList_deleted([]);
                        paymentVM.pro_ProjectId(0);
                        $("#ParentIDPayment").val(0);// set it for document upload
                        paymentVM.InvoiceDetailsList([]);
                        paymentVM.oldInvoiceDetailsList([]);
                        paymentVM.visible(false);
                        projectPaymentHeadKOVM.visible(false);
                        paymentVM.InvoiceDetailsHeaderList([]);
                    }
                    // Ended For Project Payment

                    $("#loader").hide();
                    //return false;
                    $('.projectFirst').validationEngine('hideAll');
                    EnableDisableSumbitButton(data);
                    alertify.success("Project details saved successfully."); //Data saved successfully

                    //projectVM.AfterSaveFlag(true); // Insert Save return flag for Auto Save Functionality

                    if (projectVM.projectInfo.Is_Draft() == false) {
                        window.location.href = "/Project/Project/ManageProjects";
                    }
                }
                else {
                    if (projectVM.projectInfo.pro_Village_Sector_Id() != null && projectVM.projectInfo.pro_Village_Sector_Id().length > 0) {
                        projectVM.projectInfo.pro_Village_Sector_Id((projectVM.projectInfo.pro_Village_Sector_Id()).split(',').map(Number));
                    }

                    if (data == -1) {
                        alertify.error("The Entered Contractor Bond Number already Exist.").dismissOthers();
                        $("#loader").hide();
                    } else if (data == -2) {
                        alertify.error("The Entered Job/Tender Number already Exist.").dismissOthers();
                        $("#loader").hide();
                    }
                }

            },
            error: function (jqXHR, textStatus, errorThrown) {
                alertify.error("Failure in saving Project");
                $("#loader").hide();
            }
        });
    }
    else {
        $(".projectFirst").validationEngine();
        $("#loader").hide();

    }


}

function addImageArray() {

    if (projectVM.projectImageVM().length > 0) {

        ko.utils.arrayForEach(projectVM.projectImageVM(), function (data) {

            if (data.proImage_Type() == projectImage) {
                var unmapped = ko.mapping.toJS(data);// unmapped object form old array 
                var objimageOld = ko.mapping.fromJS(unmapped); // mapped or convert object to observable object
                projectVM.projectImageGet.push(objimageOld);
            }

            if (data.proImage_Type() == tenderImage) {
                unmapped = ko.mapping.toJS(data);// unmapped object form old array 
                objimageOld = ko.mapping.fromJS(unmapped); // mapped or convert object to observable object
                projectVM.tenderImageGet.push(objimageOld);
            }

            if (data.proImage_Type() == extAppDocImage) {
                unmapped = ko.mapping.toJS(data);// unmapped object form old array 
                objimageOld = ko.mapping.fromJS(unmapped); // mapped or convert object to observable object
                projectVM.ExtendedApprovedImageGet.push(objimageOld);
            }
            // new code
            if (data.proImage_Type() == contractorImage) {
                unmapped = ko.mapping.toJS(data);// unmapped object form old array 
                objimageOld = ko.mapping.fromJS(unmapped); // mapped or convert object to observable object
                //contractorDetailsKOVM.contractorImageGet([]);
                contractorDetailsKOVM.contractorImageGet.removeAll();
                contractorDetailsKOVM.contractorImageGet.push(objimageOld);
            }

            if (data.proImage_Type() == BOQImage) {
                unmapped = ko.mapping.toJS(data);// unmapped object form old array 
                objimageOld = ko.mapping.fromJS(unmapped); // mapped or convert object to observable object
                projectVM.BOQImageGet.removeAll();
                projectVM.BOQImageGet.push(objimageOld);
            }
        });

        projectVM.projectImageVM.removeAll();
    }

    //ko.computed(function () {
    //    return ko.toJSON(projectVM.projectInfo);
    //}).subscribe(function () {
    //    $("#btnProjectDetailsSave").removeAttr("disabled");
    //    $("#btnProjectDetailsSubmit").attr("disabled", "disabled");
    //});
}