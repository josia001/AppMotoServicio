using Microsoft.AspNetCore.Mvc;
using System.Data;
using Microsoft.Data.SqlClient;
using AppMotoServicio.Models;

namespace AppMotoServicio.Controllers
{
    public class PasajeroController : Controller
    {
        private readonly string _connectionString;

        public PasajeroController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        // ===========================
        // REGISTRO
        // ===========================
        [HttpGet]
        public IActionResult Registro()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Registro(Usuario usuario)
        {
            if (!ModelState.IsValid)
                return View(usuario);

            try
            {
                // 🔐 Encriptar contraseña
                string hashedPassword = BCrypt.Net.BCrypt.HashPassword(usuario.Contrasena);

                using SqlConnection con = new SqlConnection(_connectionString);
                using SqlCommand cmd = new SqlCommand("sp_RegistrarPasajero", con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Nombre", usuario.Nombre);
                cmd.Parameters.AddWithValue("@Apellido", usuario.Apellido);
                cmd.Parameters.AddWithValue("@Correo", usuario.Correo);
                cmd.Parameters.AddWithValue("@Telefono", (object)usuario.Telefono ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Cedula", usuario.Cedula);
                cmd.Parameters.AddWithValue("@Direccion", (object)usuario.Direccion ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Contrasena", hashedPassword);

                con.Open();

                using SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    int resultado = Convert.ToInt32(reader["Resultado"]);
                    string mensaje = reader["Mensaje"].ToString();

                    if (resultado == 1)
                    {
                        TempData["Success"] = mensaje;
                        return RedirectToAction("Login");
                    }
                    else
                    {
                        ModelState.AddModelError("", mensaje);
                        return View(usuario);
                    }
                }

                ModelState.AddModelError("", "No se obtuvo respuesta del servidor.");
                return View(usuario);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error: " + ex.Message);
                return View(usuario);
            }
        }

        // ===========================
        // LOGIN
        // ===========================
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string correo, string contrasena)
        {
            if (string.IsNullOrWhiteSpace(correo) || string.IsNullOrWhiteSpace(contrasena))
            {
                ModelState.AddModelError("", "Correo y contraseña son requeridos.");
                return View();
            }

            try
            {
                using SqlConnection con = new SqlConnection(_connectionString);
                using SqlCommand cmd = new SqlCommand("sp_LoginPasajero", con);

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Correo", correo.Trim());

                con.Open();

                using SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    string hash = reader["Contrasena"].ToString();

                    if (BCrypt.Net.BCrypt.Verify(contrasena, hash))
                    {
                        // ✅ Guardar sesión
                        HttpContext.Session.SetInt32("IdUsuario", Convert.ToInt32(reader["IdUsuario"]));
                        HttpContext.Session.SetString("Nombre", reader["Nombre"].ToString());

                        return RedirectToAction("Index", "Home");
                    }
                }

                ModelState.AddModelError("", "Correo o contraseña incorrectos.");
                return View();
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error: " + ex.Message);
                return View();
            }
        }

        // ===========================
        // LOGOUT
        // ===========================
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}