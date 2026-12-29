var UserInfoPrototype = function () {
    var self = this;
    self.UserRefId = ko.observable();
    self.UserName = ko.observable();
    self.Password = ko.observable();
    self.NewPassward = ko.observable();
    self.ConfirmPassword = ko.observable();
    self.FirstName = ko.observable();
    self.MiddleName = ko.observable();
    self.LastName = ko.observable();
    self.FullName = ko.observable();
    self.MobileNo = ko.observable();
    self.Email = ko.observable();
    self.RoleTypeId = ko.observable();
    self.RoleType = ko.observable();
    self.ApplicationId = ko.observable();
    self.Application = ko.observable();
    self.DepartmentId = ko.observable();
    self.Department = ko.observable();

    self.ActionType = ko.observable();
    self.FilterType = ko.observable();
}

var UserInfoVVM = function () {
    var self = this;
    self.UserInfoVM = ko.observable(new UserInfoPrototype());
    self.ActivePage = ko.observable();
    self.UsersAppRoleList = ko.observableArray([]);

    self.IsApplicationRole = ko.observable(false);

    self.InitializeUserInfoPage = function () {
        self.ActivePage("UserInfo");
        self.BindUsersComboBox();
    }
    self.InitializeChangePasswordPage = function () {
        self.ActivePage("ChangePassword");
    }

    self.BindUsersComboBox = function () {
        jQuery("#UserNameComboBox").kendoComboBox({
            "change": self.UserNameComboBoxChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Authority/Setup/GetUserInfoAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "UserName",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "dataValueField": "UserRefId",
            "placeholder": "--select user--",
            "template": "<span>#: data.UserName # </span><span>[#: data.FullName #]</span>",
        });
    };

    self.UserNameComboBoxChangeEvent = function (e) {
        var _UserRefId = e.sender._old;

        if (_UserRefId != "" && _UserRefId != undefined) {
            var wc = e.sender.dataSource.data().find(f => f.UserRefId == _UserRefId);
            self.UserInfoVM().UserName(wc.UserName);
            self.UserInfoVM().FullName(wc.FullName);
            self.UserInfoVM().MobileNo(wc.MobileNo);

            $.ajax({
                url: "/Authority/Setup/GetUsersApplicationRoleDetail?UserRefId=" + _UserRefId,
                type: "post",
                data: ko.toJSON(_vvm.UserInfoVM()),
                contentType: "application/json",
                success: function (response) {
                    if (response != null) {
                        self.UsersAppRoleList(response);
                    }
                    else {
                        alertify.error("Provider failed to save data. Try again later..");
                    }
                },
                error: function (jqXHR, textStatus, errorThrown) {
                    alertify.error("Network Error! Try again later...");
                }
            });

            self.IsApplicationRole(true);
        }
        else {
            self.UserInfoVM().UserName('');
            self.UserInfoVM().FullName('');
            self.UserInfoVM().MobileNo('');

            self.UsersAppRoleList([]);
            self.IsApplicationRole(false);
        }
    }

    self.ChangeUserPassword = function () {
        var _Isvalid = $("#user-info-container").validationEngine("validate", { validateNonVisibleFields: true });
        if (_Isvalid) {
            if (self.UserInfoVM().NewPassward() != self.UserInfoVM().ConfirmPassword()) {
                alertify.error("new password mismatch.");
                return false;
            }
            else {
                $.ajax({
                    url: "/Authority/Setup/SaveUserInfoDetail?UserName=" + self.UserInfoVM().UserName(),
                    type: "post",
                    data: ko.toJSON(_vvm.UserInfoVM()),
                    contentType: "application/json",
                    success: function (response) {
                        if (response != null) {
                            alertify.alert('Password Change', 'Password saved successfully!', function () { window.location.reload(true); });
                        }
                        else {
                            alertify.error("Provider failed to save data. Try again later..");
                        }
                    },
                    error: function (jqXHR, textStatus, errorThrown) {
                        alertify.error("Network Error! Try again later...");
                    }
                });
            }
            
        }

    }
}