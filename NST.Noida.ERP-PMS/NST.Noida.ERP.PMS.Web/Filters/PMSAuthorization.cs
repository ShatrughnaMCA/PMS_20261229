using Microsoft.Owin.Security.OAuth;
using NST.Noida.ERP.PMS.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web;

namespace NST.Noida.ERP.PMS.Web
{
    public class PMSAuthorization : OAuthAuthorizationServerProvider
    {
        public override async Task ValidateClientAuthentication(OAuthValidateClientAuthenticationContext context)
        {
            context.Validated();
        }
        public override async Task GrantResourceOwnerCredentials(OAuthGrantResourceOwnerCredentialsContext context)
        {
            var _sessionUtility = new SessionUtility();
            if (_sessionUtility.CurrentSessionUserInfo != null)
            {
                var identity = new ClaimsIdentity(context.Options.AuthenticationType);
                identity.AddClaim(new Claim(ClaimTypes.Role, _sessionUtility.CurrentSessionUserInfo.RoleType));
                identity.AddClaim(new Claim(ClaimTypes.Name, _sessionUtility.CurrentSessionUserInfo.UserName));
                context.Validated(identity);
            }
            else
            {
                context.SetError("INVALID_USER", "PMS username and password is incorrect");
            }
        }
    }

}