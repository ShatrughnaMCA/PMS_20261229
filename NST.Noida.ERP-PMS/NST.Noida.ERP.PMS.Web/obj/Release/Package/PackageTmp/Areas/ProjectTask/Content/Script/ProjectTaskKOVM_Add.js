var ProjectTaskHeadKOVM = function () {
    var self = this;
    self.disableButton = ko.observable(false);

    self.addTask = function () {

        if (projectTaskKOVM.tas_pro_ProjectId_selected() > 0) {

            projectTaskKOVM.tas_project_index(parseInt(projectTaskKOVM.tas_project_index()) + 1);
            projectTaskKOVM.ProjectTaskList.push(new ProjectTask_Model(projectTaskKOVM.tas_pro_ProjectId_selected, projectTaskKOVM.tas_project_index));
            MoveToLastPage('projectTaskGrid');

        } else {
            alertify.error("Create a project to proceed.").dismissOthers();
        }
    }
}   