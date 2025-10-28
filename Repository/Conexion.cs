using MySql.Data.MySqlClient;

namespace Repository
{
    public class Conexion
    {
        // --- Atributos de la Conexión ---
        private readonly string _servidor = "localhost"; // o 127.0.0.1
        private readonly string _puerto = "3306";
        private readonly string _usuario = "root";
        private readonly string _password = "root"; // ¡Cambia esto por tu contraseña real!
        private readonly string _baseDeDatos = "biblioteca";
        private readonly string _cadenaConexion;

        // --- Implementación del Patrón Singleton ---
        private static Conexion? _instancia = null;
        private static readonly object _lock = new object(); // Para seguridad en hilos

        // El constructor es PRIVADO para que no se pueda instanciar desde fuera
        private Conexion()
        {
            _cadenaConexion = $"Server={_servidor};Port={_puerto};Database={_baseDeDatos};Uid={_usuario};Pwd={_password};";
        }

        // Método público y estático para obtener la única instancia
        public static Conexion getInstancia()
        {
            // Doble verificación para eficiencia y seguridad en ambientes multi-hilo
            if (_instancia == null)
            {
                lock (_lock)
                {
                    if (_instancia == null)
                    {
                        _instancia = new Conexion();
                    }
                }
            }
            return _instancia;
        }

        // --- Métodos para la Conexión ---
        public MySqlConnection CrearConexion()
        {
            return new MySqlConnection(_cadenaConexion);
        }
    }
}