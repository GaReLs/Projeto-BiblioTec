using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using BiblioTec.Data;
using BiblioTec.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BiblioTec.Controllers
{
    [Authorize(Roles = "Administrador, Aluno")]
    public class LivroController : Controller
    {
       private readonly AppDbContext _context;

       public LivroController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            List<Livro> livros = await _context.Livro.Include(l => l.IdAutorNavigation).Include(l => l.IdStatusNavigation).Include(l => l.IdCategoria).OrderBy(l => l.Titulo).ToListAsync();
            if(User.IsInRole("Administrador"))   return View("ListagemAdministrador", "livros");   
            return View("ListagemAluno", livros);
        }

    }
}