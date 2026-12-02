using Microsoft.AspNetCore.Identity;
//inheriting from IdentityUser automatically gets properties like:
// Id, UserName, Email, PasswordHash, PhoneNumber.

namespace TheCreator.Api.Models;

public class User : IdentityUser
{
}