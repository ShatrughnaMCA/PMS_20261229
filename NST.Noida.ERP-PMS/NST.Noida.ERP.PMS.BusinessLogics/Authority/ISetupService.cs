using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Kendo.Mvc.UI;
using NST.Noida.ERP.PMS.Models;
using NST.Noida.ERP.PMS.Models.Common;

namespace NST.Noida.ERP.PMS.BusinessLogics
{
    public interface ISetupService
    {
        DataSourceResult GetConfigMasterDataAsDataSource(DataSourceRequest request, SearchParameterVM model);
        DataSourceResult GetPartyMasterDataAsDataSource(DataSourceRequest request, SearchParameterVM model);
        DataSourceResult GetWorkcodeDataAsDataSource(DataSourceRequest request, SearchParameterVM model);
        DataSourceResult GetWorkcodeTypeAsDataSource(DataSourceRequest request, SearchParameterVM model);
        USP_UserInformationVM SaveUserInfoDetail(USP_UserInformationVM model);
        DataSourceResult GetAdminApprovalRightAsDataSource(DataSourceRequest request, AdminApprovalRightVM model);
        AdminApprovalRightVM GetAdminApprovalRightById(AdminApprovalRightVM model);
        ActionResponseViewModel SaveAdminApprovalRight(List<AdminApprovalRightVM> list);
        DataSourceResult GetPartyInfoListAsDataSource(DataSourceRequest request, PartyInfoViewModel model);
        PartyInfoViewModel SavePartyInfoDetail(PartyInfoViewModel model);
        PartyInfoViewModel GetPartyInfoDetailByPartyId(PartyInfoViewModel model);
    }
}
