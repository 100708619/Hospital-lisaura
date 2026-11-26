namespace Hospital_lisaura;

public partial class FrmImagenes : FormularioBase
{
    public FrmImagenes()
    {
        InitializeComponent();
        ConfigurarTabla(dgvEstudios);
        CargarPacientes(cboPaciente);
        if (cboTipoEstudio.Items.Count > 0) cboTipoEstudio.SelectedIndex = 0;
        btnSolicitar.Click += (_, _) => Solicitar();
        btnGuardarResultado.Click += (_, _) => GuardarResultado();
        Refrescar();
    }

    private Laboratorio? Actual()
    {
        if (dgvEstudios.CurrentRow?.Cells[0].Value is int id)
        {
            return Datos.Estudios.FirstOrDefault(e => e.Id == id);
        }

        return null;
    }

    private void Solicitar()
    {
        if (cboPaciente.SelectedItem is not Paciente paciente)
        {
            Error("Seleccione el paciente del estudio.");
            return;
        }

        if (cboTipoEstudio.SelectedItem is not string tipoEstudio || string.IsNullOrWhiteSpace(tipoEstudio))
        {
            Error("Seleccione el tipo de estudio o imagen.");
            return;
        }

        Datos.Estudios.Add(new Laboratorio
        {
            Id = Datos.SiguienteEstudio,
            Paciente = paciente,
            TipoEstudio = tipoEstudio,
            Fecha = DateTime.Now
        });

        rtbResultado.Clear();
        Refrescar();
        MessageBox.Show("Estudio de imagen solicitado correctamente.", "Imágenes Médicas", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void GuardarResultado()
    {
        var estudio = Actual();
        if (estudio == null)
        {
            Error("Seleccione un estudio de la tabla.");
            return;
        }

        var resultado = rtbResultado.Text.Trim();
        if (string.IsNullOrWhiteSpace(resultado))
        {
            Error("Escriba el resultado o informe médico.");
            rtbResultado.Focus();
            return;
        }

        estudio.Resultado = resultado;
        Refrescar();
        MessageBox.Show("Resultado guardado correctamente.", "Imágenes Médicas", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void Refrescar()
    {
        ActualizarTabla(
            dgvEstudios,
            Datos.Estudios
                .Where(estudio => estudio.TipoEstudio is "Rayos X" or "Sonografía" or "Resonancia" or "Tomografía")
                .Select(estudio => new
                {
                    estudio.Id,
                    Expediente = estudio.Paciente?.Expediente ?? "Sin expediente",
                    estudio.TipoEstudio,
                    estudio.Resultado,
                    estudio.Fecha
                }).ToList());
    }
}
