using App.Datos.Interfaces;
using App.Negocio.Interfaces;
using App.Negocio.Modelos;

namespace App.Negocio.Servicios;

public class AutenticacionServicio : IAutenticacionServicio
{
    private readonly IUsuarioRepositorio _usuarios;

    // Control de intentos fallidos por usuario
    private readonly Dictionary<string, (int intentos, DateTime bloqueadoHasta)> _intentos = new();
    private const int MaxIntentos = 5;
    private static readonly TimeSpan TiempoBloqueo = TimeSpan.FromMinutes(5);

    public AutenticacionServicio(IUsuarioRepositorio usuarios)
    {
        _usuarios = usuarios;
    }

    public async Task<ResultadoLogin> IniciarSesionAsync(string nombreUsuario, string password)
    {
        if (string.IsNullOrWhiteSpace(nombreUsuario))
            return ResultadoLogin.Error("Ingresa tu usuario.");

        if (string.IsNullOrWhiteSpace(password))
            return ResultadoLogin.Error("Ingresa tu contraseña.");

        var clave = nombreUsuario.Trim().ToLowerInvariant();

        // Verificar bloqueo temporal
        if (_intentos.TryGetValue(clave, out var estado) && estado.bloqueadoHasta > DateTime.UtcNow)
        {
            var segundos = (int)(estado.bloqueadoHasta - DateTime.UtcNow).TotalSeconds;
            return ResultadoLogin.Error($"Demasiados intentos fallidos. Intenta de nuevo en {segundos} segundos.");
        }

        var usuario = await _usuarios.ObtenerPorNombreUsuarioAsync(nombreUsuario.Trim());

        if (usuario is null)
        {
            RegistrarIntentoFallido(clave);
            return ResultadoLogin.Error("Usuario o contraseña incorrectos.");
        }

        if (!usuario.Activo)
            return ResultadoLogin.Error("Tu cuenta está desactivada. Contacta al administrador.");

        bool passwordValida;
        try
        {
            passwordValida = BCrypt.Net.BCrypt.Verify(password, usuario.PasswordHash);
        }
        catch (BCrypt.Net.SaltParseException)
        {
            passwordValida = false;
        }

        if (!passwordValida)
        {
            RegistrarIntentoFallido(clave);
            return ResultadoLogin.Error("Usuario o contraseña incorrectos.");
        }

        // Login exitoso: limpiar intentos
        _intentos.Remove(clave);
        return ResultadoLogin.Ok(usuario);
    }

    private void RegistrarIntentoFallido(string clave)
    {
        if (!_intentos.TryGetValue(clave, out var estado))
            estado = (0, DateTime.MinValue);

        estado.intentos++;
        if (estado.intentos >= MaxIntentos)
            estado.bloqueadoHasta = DateTime.UtcNow.Add(TiempoBloqueo);

        _intentos[clave] = estado;
    }
}
