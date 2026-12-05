using App.Entidades;
using App.Negocio.Interfaces;
namespace App.Presentacion.Formularios;

public partial class MainFrm : Form
{
    private readonly Usuario? _usuario;
    private readonly IIngresoServicio? _ingreso;
    private readonly ISalidaServicio? _salida;
    private readonly IInventarioServicio? _inventario;

    public MainFrm() : this(null, null, null, null) { }

    public MainFrm(Usuario? usuario, IIngresoServicio? ingreso, ISalidaServicio? salida, IInventarioServicio? inventario)
    {
        InitializeComponent();
        _usuario = usuario;
        _ingreso = ingreso;
        _salida = salida;
        _inventario = inventario;
        if (usuario is not null) Text = $"Sistema — {usuario.NombreCompleto} ({usuario.NombreRol})";
    }
    private async void MainFrm_Load(object? sender, EventArgs e)
    {
        await CargarInventarioAsync();
    }

    private async Task CargarInventarioAsync()
    {
        if (_inventario is null) return; // modo diseñador

        try
        {
            var lista = await _inventario.ObtenerInventarioAsync();
            dataGridView1.DataSource = lista;
        }
        catch (Exception ex)
        {
            MessageBox.Show("No se pudo cargar el inventario.\n" + ex.Message,
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
    private void btnIngreso_Click(object? sender, EventArgs e)
    {
        if (_ingreso is null || _usuario is null) return;
        using var frm = new IngresoFrm(_ingreso, _usuario);
        frm.ShowDialog(this);
    }

    private void btnSalida_Click(object? sender, EventArgs e)
    {
        if (_salida is null || _usuario is null) return;
        using var frm = new SalidaFrm(_salida, _usuario);
        frm.ShowDialog(this);
    }

    private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
    {

    }

    private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
    {

    }
}
