using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace AutosColombia.Controllers
{
    public class LoginController : Controller
    {
        private const string UsuariosDemoJson = @"[
            {
                ""usuario"":""admin"",
                ""nombreCompleto"":""Juan Beltran"",
                ""clave"":""1234"",
                ""rol"":""Administrador"",
                ""estado"":""Activo""
            }
         /*   {
                ""usuario"":""encargado"",
                ""nombreCompleto"":""Ferney Echeverri"",
                ""clave"":""56789"",
                ""rol"":""Encargado"",
                ""estado"":""Activo""
            },
            {
                ""usuario"":""encargado"",
                ""nombreCompleto"":""Maria Fernanda"",
                ""clave"":""01234"",
                ""rol"":""Encargado"",
                ""estado"":""Inactivo""
            }*/
        ]";

        public class LoginUser
        {
            public string? usuario { get; set; }
            public string? nombreCompleto { get; set; }
            public string? clave { get; set; }
            public string? rol { get; set; }
            public string? estado { get; set; }
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Ingresar(string usuario, string clave, string? usuariosJson)
        {
            var lista = LeerUsuarios(usuariosJson);
            var encontrado = lista.FirstOrDefault(x =>
                string.Equals((x.usuario ?? "").Trim(), (usuario ?? "").Trim(), StringComparison.OrdinalIgnoreCase)
                && (x.clave ?? "") == (clave ?? ""));

            if (encontrado == null)
            {
                ViewBag.Error = "Datos incorrectos";
                return View("Index");
            }

            if (!string.Equals(encontrado.estado, "Activo", StringComparison.OrdinalIgnoreCase))
            {
                ViewBag.Error = "Este usuario no está activo.";
                return View("Index");
            }

            var rol = string.Equals(encontrado.rol, "Administrador", StringComparison.OrdinalIgnoreCase)
                ? "Administrador"
                : "Encargado";

            HttpContext.Session.SetString("usuario", encontrado.usuario ?? usuario ?? "");
            HttpContext.Session.SetString("nombreCompleto", encontrado.nombreCompleto ?? encontrado.usuario ?? usuario ?? "");
            HttpContext.Session.SetString("rol", rol);

            return RedirectToAction("Index", "Parqueo");
        }

        public IActionResult Salir()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index");
        }

        private static List<LoginUser> LeerUsuarios(string? usuariosJson)
        {
            var opciones = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

            try
            {
                var lista = JsonSerializer.Deserialize<List<LoginUser>>(string.IsNullOrWhiteSpace(usuariosJson) ? UsuariosDemoJson : usuariosJson, opciones);
                if (lista != null && lista.Count > 0)
                {
                    return lista;
                }
            }
            catch
            {
            }

            return JsonSerializer.Deserialize<List<LoginUser>>(UsuariosDemoJson, opciones) ?? new List<LoginUser>();
        }
    }
}
