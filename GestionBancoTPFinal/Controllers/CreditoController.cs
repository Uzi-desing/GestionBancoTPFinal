using GestionBancoTPFinal.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Globalization;

namespace GestionBancoTPFinal.Controllers
{
    public class CreditoController : Controller
    {
        private readonly BancoContext _context;

        public CreditoController(BancoContext context)
        {
            _context = context;
        }

        // GET: Credito
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var bancoContext = _context.Creditos.Include(c => c.IdPersonaNavigation);
            return View(await bancoContext.ToListAsync());
        }

        // GET: Credito/Details/5
        [HttpGet]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var credito = await _context.Creditos
                .Include(c => c.IdPersonaNavigation)
                .FirstOrDefaultAsync(m => m.IdCredito == id);
            if (credito == null)
            {
                return NotFound();
            }

            return View(credito);
        }

        // GET: Credito/Create
        [HttpGet]
        public IActionResult Create()
        {
            var ultimo = _context.Creditos.OrderByDescending(c => c.IdCredito).Select(c => c.NroCredito).FirstOrDefault();

            int siguienteNumero = 1;

            if (ultimo != null)
            {
                int numero = int.Parse(ultimo);
                siguienteNumero = numero + 1;
            }

            ViewBag.NroGenerado = siguienteNumero.ToString("D4");
            ViewData["IdPersona"] = new SelectList(_context.Personas, "IdPersona", "Apellido");
            return View();
        }

        // POST: Credito/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdCredito,NroCredito,Monto,Intereses,Cuotas,Estado,IdPersona")] Credito credito)
        {
            if (ModelState.IsValid)
            {
                var ultimoCredito = await _context.Creditos.OrderByDescending(c => c.IdCredito).FirstOrDefaultAsync();

                int siguienteNumero = 1;

                if (ultimoCredito != null)
                {
                    int numeroActual = int.Parse(ultimoCredito.NroCredito);

                    siguienteNumero = numeroActual + 1;
                }

                credito.NroCredito = siguienteNumero.ToString("D4");

                _context.Add(credito);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["IdPersona"] = new SelectList(_context.Personas, "IdPersona", "Apellido", credito.IdPersona);
            return View(credito);
        }

        // GET: Credito/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var credito = await _context.Creditos.FindAsync(id);
            if (credito == null)
            {
                return NotFound();
            }
            ViewData["IdPersona"] = new SelectList(_context.Personas, "IdPersona", "Apellido", credito.IdPersona);
            return View(credito);
        }

        // POST: Credito/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdCredito,NroCredito,Monto,Intereses,Cuotas,Estado,IdPersona")] Credito credito)
        {
            if (id != credito.IdCredito)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(credito);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CreditoExists(credito.IdCredito))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["IdPersona"] = new SelectList(_context.Personas, "IdPersona", "Apellido", credito.IdPersona);
            return View(credito);
        }

        // GET: Credito/ActualizarIntereses
        [HttpGet]
        public IActionResult ActualizarIntereses()
        {
            return View();
        }

        // POST: Credito/ActualizarIntereses
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ActualizarIntereses(decimal porcentaje)
        {
            if (porcentaje <= 0)
            {
                ViewBag.Error = "El porcentaje debe ser mayor a cero.";
                return View();
            }

            decimal factor = porcentaje / 100;

            var creditos = await _context.Creditos.Where(c => c.Estado == true).ToListAsync();

            foreach (var c in creditos)
            {
                decimal nuevoInteres = c.Monto * factor;
                c.Intereses += nuevoInteres;
            }

            await _context.SaveChangesAsync();

            TempData["Mensaje"] = $"Éxito: Se aplicó un interés del {porcentaje}% sobre el monto de {creditos.Count} créditos activos.";

            return RedirectToAction("Index");
           
        }

        public async Task<IActionResult> ListarCreditosSaldados()
        {
            var creditosSaldados = await _context.Creditos.Where(c => c.Estado == false).ToListAsync();

            return View(creditosSaldados);
        }

        private bool CreditoExists(int id)
        {
            return _context.Creditos.Any(e => e.IdCredito == id);
        }
    }
}
