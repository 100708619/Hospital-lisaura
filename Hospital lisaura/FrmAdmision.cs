namespace Hospital_lisaura;

public partial class FrmAdmision : FormularioBase
{
    public FrmAdmision()
    {
        InitializeComponent();
        ConfigurarTabla(dgvIngresos);
        cboMedico.Items.AddRange(new[] { "Dr. García", "Dra. López", "Dr. Martínez" });
        cboMedico.SelectedIndex = 0;
        dtpFechaIngreso.Value = DateTime.Now;
        btnRegistrarIngreso.Click += (_, _) => Registrar();
        CargarPacientes(cboPaciente);
        Refrescar();
    }

    private void Registrar()
    {
        if (cboPaciente.SelectedItem is not Paciente p)
        {
            Error("Seleccione el paciente que será admitido.");
            return;
        }

        var motivo = txtMotivo.Text.Trim();
        if (string.IsNullOrWhiteSpace(motivo))
        {
            Error("Indique el motivo de la admisión.");
            txtMotivo.Focus();
            return;
        }

        if (cboMedico.SelectedItem is not string medico || string.IsNullOrWhiteSpace(medico))
        {
            Error("Seleccione el médico responsable.");
            cboMedico.Focus();
            return;
        }

        if (dtpFechaIngreso.Value > DateTime.Now)
        {
            Error("La fecha y hora de ingreso no pueden estar en el futuro.");
            dtpFechaIngreso.Focus();
            return;
        }

        if (Datos.TieneIngresoActivo(p))
        {
            Error("El paciente ya tiene un ingreso activo.");
            return;
        }

        Datos.Ingresos.Add(new Ingreso
        {
            Paciente = p,
            FechaIngreso = dtpFechaIngreso.Value,
            Motivo = motivo,
            Medico = medico
        });

        Refrescar();
        MessageBox.Show("Ingreso registrado.");
    }

    private void Refrescar()
    {
        ActualizarTabla(
            dgvIngresos,
            Datos.Ingresos.Select(i => new
            {
                i.Paciente.Expediente,
                Paciente = $"{i.Paciente.Nombre} {i.Paciente.Apellido}",
                i.FechaIngreso,
                i.Motivo,
                i.Medico,
                Estado = i.Activo ? "Activo" : "Cerrado"
            }).ToList());
    }
}
