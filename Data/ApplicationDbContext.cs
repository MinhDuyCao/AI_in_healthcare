using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using AspNetCoreMvcWebSite.Models;

namespace AspNetCoreMvcWebSite.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
{

public DbSet<AspNetCoreMvcWebSite.Models.AIImage> AIImage { get; set; } = default!;
}
