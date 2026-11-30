using App.Entidades;
namespace App.Presentacion.Formularios;

public partial class MainFrm : Form
{
    public MainFrm() : this(null) { }
    public MainFrm(Usuario? usuario)
    {
        InitializeComponent();
        if (usuario is not null) Text = $"Sistema — {usuario.NombreCompleto} ({usuario.NombreRol})";
    }
}