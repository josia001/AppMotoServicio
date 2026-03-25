namespace AppMotoServicio.Models
{
    public class Usuario
    {
        public int IdUsuario { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Correo { get; set; }
        public string Telefono { get; set; }
        public string Cedula { get; set; }
        public string Direccion { get; set; }
        public string Contrasena { get; set; }
        public string Estado { get; set; }
        public int IdRol { get; set; }
    }
}
