using Dapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using MySqlConnector;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Настройки
string connString = "Server=localhost;Database=tasks_db;User ID=root;Password=root;";
string jwtKey = "ThisIsASecretKeyForJwtTokenGeneration12345";
string jwtIssuer = "TasksApi";

// Настройка JWT авторизации и внедрения БД
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o => o.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = false,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtIssuer,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
    });
builder.Services.AddAuthorization();
builder.Services.AddScoped<MySqlConnection>(_ => new MySqlConnection(connString));

var app = builder.Build();
app.UseAuthentication();
app.UseAuthorization();

// 1. АВТОРИЗАЦИЯ
app.MapPost("/login", async (LoginReq req, MySqlConnection db) =>
{
    var user = await db.QueryFirstOrDefaultAsync<User>("SELECT * FROM Users WHERE Login=@l AND Password=@p", new { l = req.Login, p = req.Password });
    if (user == null) return Results.Unauthorized();

    var claims = new[] { new Claim(ClaimTypes.Name, user.Login), new Claim(ClaimTypes.Role, user.Role) };
    var token = new JwtSecurityToken(
        issuer: jwtIssuer, claims: claims, expires: DateTime.Now.AddHours(8),
        signingCredentials: new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)), SecurityAlgorithms.HmacSha256));

    return Results.Ok(new { Token = new JwtSecurityTokenHandler().WriteToken(token) });
});

// 2. ЗАДАЧИ
app.MapGet("/tasks", async (ClaimsPrincipal user, MySqlConnection db) =>
{
    var role = user.FindFirst(ClaimTypes.Role)?.Value;
    var login = user.Identity.Name;
    var tasks = role == "superadmin"
        ? await db.QueryAsync<TaskItem>("SELECT * FROM Tasks")
        : await db.QueryAsync<TaskItem>("SELECT * FROM Tasks WHERE Login=@l", new { l = login });
    return Results.Ok(tasks);
}).RequireAuthorization();

app.MapPost("/tasks", async (string text, ClaimsPrincipal user, MySqlConnection db) =>
{
    await db.ExecuteAsync("INSERT INTO Tasks (Login, Text, IsDone) VALUES (@l, @t, 0)", new { l = user.Identity.Name, t = text });
    return Results.Ok("Задача добавлена");
}).RequireAuthorization();

app.MapPut("/tasks/{id}", async (int id, TaskItem t, MySqlConnection db) =>
{
    await db.ExecuteAsync("UPDATE Tasks SET Text=@t, IsDone=@d WHERE Id=@id", new { t = t.Text, d = t.IsDone, id = id });
    return Results.Ok("Задача обновлена");
}).RequireAuthorization();

app.MapDelete("/tasks/{id}", async (int id, MySqlConnection db) =>
{
    await db.ExecuteAsync("DELETE FROM Tasks WHERE Id=@id", new { id = id });
    return Results.Ok("Задача удалена");
}).RequireAuthorization();

// 3. ПОЛЬЗОВАТЕЛИ (Только для admin и superadmin)
var adminPolicy = new Action<Microsoft.AspNetCore.Authorization.AuthorizationPolicyBuilder>(p => p.RequireRole("admin", "superadmin"));

app.MapGet("/users", async (ClaimsPrincipal user, MySqlConnection db) =>
{
    var role = user.FindFirst(ClaimTypes.Role)?.Value;
    var targetRole = role == "admin" ? "user" : "admin";
    return Results.Ok(await db.QueryAsync<User>("SELECT * FROM Users WHERE Role=@r", new { r = targetRole }));
}).RequireAuthorization(adminPolicy);

app.MapPost("/users", async (UserReq req, ClaimsPrincipal user, MySqlConnection db) =>
{
    var role = user.FindFirst(ClaimTypes.Role)?.Value;
    var targetRole = role == "admin" ? "user" : "admin";
    await db.ExecuteAsync("INSERT INTO Users (Login, Password, Role) VALUES (@l, @p, @r)", new { l = req.NewLogin, p = req.Password, r = targetRole });
    return Results.Ok("Пользователь добавлен");
}).RequireAuthorization(adminPolicy);

app.MapPut("/users", async (UserReq req, MySqlConnection db) =>
{
    await db.ExecuteAsync("UPDATE Users SET Login=@nl, Password=@p WHERE Login=@ol", new { nl = req.NewLogin, p = req.Password, ol = req.OldLogin });
    return Results.Ok("Пользователь обновлен");
}).RequireAuthorization(adminPolicy);

app.MapDelete("/users/{login}", async (string login, MySqlConnection db) =>
{
    await db.ExecuteAsync("DELETE FROM Users WHERE Login=@l", new { l = login });
    return Results.Ok("Пользователь удален");
}).RequireAuthorization(adminPolicy);

app.Run();

// --- МОДЕЛИ ДАННЫХ (в самом низу, чтобы не мешали) ---
public record User(string Login, string Password, string Role);
public record TaskItem(int Id, string Login, string Text, bool IsDone);
public record LoginReq(string Login, string Password);
public record UserReq(string OldLogin, string NewLogin, string Password);