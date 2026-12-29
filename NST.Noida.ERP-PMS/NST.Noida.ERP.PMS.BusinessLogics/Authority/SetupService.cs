using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Kendo.Mvc.UI;
using NST.Noida.ERP.PMS.DataAccess;
using NST.Noida.ERP.PMS.Models;
using NST.Noida.ERP.PMS.Models.Common;

namespace NST.Noida.ERP.PMS.BusinessLogics
{
    public class SetupService : ISetupService
    {
        ISetupRepository _setupRepository;
        public SetupService()
        {
            _setupRepository = new SetupRepository();
        }

        public DataSourceResult GetAdminApprovalRightAsDataSource(DataSourceRequest request, AdminApprovalRightVM model)
        {
            return _setupRepository.GetAdminApprovalRightAsDataSource(request, model);
        }

        public AdminApprovalRightVM GetAdminApprovalRightById(AdminApprovalRightVM model)
        {
            return _setupRepository.GetAdminApprovalRightById(model);
        }

        public DataSourceResult GetConfigMasterDataAsDataSource(DataSourceRequest request, SearchParameterVM model)
        {
            return _setupRepository.GetConfigMasterDataAsDataSource(request,model);
        }

        public PartyInfoViewModel GetPartyInfoDetailByPartyId(PartyInfoViewModel model)
        {
            return _setupRepository.GetPartyInfoDetailByPartyId( model);
        }

        public DataSourceResult GetPartyInfoListAsDataSource(DataSourceRequest request, PartyInfoViewModel model)
        {
            return _setupRepository.GetPartyInfoListAsDataSource(request, model);
        }

        public DataSourceResult GetPartyMasterDataAsDataSource(DataSourceRequest request, SearchParameterVM model)
        {
            return _setupRepository.GetPartyMasterDataAsDataSource(request, model);
        }

        public DataSourceResult GetWorkcodeDataAsDataSource(DataSourceRequest request, SearchParameterVM model)
        {
            return _setupRepository.GetWorkcodeDataAsDataSource(request, model);
        }

        public DataSourceResult GetWorkcodeTypeAsDataSource(DataSourceRequest request, SearchParameterVM model)
        {
            return _setupRepository.GetWorkcodeTypeAsDataSource(request, model);
        }

        public ActionResponseViewModel SaveAdminApprovalRight(List<AdminApprovalRightVM> list)
        {
            return _setupRepository.SaveAdminApprovalRight(list);
        }

        public PartyInfoViewModel SavePartyInfoDetail(PartyInfoViewModel model)
        {
            return _setupRepository.SavePartyInfoDetail(model);
        }

        public USP_UserInformationVM SaveUserInfoDetail(USP_UserInformationVM model)
        {
            return _setupRepository.SaveUserInfoDetail(model);
        }
    }
}
