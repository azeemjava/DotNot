using Crud2.BusinessLogic;
using Crud2.BusinessLogic.IBusinessLogic;
using Crud2.BusinessRepository;
using Crud2.BusinessRepository.IBusinessRepository;
using Crud2.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Master DB (User Info)

builder.Services.AddDbContext<NewDbContext>(opt =>
opt.UseNpgsql(builder.Configuration.GetConnectionString("DbConnection")));

builder.Services.AddControllers();
builder.Services.AddScoped<ICourseBl, CourseBl>();
builder.Services.AddScoped<ICourseBr, CourseBr>();

// Swagger

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(c =>

{

    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Azeem Authentication", Version = "v1" });


});

var app = builder.Build();

if (app.Environment.IsDevelopment() || app.Environment.IsProduction())

{

    app.UseSwagger();

    app.UseSwaggerUI();

}

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
