using App.Datos.Repositorios;
using App.Negocio.Interfaces;
using App.Negocio.Servicios;
namespace App.Presentacion.Formularios;

public partial class LoginFrm : Form
{
    private readonly IAutenticacionServicio _auth;
    public LoginFrm() { InitializeComponent(); _auth = new AutenticacionServicio(new UsuarioRepositorio()); }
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
            Hide(); new MainFrm(r.Usuario!).ShowDialog(); Close();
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