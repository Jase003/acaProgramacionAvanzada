using App.Entidades;
using App.Negocio.Interfaces;
namespace App.Presentacion.Formularios;

public partial class IngresoFrm : Form
{
    // null! solo para el diseñador. En runtime los inyecta MainFrm.
    private readonly IIngresoServicio _ingreso = null!;
    private readonly Usuario _usuario = null!;

    public IngresoFrm()
    {
        InitializeComponent();
    }

    public IngresoFrm(IIngresoServicio ingreso, Usuario usuario) : this()
    {
        _ingreso = ingreso;
        _usuario = usuario;
    }

    private async void IngresoFrm_Load(object? sender, EventArgs e)
    {
        if (_ingreso is null) return;   // modo diseñador

        try
        {
            var bodegas = await _ingreso.ObtenerBodegasAsync();
            var productos = await _ingreso.ObtenerProductosAsync();

            // Primero DisplayMember/ValueMember, después DataSource.
            cboBodega.DisplayMember = nameof(Bodega.Etiqueta);
            cboBodega.ValueMember = nameof(Bodega.IdBodega);
            cboBodega.DataSource = bodegas;

            cboProducto.DisplayMember = nameof(Producto.Etiqueta);
            cboProducto.ValueMember = nameof(Producto.IdProducto);
            cboProducto.DataSource = productos;
            cboProducto.SelectedIndex = -1;   // obliga a elegir el producto a propósito

            if (bodegas.Count == 0 || productos.Count == 0)
            {
                MessageBox.Show("No hay bodegas o productos activos. Crea al menos uno en la base de datos.",
                    "Ingreso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnGuardar.Enabled = false;
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("No se pudieron cargar los datos.\n" + ex.Message,
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            btnGuardar.Enabled = false;
        }
    }

    private async void btnGuardar_Click(object? sender, EventArgs e)
    {
        // SelectedValue es null si no hay nada elegido.
        int idBodega = cboBodega.SelectedValue is int b ? b : 0;
        int idProducto = cboProducto.SelectedValue is int p ? p : 0;

        btnGuardar.Enabled = false; UseWaitCursor = true;
        try
        {
            var r = await _ingreso.RegistrarIngresoAsync(
                idProducto, idBodega, nudCantidad.Value, txtObservacion.Text, _usuario.IdUsuario);

            if (!r.Exitoso)
            {
                MessageBox.Show(r.Mensaje, "Ingreso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show($"Ingreso registrado (movimiento #{r.IdMovimiento}).",
                "Ingreso", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Limpiar para registrar otro ingreso
            nudCantidad.Value = 0;
            txtObservacion.Clear();
            cboProducto.SelectedIndex = -1;
            cboProducto.Focus();
        }
        catch (Exception ex)
        {
            MessageBox.Show("No se pudo registrar el ingreso.\n" + ex.Message,
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally { UseWaitCursor = false; btnGuardar.Enabled = true; }
    }

    private void btnCerrar_Click(object? sender, EventArgs e) => Close();
}
