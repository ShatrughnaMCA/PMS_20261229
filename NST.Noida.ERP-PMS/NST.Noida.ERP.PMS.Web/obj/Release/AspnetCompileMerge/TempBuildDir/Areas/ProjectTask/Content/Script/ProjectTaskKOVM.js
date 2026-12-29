/// <reference path="../../../../scripts/knockout-3.4.2.js" />

//Project Task Model
var ProjectTask_Model = function (taskProjectId, taskindex) {

    var self = this;
    self.tas_Id = ko.observable();
    self.tas_index = ko.observable('n' + taskindex());
    self.tas_pro_ProjectId = ko.observable(taskProjectId());
    self.tas_Name = ko.observable('');
    self.tas_AssignedTo = ko.observable();
    self.tas_PlannedStartDate = ko.observable();
    self.tas_PlannedEndDate = ko.observable();
    self.tas_ActualStartDate = ko.observable();
    self.tas_ActualEndDate = ko.observable();
    self.tas_SytemCreatedDate = ko.observable();
    self.tas_LastModifiedDate = ko.observable();
    self.tas_AddedBy = ko.observable();
    self.tas_UpdatedBy = ko.observable();
    self.tas_IsActive = ko.observable();
    self.tas_Status = ko.observable();
    self.tas_mil_id = ko.observable();
    self.tas_mil_name = ko.observable();
    self.tas_Image = ko.observable();
    self.IsVisible = ko.observable(true);
    self.data_Type = ko.observable('created');

    self.tas_status_name = ko.observable();
    self.tas_assignedTo_name = ko.observable();
}

// function to replace data/item/object in Array
function Arrayfilter(projectTask) {

    if (projectTaskKOVM.ProjectTaskList_Old().length > 0) {

        ko.utils.arrayForEach(projectTaskKOVM.ProjectTaskList_Old(), function (projectTask_Old) {

            if (projectTask_Old.tas_Id() == projectTask.tas_Id()) {

                var unmapped = ko.mapping.toJS(projectTask_Old);// unmapped object form old array 
                var objprojectTaskOld = ko.mapping.fromJS(unmapped); // mapped or convert object to observable object
                projectTaskKOVM.ProjectTaskList.replace(projectTask, objprojectTaskOld); // replace that observable object in that array/list

            }
        });
    }
}

function checkValidation() {
    for (var i = 0; i < projectTaskKOVM.ProjectTaskList().length; i++) {
        var task = projectTaskKOVM.ProjectTaskList()[i];
        if (task.tas_Status() == undefined || task.tas_Name() == undefined || task.tas_AssignedTo() == undefined) {
            var gridR = $("#projectTaskGrid").data("kendoGrid");
            var dataSource = gridR.dataSource;
            var items = dataSource.data().length;
            var pageSize = dataSource.pageSize();
            var pageNum = parseInt((i + 1) / pageSize) + 1;
            dataSource.page(pageNum);
            return true;
        }
    }
    return false;
}

// Project Task View Model
var ProjectTaskKOVM = function () {

    var self = this;
    self.ProjectTaskList = ko.observableArray([]); // Updated data List
    self.ProjectTaskList_Old = ko.observableArray([]);// Old/Previous data List
    self.ProjectTaskList_deleted = ko.observableArray([]); //Deleted/Removed data List
    self.tas_pro_ProjectId_selected = ko.observable(); // Selected Project Id

    self.TotalProjectTaskList = ko.observableArray([]);// Insert data to send to server data List

    self.taskStatus = ko.observableArray([]);
    self.taskMilestone = ko.observableArray([]);
    self.taskMilestoneData = ko.observableArray([]);
    self.ProjectTaskAssignedTo = ko.observableArray([]);

    self.tas_project_index = ko.observable();
    self.task_projectId = ko.observable();

    // Get Project Task data on change of Project Dropdown
    //projectPMSPartialKOVM.selectedValue.subscribe(function (data) {
    //    $("#loader").show();
    //    self.task_projectId(data);
    //    if (data) {
    //        $("#ParentIDTask").val(data);
    //        self.load_ProjectTaskData(data);
    //        self.ProjectTaskList_deleted.removeAll();
    //    }
    //    else {
    //        self.load_ProjectTaskData('');
    //    }

    //}, this);

    self.load_ProjectTaskData = function (data) {
        if (data) {
            $.ajax({
                type: "GET",
                dataType: "json",
                contentType: 'application/json; charset=utf-8',
                url: api + 'ProjectTasks/GetProjectTasksByProjectId?projectId=' + data,
                //data: JSON.stringify({ projectId: data }),
                success: function (result) {
                    self.ProjectTaskList([]); // Empty Prevoius data/List
                    self.ProjectTaskList_Old([]); // Empty Prevoius data/List
                    self.tas_pro_ProjectId_selected(data);
                    self.tas_project_index(data);
                    self.taskMilestone([]);// Empty milestone List
                    self.load_TaskMilestone(result);
                    $("#loader").hide();
                }
            })
        }
        else {
            self.ProjectTaskList([]); // Empty Prevoius data/List
            self.ProjectTaskList_Old([]); // Empty Prevoius data/List
            self.tas_pro_ProjectId_selected([]);
            self.tas_project_index([]);
            self.taskMilestone([])// Empty milestone List
            $("#loader").hide();
        }

    }

    self.fileSelect = function (elemet, event) {
        var files = event.target.files;// FileList object
        // Loop through the FileList and render image files as thumbnails.
        for (var i = 0, f; f = files[i]; i++) {

            var reader = new FileReader();

            reader.onload = (function (theFile) {
                elemet.tas_Image(decodeURIComponent(theFile.name))
                return function (e) {
                };
            })(f);

        }
    };

    ko.observableArray.fn.pushAll = function (valuesToPush) {
        var underlyingArray = this();
        this.valueWillMutate();
        ko.utils.arrayPushAll(underlyingArray, valuesToPush);
        this.valueHasMutated();
        return this;
    };

    //Get Status
    self.load_Status = function () {
        $.ajax({
            type: "GET",
            dataType: "json",
            contentType: 'application/json; charset=UTF-8',
            url: api + 'General/GetStatusList',
            success: function (result) {
                self.taskStatus(result);
            }
        });
    }

    self.load_Status();

    //Get Project Task Assigned To
    self.load_AssignedTo = function () {

        $.ajax({
            type: "GET",
            dataType: "json",
            contentType: 'application/json; charset=UTF-8',
            url: api + 'General/GetConfigValuesListByTypeName?masterDataType=' + assignedTo_MasterType,
            success: function (assignedTo) {
                if (assignedTo != null && assignedTo.length > 0) {
                    self.ProjectTaskAssignedTo(assignedTo);
                } else {
                    alertify.error("please add assigned To.").dismissOthers();
                }
            }
        });
    }

    self.load_AssignedTo();

    //Get Project Milestone
    self.load_TaskMilestone = function (result) {

        $.ajax({
            type: "GET",
            dataType: "json",
            contentType: 'application/json; charset=UTF-8',
            url: api + 'ProjectMilestone/GetMilestonesListByProjectId?projectId=' + self.tas_pro_ProjectId_selected(),
            success: function (milestoneList) {
                if (milestoneList != null && milestoneList.length > 0) {
                    self.taskMilestone(milestoneList); // mapped/added to milestone array
                    if (result != null && result.length > 0) {
                        projectTaskHeadKOVM.disableButton(false);
                        ko.mapping.fromJS(result, {}, self.ProjectTaskList);//mapped data to list
                        ko.mapping.fromJS(result, {}, self.ProjectTaskList_Old);// mapped data to list
                    }
                    //else {
                    //    projectTaskHeadKOVM.disableButton(false);
                    //    alertify.error("no tasks found for this project").dismissOthers();
                    //}
                }
                //else {
                //    self.taskMilestone.removeAll();
                //    projectTaskHeadKOVM.disableButton(true);
                //    alertify.error("please add project milestone for this project").dismissOthers();
                //}
                $("#loader").hide();
            }
        });
    }


    //On Edit click
    self.savetask = function (data) {

        if (self.ProjectTaskList().length > 0) {
            if (data != null) {
                var flag = false;
                flag = !data.IsVisible();

                data.IsVisible(flag);// to handle visibility of input and label           

                if (data.tas_Id() > 0) {
                    data.data_Type('updated');
                } else {
                    data.data_Type('created');
                }
            }
        } /*else { alertify.error("No data found").dismissOthers(); }*/
    }

    //On cancel/Delete
    self.removeTask = function (data) {
        if (self.ProjectTaskList().length > 0) {

            if (data.tas_Id() > 0) {
                if (data.data_Type() == 'updated') {
                    data.data_Type(null);
                    Arrayfilter(data);

                } else if (data.IsVisible() == true) {
                    data.data_Type('deleted');
                    self.ProjectTaskList_deleted.push(data);
                }
            } else {
                self.ProjectTaskList.remove(data);
            }
            MoveToPreviousPage('projectTaskGrid');
        } /*else { alertify.error("No data found").dismissOthers(); }*/
    }

    //On Cancel [bottom]
    self.btnCancel = function () {
        window.location.href = "/";
    }

    //On Delete
    self.deletetTask = function (data) {

        if (self.ProjectTaskList().length > 0) {

            if (data.tas_Id() > 0) {
                data.data_Type('deleted');
                self.ProjectTaskList.remove(data);
                self.ProjectTaskList_deleted.push(data);
                MoveToPreviousPage('projectTaskGrid');
            }
        } /*else { alertify.error("No data found").dismissOthers(); }*/
    }

    // final Submit [bottom]
    self.btnSubmit = function () {

        //check validations
        var valid = $("#projectTaskFormID").validationEngine("validate", { validateNonVisibleFields: true });

        if (valid == true) {
            self.TotalProjectTaskList([]);
            $("#loader").show();

            //Re-check validation for un saved rows
            var reCheck = checkValidation();
            if (reCheck) {
                $('#ErrorMsg').validationEngine('showPrompt', 'Please fill all fields.', "updatePromptsPosition");
                $("#loader").hide();
                return;
            }

            self.TotalProjectTaskList.pushAll(self.ProjectTaskList());

            self.TotalProjectTaskList.remove(
                function (item) {
                    return item.data_Type() == null;
                }
            )

            self.TotalProjectTaskList.pushAll(self.ProjectTaskList_deleted());

            var data = ko.toJS(self.TotalProjectTaskList());
            $.each(data, function (index, item) {
                item.tas_PlannedStartDate = CorrectDate(item.tas_PlannedStartDate);
                item.tas_PlannedEndDate = CorrectDate(item.tas_PlannedEndDate);
                if (item.tas_ActualStartDate != null)
                    item.tas_ActualStartDate = CorrectDate(item.tas_ActualStartDate);
                if (item.tas_ActualEndDate != null)
                    item.tas_ActualEndDate = CorrectDate(item.tas_ActualEndDate);
            });

            if (self.TotalProjectTaskList().length > 0) {

                $.ajax({
                    type: "POST",
                    dataType: "json",
                    contentType: 'application/json; charset=UTF-8',
                    url: api + 'ProjectTasks/AddEditProjectTask',
                    data: ko.toJSON(data),
                    success: function (result) {
                        if (result == true) {
                            $("projectTaskFormID").submit();
                            self.load_ProjectTaskData(self.tas_pro_ProjectId_selected());
                            taskPartialViewKOVM.selectedValue(self.tas_pro_ProjectId_selected());
                            alertify.success("data saved successfully.").dismissOthers();
                        } else {
                            self.load_ProjectTaskData(self.tas_pro_ProjectId_selected());
                            $("#loader").hide();
                            alertify.success("Everything is upto date").dismissOthers();
                        }

                    },
                    error: function (textStatus, errorThrown) {
                        alertify.error("Something went wrong. Please contact ADMIN.").dismissOthers();
                        $("#loader").hide();
                    }
                });

            } else {
                $("#loader").hide();
                if (self.task_projectId()) {
                    alertify.success('Everything is already up to date.').dismissOthers();
                }
                else {
                    alertify.error("Create a project to proceed.").dismissOthers();
                }
            }

        } else {
            $("#projectTaskFormID").validationEngine();
        }


    }
}