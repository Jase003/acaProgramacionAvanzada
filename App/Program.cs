using App.Datos.Repositorios;
using App.Negocio.Servicios;
using App.Presentacion.Formularios;

using DotNetEnv;
using System.IO;

namespace App
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Busca .env caminando hacia arriba desde el exe y el directorio actual.
            // No se lee el archivo aquí; DotNetEnv lo carga internamente.
            CargarEnv();

            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            // Manejador global de excepciones no capturadas
            Application.ThreadException += (s, e) =>
            {
                MessageBox.Show("Ocurrió un error inesperado.\n\n" + e.Exception.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            };
            AppDomain.CurrentDomain.UnhandledException += (s, e) =>
            {
                if (e.ExceptionObject is Exception ex)
                    MessageBox.Show("Error fatal.\n\n" + ex.Message,
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            };

            // Composition root: Presentacion no conoce implementaciones de Datos.
            var autenticacion = new AutenticacionServicio(new UsuarioRepositorio());
            var ingreso = new IngresoServicio(new ProductoRepositorio(), new BodegaRepositorio(), new MovimientoRepositorio());
            var inventario = new InventarioServicio(new InventarioRepositorio());
            Application.Run(new LoginFrm(autenticacion, usuario => new MainFrm(usuario, ingreso, inventario)));
        }

        private static void CargarEnv()
        {
            // Solo carga .env si está en la carpeta de la solución (marcada por App.slnx).
            // Así se evita cargar .env ajenos de carpetas padre y no se sobrescriben
            // variables de entorno del sistema (clobber: false) en producción.
            foreach (var baseDir in new[] { AppContext.BaseDirectory, Directory.GetCurrentDirectory() })
            {
                var dir = new DirectoryInfo(baseDir);
                for (var i = 0; i < 10 && dir != null; i++, dir = dir.Parent)
                {
                    var solucion = Path.Combine(dir.FullName, "App.slnx");
                    if (File.Exists(solucion))
                    {
                        var env = Path.Combine(dir.FullName, ".env");
                        if (File.Exists(env) && string.IsNullOrEmpty(Environment.GetEnvironmentVariable("APP_DB_CONNECTION")))
                        {
                            // Solo carga .env si la variable no viene ya del sistema (produccion).
                            Env.Load(env);
                        }
                        return; // solución encontrada: no seguir buscando
                    }
                }
            }
        }
    }
}
