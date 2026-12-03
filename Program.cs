using BiblioTec.Data;
using BiblioTec.Models;
using DotNetEnv;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

Env.Load(); // A ordem é importante -> precisamos carregar as variaveis de ambiente (Env) antes de inicializar as configurações da aplicação

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<AppDbContext>(options => 
    options.UseSqlServer(builder.Configuration.GetConnectionString("ConexaoPadrao"))
);
//Configura a autenticação utzilizando cooks
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(options =>
{
    
    options.LoginPath = "/Login/Index";
    options.AccessDeniedPath = "/Login/AcessoNegado"; // Pagina para qual o usuario sera direciona caso o suuario não tenha permissão
    options.ExpireTimeSpan = TimeSpan.FromHours(2);

    options.SlidingExpiration = true;
});
builder.Services.AddAuthorization();

builder.Services.AddScoped<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();
var app = builder.Build();
  
// // Código temporário para atualizar as senhas de teste.
// using (var scope = app.Services.CreateScope())
// {
//     // Obtém o contexto do banco de dados.
//     var contexto = scope.ServiceProvider.GetRequiredService<AppDbContext>();

//     // Obtém o serviço responsável pela geração do hash.
//     var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<Usuario>>();

//     // Busca os usuários que ainda possuem a senha de teste em texto puro.
//     var usuarios = contexto.Usuario
//         .Where(u => u.Senha == "admin456")
//         .ToList();

//     foreach (var usuario in usuarios)
//     {
//         // Gera o hash da senha do usuário.
//         usuario.Senha = passwordHasher.HashPassword(usuario, usuario.Senha);
//     }

//     // Salva as alterações no banco de dados.
//     contexto.SaveChanges();
// }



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
    pattern: "{controller=Login}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
