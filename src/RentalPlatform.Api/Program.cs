using RentalPlatform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using RentalPlatform.Application.Abstractions;
using RentalPlatform.Infrastructure.Services;
using RentalPlatform.Api.Services;
using RentalPlatform.Infrastructure.Repositories;
using RentalPlatform.Infrastructure.Identity;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using RentalPlatform.Application.Features.ApplicationUser.Registration;
using RentalPlatform.Application.Features.ApplicationUser.Login;
using Microsoft.OpenApi;
using RentalPlatform.Application.Features.Properties.CreateProperty;
using RentalPlatform.Application.Features.Properties.DeleteProperty;
using RentalPlatform.Application.Features.Properties.MarkPropertyAvailable;
using RentalPlatform.Application.Features.Properties.GetPropertyDetails;
using RentalPlatform.Application.Features.Properties.GetAllProperties;
using RentalPlatform.Application.Features.PropertyListings.CreateListing;
using RentalPlatform.Application.Features.PropertyListings.PermanentWithdrawListing;
using RentalPlatform.Application.Features.PropertyListings.TemporaryWithdrawListing;
using RentalPlatform.Application.Features.PropertyListings.SendForReview;
using RentalPlatform.Application.Features.PropertyListings.RepublishListing;
using RentalPlatform.Application.Features.PropertyListings.GetListingDetails;
using RentalPlatform.Application.Features.PropertyListings.GetListings;
using RentalPlatform.Application.Features.PropertyListings.UpdateListing;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter your JWT token."
    });

    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
    });
});

builder.Services.AddDbContext<RentalPlatformDbContext>(options => options.UseSqlServer(
    builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddHttpContextAccessor();

builder.Services.AddScoped<IUserAccountService, UserAccountService>();
builder.Services.AddScoped<IExistingUser, ExistingUserService>();

builder.Services.AddScoped<ILoginAccountService, LoginAccountService>();
builder.Services.AddScoped<JwtTokenService>();
builder.Services.AddScoped<RefreshTokenService>();
builder.Services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();

builder.Services.AddScoped<IAccountSuspension, AccountSuspensionService>();
builder.Services.AddScoped<IAccountUnsuspension, AccountUnsuspensionService>();

builder.Services.AddScoped<ISelfAccountDeactivation, SelfAccountDeactivationService>();
builder.Services.AddScoped<IAdminDeactivateAccount, AdminDeactivateAccountService>();

builder.Services.AddScoped<ICurrentUser, CurrentUserService>();
builder.Services.AddScoped<IUserAccountReader, UserAccountReader>();
builder.Services.AddScoped<IPropertyRepository, PropertyRepository>();

builder.Services.AddScoped<IListingRepository, ListingRepository>();

builder.Services.AddScoped<IImageRepository, ImageRepository>();

builder.Services.AddScoped<IReviewRepository, ReviewRepository>();

builder.Services.AddScoped<IRentalRequestRepository, RentalRequestRepository>();

builder.Services.AddScoped<ITenancyRepository, TenancyRepository>();

builder.Services.AddScoped<ISystemExecutionContext, SystemExecutionContext>();

builder.Services.AddScoped<RoleSeeder>();

builder.Services.AddScoped<RegistrationUseCase>();
builder.Services.AddScoped<LoginUseCase>();

builder.Services.AddScoped<CreatePropertyUseCase>();
builder.Services.AddScoped<DeletePropertyUseCase>();
builder.Services.AddScoped<MarkPropertyAvailableUseCase>();
builder.Services.AddScoped<GetPropertyDetailsUseCase>();
builder.Services.AddScoped<GetAllPropertiesUseCase>();

builder.Services.AddScoped<CreateListingUseCase>();
builder.Services.AddScoped<PermanentWithdrawListingUseCase>();
builder.Services.AddScoped<TemporaryWithdrawListingUseCase>();
builder.Services.AddScoped<SendForReviewUseCase>();
builder.Services.AddScoped<UpdateListingUseCase>();
builder.Services.AddScoped<RepublishListingUseCase>();
builder.Services.AddScoped<GetListingDetailsUseCase>();
builder.Services.AddScoped<GetListingsUseCase>();

builder.Services.AddIdentityCore<ApplicationUser>(options
    =>
{
    options.User.RequireUniqueEmail = true;

    options.Password.RequiredLength = 8;
    options.Password.RequireDigit = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = true;
})
    .AddRoles<IdentityRole<int>>()
    .AddEntityFrameworkStores<RentalPlatformDbContext>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,

            ValidIssuer = builder.Configuration["Jwt:Issuer"]
            ?? throw new InvalidOperationException("JWT issuer is not configured."),

            ValidateAudience = true,

            ValidAudience = builder.Configuration["Jwt:Audience"]
            ?? throw new InvalidOperationException("JWT audience is not configured."),

            ValidateLifetime = true,

            ValidateIssuerSigningKey = true,

            IssuerSigningKey = new SymmetricSecurityKey(
                Convert.FromBase64String(
                    builder.Configuration["Jwt:Key"]
                    ?? throw new InvalidOperationException("JWT secret key is not configured.")))
        };
    });

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        policy.WithOrigins("http://127.0.0.1:5500").AllowAnyHeader().AllowAnyMethod().AllowCredentials();
    });
});

builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "X-CSRF-TOKEN";

    options.Cookie.SameSite = SameSiteMode.None;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var roleSeeder = scope.ServiceProvider.GetRequiredService<RoleSeeder>();

    await roleSeeder.InitializeAsync();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseCors("Frontend");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();