using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using GestionBancoTPFinal.Models;

namespace GestionBancoTPFinal.Controllers
{
    public class BancoController : Controller
    {
        private readonly BancoContext _context;

        public BancoController(BancoContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            return View(await _context.Bancos.ToListAsync());
        }

    }
}
