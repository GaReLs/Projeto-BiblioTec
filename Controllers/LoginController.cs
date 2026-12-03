using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using BiblioTec.Data;
using BiblioTec.Models;
using BiblioTec.ViewModel;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace BiblioTec.Controllers
{
    public class LoginController : Controller
    {

        // Recebendo Dependenias (Registradas na program)
        // Permite consultar e manipular os dados do banco
        private readonly AppDbContext _context;

        private readonly IPasswordHasher<Usuario> _passwordHasher; // Permite gerar e validar o hash das senhas

        public LoginController(AppDbContext context, IPasswordHasher<Usuario> passwordHasher)
        {
            _context = context;
            _passwordHasher = passwordHasher;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]

        public async Task<IActionResult> Index(LoginViewModel model)
        {
            if(!ModelState.IsValid)
                return View(model);

            // ModelState.AddModelError("","Autentificação ainda não implementada");
            Usuario usuario = await _context.Usuario.FirstOrDefaultAsync(u => u.Email == model.Email && u.Excluido == false); //Busca pelo usuario pelo email informado e verifica se ele foi excluido(retorna em valor bool)

            if(usuario == null)
            {
                ModelState.AddModelError("", "E-mail ou senha invalidos");
                return View(model);
            }

            var resultadoSenha = _passwordHasher.VerifyHashedPassword(usuario,usuario.Senha,model.Senha); // Verifica se a senha é a mesma que a digitada. Recebe 3 parametros: Usuario encontrado no banco, A senha do usuario no banco e a senha digitada

            if(resultadoSenha == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError("", "E-mail ou senha invalidos");
                return View(model);
            }

            if(resultadoSenha == PasswordVerificationResult.Success)
            {
                usuario.Senha = _passwordHasher.HashPassword(usuario, model.Senha);
                await _context.SaveChangesAsync();
            }
            bool administrador = await _context.Administrador.AnyAsync(a => a.IdAdministrador == usuario.IdUsuario); //Verifica na tabela adm se o usuario possui registro(true ou false)
            bool aluno = await _context.Aluno.AnyAsync(a => a.IdAluno == usuario.IdUsuario);
            string? tipoUsuario = administrador ? "Administrador" : aluno ? "Aluno" : null;

            var claims = new List<Claim> // Lista de informações do usuario autenticado  Clains -> ~sao informações do usuario
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.IdUsuario.ToString()),
                new Claim(ClaimTypes.Name, usuario.Nome),
                new Claim(ClaimTypes.Email, usuario.Email),
                new Claim(ClaimTypes.Role, tipoUsuario)
            };

            var identidade = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme); // Cria a identidade de usuario utilizando as claims
            var principal = new ClaimsPrincipal(identidade); // Classe do asp.net para reprentar o usuario

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

            return RedirectToAction("Index", "Home");
        }
        [HttpPost]
        public async Task<IActionResult> logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            //Redireciona o usuario para a tela de login
            return RedirectToAction("Index","Login");
        }

        [HttpGet]
        [Authorize]
        public IActionResult AcessoNegado()
        {
            return View();
        }
    }
}