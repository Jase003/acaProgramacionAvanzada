using App.Datos.Interfaces;
using App.Negocio.Interfaces;
using App.Negocio.Modelos;
namespace App.Negocio.Servicios;

public class AutenticacionServicio : IAutenticacionServicio
{
    private readonly IUsuarioRepositorio _usuarios;
    public AutenticacionServicio(IUsuarioRepositorio u) => _usuarios = u;
    public async Task<ResultadoLogin> IniciarSesionAsync(string nombreUsuario, string password)
    {
        if (string.IsNullOrWhiteSpace(nombreUsuario)) return ResultadoLogin.Error("Ingresa tu usuario.");
        if (string.IsNullOrWhiteSpace(password)) return ResultadoLogin.Error("Ingresa tu contraseña.");
        var u = await _usuarios.ObtenerPorNombreUsuarioAsync(nombreUsuario.Trim());
        if (u is null) return ResultadoLogin.Error("Usuario o contraseña incorrectos.");
        if (!u.Activo) return ResultadoLogin.Error("Tu cuenta está desactivada.");
        bool ok; try { ok = BCrypt.Net.BCrypt.Verify(password, u.PasswordHash); }
        catch (BCrypt.Net.SaltParseException) { ok = false; }
        if (!ok) return ResultadoLogin.Error("Usuario o contraseña incorrectos.");
        return ResultadoLogin.Ok(u);
    }
}