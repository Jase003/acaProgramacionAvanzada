using App.Entidades;
using App.Negocio.Interfaces;
using App.Negocio.Servicios;
namespace App.Presentacion.Formularios;

public partial class LoginFrm : Form
{
    // null! solo para el diseñador (design-time). En runtime Program.cs inyecta el servicio.
    private readonly IAutenticacionServicio _auth = null!;
    // Fábrica que crea la ventana principal con el usuario ya autenticado.
    private readonly Func<Usuario, Form> _crearPrincipal = null!;

    public LoginFrm() : this(null!, null!) { }

    public LoginFrm(IAutenticacionServicio autenticacion, Func<Usuario, Form> crearPrincipal)
    {
        InitializeComponent();
        _auth = autenticacion;
        _crearPrincipal = crearPrincipal;
    }
    private async void btnLogin_Click(object sender, EventArgs e)
    {
        btnLogin.Enabled = false; UseWaitCursor = true;
        try
        {
            var r = await _auth.IniciarSesionAsync(txtUser.Text, txtPassword.Text);
            if (!r.Exitoso)
            {
                MessageBox.Show(r.Mensaje, "Inicio de sesión", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Clear(); txtPassword.Focus(); return;
            }
            Hide(); _crearPrincipal(r.Usuario!).ShowDialog(); Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show("No se pudo conectar.\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally { UseWaitCursor = false; btnLogin.Enabled = true; }
    }
    private void btnCancel_Click(object sender, EventArgs e) => Close();
    private void LoginFrm_Load(object sender, EventArgs e) => txtUser.Focus();
}