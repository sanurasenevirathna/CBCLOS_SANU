using Authentication.Services.Foundations.JWDTokenGeneration;
using Authentication.Services.Foundations.UserContext;
using CBCFLOS_Backend.Brokers.DateTimes;
using CBCFLOS_Backend.Brokers.Loggings;
using CBCFLOS_Backend.Brokers.Storages; 
using CBCFLOS_Backend.Services.Foundations.Configuration;
using CBCFLOS_Backend.Services.Foundations.Configuration.AssignAlternativeUsers;
using CBCFLOS_Backend.Services.Foundations.Configuration.BankAndFinancialInstitute;
using CBCFLOS_Backend.Services.Foundations.Configuration.FacilityPurpose;
using CBCFLOS_Backend.Services.Foundations.Configuration.ManageAgeofVehicle;
using CBCFLOS_Backend.Services.Foundations.Configuration.ManageExecutiveCreditCommittee;
using CBCFLOS_Backend.Services.Foundations.Configuration.ManagePurpose;
using CBCFLOS_Backend.Services.Foundations.Configuration.ManageRiskOfficerGrading;
using CBCFLOS_Backend.Services.Foundations.Configuration.ManageSecondOpinionAmount;
using CBCFLOS_Backend.Services.Foundations.Configuration.ManageSectors;
using CBCFLOS_Backend.Services.Foundations.Configuration.ManageSubSectors;
using CBCFLOS_Backend.Services.Foundations.Configuration.ManageSubVehicleType;
using CBCFLOS_Backend.Services.Foundations.Configuration.ManageUploadingDocuments;
using CBCFLOS_Backend.Services.Foundations.Configuration.ManageValuer;
using CBCFLOS_Backend.Services.Foundations.Configuration.ManageVehicleType;
using CBCFLOS_Backend.Services.Foundations.Configuration.Referances;
using CBCFLOS_Backend.Services.Foundations.Login;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using CBCFLOS_Backend.Services.Foundations.Configuration.ManageDSCR;
using CBCFLOS_Backend.Services.Foundations.Configuration.ManageDeviation;
using CBCFLOS_Backend.Services.Foundations.Configuration.ManageLTVRatio;
using CBCFLOS_Backend.Services.Foundations.Configuration.ManageCustomerType;
using CBCFLOS_Backend.Services.Foundations.Configuration.ManageLicenseIssuer;
using CBCFLOS_Backend.Services.Foundations.Configuration.LicenseType;
using CBCFLOS_Backend.Services.Foundations.Configuration.DAGroup;
using CBCFLOS_Backend.Services.Foundations.Configuration.DAGroupWorkFlow;
using CBCFLOS_Backend.Services.Foundations.Configuration.ManageWorkFlow;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers(options =>
{
    options.ModelMetadataDetailsProviders.Add(new SystemTextJsonValidationMetadataProvider());
});

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    // add JWT Authentication
    var securityScheme = new OpenApiSecurityScheme
    {
        Name = "JWT Authentication",
        Description = "Enter JWT Bearer token **_only_**",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer", // must be lower case
        BearerFormat = "JWT",
        Reference = new OpenApiReference
        {
            Id = JwtBearerDefaults.AuthenticationScheme,
            Type = ReferenceType.SecurityScheme
        }
    };
    options.AddSecurityDefinition(securityScheme.Reference.Id, securityScheme);
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {securityScheme, new string[] { }}
    });
});

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IUserContextService, UserContextService>();

builder.Services.AddSingleton<IAuthTokenRepository, AuthTokenRepository>();
builder.Services.AddScoped<JwtService>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidAudience = builder.Configuration["JWT:Audience"],
        ValidIssuer = builder.Configuration["JWT:Issuer"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JWT:Key"])),
        ClockSkew = TimeSpan.FromSeconds(3600)//TimeSpan.Zero
    };
});

builder.Services.AddTransient<IDateTimeBroker, DateTimeBroker>();
builder.Services.AddTransient<ILoggingBroker, LoggingBroker>();
builder.Services.AddTransient<IStorageBroker, StorageBroker>();


builder.Services.AddTransient<ILoginValidationService, LoginValidationService>();
builder.Services.AddTransient<IConfigService, ConfigService>();
builder.Services.AddTransient<IManageSecondOpinionAmount, ManageSecondOpinionAmount>();
builder.Services.AddTransient<IReferances, Referances>();
builder.Services.AddTransient<IManageUploadingDocuments, ManageUploadingDocuments>();
builder.Services.AddTransient<IManageAgeofVehicles, ManageAgeofVehicles>();
builder.Services.AddTransient<IManageVehicleTypeService, ManageVehicleTypeService>();
builder.Services.AddTransient<IManageSubVehicleTypeService, ManageSubVehicleTypeService>();
builder.Services.AddTransient<IBankAndFinancialInstituteService, BankAndFinancialInstituteService>();
builder.Services.AddTransient<IManageSectorsService, ManageSectorsService>();
builder.Services.AddTransient<IManageSubSectorServices, ManageSubSectorServices>();
builder.Services.AddTransient<IManageRiskOfficerGradingService, ManageRiskOfficerGradingService>();
builder.Services.AddTransient<IManageExecutiveCreditCommitteeService, ManageExecutiveCreditCommitteeService>();
builder.Services.AddTransient<IAssignAlternativeUsersService, AssignAlternativeUsersService>();
builder.Services.AddTransient<ILicenseTypeService, LicenseTypeService>();
builder.Services.AddTransient<IDAGroupService, DAGroupService>();
builder.Services.AddTransient<IDAGroupWorkFlowService, DAGroupWorkFlowService>();
 
builder.Services.AddTransient<IValuerService, ValuerService>();
builder.Services.AddTransient<IFacilityPurposeService, FacilityPurposeService>();
builder.Services.AddTransient<IDSCRService, DSCRService>();
builder.Services.AddTransient<IDeviationService, DeviationService>();
builder.Services.AddTransient<ILTVService, LTVService>();
builder.Services.AddTransient<ICustomerTypeService, CustomerTypeService>();
builder.Services.AddTransient<ILicenseIssuerService, LicenseIssuerService>();
builder.Services.AddTransient<IWorkFlowService, WorkFlowService>();

builder.Services.AddApiVersioning();

var app = builder.Build();

// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
    app.UseSwagger();
    app.UseSwaggerUI();

//}

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.UseMiddleware<JwtValidationMiddleware>();

//#pragma warning disable ASP0014 // Suggest using top level route registrations
//app.UseEndpoints(endpoints =>
//{
//    endpoints.MapControllerRoute(
//        name: "areas",
//        pattern: "{area:exists}/{controller}/{action}"
//    );
    
//});
//#pragma warning restore ASP0014 // Suggest using top level route registrations
app.UseHttpsRedirection();
 
app.MapControllers();

app.Run();
