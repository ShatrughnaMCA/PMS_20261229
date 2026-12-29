var AllProjectRemarkKOVM = function () {
    self.AllProjectRemarks = ko.observableArray([]);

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
}