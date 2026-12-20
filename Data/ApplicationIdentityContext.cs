using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace NorthwindLab.Data;

public sealed class ApplicationIdentityContext
    : IdentityDbContext<IdentityUser>
{
    public ApplicationIdentityContext(
        DbContextOptions<ApplicationIdentityContext> options)
        : base(options) { }
}