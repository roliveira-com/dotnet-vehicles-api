using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using DotnetMinimalApi;
using DotnetMinimalApi.Domain.DTO;
using DotnetMinimalApi.Domain.Entity;
using DotnetMinimalApi.Domain.Enum;
using DotnetMinimalApi.Domain.Interface;
using DotnetMinimalApi.Domain.ModelViews;
using DotnetMinimalApi.Domain.Service;
using DotnetMinimalApi.Repository.DB;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

public class Startup
{
  public Startup(IConfiguration configuration)
  {
    Configuration = configuration;
    jwtKey = Configuration.GetSection("Jwt").ToString() ?? "";
  }

  private string jwtKey;

  public IConfiguration Configuration { get; set; }

  public void ConfigureServices(IServiceCollection services)
  {
    services.AddAuthentication(option =>
      {
        option.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        option.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
      }).AddJwtBearer(options =>
      {
        options.TokenValidationParameters = new TokenValidationParameters
        {
          ValidateIssuer = false,
          ValidateAudience = false,
          ValidateLifetime = true,
          // ValidateIssuerSigningKey = true,
          IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey ?? ""))
        };
      });

    services.AddAuthorization();

    // Adiciona serviço no escopo da aplicação;
    services.AddScoped<IValidationService, ValidationService>();
    services.AddScoped<IUserAdminService, UserAdminService>();
    services.AddScoped<IVehicleService, VehicleService>();

    services.AddEndpointsApiExplorer();
    services.AddSwaggerGen(options =>
    {
      options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
      {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Obtenha o token na rota /admin/login e insira abaixo"
      });

      options.AddSecurityRequirement(new OpenApiSecurityRequirement
      {
    {
      new OpenApiSecurityScheme
      {
        Reference = new OpenApiReference
        {
          Type = ReferenceType.SecurityScheme,
          Id = "Bearer"
        }
      },
      new string[] {}
    }
      });
    });
    services.AddSwaggerGen();

    services.AddDbContext<DBConfig>(options =>
    {
      options.UseMySql(
        Configuration.GetConnectionString("mysql"),
        ServerVersion.AutoDetect(Configuration.GetConnectionString("mysql"))
      );
    });
  }

  public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
  {
    app.UseSwagger();
    app.UseSwaggerUI();

    app.UseRouting();

    app.UseAuthentication();
    app.UseAuthorization();

    app.UseEndpoints(endpoints =>
    {
      // #region Home Route
      // endpoints.MapGet("/", () =>
      // {
      //   return Results.Redirect("/swagger");
      //   // return Results.Json(new Home());
      // }).AllowAnonymous().WithTags("Home");
      // #endregion

      #region Admin Routes
      string ProvideJwtToken(UserAdmin user)
      {
        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey ?? ""));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>()
        {
          new Claim("Email", user.Email),
          new Claim("Perfil", user.Perfil),
          new Claim(ClaimTypes.Role, user.Perfil)
        };
        var token = new JwtSecurityToken(
          claims: claims,
          expires: DateTime.Now.AddDays(1),
          signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
      }

      endpoints.MapPost("/admin/login", ([FromBody] LoginDTO loginDto, IUserAdminService userAdminService) =>
      {
        var logged = userAdminService.Login(loginDto);
        if (logged != null)
        {
          var userToken = ProvideJwtToken(logged);
          return Results.Ok(
            new LoggedUserView
            {
              Email = logged.Email,
              Perfil = logged.Perfil,
              Token = userToken
            }
          );
        }
        else
        {
          return Results.Unauthorized();
        }
      }).AllowAnonymous().WithTags("Admin");

      endpoints.MapPost("/admin/user", ([FromBody] UserAdminDTO user, IUserAdminService userAdminService, IValidationService validationService) =>
      {
        var validation = validationService.OnAdminValidate(user);
        if (validation.IsInvalid)
        {
          return Results.BadRequest(validation);
        }

        var userAdd = new UserAdmin
        {
          Email = user.Email,
          Senha = user.Senha,
          Perfil = user.Perfil.ToString() ?? UserProfile.Admin.ToString(),
        };

        userAdminService.Add(userAdd);

        return Results.Created($"/admin/{userAdd.Id}", user);
      }).RequireAuthorization().RequireAuthorization(new AuthorizeAttribute { Roles = UserProfile.Admin.ToString() }).WithTags("Admin");

      endpoints.MapGet("/admin/users/", ([FromQuery] int? page, string? email, IUserAdminService userAdminService) =>
      {
        int? _page = page ?? 1;
        var usersList = userAdminService.GetAll(_page, email);

        var admins = new List<UserAdminView>();
        foreach (var user in usersList)
        {
          admins.Add(new UserAdminView
          {
            Id = user.Id,
            Email = user.Email,
            Perfil = user.Perfil
          });
        }

        return Results.Ok(admins);
      }).RequireAuthorization().RequireAuthorization(new AuthorizeAttribute { Roles = UserProfile.Admin.ToString() }).WithTags("Admin");

      endpoints.MapGet("/admin/users/{id}", ([FromRoute] int id, IUserAdminService userAdminService) =>
      {
        var user = userAdminService.GetById(id);

        var userResponse = new UserAdminView
        {
          Id = user.Id,
          Email = user.Email,
          Perfil = user.Perfil
        };

        return Results.Ok(userResponse);
      }).RequireAuthorization().RequireAuthorization(new AuthorizeAttribute { Roles = UserProfile.Admin.ToString() }).WithTags("Admin");
      #endregion

      #region Vehicle Routes
      endpoints.MapPost("/vehicle", ([FromBody] VehicleDTO vehicleDTO, IVehicleService vehicleService, IValidationService validationService) =>
      {
        var validation = validationService.OnValidate(vehicleDTO);
        if (validation.IsInvalid)
        {
          return Results.BadRequest(validation);
        }

        var veiculo = new Vehicle
        {
          Ano = vehicleDTO.Ano,
          Marca = vehicleDTO.Marca,
          Modelo = vehicleDTO.Modelo,
        };

        vehicleService.Add(veiculo);

        return Results.Created($"/vehicle/{veiculo.Id}", veiculo);
      })
      .RequireAuthorization()
      .RequireAuthorization(new AuthorizeAttribute { Roles = $"{UserProfile.Admin.ToString()},{UserProfile.Editor.ToString()}" })
      .WithTags("Vehicles");

      endpoints.MapGet("/vehicle", ([FromQuery] int? page, [FromQuery] string? modelo, IVehicleService vehicleService) =>
      {
        int? _page = page ?? 1;
        var veiculos = vehicleService.GetAll(_page, null, modelo);
        return Results.Ok(veiculos);
      }).WithTags("Vehicles");

      endpoints.MapGet("vehicle/{id}", ([FromRoute] int id, IVehicleService vehicleService) =>
      {
        var vehicleItem = vehicleService.GetById(id);

        if (vehicleItem == null) Results.NotFound();

        return Results.Ok(vehicleItem);
      }).RequireAuthorization().WithTags("Vehicles");

      endpoints.MapPut("vehicle/{id}", ([FromRoute] int id, VehicleDTO vehicleDto, IVehicleService vehicleService, IValidationService validationService) =>
      {
        var validation = validationService.OnValidate(vehicleDto);
        if (validation.IsInvalid)
        {
          return Results.BadRequest(validation);
        }

        var vehicleToEdit = vehicleService.GetById(id);
        if (vehicleToEdit == null) return Results.NotFound();

        vehicleToEdit.Id = id;
        vehicleToEdit.Marca = vehicleDto.Marca;
        vehicleToEdit.Modelo = vehicleDto.Modelo;

        vehicleService.Edit(vehicleToEdit);

        return Results.Ok(vehicleToEdit);
      }).RequireAuthorization().RequireAuthorization(new AuthorizeAttribute { Roles = UserProfile.Admin.ToString() }).WithTags("Vehicles");

      endpoints.MapDelete("vehicle/{id}", ([FromRoute] int id, IVehicleService vehicleService) =>
      {
        var removeVehicle = vehicleService.GetById(id);
        if (removeVehicle == null) return Results.NotFound();

        vehicleService.Remove(removeVehicle);

        return Results.NoContent();
      }).RequireAuthorization().RequireAuthorization(new AuthorizeAttribute { Roles = UserProfile.Admin.ToString() }).WithTags("Vehicles");
      #endregion
    });
  }
}