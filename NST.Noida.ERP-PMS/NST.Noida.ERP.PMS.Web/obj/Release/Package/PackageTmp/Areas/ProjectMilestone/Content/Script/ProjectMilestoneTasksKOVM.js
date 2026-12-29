/// <reference path="../../../../scripts/knockout-3.4.2.js" />

//Project Task Model
var ProjectTask_Model = function (taskProjectId, mil_id, taskindex) {

    var self = this;
    self.tas_Id = ko.observable();
    self.tas_index = ko.observable('n' + taskindex);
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
    self.tas_mil_id = ko.observable(mil_id());
    self.tas_mil_name = ko.observable();
    self.tas_Image = ko.observable();
    self.IsVisible = ko.observable(true);
    self.data_Type = ko.observable('created');

    self.tas_status_name = ko.observable();
    self.tas_assignedTo_name = ko.observable();
}

var ProjectMilestoneTasksKOVM = function () {
    var self = this;
    self.taskStatus = ko.observableArray([]);
    self.ProjectTaskAssignedTo = ko.observableArray([]);
    self.ProjectTaskList_deleted = ko.observableArray([]);
    self.addMilestoneTask = function (data) {

        if (milestoneVM.projectId() != undefined && milestoneVM.projectId() > 0) {
            ko.utils.arrayForEach(milestoneVM.projectMilestones(), function (projMileStones) {
                if (projMileStones.mil_index() == data.mil_index()) {

                    var task_index = ((projMileStones.ProjectTasks().length != undefined && projMileStones.ProjectTasks().length != null) ? projMileStones.ProjectTasks().length : 0) + 1

                    projMileStones.ProjectTasks.push(new ProjectTask_Model(milestoneVM.projectId, data.mil_index, task_index));
                }
            });
        } else {
            //alertify.error("Create a project to proceed.").dismissOthers();
        }
    }


    self.removeMilestoneTask = function (data) {

        if (milestoneVM.projectMilestones().length > 0) {

            if (data.tas_Id() > 0) {

                if (data.data_Type() == 'updated') {

                    if (data.tas_mil_id() != undefined) {
                        alertify.confirm('Information!', 'Are you sure, you want to undo this task?', function () {
                            $.each(milestoneVM.projectOldMilestones, function (index, val) {
                                if (val.mil_Id == data.tas_mil_id()) {
                                    $.each(val.ProjectTasks, function (index_task, val_task) {
                                        if (val_task.tas_Id == data.tas_Id()) {

                                            ko.utils.arrayForEach(milestoneVM.projectMilestones(), function (item) {

                                                if (item.mil_Id() == data.tas_mil_id()) {
                                                    ko.utils.arrayForEach(item.ProjectTasks(), function (circleWList) {
                                                        if (circleWList.tas_Id() == data.tas_Id()) {
                                                            item.ProjectTasks.replace(data, ko.mapping.fromJS(val_task));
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
                            , function () {
                                // no
                            });
                    }

                } else if (data.IsVisible() == null) {

                    alertify.confirm('Information!', 'Are you want to delete this task?', function () {
                        if (milestoneVM.projectId() != undefined && milestoneVM.projectId() > 0) {
                            ko.utils.arrayForEach(milestoneVM.projectMilestones(), function (projMileStones) {
                                if (projMileStones.mil_Id() == data.tas_mil_id()) {
                                    data.data_Type('deleted');
                                }
                            });
                        }
                    }
                        , function () {
                            // no
                        });

                }


            } else {
                alertify.confirm('Information!', 'Are you sure, you want to undo this task?', function () {
                    if (milestoneVM.projectId() != undefined && milestoneVM.projectId() > 0) {
                        ko.utils.arrayForEach(milestoneVM.projectMilestones(), function (projMileStones) {
                            //if (projMileStones.mil_Id() == data.tas_mil_id()) {
                            projMileStones.ProjectTasks.remove(data);
                            //}
                        });

                    } else {
                        //alertify.error("Create a project to proceed.").dismissOthers();
                    }
                }
                    , function () {
                        // no
                    });
            }
        }


    }



    self.savetask = function (data) {

        if (milestoneVM.projectMilestones().length > 0) {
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
        }
    }



}