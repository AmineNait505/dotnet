using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Misty.DataAccess;
using Misty.DataAccess.Repository;
using Misty.Utility;

var builder = WebApplication.CreateBuilder(args);

//------------------------------------------------------
// 1) DATABASE CONFIGURATION (SQL SERVER)
//------------------------------------------------------
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

//------------------------------------------------------
// 2) IDENTITY (User + Roles)
//------------------------------------------------------
builder.Services.AddIdentity<IdentityUser, IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

// Login path redirection
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
});

//------------------------------------------------------
// 3) ADD REPOSITORIES (Unit of Work)
//------------------------------------------------------
builder.Services.AddScoped<DbInitializer>();

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

//------------------------------------------------------
// 4) MVC + RAZOR PAGES + AREAS
//------------------------------------------------------
builder.Services.AddControllersWithViews();

var app = builder.Build();

//------------------------------------------------------
// 5) ERROR HANDLING
//------------------------------------------------------
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

//------------------------------------------------------
// 6) MIDDLEWARE
//------------------------------------------------------
app.UseHttpsRedirection();
app.UseStaticFiles();         // Allows images, css, js

app.UseRouting();

app.UseAuthentication();      // user login
app.UseAuthorization();       // roles, admin area

//------------------------------------------------------
// 7) AREAS ROUTING (IMPORTANT FOR ADMIN PAGES)
//------------------------------------------------------

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}"
);

//------------------------------------------------------
// 8) DEFAULT ROUTE
//------------------------------------------------------
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);
try
{
    using (var scope = app.Services.CreateScope())
    {
        var services = scope.ServiceProvider;
        
        // Ensure database is created
        var context = services.GetRequiredService<ApplicationDbContext>();
        context.Database.EnsureCreated();
        
        // Seed admin user and roles
        var dbInit = services.GetRequiredService<DbInitializer>();
        dbInit.Seed().GetAwaiter().GetResult();
    }
}
catch (Exception ex)
{
    Console.WriteLine("ERROR DURING INITIALIZATION: " + ex.ToString());
}




app.Run();
