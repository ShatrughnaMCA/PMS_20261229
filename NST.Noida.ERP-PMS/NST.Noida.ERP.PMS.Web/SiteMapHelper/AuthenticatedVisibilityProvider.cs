using MvcSiteMapProvider;
using NST.Noida.ERP.PMS.Common;
using NST.Noida.ERP.PMS.Models.AdminModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace NST.Noida.ERP.PMS.Web.SiteMapHelper
{
    public class AuthenticatedVisibilityProvider : SiteMapNodeVisibilityProviderBase
    {
        public override bool IsVisible(ISiteMapNode node, IDictionary<string, object> sourceMetadata)
        {
            {
                if (sourceMetadata.ContainsKey("HtmlHelper") &&
                    sourceMetadata["HtmlHelper"].ToString().Equals("MvcSiteMapProvider.Web.Html.MenuHelper"))
                {
                    if (node.Attributes.ContainsKey("visibility") && node.Attributes["visibility"] != null && (string)node.Attributes["visibility"] == "false")
                    {
                        return false;
                    }
                }
                return IsMenuActiveForUser(node);
            }
        }

        public bool IsMenuActiveForUser(ISiteMapNode node)
        {
            //var _USER = (CurrentUserDetail)HttpContext.Current.Session["CurrentUserDetail"];
            var _USER = (SessionUserInfoModel)HttpContext.Current.Session["CurrentUserDetail"];
            if (_USER != null)
            {
                List<int> allMenudIdsForRoleUser = _USER.MenuMaster.Select(x => x.MenuId).ToList();

                var menuId = Convert.ToInt32(node.Attributes["id"]);
                return allMenudIdsForRoleUser.Contains(menuId);
            }
            return false;
        }
    }
}