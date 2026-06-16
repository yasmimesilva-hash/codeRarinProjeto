using codeRarinProjeto.Context;
using codeRarinProjeto.Interfaces;
using codeRarinProjeto.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// pegando a connectionString
var connctionString = builder.Configuration.GetConnectionString("DefaultConnection");

// Regitrando o DbContext
builder.Services.AddDbContext<CodeRarinContext>(options =>
options.UseSqlServer(connctionString));

// registrando o Dbcontext
builder.Services.AddScoped<IRarinRepository, RarinRepository>();
builder.Services.  AddScoped<IUsuarioRepository, UsuarioRepository>();






// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
// add JWT atenticação com swagger
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Coloque seu Bearer {token}"
    });

    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
    });
});



// Habilitando AUTENTICAÇÃO via JWT
var key = Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]);

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(key)
        };
    });


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    // ativar a exibição do swagger
    app.UseSwagger();
    app.UseSwaggerUI();
}


// CONFIGURANDO UMA ROTA ESTATICA PARA ACESSAR OS ARQUIVOS DE IMAGEM
var uploadsPath = Path.Combine(app.Environment.ContentRootPath, "Uploads");

Directory.CreateDirectory(uploadsPath);




app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(uploadsPath),

    RequestPath = "/Uploads"
});   

app.UseHttpsRedirection();
// disponibulizar o uso de autenticação
app.UseAuthentication();    

app.UseAuthorization();

app.MapControllers();

app.Run();
