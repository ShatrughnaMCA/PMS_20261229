var ClosurePrototype = function () {
    var self = this;
    self.pro_ProjectId = ko.observable();
    self.pro_status = ko.observable(1);
    self.pro_ClosureAmount = ko.observable();
    self.pro_ClosureDate = ko.observable();
    self.Bond_ClosureDate = ko.observable();
    self.pro_CBAmount = ko.observable();
    self.pro_VariationAmount = ko.observable();
    self.pro_Remarks = ko.observable();
    self.pro_Closure_ApprovedBy = ko.observable();
    self.pro_Closure_ApproveDate = ko.observable();
    self.pro_Closure_ApprovedFlag = ko.observable();
    self.pro_Closure_ApproverRemark = ko.observable();
    self.ApprovedBy = ko.observable();
    self.ApproveDate = ko.observable();
    self.ApprovedFlag = ko.observable();
    self.Remark = ko.observable();
    self.TabMenuId = ko.observable();
    self.Is_Draft = ko.observable(false);

    self.pro_Closure_ActualCompletionDate = ko.observable();
    self.pro_Closure_PanaltyTimeExtention = ko.observable();
    self.pro_Closure_DefaultMemo = ko.observable();
    self.pro_Closure_AnyOtherRecovery = ko.observable();
    self.pro_Closure_JuniorManager = ko.observable();
    self.pro_Closure_Manager = ko.observable();
    self.pro_Closure_SeniorManager = ko.observable();
    self.pro_Closure_SecurityWithHeldAmount = ko.observable();

    self.pro_Project_Milestone = ko.observable();
}

//View model
var ProjectClosureVVM = function () {
    var self = this;
    self.ClosureVM = ko.observable(new ClosurePrototype());

    self.ProjectClosureStatus = ko.observable(1);//1-Open, 3-Closed

    self.pro_ProjectId = ko.observable();

    self.StatusDropDownList = ko.observableArray([
        { 'Text': 'Open', 'Value': 1 },
        { 'Text': 'Closed', 'Value': 3 }
    ]);


    self.InitializeClosureBasicInfo = function () {


    }
    

    self.CancelClosureAction = function () {
        window.location.href = "/Authority/Project/ManageProject";
    }

    self.SubmitClosureDetail = function () {
        $("#loader").show();
        self.ClosureVM().Is_Draft(false);
        var _closureProjectId = $('#NewProjectId').val();
        if (_closureProjectId != undefined && _closureProjectId != '') {
            var closureForm = $("#closure-form-container").validationEngine('validate', { validateNonVisibleFields: false });
            if (closureForm) {
                self.pro_ProjectId(_closureProjectId);
                self.ClosureVM().pro_ProjectId(_closureProjectId);
                var varamt = parseFloat(self.ClosureVM().pro_VariationAmount());
                var flgvarAmt = false;
                var varCBamount = parseFloat(self.ClosureVM().pro_CBAmount());
                var flgvarCBamount = false;
                if (varamt == null || varamt == '' || varamt == 'undefined' || isNaN(varamt)) //parseFloat(varamt) == 'NaN')
                {
                    self.ClosureVM().pro_VariationAmount(0);
                    flgvarAmt = true;
                }
                if (varCBamount == null || varCBamount == '' || varCBamount == 'undefined' || isNaN(varCBamount))//parseFloat(varCBamount) == 'NaN') 
                {
                    self.ClosureVM().pro_CBAmount(0);
                    flgvarCBamount = true;
                }

                var OriginalAmt = parseFloat(self.ClosureVM().pro_VariationAmount()) + self.ClosureVM().pro_CBAmount();
                if (flgvarAmt == true) { self.ClosureVM().pro_VariationAmount(''); }
                if (flgvarCBamount == true) { self.ClosureVM().pro_CBAmount('') }

                if (parseFloat(self.ClosureVM().pro_ClosureAmount()) > OriginalAmt) {
                    alertify.error("Closure Amount should be less than or equal to the sum of CB Amount and Variation Amount.");
                    $("#loader").hide();
                }
                self.ClosureVM().TabMenuId(ProjectClosure);

                $.ajax({
                    type: "POST",
                    url: "/Authority/Project/SaveProjectClosureDetail",
                    data: ko.toJSON(self.ClosureVM()),
                    contentType: "application/json",
                    success: function (data) {
                        if (data) {
                            $("#loader").hide();
                            alertify.success("Closure Successfully Updated").dismissOthers();

                            // new line
                            //$('#SelectClosureApproverPopUp').modal('hide');
                            window.location.href = "/Authority/Project/Manage";
                            // new line
                        }
                        else {
                            $("#loader").hide();
                            alertify.error("Network Error! Try again later.....").dismissOthers();
                        }
                    },
                });
            }
            else {
                $("#loader").hide();
            }
        }
        else {
            $("#loader").hide();
            alertify.error("Create a project to proceed.");
        }
    }

    //self.SubmitClosureDetail = function () {
    //    $("#loader").show();
    //    self.ClosureVM().Is_Draft(false);
    //    if (self.pro_ProjectId()) {

    //        var closureForm = $("#closure-form-container").validationEngine('validate', { validateNonVisibleFields: false });
    //        if (closureForm) {

    //            self.ClosureVM().pro_ProjectId(self.pro_ProjectId);

    //            //Date.prototype.toJSON = function () {
    //            //    return moment(this).format();
    //            //}

    //            var varamt = parseFloat(self.ClosureVM().pro_VariationAmount());
    //            var flgvarAmt = false;
    //            var varCBamount = parseFloat(self.ClosureVM().pro_CBAmount());
    //            var flgvarCBamount = false;
    //            if (varamt == null || varamt == '' || varamt == 'undefined' || isNaN(varamt)) //parseFloat(varamt) == 'NaN')
    //            {
    //                self.ClosureVM().pro_VariationAmount(0);
    //                flgvarAmt = true;
    //            }
    //            if (varCBamount == null || varCBamount == '' || varCBamount == 'undefined' || isNaN(varCBamount))//parseFloat(varCBamount) == 'NaN') 
    //            {
    //                self.ClosureVM().pro_CBAmount(0);
    //                flgvarCBamount = true;
    //            }
    //            var OriginalAmt = parseFloat(self.ClosureVM().pro_VariationAmount()) + self.ClosureVM().pro_CBAmount();

    //            if (flgvarAmt == true) { self.ClosureVM().pro_VariationAmount(''); }
    //            if (flgvarCBamount == true) { self.ClosureVM().pro_CBAmount('') }

    //            if (parseFloat(self.ClosureVM().pro_ClosureAmount()) > OriginalAmt) {
    //                alertify.error("Closure Amount should be less than or equal to the sum of CB Amount and Variation Amount.");
    //                $("#loader").hide();
    //            }
    //            self.ClosureVM().TabMenuId(ProjectClosure);

    //            $.ajax({
    //                type: "POST",
    //                url: "/Authority/Project/SaveProjectClosureDetail",
    //                data: ko.toJSON(self.ClosureVM()),
    //                contentType: "application/json",
    //                success: function (data) {
    //                    if (data) {

    //                        if (self.pro_ProjectId() != undefined && self.pro_ProjectId() != 0 && self.pro_ProjectId() != "" && self.pro_ProjectId() != null) {
    //                            projectVM.GetDataForButton(self.pro_ProjectId());
    //                        }

    //                        $("#loader").hide();
    //                        alertify.success("Closure Successfully Updated").dismissOthers();

    //                        // new line
    //                        $('#SelectClosureApproverPopUp').modal('hide');
    //                        window.location.href = "/Authority/Project/ManageProject";
    //                        // new line
    //                    }
    //                    else {
    //                        $("#loader").hide();
    //                        alertify.error("Network Error! Try again later.....").dismissOthers();
    //                    }
    //                },
    //            });
    //        }
    //        else {
    //            $("#loader").hide();
    //        }
    //    }
    //    else {
    //        $("#loader").hide();
    //        alertify.error("Create a project to proceed.");
    //    }
    //}

    self.GetClosureDetailByProjectId = function (projectId) {
        $("#loader").show();
        $.ajax({
            type: "GET",
            dataType: "Json",
            url: '/Authority/Project/GetProjectClosureDetailById/?pro_ProjectId=' + projectId,
            contentType: "application/json",
            beforeSend: function () {
                $('#loader').show();
            },
            complete: function () {
                $("#loader").hide();
            },
            success: function (response) {
                ko.mapping.fromJS(response, {}, self.ClosureVM);
                $("#loader").hide();
            },
            error: function (textStatus, errorThrown) {
                $("#loader").hide();
                alertify.error("Network Error! Try again later....").dismissOthers();
            }
        });
    }

    self.CheckClosureAmount = function (obj, event) {

        if (event.originalEvent) { //user changed

            var varamt = parseFloat(self.ClosureVM().pro_VariationAmount()); var flgvarAmt = false;
            var varCBamount = parseFloat(self.ClosureVM().pro_CBAmount()); var flgvarCBamount = false;

            varamt = parseFloat(self.ClosureVM().pro_VariationAmount());
            varCBamount = parseFloat(self.ClosureVM().pro_CBAmount());
            if (varamt == null || varamt == '' || varamt == 'undefined' || isNaN(varamt)) //parseFloat(varamt) == 'NaN')
            {
                self.ClosureVM().pro_VariationAmount(0); flgvarAmt = true;
            }


            if (varCBamount == null || varCBamount == '' || varCBamount == 'undefined' || isNaN(varCBamount))//parseFloat(varCBamount) == 'NaN') 
            {
                self.ClosureVM().pro_CBAmount(0); flgvarCBamount = true;
            }

            var OriginalAmt = parseFloat(self.ClosureVM().pro_VariationAmount()) + self.ClosureVM().pro_CBAmount();

            if (flgvarAmt == true) { self.ClosureVM().pro_VariationAmount(''); }
            if (flgvarCBamount == true) { self.ClosureVM().pro_CBAmount('') }

            if (parseFloat(self.ClosureVM().pro_ClosureAmount()) > OriginalAmt) {
                alertify.error("Closure Amount should be less than or equal to the sum of CB Amount and Variation Amount.");
            } else { // program changed

            }
        }

    }
}