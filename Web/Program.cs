using Application.UseCases;
using Domain.Interfaces;
using Infrastructure;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Web.Data;
using Web.Hubs;
using Web.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddDefaultIdentity<MyClass>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddEntityFrameworkStores<ApplicationDbContext>();
builder.Services.AddControllersWithViews();

// Register GenericRepository for DI
builder.Services.AddScoped(typeof(IRepository<>), typeof(DapperRepository<>));
builder.Services.AddScoped(typeof(EntityService<>));


//add sessions code in the program.cs
builder.Services.AddDistributedMemoryCache();//this line would store the session data into server catche
builder.Services.AddSession();

//this line is add for cofiguration of SignalR in mvc project 10 oct 2024 and have to put before bulider.build method
builder.Services.AddSignalR();



//This is the policy for login (at checkout)
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("RequireAuthenticatedUser", policy =>
        policy.RequireAuthenticatedUser());
});

//this is the policy for the admin
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminPolicy", policy =>
        policy.RequireClaim("IsAdmin", "True"));
});


builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("RequireAuthenticatedAdmin", policy =>
        policy.RequireAuthenticatedUser()
              .RequireRole("Administrator"));
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

//this line of code I add for the session and it must be after the line app.UseRouting();
app.UseSession();//this line would act as midleware

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Product}/{action=UNSTITCHED}/{id?}");
app.MapRazorPages();


//this lien of code is ued to map the hubs that we have created so far we have ceared only one hub here we just meant to say that we have endpoint
app.MapHub<Chathub>("/ChatHub");//in the () this could be any meaningful string that is used to give the endpoint to hub


app.Run();
