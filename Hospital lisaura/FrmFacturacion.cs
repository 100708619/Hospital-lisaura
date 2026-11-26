namespace Hospital_lisaura;

public partial class FrmFacturacion : FormularioBase
{
    public FrmFacturacion()
    {
        InitializeComponent();
        ConfigurarTabla(dgvFacturas);
        CargarPacientes(cboPaciente);
        btnCalcular.Click += (_, _) => Calcular();
        btnGuardarFactura.Click += (_, _) => Guardar();
        Refrescar();
    }

    private bool ObtenerImportes(out decimal hospitalizacion, out decimal laboratorio, out decimal medicamentos, out decimal cobertura)
    {
        hospitalizacion = 0;
        laboratorio = 0;
        medicamentos = 0;
        cobertura = 0;

        if (!LeerImporte(txtCostoHospitalizacion, "el costo de hospitalización", out hospitalizacion) ||
            !LeerImporte(txtCostoLaboratorio, "el costo de laboratorio e imágenes", out laboratorio) ||
            !LeerImporte(txtCostoMedicamentos, "el costo de medicamentos", out medicamentos) ||
            !LeerImporte(txtCoberturaSeguro, "la cobertura del seguro", out cobertura))
        {
            return false;
        }

        var total = hospitalizacion + laboratorio + medicamentos;
        if (cobertura > total)
        {
            Error("La cobertura del seguro no puede superar el total de servicios.");
            txtCoberturaSeguro.Focus();
            return false;
        }

        return true;
    }

    private bool LeerImporte(TextBox campo, string descripcion, out decimal importe)
    {
        if (!decimal.TryParse(campo.Text.Trim(), out importe) || importe < 0)
        {
            Error($"Ingrese un importe válido para {descripcion}. Use valores iguales o mayores que cero.");
            campo.Focus();
            return false;
        }

        return true;
    }

    private bool CalcularImportes(out decimal total, out decimal montoPaciente)
    {
        total = 0;
        montoPaciente = 0;
        if (!ObtenerImportes(out var hospitalizacion, out var laboratorio, out var medicamentos, out var cobertura))
        {
            return false;
        }

        total = hospitalizacion + laboratorio + medicamentos;
        montoPaciente = total - cobertura;
        txtTotal.Text = total.ToString("0.00");
        txtMontoPaciente.Text = montoPaciente.ToString("0.00");
        return true;
    }

    private void Calcular()
    {
        CalcularImportes(out _, out _);
    }

    private void Guardar()
    {
        if (cboPaciente.SelectedItem is not Paciente paciente)
        {
            Error("Seleccione el paciente de la factura.");
            return;
        }

        if (!CalcularImportes(out _, out _))
        {
            return;
        }

        ObtenerImportes(out var hospitalizacion, out var laboratorio, out var medicamentos, out var cobertura);
        Datos.Facturas.Add(new Factura
        {
            Id = Datos.SiguienteFactura,
            Paciente = paciente,
            CostoHospitalizacion = hospitalizacion,
            CostoLaboratorio = laboratorio,
            CostoMedicamentos = medicamentos,
            CoberturaSeguro = cobertura,
            Fecha = DateTime.Now
        });

        Refrescar();
        MessageBox.Show("Factura guardada correctamente.", "Facturación", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void Refrescar()
    {
        ActualizarTabla(
            dgvFacturas,
            Datos.Facturas.Select(factura => new
            {
                factura.Id,
                factura.Paciente.Expediente,
                factura.CostoHospitalizacion,
                factura.CostoLaboratorio,
                factura.CostoMedicamentos,
                factura.Total,
                factura.CoberturaSeguro,
                factura.MontoPaciente,
                factura.Fecha
            }).ToList());
    }

    private void grpDatos_Enter(object sender, EventArgs e)
    {

    }
}
