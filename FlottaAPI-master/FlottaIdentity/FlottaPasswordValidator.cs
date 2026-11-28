using Duende.IdentityServer.Validation;
using FlottaAPI.Models;
using Argon2Sharp;
using Duende.IdentityServer.Endpoints.Results;
using Duende.IdentityServer.Models;
namespace FlottaIdentity
{
    public class FlottaPasswordValidator : IResourceOwnerPasswordValidator
    {
        FlottaContext _context;

        public FlottaPasswordValidator(FlottaContext context) {
            _context = context;
        }


        public async Task ValidateAsync(ResourceOwnerPasswordValidationContext context)
        {
            var given = _context.Users.FirstOrDefault(user => user.LoginName == context.UserName);


            if (given == null || !given.Active || !Argon2PhcFormat.VerifyPhcString(context.Password, given.Hash).IsValid)
            {
                context.Result = new GrantValidationResult(
                    TokenRequestErrors.InvalidGrant, "Hibás felhasználónév vagy jelszó"
                );
            }

            else {
                context.Result = new GrantValidationResult(
                      subject: given.Id.ToString(),
                      authenticationMethod: "custom_argon2"
                    );
            }
        }
    }
}
