using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RealAndNatural.Infrastructure;
using RealAndNatural.Application;
using RealAndNatural.Domain;
using Serilog;
var builder=WebApplication.CreateBuilder(args);
builder.Host.UseSerilog((ctx,services,log)=>log.WriteTo.Console().Enrich.FromLogContext());
builder.Services.AddDbContext<StoreDb>(o=>o.UseSqlServer(builder.Configuration.GetConnectionString("Store") ?? throw new InvalidOperationException("Configure ConnectionStrings:Store")));
builder.Services.AddIdentity<IdentityUser,IdentityRole>(o=>{o.Password.RequiredLength=12;o.Lockout.MaxFailedAccessAttempts=5;}).AddEntityFrameworkStores<StoreDb>().AddDefaultTokenProviders();
builder.Services.ConfigureApplicationCookie(o=>{o.LoginPath="/Account/Login";o.Cookie.HttpOnly=true;o.Cookie.SecurePolicy=CookieSecurePolicy.Always;});
builder.Services.AddControllersWithViews(o=>o.Filters.Add(new AutoValidateAntiforgeryTokenAttribute()));
builder.Services.AddDistributedMemoryCache(); builder.Services.AddSession(o=>{o.Cookie.HttpOnly=true;o.Cookie.IsEssential=true;o.Cookie.SecurePolicy=CookieSecurePolicy.Always;}); builder.Services.AddScoped<ICatalog,Catalog>();
var app=builder.Build(); if(!app.Environment.IsDevelopment()){app.UseExceptionHandler("/Home/Error");app.UseHsts();} app.UseHttpsRedirection(); app.Use(async(ctx,next)=>{ctx.Response.Headers["X-Content-Type-Options"]="nosniff";ctx.Response.Headers["X-Frame-Options"]="DENY";ctx.Response.Headers["Referrer-Policy"]="strict-origin-when-cross-origin";await next();}); app.UseStaticFiles();app.UseRouting();app.UseSession();app.UseAuthentication();app.UseAuthorization();app.MapControllerRoute("default","{controller=Home}/{action=Index}/{id?}");
if(args.Contains("--seed")){using var scope=app.Services.CreateScope(); var db=scope.ServiceProvider.GetRequiredService<StoreDb>(); await db.Database.MigrateAsync(); var roles=scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>(); foreach(var role in new[]{"Admin","SuperAdmin","Customer"}) if(!await roles.RoleExistsAsync(role))await roles.CreateAsync(new(role)); var users=scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>(); var email=builder.Configuration["Admin:Email"];var pass=builder.Configuration["Admin:Password"];if(!string.IsNullOrEmpty(email)&&!string.IsNullOrEmpty(pass)&&await users.FindByEmailAsync(email)==null){var u=new IdentityUser{UserName=email,Email=email};var result=await users.CreateAsync(u,pass);if(!result.Succeeded)throw new Exception(string.Join("; ",result.Errors.Select(e=>e.Description)));await users.AddToRoleAsync(u,"SuperAdmin");} if(!await db.Categories.AnyAsync()){foreach(var item in new[]{("Golden Raisins","Golden",220m,420m),("Green Kishmish","Green",210m,400m),("Black Raisins","Black",230m,440m),("Mix Raisins","Mixed",220m,420m)}){var c=new Category{Name=item.Item1};var p=new Product{Name=item.Item1,Category=c,Color=item.Item2,Description="Sample catalogue item. Confirm product details before publishing.",ImageUrl="/images/raisins.svg"};p.Variants.Add(new(){Sku=item.Item2+"-250",Grams=250,Price=item.Item3,Mrp=item.Item3,Stock=25});p.Variants.Add(new(){Sku=item.Item2+"-500",Grams=500,Price=item.Item4,Mrp=item.Item4,Stock=25});db.Products.Add(p);}await db.SaveChangesAsync();} return;}
app.Run();
