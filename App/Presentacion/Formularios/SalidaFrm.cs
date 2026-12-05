using App.Entidades;
using App.Negocio.Interfaces;
namespace App.Presentacion.Formularios;

public partial class SalidaFrm : Form
{
    // null! solo para el diseñador. En runtime los inyecta MainFrm.
    private readonly ISalidaServicio _salida = null!;
    private readonly Usuario _usuario = null!;

    public SalidaFrm()
    {
        InitializeComponent();
    }

    public SalidaFrm(ISalidaServicio salida, Usuario usuario) : this()
    {
        _salida = salida;
        _usuario = usuario;
    }

    private async void SalidaFrm_Load(object? sender, EventArgs e)
    {
        if (_salida is null) return;   // modo diseñador

        try
        {
            var bodegas = await _salida.ObtenerBodegasAsync();
            var productos = await _salida.ObtenerProductosAsync();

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
                    "Salida", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            var r = await _salida.RegistrarSalidaAsync(
                idProducto, idBodega, nudCantidad.Value, txtObservacion.Text, _usuario.IdUsuario);

            if (!r.Exitoso)
            {
                MessageBox.Show(r.Mensaje, "Salida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show($"Salida registrada (movimiento #{r.IdMovimiento}).",
                "Salida", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Limpiar para registrar otra salida
            nudCantidad.Value = 0;
            txtObservacion.Clear();
            cboProducto.SelectedIndex = -1;
            cboProducto.Focus();
        }
        catch (Exception ex)
        {
            MessageBox.Show("No se pudo registrar la salida.\n" + ex.Message,
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally { UseWaitCursor = false; btnGuardar.Enabled = true; }
    }

    private void btnCerrar_Click(object? sender, EventArgs e) => Close();
}
