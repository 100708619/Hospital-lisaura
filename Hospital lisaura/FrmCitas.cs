namespace Hospital_lisaura;

public partial class FrmCitas : FormularioBase
{
    public FrmCitas()
    {
        InitializeComponent();

        if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime)
        {
            return;
        }

        ConfigurarTabla(dgvCitas);
        CargarPacientes(cboPaciente);
        cboPaciente.SelectedIndexChanged += (_, _) => MostrarPacienteSeleccionado();
        btnAgendar.Click += (_, _) => Agendar();
        btnModificar.Click += (_, _) => Modificar();
        btnCancelar.Click += (_, _) => Cancelar();
        if (cboArea.Items.Count > 0) cboArea.SelectedIndex = 0;
        Refrescar();
    }

    private DateTime Fecha() => dtpFecha.Value.Date + dtpHora.Value.TimeOfDay;

    private CitaMedica? Actual()
    {
        var indice = dgvCitas.CurrentRow?.Index ?? -1;
        return indice >= 0 && indice < Datos.Citas.Count ? Datos.Citas[indice] : null;
    }

    private void MostrarPacienteSeleccionado()
    {
        if (cboPaciente.SelectedItem is Paciente paciente)
        {
            txtNombre.Text = paciente.Nombre;
            txtApellido.Text = paciente.Apellido;
            txtCedula.Text = paciente.Cedula;
        }
    }

    private void Agendar()
    {
        if (string.IsNullOrWhiteSpace(txtNombre.Text) || string.IsNullOrWhiteSpace(txtApellido.Text) || string.IsNullOrWhiteSpace(txtCedula.Text))
        { Error("Ingrese el nombre, apellido y cédula del paciente."); return; }
        if (string.IsNullOrWhiteSpace(cboArea.Text) || string.IsNullOrWhiteSpace(cboMedico.Text))
        { Error("Seleccione el área médica y el médico responsable."); return; }

        var paciente = Datos.Pacientes.FirstOrDefault(p => p.Cedula.Equals(txtCedula.Text.Trim(), StringComparison.OrdinalIgnoreCase));
        if (paciente == null)
        {
            paciente = new Paciente { Nombre = txtNombre.Text.Trim(), Apellido = txtApellido.Text.Trim(), Cedula = txtCedula.Text.Trim(), Expediente = Datos.NuevoExpediente() };
            Datos.Pacientes.Add(paciente);
            CargarPacientes(cboPaciente);
        }

        var fecha = Fecha();
        if (Datos.Citas.Any(c => c.Medico == cboMedico.Text && c.Fecha == fecha && c.Estado != "Cancelada"))
        { Error("El médico ya tiene una cita en ese horario."); return; }

        Datos.Citas.Add(new CitaMedica { Id = Datos.SiguienteCita, Paciente = paciente, Area = cboArea.Text, Medico = cboMedico.Text, Fecha = fecha });
        Refrescar();
        MessageBox.Show($"Cita agendada en {cboArea.Text}.", "Agenda médica", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void Modificar()
    {
        var cita = Actual();
        if (cita == null) { Error("Seleccione una cita para modificar."); return; }
        if (string.IsNullOrWhiteSpace(cboArea.Text) || string.IsNullOrWhiteSpace(cboMedico.Text)) { Error("Seleccione el área médica y el médico."); return; }
        var fecha = Fecha();
        if (Datos.Citas.Any(c => c != cita && c.Medico == cboMedico.Text && c.Fecha == fecha && c.Estado != "Cancelada")) { Error("El médico ya tiene una cita en ese horario."); return; }
        cita.Area = cboArea.Text; cita.Medico = cboMedico.Text; cita.Fecha = fecha;
        Refrescar();
    }

    private void Cancelar()
    {
        var cita = Actual();
        if (cita != null && MessageBox.Show("¿Desea cancelar la cita seleccionada?", "Confirmar cancelación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
        { cita.Estado = "Cancelada"; Refrescar(); }
    }

    private void Refrescar()
    {
        ActualizarTabla(dgvCitas, Datos.Citas.Select(c => new { c.Id, Paciente = $"{c.Paciente.Nombre} {c.Paciente.Apellido}", c.Paciente.Cedula, Área = c.Area, c.Medico, c.Fecha, c.Estado }).ToList());
    }
}