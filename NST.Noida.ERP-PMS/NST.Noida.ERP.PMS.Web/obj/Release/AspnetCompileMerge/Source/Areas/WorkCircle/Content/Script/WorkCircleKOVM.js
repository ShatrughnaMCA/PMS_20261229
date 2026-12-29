var WorkCircleDetails = function (data) {
    var self = this;
    self.CircleCodeUID = ko.observable();
    self.WorkCircleCode = ko.observable();
    self.SectorID = ko.observable();
    self.BlockID = ko.observableArray();
    self.isVisible = ko.observable(data);
    self.IsVillage = ko.observable(false);
    self.VillageID = ko.observable();
    self.IsActive = ko.observable();

    self.BlockList = ko.observable();
    self.IsFirstRow = ko.observable();
    self.SectorName = ko.observable();
    self.BlockName = ko.observable();
    self.IsVillageName = ko.observable();
}

var WorkCircleMaster = function () {
    var self = this;
    self.WorkCircleCode = ko.observable();
    self.WorkCircle = ko.observable();
    self.ProjectCategory = ko.observable();
    self.ProjectType = ko.observable();
    self.isVisible = ko.observable();
    self.IsActive = ko.observable();

    self.ProjectCategoryName = ko.observable();
    self.ProjectTypeName = ko.observable();
}

var WorkCircleVM = function () {
    var self = this;
    self.workcirclemaster = ko.observable(new WorkCircleMaster());
    self.workcircledetailslist = ko.observableArray([]);
    self.workcircledetailslist.push(new WorkCircleDetails(false));
    self.isVisible = ko.observable();
}

function Arrayfilter(projectWorkCircle) {

    if (workCircleKOVM.workCircleMasterVMList_Old().length > 0) {

        ko.utils.arrayForEach(workCircleKOVM.workCircleMasterVMList_Old(), function (projectWorkCircle_Old) {

            if (projectWorkCircle_Old.workcirclemaster.WorkCircleCode() == projectWorkCircle.workcirclemaster.WorkCircleCode()) {

                var unmapped = ko.mapping.toJS(projectWorkCircle_Old);// unmapped object form old array 
                var objprojectWorkOld = ko.mapping.fromJS(unmapped); // mapped or convert object to observable object
                workCircleKOVM.workCircleMasterVMList.replace(projectWorkCircle, objprojectWorkOld); // replace that observable object in that array/list

            }
        });
    }
}

function ArrayfilterSector(projectWorkCircle) {

    if (workCircleKOVM.workCircleMasterVMList_Old().length > 0) {

        ko.utils.arrayForEach(workCircleKOVM.workCircleMasterVMList_Old(), function (projectWorkCircle_Old) {

            if (projectWorkCircle_Old.workcirclemaster.WorkCircleCode() == projectWorkCircle.WorkCircleCode()) {

                ko.utils.arrayForEach(projectWorkCircle_Old.workcircledetailslist(), function (Worklist) {
                    if (Worklist.CircleCodeUID() == projectWorkCircle.CircleCodeUID()) {
                        var unmapped = ko.mapping.toJS(Worklist);// unmapped object form old array 
                        var objprojectWorkOld = ko.mapping.fromJS(unmapped); // mapped or convert object to observable object

                        ko.utils.arrayForEach(workCircleKOVM.workCircleMasterVMList(), function (circleList) {

                            if (circleList.workcirclemaster.WorkCircleCode() == projectWorkCircle.WorkCircleCode()) {
                                ko.utils.arrayForEach(circleList.workcircledetailslist(), function (circleWList) {
                                    if (circleWList.CircleCodeUID() == projectWorkCircle.CircleCodeUID()) {
                                        circleList.workcircledetailslist.replace(projectWorkCircle, objprojectWorkOld);
                                        return true;
                                    }
                                });
                            }
                        })
                    }
                });
            }
        });
    }
}


var WorkCircleKOVM = function () {

    var self = this;
    self.SectorArray = ko.observableArray();
    self.BlockArray = ko.observableArray();
    self.VillageArray = ko.observableArray();

    self.ProjectCatList = ko.observableArray([]);
    self.ProjectTypeList = ko.observableArray([]);
    self.workCircleMasterVMList = ko.observableArray([]);
    self.workCircleMasterVMList_Old = ko.observableArray([]);
    self.workCircleMasterVMList_Deleted = ko.observableArray([]);

    self.workCircleDetailsList_Deleted = ko.observableArray([]);
    self.workCircle_ResultMessage = ko.observableArray([]);

    self.visible = ko.observable(false);
    self.WorkCircleVM = ko.observable(new WorkCircleVM());

    self.workCircleDeletedArray = ko.observableArray([]);
    self.OldWorkCircleDetails = ko.observableArray([]);

    self.getBlockDropDownData = function (data) {
        $.ajax({
            type: "GET",
            dataType: "Json",
            url: apiUrlLMS + 'General/GetAllBlocks',
            success: function (response) {
                ko.mapping.fromJS(response, {}, self.BlockArray);
                self.getVillageDropDownData(data);
            }
        });
    }

    self.getVillageDropDownData = function (data) {

        $.ajax({
            type: "GET",
            dataType: "Json",
            contentType: 'application/json;',
            url: APIUrl + 'General/GetConfigValuesListByTypeName?masterDataType=' + 'Project_Village',
            success: function (response) {
                if (response != null) {
                    ko.mapping.fromJS(response, {}, self.VillageArray);
                    if (data != null) {
                        ko.mapping.fromJS(data, {}, self.workCircleMasterVMList);
                        ko.mapping.fromJS(data, {}, self.workCircleMasterVMList_Old);
                    }
                    $("#loader").hide();
                } else { $("#loader").hide(); }
            }
        });
    }

    self.getSectorDropDownData = function (data) {
        $.ajax({
            type: "GET",
            dataType: "Json",
            url: apiUrlLMS + 'General/GetAllSectors',
            success: function (response) {
                self.getBlockDropDownData(data);
                ko.mapping.fromJS(response, {}, self.SectorArray);
            }
        });
    }

    self.loadProjectTypeList = function () {
        $.ajax({
            type: "GET",
            dataType: "Json",
            contentType: 'application/json;',
            url: APIUrl + 'General/GetConfigValuesListByTypeName?masterDataType=' + 'ProjectType',
            success: function (response) {
                ko.mapping.fromJS(response, {}, self.ProjectTypeList);
            }
        });
    }
    self.loadProjectTypeList();

    self.loadProjectCatList = function () {
        $.ajax({
            type: "GET",
            dataType: "Json",
            contentType: 'application/json;',
            url: APIUrl + 'General/GetConfigValuesListByTypeName?masterDataType=' + 'Category',
            success: function (response) {
                ko.mapping.fromJS(response, {}, self.ProjectCatList);
            }
        });
    }
    self.loadProjectCatList();

    self.GetData = function () {
        $.ajax({
            type: "GET",
            dataType: "Json",
            url: APIUrl + 'WorkCircle/GetAllWorkCodeData',
            success: function (response) {
                if (response != null) {
                    ko.mapping.fromJS(response, {}, wc);
                } else {
                    alertify.error("There is no Work Circle.").dismissOthers();
                    window.location.href = '/';
                }
            },
            error: function (textStatus, errorThrown) {
                alertify.error("Something went wrong. Please contact ADMIN.").dismissOthers();
            }
        });
    }

    self.GetWorkCircleData = function () {
        $("#loader").show();
        $.ajax({
            type: "GET",
            dataType: "Json",
            url: APIUrl + 'WorkCircle/GetAllWorkCodeData',
            success: function (response) {
                if (response != null) {

                } else {
                    $("#loader").hide();
                }
                self.getSectorDropDownData(response);

            },
            error: function (objAjaxRequest, strError) {
                var respText = objAjaxRequest.responseText;
                $("#loader").hide();
            }
        });
    }

    self.btnCancel = function () {
        history.back(-1);
    }

    //self.IsVillage.subscribe(function (data) {
    //    alert("in");
    //});

    self.editWorkCircle = function (workCircle) {
        workCircle.workcirclemaster.isVisible(true);
    }

    self.editWorkCircleDetails = function (workCircledetails) {
        workCircledetails.isVisible(true);
    }

    self.clearWorkCircle = function (workCircle) {
        alertify.confirm('Information!', 'Are you want to undo all the changes for this record?', function () {
            Arrayfilter(workCircle);
        }
            , function () {
                // no
            });
    }

    self.addWorkCircle_Grid = function (data) {
        if (data != null) {
            if (data.WorkCircleCode() != null) {
                ko.utils.arrayForEach(workCircleKOVM.workCircleMasterVMList(), function (circle) {
                    if (circle.workcirclemaster.WorkCircleCode() == data.WorkCircleCode()) {
                        circle.workcircledetailslist.push({
                            CircleCodeUID: ko.observable(0),
                            WorkCircleCode: ko.observable(data.WorkCircleCode()),
                            SectorID: ko.observable(),
                            BlockID: ko.observableArray(),
                            SectorName: ko.observable(),
                            BlockName: ko.observable(),
                            isVisible: ko.observable(true),
                            BlockList: ko.observable(),
                            IsFirstRow: ko.observable(false),
                            IsVillage: ko.observable(false),
                            VillageID: ko.observable(),
                            IsActive: ko.observable(true),
                            IsVillageName: ko.observable()
                        });
                    }
                });
            }
        }
    }

    self.removeWorkCircle_Grid = function (data) {
        alertify.confirm('Information!', 'Are you want to delete this work circle?', function () {
            if (workCircleKOVM.workCircleMasterVMList().length > 0) {
                data.workcirclemaster.IsActive(false);
            }
        }
            , function () {
                // no
            });
    }

    self.addWorkCircle = function () {
        self.WorkCircleVM().workcircledetailslist.push(new WorkCircleDetails(true));
    }

    self.removeWorkCircle = function (row) {
        self.WorkCircleVM().workcircledetailslist.remove(row);
    }

    self.removeWorkCircleDetails_Grid = function (row) {
        if (workCircleKOVM.workCircleMasterVMList().length > 0) {
            ko.utils.arrayForEach(workCircleKOVM.workCircleMasterVMList(), function (circle) {
                if (circle.workcirclemaster.WorkCircleCode() == row.WorkCircleCode()) {
                    if (circle.workcircledetailslist().length > 1) {
                        alertify.confirm('Information!', 'Are you want to delete this record?', function () {
                            circle.workcircledetailslist.remove(row);
                            self.workCircleDetailsList_Deleted.push(row);
                        }
                            , function () {
                                // no
                            });
                    } else {
                        alertify.error("you cannot delete record if there is only one record.");
                    }
                }
            });
        }
    }

    self.clearCircleDetails_Grid = function (data) {
        if (data.CircleCodeUID() > 0) {
            alertify.confirm('Information!', 'Are you want to undo all the changes for this record?', function () {
                ArrayfilterSector(data);
            }
                , function () {
                    // no
                });
        } else {

            self.removeWorkCircleDetails_Grid(data);
        }
    }

    self.TaskCollapsed = function (data) {
        var result = false;
        var coll = data.IsTaskCollapsable();
        if (coll == false) { result = true; }

        data.IsTaskCollapsable(result);
    }

    self.UpdateData = function () {
        $("#loader").show();
        var data = [];

        if ($("#WorkCircleGrid").validationEngine('validate', { validateNonVisibleFields: true })) {
            $.each(workCircleKOVM.workCircleMasterVMList(), function (index, val) {
                var flag = false;

                if (val.workcirclemaster.isVisible() || !val.workcirclemaster.IsActive()) {
                    flag = true;
                }

                if (!flag) {
                    $.each(val.workcircledetailslist(), function (index_det, val_det) {
                        if (val_det.isVisible()) {
                            flag = true;
                        }
                    });
                }

                if (!flag) {
                    $.each(workCircleKOVM.workCircleDetailsList_Deleted(), function (index_circle, val_circle) {
                        if (val_circle.WorkCircleCode() == val.workcirclemaster.WorkCircleCode()) {
                            if (flag != true) { flag = true; }
                        }
                    });
                }

                if (flag) { data.push(val); }
            })
            SaveWorkCircle(data);
        }
        else {
            $("#WorkCircleGrid").validationEngine({});
            $("#loader").hide();
        }
    }

    self.SaveData = function () {
        $("#loader").show();
        var data = [];
        if ($("#WorkCircleInputs").validationEngine('validate', { validateNonVisibleFields: true })) {

            $.ajax({
                dataType: 'json',
                type: 'Post',
                contentType: 'application/json',
                data: ko.toJSON(workCircleKOVM.WorkCircleVM()),
                url: APIUrl + "WorkCircle/AddWorkCircle",
                success: function (data) {
                    if (data != null) {
                        if (data == true) {
                            alertify.success("Data saved successfully.").dismissOthers();
                            self.GetWorkCircleData();
                            self.loadProjectTypeList();
                            self.loadProjectCatList();
                            window.location.href = "/WorkCircle/WorkCircleMaster/AddWorkCircle";
                        }
                        else {
                            //alertify.error("This Work Circle / Division having project category & type is already exists.").dismissOthers();
                            alertify.error("This Work Circle / Division is already exists.").dismissOthers();
                        }
                    }
                    else {
                        alertify.error("Something went wrong contact admin.").dismissOthers();
                    }
                    $("#loader").hide();
                },
                error: function (objAjaxRequest, strError) {
                    var respText = objAjaxRequest.responseText;
                    $("#loader").hide();
                }
            });
        }
        else {
            $("#WorkCircleInputs").validationEngine({});
            $("#loader").hide();
        }
    }

    function SaveWorkCircle(data) {
        if (data != null && data.length > 0) {
            $.ajax({
                dataType: 'json',
                type: 'Post',
                contentType: 'application/json',
                data: ko.toJSON(data),
                url: APIUrl + "WorkCircle/SaveWorkCircleDetails",
                success: function (data) {
                    if (data != null) {
                        ko.mapping.fromJS(data, {}, self.workCircle_ResultMessage);
                        alertify.success("Data saved successfully.").dismissOthers();
                        $("#ResultModal").modal('show');
                        self.GetWorkCircleData();
                    }
                    else {
                        alertify.error("Something went wrong contact admin.").dismissOthers();
                    }
                    $("#loader").hide();
                },
                error: function (objAjaxRequest, strError) {
                    var respText = objAjaxRequest.responseText;
                    $("#loader").hide();
                }
            });
        } else { $("#loader").hide(); }
    }

}

