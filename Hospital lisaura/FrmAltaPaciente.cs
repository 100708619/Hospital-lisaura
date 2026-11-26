namespace Hospital_lisaura;

public partial class FrmAltaPaciente : FormularioBase
{
    public FrmAltaPaciente()
    {
        InitializeComponent();
        ConfigurarTabla(dgvAltas);
        CargarPacientes(cboPaciente);
        dtpFechaAlta.Value = DateTime.Now;
        btnDarAlta.Click += (_, _) => DarAlta();
        Refrescar();
    }

    private void DarAlta()
    {
        if (cboPaciente.SelectedItem is not Paciente paciente)
        {
            Error("Seleccione el paciente que recibirá el alta.");
            return;
        }

        var motivo = rtbDiagnosticoFinal.Text.Trim();
        if (string.IsNullOrWhiteSpace(motivo))
        {
            Error("Indique el motivo o condición de alta.");
            rtbDiagnosticoFinal.Focus();
            return;
        }

        var observaciones = rtbObservaciones.Text.Trim();
        if (dtpFechaAlta.Value > DateTime.Now)
        {
            Error("La fecha y hora de alta no pueden estar en el futuro.");
            dtpFechaAlta.Focus();
            return;
        }

        if (string.IsNullOrWhiteSpace(txtFirmaDoctor.Text))
        {
            Error("Ingrese la firma del doctor que autoriza el alta.");
            txtFirmaDoctor.Focus();
            return;
        }

        if (string.IsNullOrWhiteSpace(txtFirmaSalida.Text))
        {
            Error("Ingrese la firma del paciente o responsable de salida.");
            txtFirmaSalida.Focus();
            return;
        }

        var ingreso = Datos.Ingresos.LastOrDefault(i => i.Paciente == paciente && i.Activo);
        if (ingreso == null)
        {
            Error("El paciente no tiene una admisión activa para cerrar.");
            return;
        }

        var diagnosticoFinal = string.IsNullOrWhiteSpace(observaciones)
            ? motivo
            : $"{motivo}{Environment.NewLine}Observaciones: {observaciones}";

        ingreso.Activo = false;
        Datos.LiberarCama(paciente);
        Datos.Altas.Add(new Alta
        {
            Paciente = paciente,
            Fecha = dtpFechaAlta.Value,
            DiagnosticoFinal = diagnosticoFinal,
            FirmaDoctorAlta = txtFirmaDoctor.Text.Trim(),
            FirmaPacienteResponsable = txtFirmaSalida.Text.Trim()
        });

        LimpiarCampos();
        Refrescar();
        MessageBox.Show("Alta registrada correctamente.", "Alta del paciente", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void LimpiarCampos()
    {
        rtbDiagnosticoFinal.Clear();
        rtbObservaciones.Clear();
        txtFirmaDoctor.Clear();
        txtFirmaSalida.Clear();
        dtpFechaAlta.Value = DateTime.Now;
    }

    private void Refrescar()
    {
        ActualizarTabla(
            dgvAltas,
            Datos.Altas.Select(alta => new
            {
                alta.Paciente.Expediente,
                Paciente = $"{alta.Paciente.Nombre} {alta.Paciente.Apellido}",
                alta.Fecha,
                alta.DiagnosticoFinal,
                alta.FirmaDoctorAlta,
                alta.FirmaPacienteResponsable
            }).ToList());
    }
}
