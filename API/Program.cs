using API.Data;
using API.Entities;
using API.Middleware;
using API.RequestHelpers;
using API.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

//for Cloudinary settings
builder.Services.Configure<CloudinarySettings>(builder.Configuration.GetSection("Cloudinary"));

// Add services to the container.
builder.Services.AddControllers();

//this is for DbContext
builder.Services.AddDbContext<StoreContext>(options =>{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});
//fixed CORS issue
builder.Services.AddCors();

//for automapper
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

//for Expception Middleware
builder.Services.AddTransient<ExceptionMiddleware>();
//builder.Services.AddScoped<IMiddleware>()


//for Stripe Online Payment
builder.Services.AddScoped<PaymentsService>();

//for Cloudinary
builder.Services.AddScoped<ImageService>();

//for Identity
builder.Services.AddIdentityApiEndpoints<User>(options =>
{
    options.User.RequireUniqueEmail = true;
})
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<StoreContext>();


/**************************************/
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
// builder.Services.AddOpenApi();
/**************************************/
var app = builder.Build();

//for Exception Handling
app.UseMiddleware<ExceptionMiddleware>();

//for publishing purpose
app.UseDefaultFiles();
app.UseStaticFiles();


// Configure the HTTP request pipeline.
/**************************************/
// if (app.Environment.IsDevelopment())
// {
//     app.MapOpenApi();
// }

// app.UseHttpsRedirection();

// app.UseAuthorization();
/**************************************/

//for allowing client's access
app.UseCors(opt =>{
    opt.AllowAnyHeader().AllowAnyMethod().AllowCredentials().WithOrigins("https://localhost:3000");
});

//for identity
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

//for identity
app.MapGroup("api").MapIdentityApi<User>();// api/login

//for publishing purpose, fallback page
app.MapFallbackToController("Index", "Fallback");

await DbInitializer.InitDb(app);

app.Run();
