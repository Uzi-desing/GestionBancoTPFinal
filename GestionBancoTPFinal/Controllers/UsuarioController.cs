using GestionBancoTPFinal.Models;
using Microsoft.AspNetCore.Mvc;

namespace GestionBancoTPFinal.Controllers
{
    public class UsuarioController : Controller
    {
        private readonly BancoContext _context;

        public UsuarioController(BancoContext context) 
        { 
            _context = context;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        //POST de Login
        [HttpPost]
        public IActionResult Login(string nombreUsuario, string password)
        {
            if (string.IsNullOrEmpty(nombreUsuario) || string.IsNullOrEmpty(password))
            {
                ViewBag.Error = "Debe ingresar usuario y password";
                return View();
            }

            var usuario = _context.Usuarios.FirstOrDefault(u => u.NombreUsuario == nombreUsuario && u.Passwords == password);

            if (usuario != null)
            {
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "Usuario o Contraseña incorrecta";

            return View();
        }

        //POST De Register
        [HttpPost]
        public async Task<IActionResult> Register([Bind("NombreUsuario,Passwords")] Usuario nuevoUsuario)
        {
            if (string.IsNullOrWhiteSpace(nuevoUsuario.NombreUsuario) || string.IsNullOrWhiteSpace(nuevoUsuario.Passwords))
            {
                ViewBag.Error = "Debe completar todos los campos.";
                return View(nuevoUsuario);
            }

            var existe = _context.Usuarios.Any(u => u.NombreUsuario == nuevoUsuario.NombreUsuario);
            if (existe)
            {
                ViewBag.Error = "El usuario ya existe.";
                return View(nuevoUsuario);
            }

            _context.Usuarios.Add(nuevoUsuario);
            await _context.SaveChangesAsync();

            TempData["RegistroExitoso"] = "Usuario registrado correctamente. Ahora podés iniciar sesión.";
            return RedirectToAction("Login");
        }
    }
}
