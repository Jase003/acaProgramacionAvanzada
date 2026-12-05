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
            // Orden de precedencia: variable de entorno -> .env junto al exe -> .env de la solución.
            // No se lee el archivo aquí; DotNetEnv lo carga internamente.
            CargarEnv();

            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("APP_DB_CONNECTION")))
            {
                MessageBox.Show(
                    "No se encontró la configuración de la base de datos.\n\n" +
                    "Define la variable de entorno APP_DB_CONNECTION o coloca un archivo .env " +
                    "junto al ejecutable (o en la raíz de la solución en desarrollo).",
                    "Configuración faltante", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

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
            var salida = new SalidaServicio(new ProductoRepositorio(), new BodegaRepositorio(), new SalidaRepositorio());
            var inventario = new InventarioServicio(new InventarioRepositorio());
            Application.Run(new LoginFrm(autenticacion, usuario => new MainFrm(usuario, ingreso, salida, inventario)));
        }

        private static void CargarEnv()
        {
            // 1) Variable del sistema/entorno: tiene prioridad en producción.
            //    Si ya existe, no se carga ningún archivo y no se sobrescribe.
            if (!string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("APP_DB_CONNECTION")))
                return;

            // 2) .env junto al ejecutable: permite mover la carpeta de salida a cualquier ruta.
            var juntoAlExe = Path.Combine(AppContext.BaseDirectory, ".env");
            if (File.Exists(juntoAlExe))
            {
                Env.Load(juntoAlExe);
                if (!string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("APP_DB_CONNECTION")))
                    return;
            }

            // 3) .env en la raíz de la solución (desarrollo), marcada por App.slnx.
            //    Así se evita cargar .env ajenos de carpetas padre.
            foreach (var baseDir in new[] { AppContext.BaseDirectory, Directory.GetCurrentDirectory() })
            {
                var dir = new DirectoryInfo(baseDir);
                for (var i = 0; i < 10 && dir != null; i++, dir = dir.Parent)
                {
                    if (File.Exists(Path.Combine(dir.FullName, "App.slnx")))
                    {
                        var env = Path.Combine(dir.FullName, ".env");
                        if (File.Exists(env)) Env.Load(env);
                        return; // solución encontrada: no seguir buscando
                    }
                }
            }
        }
    }
}
