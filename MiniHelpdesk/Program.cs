using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MiniHelpdesk.Data;
using MiniHelpdesk.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Configure PostgreSQL
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Configure Identity
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequiredLength = 8;
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

// Configure authentication cookie
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/AccessDenied";
});

// Register repositories
builder.Services.AddScoped<MiniHelpdesk.Interfaces.ITicketRepository, MiniHelpdesk.Repositories.TicketRepository>();
builder.Services.AddScoped<MiniHelpdesk.Interfaces.ICategoryRepository, MiniHelpdesk.Repositories.CategoryRepository>();
builder.Services.AddScoped<MiniHelpdesk.Interfaces.ICommentRepository, MiniHelpdesk.Repositories.CommentRepository>();

// Register services
builder.Services.AddScoped<MiniHelpdesk.Interfaces.ITicketService, MiniHelpdesk.Services.TicketService>();
builder.Services.AddScoped<MiniHelpdesk.Interfaces.ICommentService, MiniHelpdesk.Services.CommentService>();
builder.Services.AddScoped<MiniHelpdesk.Interfaces.ICategoryService, MiniHelpdesk.Services.CategoryService>();
builder.Services.AddScoped<MiniHelpdesk.Interfaces.IUserService, MiniHelpdesk.Services.UserService>();

var app = builder.Build();

// Seed database
await DbSeeder.SeedAsync(app.Services);

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Dashboard}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
