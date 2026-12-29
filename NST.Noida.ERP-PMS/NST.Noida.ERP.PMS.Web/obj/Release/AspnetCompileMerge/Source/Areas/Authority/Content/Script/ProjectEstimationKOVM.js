var EstimationPrototype = function () {
    var self = this;
    self.Id = ko.observable();
    self.FinancialYear = ko.observable();
    self.ProjectId = ko.observable();
    self.DivisionId = ko.observable();
    self.JobNo = ko.observable();
    self.BondTypeId = ko.observable();
    self.WorkTypeId = ko.observable();
    self.WorkCodeId = ko.observable();
    self.WorkName = ko.observable();
    self.Location = ko.observable();
    self.Description = ko.observable();
    self.WorkArea = ko.observable();
    self.PR_Amount = ko.observable();
    self.PR_ApprovedBy = ko.observable();
    self.PR_Approver_Name = ko.observable();
    self.PR_Approval_Date = ko.observable();
    self.EST_Amount = ko.observable();
    self.EST_Approver_01 = ko.observable();
    self.EST_Approver_02 = ko.observable();
    self.EST_Approver_03 = ko.observable();
    self.EST_Approver_04 = ko.observable();
    self.EST_Approver_05 = ko.observable();
    self.EST_Approval_Date = ko.observable();
    self.EST_Remarks = ko.observable();
    self.RegisterSerialNo = ko.observable();
    self.NIT_Amount = ko.observable();
    self.NIT_CessRate = ko.observable();
    self.NIT_Variance = ko.observable();
    self.NIT_BOQ_Amount = ko.observable();
    self.NIT_ApprovedBy = ko.observable("SM");
    self.NIT_Approver_Name = ko.observable();
    self.NIT_Approval_Date = ko.observable();
    self.Is_ET_Invitation = ko.observable("TRUE");
    self.ET_Amount = ko.observable();
    self.ET_Approver_01 = ko.observable();
    self.ET_Approver_02 = ko.observable();
    self.ET_Approver_03 = ko.observable();
    self.ET_Approver_04 = ko.observable();
    self.ET_Approver_05 = ko.observable();
    self.ET_Approval_Date = ko.observable();
    self.ET_Remarks = ko.observable();
    self.ET_StatusId = ko.observable(1);
    self.WorkStartDate = ko.observable();
    self.WorkEndDate = ko.observable();
    self.ApproverId = ko.observable();
    self.ApproverStatusId = ko.observable();
    self.ApprovalDate = ko.observable();
    self.ApproverRemarks = ko.observable();
    self.IsActive = ko.observable();
    self.StatusId = ko.observable();
    self.CreatedBy = ko.observable();
    self.CreatedDate = ko.observable();
    self.ModifiedBy = ko.observable();
    self.ModifiedDate = ko.observable();
    self.JobReferenceCode = ko.observable();

    self.UserRefId = ko.observable();

    self.Division = ko.observable();
    self.DivisionCode = ko.observable();
    self.BondType = ko.observable();
    self.BondTypeCode = ko.observable();
    self.WorkType = ko.observable();
    self.WorkCode = ko.observable();
    self.WorkCodeDescription = ko.observable();
    self.Status = ko.observable();
    self.ProjectApprover = ko.observable();
    self.ActionType = ko.observable();
};

var ProjectWorkInfoVVM = function () {
    var self = this;
    self.ProjectVM = ko.observable(new EstimationPrototype());

    self.ActivePage = ko.observable();
                          

    self.WorkTypeDropDownList = ko.observableArray([
        { Text: "DEVELOPMENT", Value: 2 },
        { Text: "CONSTRUCTION", Value: 1 },
        { Text: "MAINTENANCE", Value: 3 }
    ]);

    self.BondTypeDropDownList = ko.observableArray([
        { Text: "CONTRACT BOND", Value: 1, RefCode: "CB" },
        { Text: "WORK ORDER", Value: 2, RefCode: "WO" },
        { Text: "SUPPLY ORDER", Value: 3, RefCode: "SO" },
        { Text: "EXPRESSION OF INTEREST", Value: 4, RefCode: "EOI" },
        { Text: "MOU", Value: 5, RefCode: "MOU" },
        { Text: "AMC", Value: 34, RefCode: "AMC" }
    ]);

    self.TenderStatusDropDownList = ko.observableArray([
        { Text: "PUBLISHED", Value: 3 },
        { Text: "CLEARED", Value: 1 },
        { Text: "WAITING", Value: 2 },
        { Text: "NOT REQUIRED", Value: 0 }
    ]);

    self.ProjectStatusDropDownList = ko.observableArray([
        { Text: "ACTIVE", Value: 1 },
        //{ Text: "APPROVAL AWAITING", Value: 2 },
        { Text: "CLOSED", Value: 3 },
        { Text: "REJECTED", Value: 4 },
        { Text: "DRAFT", Value: 0 }
    ]);

    self.SanctionOfficerDropDownList = ko.observableArray([
        { Text: "SENIOR MANAGER", Value: "SM" },
        { Text: "ASSISTANT GENERAL MANAGER", Value: "AGM" },
        { Text: "DEPUTY GENERAL MANAGER", Value: "DGM" },
        { Text: "GENERAL MANAGER", Value: "GM" },
        { Text: "DEPUTY DIRECTOR", Value: "DD" },
        { Text: "DIRECTOR", Value: "D" },
        { Text: "OSD", Value: "OSD" },
        { Text: "ACEO", Value: "ACEO" },
        { Text: "CEO", Value: "CEO" }
    ]);

    self.StatusDropDownList = ko.observableArray([
        { Text: "INITIATED", Value: 4 },
        { Text: "ACTIVE", Value: 1 },
        { Text: "DRAFT", Value: 0 },
        { Text: "WAITING FOR APPROVAL", Value: 2 },
        { Text: "CLOSED", Value: 3 }
    ]);


    self.InitializeManageWorkInfoPage = function () {
        self.ActivePage("ManageWorkInfo");
        self.BindFinancialYearDropDownList();
        self.BindDivisionDropDownList();
        self.BindProjectTypeDropDownList();
        self.BindWorkStatusDropDownList();
    };    

    self.InitializeEstimationPage = function () {
        self.ActivePage("Estimation");
        self.BindFinancialYearDropDownList();
        self.BindDivisionDropDownList();
        self.BindWorkCodeDropDownList();
        self.BindProjectApproverDropDownList();
    };

    self.InitializeEstimationEPage = function (id) {
        if (id != undefined && id != '' && id != null) {
            self.ActivePage("EstimationE");
            self.BindProjectTypeDropDownList();
            self.BindWorkStatusDropDownList();
            self.BindWorkCodeDropDownList();
            self.BindProjectApproverDropDownList();

            self.BindProjectEstimationDetailById(id);
        }
    };

    self.InitializeEstimationVPage = function (id) {
        if (id != undefined && id != '' && id != null) {
            self.ActivePage("EstimationV");
            //self.BindProjectTypeDropDownList();
            //self.BindWorkStatusDropDownList();
            self.BindProjectApproverDropDownList();

            self.BindProjectEstimationDetailById(id);
        }
    };

    self.JobNoAutoComputation = ko.computed(function () {
        if (self.ActivePage() === "Estimation" || self.ActivePage() === "EstimationE") {
            var _fy = (self.ProjectVM().FinancialYear() === undefined || self.ProjectVM().FinancialYear() === "") ? "" : self.ProjectVM().FinancialYear();
            var _dvc = (self.ProjectVM().DivisionCode() === undefined || self.ProjectVM().DivisionCode() === "") ? "" : self.ProjectVM().DivisionCode();
            var _officer = (self.ProjectVM().NIT_ApprovedBy() === undefined || self.ProjectVM().NIT_ApprovedBy() === "") ? "" : self.ProjectVM().NIT_ApprovedBy();
            var _cbno = (self.ProjectVM().RegisterSerialNo() === undefined || self.ProjectVM().RegisterSerialNo() === "") ? "" : self.ProjectVM().RegisterSerialNo();
            //var _cbsno = (_cbno !== undefined && _cbno !== '' && parseInt(_cbno) < 10) ? "0" + _cbno.slice(-2) : _cbno;
            var _cbsno = '';
            if (_cbno === undefined || _cbno === '') {
                _cbsno = '';
            }
            else {
                if (parseInt(_cbno) < 10) {
                    _cbsno = "0" + _cbno.toString().slice(-2);
                }
                else {
                    _cbsno = _cbno;
                }
            }
            var _bt = (self.ProjectVM().BondTypeCode() === undefined || self.ProjectVM().BondTypeCode() === "") ? "CB" : self.ProjectVM().BondTypeCode();

            var val = '';
            if (self.ProjectVM().Is_ET_Invitation() === 'TRUE') {
                val = _cbsno + "/" + _officer + "/" + _dvc + "/" + _bt + "/ET/" + _fy;
            }
            else {
                val = _cbsno + "/" + _officer + "/" + _dvc + "/" + _bt + "/" + _fy;
            }

            self.ProjectVM().JobReferenceCode(val);
            self.ProjectVM().JobNo(val);
        }
        return false;
    });

    self.NITAmountComputation = ko.computed(function () {
        if (self.ActivePage() === "Estimation" || self.ActivePage() === "EstimationE") {
            var _cr = (self.ProjectVM().NIT_CessRate() === undefined || self.ProjectVM().NIT_CessRate() === '') ? 0 : self.ProjectVM().NIT_CessRate();
            var _boq = (self.ProjectVM().NIT_BOQ_Amount() === undefined || self.ProjectVM().NIT_BOQ_Amount() === '') ? 0 : self.ProjectVM().NIT_BOQ_Amount();
            var val = (parseFloat(_boq) + parseFloat(_cr));
            self.ProjectVM().NIT_Amount(val.toFixed(2));
        }
        return false;
    });

    self.BindFinancialYearDropDownList = function () {
        jQuery("#FinancialYearDropDownList").kendoDropDownList({
            "dataBound": self.FinancialYearDropDownListDataBoundEvent,
            "change": self.FinancialYearDropDownListChangeEvent,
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
    };

    self.FinancialYearDropDownListDataBoundEvent = function (e) {
        var _FY = e.sender.dataSource.data().at(0);
        self.ProjectVM().FinancialYear(_FY.Text);
    };

    self.FinancialYearDropDownListChangeEvent = function (e) {
        if (e.sender._old !== undefined && e.sender._old !== "") {
            var _FY = e.sender.dataSource.data().find(x => x.Text === e.sender._old);
            self.ProjectVM().FinancialYear(_FY.Text);
        }
        else {
            var _FY2 = e.sender.dataSource.data().at(0);
            self.ProjectVM().FinancialYear(_FY2.Text);
        }
    };

    self.BindDivisionDropDownList = function () {
        jQuery("#DivisionId").kendoDropDownList({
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
    };

    self.DivisionDropDownListChangeEvent = function (e) {
        if (e.sender._old !== undefined && e.sender._old !== "") {
            var _dvzn = e.sender.dataSource.data().find(x => x.Id == e.sender._old);
            self.ProjectVM().Division(_dvzn.Text);
            self.ProjectVM().DivisionCode(_dvzn.RefCode);
        }
        else {
            self.ProjectVM().Division('');
            self.ProjectVM().DivisionCode('');
        }
    };

    self.ProjectVM().DivisionId.subscribe(function (id) {
        if (self.ActivePage() === "EstimationE") {
            if (id !== undefined && id !== '') {
                var _divisionId = self.ProjectVM().DivisionId();
                $('#WorkCodeId').data("kendoDropDownList").dataSource.filter({ field: 'RefId', operator: 'eq', value: _divisionId });
                $('#WorkCodeId').data("kendoDropDownList").dataSource.read();
            }
        }   
    });

    self.BindWorkCodeDropDownList = function () {
        jQuery("#WorkCodeId").kendoDropDownList({
            "dataBound" : self.WorkCodeDropDownListDataBoundEvent,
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
            "cascadeFrom": "DivisionId",
            "cascadeFromField": "RefId"
        });
    };

    self.WorkCodeDropDownListDataBoundEvent = function (e) {
        e.preventDefault();
        if (self.ActivePage() === "EstimationE") {
            var _workCodeId = self.ProjectVM().WorkCodeId();
            var _workCode = self.ProjectVM().WorkCode();
            if (_workCodeId !== undefined && _workCodeId !== '' && _workCodeId !== null) {
                $('#WorkCodeId').data("kendoDropDownList").value(_workCodeId);
                //$('#WorkCodeId').data("kendoDropDownList").text(_workCode);
            }
            if (_workCode !== undefined && _workCode != null && _workCode !== '') {
                $('#WorkCodeId').data("kendoDropDownList").text(_workCode);
            }
        }
    };

    self.WorkCodeDropDownChangeEvent = function (e) {
        if (e.sender._old !== undefined && e.sender._old !== "") {
            var wc = jQuery("#WorkCodeId").data("kendoDropDownList").dataSource.data().find(f => f.Id === parseInt(e.sender._old));
            self.ProjectVM().WorkCodeDescription(wc.RefName);
            self.ProjectVM().WorkCode(wc.Text);
        }
        else {
            self.ProjectVM().WorkCodeDescription('');
            self.ProjectVM().WorkCode('');
        }
    };

    self.BindProjectTypeDropDownList = function () {
        jQuery("#ProjectTypeId").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": '/Authority/Project/GetMasterDataConfigValueByTypeAsDataSource?FilterType=ProjectType'
                    }
                },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Text", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---"
        });
    };

    self.BindWorkStatusDropDownList = function () {
        jQuery("#StatusId").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": '/Authority/Project/GetMasterDataConfigValueByTypeAsDataSource?FilterType=Work_Status'
                    }
                },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Text", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---"
        });
    };

    self.BindProjectApproverDropDownList = function () {
        jQuery("#ApproverId").kendoDropDownList({
            "change": self.ProjectApproverDropDownListChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": '/Authority/Project/GetApproverListAsDataSource?RefId=107'
                    }
                },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "RefName", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---"
        });
    };

    self.ProjectApproverDropDownListChangeEvent = function (e) {
        if (e.sender._old != undefined && e.sender._old != "") {
            var ap = jQuery("#ApproverId").data("kendoDropDownList").dataSource.data().find(f => f.Id == e.sender._old);
            self.ProjectVM().ProjectApprover(ap.RefName);
        }
        else {
            self.ProjectVM().ProjectApprover('');
        }
    };

    self.ProjectVM().BondTypeId.subscribe(function (val) {
        if (val !== undefined && val !== "") {
            var _BT = self.BondTypeDropDownList().find(x => x.Value === parseInt(val));
            self.ProjectVM().BondType(_BT.Text);
            self.ProjectVM().BondTypeCode(_BT.RefCode);
        }
        else {
            self.ProjectVM().BondType("CONTRACT BOND");
            self.ProjectVM().BondTypeCode("CB");
        }
    });

    self.SaveProjectPrincipleAcceptance = function () {
        var _Isvalid = $("#principle-form").validationEngine("validate", { validateNonVisibleFields: true });
        if (_Isvalid) {
            self.ProjectVM().ActionType("SAVE_PRINCIPLE");
            var _FY = $('#FinancialYearDropDownList').val(); 
            if (self.ActivePage() == "Estimation") {
                if (_FY === null || _FY === undefined || _FY === "") {
                    alertify.error("Please select Financial Year");
                    return false;
                }
                else {
                    self.ProjectVM().FinancialYear(_FY);
                }
            }
            
            var _projectId = self.ProjectVM().Id();
            if (parseInt(_projectId) > 0) {
                var _pr_approval_date = self.ProjectVM().PR_Approval_Date();
                if (_pr_approval_date != undefined && _pr_approval_date != '' && _pr_approval_date != null && typeof (_pr_approval_date) == 'string') {
                    self.ProjectVM().PR_Approval_Date(new Date(parseInt(_pr_approval_date.replace('/Date(', ''))));
                }
            }
            var formData = new FormData($("#principle-form").get(0));
            if (formData != null) {
                $.ajax({
                    url: '/Authority/Project/SaveProjectEstimationInfo',
                    type: "POST",
                    data: formData,
                    contentType: false,
                    enctype: 'multipart/form-data',
                    processData: false,
                    success: function (response) {
                        if (response !== null && response !== '') {
                            if (self.ActivePage() === "Estimation") {
                                self.ProjectVM().Id(response.Id);
                            }
                            alertify.success("Principle Acceptance info saved successfully.");
                        }
                        else {
                            alertify.error("Provider failed to save principle acceptance info, try again..");
                        }
                    }
                });
            }
        }
    };

    self.SaveProjectEstimationDetail = function () {
        var _Isvalid = $("#estimation-form").validationEngine("validate", { validateNonVisibleFields: true });
        if (_Isvalid) {
            self.ProjectVM().ActionType("SAVE_ESTIMATION");
            var _projectId = self.ProjectVM().Id();
            var flag = false;
            if (parseInt(_projectId) > 0) {
                flag = true;
                self.ProjectVM().ET_StatusId(1);
                var _est_approval_date = self.ProjectVM().EST_Approval_Date();
                if (_est_approval_date != undefined && _est_approval_date != '' && _est_approval_date != null && typeof (_est_approval_date) == 'string') {
                    self.ProjectVM().EST_Approval_Date(new Date(parseInt(_est_approval_date.replace('/Date(', ''))));
                }
            }

            if (flag) {
                var formData = new FormData($("#estimation-form").get(0));
                if (formData != null) {
                    $.ajax({
                        url: '/Authority/Project/SaveProjectEstimationInfo',
                        type: "POST",
                        data: formData,
                        contentType: false,
                        enctype: 'multipart/form-data',
                        processData: false,
                        success: function (response) {
                            if (response != null && response != '') {
                                alertify.success("Estimation detail saved successfully.");
                            }
                            else {
                                alertify.error("Provider failed to save estimation info, try again..");
                            }
                        }
                    });
                }
            }
            else {
                alertify.error("Please save principle acceptance early...");
            }
        }
    };

    self.GenerateProjectJobNo = function () {
        alert("GenerateProjectJobNo");
        var _projectId = self.ProjectVM().Id();
        //if (_projectId != undefined && _projectId != '' && _projectId > 0) {
        //    var _Isvalid = $("#etender-form").validationEngine("validate", { validateNonVisibleFields: true });
        //    if (_Isvalid) {
        //        self.ProjectVM().ActionType("SAVE_JOBNO");
        //        var _nit_approval_date = self.ProjectVM().NIT_Approval_Date();
        //        var _et_approval_date = self.ProjectVM().ET_Approval_Date();
        //        var _work_start_date = self.ProjectVM().WorkStartDate();
        //        var _work_end_date = self.ProjectVM().WorkEndDate();
        //        if (_nit_approval_date != undefined && _nit_approval_date != '' && _nit_approval_date != null && typeof (_nit_approval_date) == 'string') {
        //            self.ProjectVM().NIT_Approval_Date(new Date(parseInt(_nit_approval_date.replace('/Date(', ''))));
        //        }
        //        if (_et_approval_date != undefined && _et_approval_date != '' && _et_approval_date != null && typeof (_et_approval_date) == 'string') {
        //            self.ProjectVM().ET_Approval_Date(new Date(parseInt(_et_approval_date.replace('/Date(', ''))));
        //        }
        //        if (_work_start_date != undefined && _work_start_date != '' && _work_start_date != null && typeof (_work_start_date) == 'string') {
        //            self.ProjectVM().WorkStartDate(new Date(parseInt(_work_start_date.replace('/Date(', ''))));
        //        }
        //        if (_work_end_date != undefined && _work_end_date != '' && _work_end_date != null && typeof (_work_end_date) == 'string') {
        //            self.ProjectVM().WorkEndDate(new Date(parseInt(_work_end_date.replace('/Date(', ''))));
        //        }

        //        var formData = new FormData($("#etender-form").get(0));
        //        if (formData != null) {
        //            $.ajax({
        //                url: '/Authority/Project/SaveProjectEstimationInfo',
        //                type: "POST",
        //                data: formData,
        //                contentType: false,
        //                enctype: 'multipart/form-data',
        //                processData: false,
        //                success: function (response) {
        //                    if (response !== null && response !== '') {
        //                        alertify.success("NIT & E-Tender info saved successfully.");
        //                    }
        //                    else {
        //                        alertify.error("Provider failed to save info, try again..");
        //                    }
        //                }
        //            });
        //        }
        //    }
        //}
        //else {
        //    alertify.error("Please fill principle acceptance to proceed.");
        //}
    };

    self.SaveETenderNITInfo = function () {
        var _projectId = self.ProjectVM().Id();
        if (_projectId != undefined && _projectId != '' && _projectId > 0) {
            var _Isvalid = $("#etender-form").validationEngine("validate", { validateNonVisibleFields: true });
            if (_Isvalid) {
                self.ProjectVM().ActionType("SAVE_E_TENDER");
                var _nit_approval_date = self.ProjectVM().NIT_Approval_Date();
                var _et_approval_date = self.ProjectVM().ET_Approval_Date();
                var _work_start_date = self.ProjectVM().WorkStartDate();
                var _work_end_date = self.ProjectVM().WorkEndDate();
                if (_nit_approval_date != undefined && _nit_approval_date != '' && _nit_approval_date != null && typeof (_nit_approval_date) == 'string') {
                    self.ProjectVM().NIT_Approval_Date(new Date(parseInt(_nit_approval_date.replace('/Date(', ''))));
                }
                if (_et_approval_date != undefined && _et_approval_date != '' && _et_approval_date != null && typeof (_et_approval_date) == 'string') {
                    self.ProjectVM().ET_Approval_Date(new Date(parseInt(_et_approval_date.replace('/Date(', ''))));
                }
                if (_work_start_date != undefined && _work_start_date != '' && _work_start_date != null && typeof (_work_start_date) == 'string') {
                    self.ProjectVM().WorkStartDate(new Date(parseInt(_work_start_date.replace('/Date(', ''))));
                }
                if (_work_end_date != undefined && _work_end_date != '' && _work_end_date != null && typeof (_work_end_date) == 'string') {
                    self.ProjectVM().WorkEndDate(new Date(parseInt(_work_end_date.replace('/Date(', ''))));
                }

                var flag = self.ProjectVM().Is_ET_Invitation() === 'TRUE' ? 1 : 0; 
                //$("input[name='Is_ET_Invitation']").val(flag);

                var formData = new FormData($("#etender-form").get(0));
                if (formData != null) {
                    $.ajax({
                        url: '/Authority/Project/SaveProjectEstimationInfo',
                        type: "POST",
                        data: formData,
                        contentType: false,
                        enctype: 'multipart/form-data',
                        processData: false,
                        success: function (response) {
                            if (response !== null && response !== '') {
                                if (response.Message === "SUCCESS") {
                                    alertify.success("NIT & E-Tender info saved successfully.");
                                }
                                else if (response.Message === "EXIST") {
                                    alertify.error("This Job No is already exist, Job no can't be duplicate.");
                                }
                                else {
                                    alertify.error("Provider failed to save info, try again..");
                                }
                            }
                            else {
                                alertify.error("Provider failed to save info, try again..");
                            }
                        }
                    });
                }
            }
        }
        else {
            alertify.error("Please fill principle acceptance to proceed.");
        }
    };

    self.SaveProjectApproverInfo = function () {
        var _projectId = self.ProjectVM().Id();
        if (_projectId != undefined && _projectId != '' && _projectId > 0) {
            var _Isvalid = $("#submission-form-container").validationEngine("validate", { validateNonVisibleFields: true });
            if (_Isvalid) {
                self.ProjectVM().ActionType("SUBMIT_PROJECT");
                $.ajax({
                    url: "/Authority/Project/SaveProjectEstimationInfo",
                    type: "post",
                    data: ko.toJSON(self.ProjectVM),
                    contentType: "application/json",
                    success: function (response) {
                        if (response != null && response != '') {
                            alertify.success("Project Estimation Detail submitted successfully.");
                        }
                        else {
                            alertify.error("Provider failed to save info, try again..");
                        }
                    },
                    error: function (jqXHR, textStatus, errorThrown) {
                        alertify.error("Network Error! Try again later...");
                    }
                });
            }
        }
        else {
            alertify.error("Please fill Principle Acceptance to proceed..");
        }
    };

    self.SearchProjectWorkInfo = function () {
        $('#ProjectWorkInfoKendoGrid').data("kendoGrid").dataSource.read();
    };

    self.ProjectVM().Is_ET_Invitation.subscribe(function (data) {
        //alert(data);
    });

    self.BindProjectEstimationDetailById = function (id) {
        $.ajax({
            url: "/Authority/Project/GetProjectEstimationDetailById",
            type: "post",
            data: ko.toJSON({ Id: id }),
            contentType: "application/json",
            success: function (response) {
                $('#hdr_FinancialYear').val(response.FinancialYear);
                ko.mapping.fromJS(response, {}, self.ProjectVM);

                var etflag = response.Is_ET_Invitation == true ? "TRUE" : "FALSE";
                self.ProjectVM().Is_ET_Invitation(etflag);
                //jQuery('input:radio[name="rbtn-e-tender",value="TRUE"]').attr('checked', 'checked');
                //$("#rbtn-et-true").attr('checked', 'checked');
            },
            error: function (jqXHR, textStatus, errorThrown) {
                alertify.error("Network Error! Try again later...");
            }
        });
    };

    self.RejectProjectEstimation = function () {
        var _projectId = self.ProjectVM().Id();
        if (_projectId != undefined && _projectId != '' && _projectId > 0) {
            self.ProjectVM().ActionType("SAVE_STATUS");
            self.ProjectVM().ApproverStatusId(4);
            $.ajax({
                url: "/Authority/Project/SaveProjectEstimationInfo",
                type: "post",
                data: ko.toJSON(self.ProjectVM),
                contentType: "application/json",
                success: function (response) {
                    if (response != null && response != '') {
                        alertify.success("Project Estimation rejected successfully.");
                    }
                    else {
                        alertify.error("Provider failed to save info, try again..");
                    }
                },
                error: function (jqXHR, textStatus, errorThrown) {
                    alertify.error("Network Error! Try again later...");
                }
            });
        }
        else {
            //alertify.error("Please fill Principle Acceptance to proceed..");
        }
    };

    self.ApproveProjectEstimation = function () {
        var _projectId = self.ProjectVM().Id();
        if (_projectId != undefined && _projectId != '' && _projectId > 0) {
            self.ProjectVM().ActionType("SAVE_STATUS");
            self.ProjectVM().ApproverStatusId(1);
            $.ajax({
                url: "/Authority/Project/SaveProjectEstimationInfo",
                type: "post",
                data: ko.toJSON(self.ProjectVM),
                contentType: "application/json",
                success: function (response) {
                    if (response != null && response != '') {
                        alertify.success("Project Estimation approved successfully.");
                    }
                    else {
                        alertify.error("Provider failed to save info, try again..");
                    }
                },
                error: function (jqXHR, textStatus, errorThrown) {
                    alertify.error("Network Error! Try again later...");
                }
            });
        }
        else {
            //alertify.error("Please fill Principle Acceptance to proceed..");
        }
    };

    self.DownloadProjectEstimation = function () {
        window.location.href = "/Authority/Report/DownloadProjectEstimationSummary?id=" + self.ProjectVM().Id();
    };
};