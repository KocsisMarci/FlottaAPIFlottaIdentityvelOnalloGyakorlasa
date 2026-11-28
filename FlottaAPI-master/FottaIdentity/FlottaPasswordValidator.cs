using Duende.IdentityServer.Validation;
using FlottaAPI.Models;
using Argon2Sharp;
namespace FottaIdentity
{
    public class FlottaPasswordValidator:IResourceOwnerPasswordValidator
    {
        FlottaContext _context;

        public FlottaPasswordValidator(FlottaContext context) {
            _context = context;
        }

        public async Task ValidateAsync(ResourceOwnerPasswordValidationContext context)
        {
            var givenUser =_context.Users.FirstOrDefault(user => user.LoginName == context.UserName);

            if (givenUser == null || !givenUser.Active || !Argon2PhcFormat.VerifyPhcString(context.Password, givenUser.Hash).IsValid)
            {

                context.Result = new GrantValidationResult(
                    Duende.IdentityServer.Models.TokenRequestErrors.InvalidGrant, "Hibás felhasználónév vagy jelszó"
                );
            }

            else {
                context.Result = new GrantValidationResult(
                       subject:givenUser.Id.ToString(),
                       authenticationMethod:"custom_argon2"
                    );
            }
        }



    }
}
