namespace Hospital_lisaura;

public partial class FrmPacientes : FormularioBase
{
    private Paciente? pacienteSeleccionado;
    private readonly BindingSource fuentePacientes = new();

    public FrmPacientes()
    {
        InitializeComponent(); ConfigurarTabla(dgvPacientes); txtCedula.KeyPress += SoloNumeros;
        btnGuardar.Click += (_, _) => Guardar(); btnEditar.Click += (_, _) => Editar(); btnBuscar.Click += (_, _) => Buscar(); btnEliminar.Click += (_, _) => Eliminar();
        dgvPacientes.CellClick += (_, e) => CargarPacienteSeleccionado(e.RowIndex);
        fuentePacientes.DataSource = Datos.Pacientes;
        dgvPacientes.DataSource = fuentePacientes;
        Refrescar();
    }

    private static void SoloNumeros(object? sender, KeyPressEventArgs e) { if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) e.Handled = true; }
    private Paciente? Seleccionado() => pacienteSeleccionado;

    private void CargarPacienteSeleccionado(int indiceFila)
    {
        if (indiceFila < 0 || indiceFila >= dgvPacientes.Rows.Count) return;

        // RowIndex puede ser -1 al pulsar la cabecera o cuando no hay selección.
        // Se valida antes de acceder a la fila y se obtiene el objeto enlazado.
        pacienteSeleccionado = dgvPacientes.Rows[indiceFila].DataBoundItem as Paciente;
        if (pacienteSeleccionado != null) CargarEnFormulario(pacienteSeleccionado);
    }

    private void CargarEnFormulario(Paciente p)
    {
        txtNombre.Text = p.Nombre; txtApellido.Text = p.Apellido; txtCedula.Text = p.Cedula;
        nudEdad.Value = Math.Clamp(p.Edad, (int)nudEdad.Minimum, (int)nudEdad.Maximum);
        cboSeguro.Text = p.Seguro; txtInfoSeguro.Text = p.InformacionSeguro; txtAlergias.Text = p.Alergias;
        txtContactoEmergencia.Text = p.ContactoEmergencia; txtTutor.Text = p.ResponsableMenor; txtExpediente.Text = p.Expediente;
    }

    private void Guardar()
    {
        if (string.IsNullOrWhiteSpace(txtNombre.Text) || string.IsNullOrWhiteSpace(txtApellido.Text) || txtCedula.Text.Length != 11) { Error("Ingrese nombres, apellidos y una cédula de exactamente 11 números."); return; }
        if (nudEdad.Value < 18 && string.IsNullOrWhiteSpace(txtTutor.Text)) { Error("Para pacientes menores de 18 años debe indicar el padre, madre o tutor."); return; }

        if (Datos.Pacientes.Any(p => p.Cedula == txtCedula.Text.Trim())) { Error("La cédula ya está registrada."); return; }
        var p = new Paciente { Nombre = txtNombre.Text.Trim(), Apellido = txtApellido.Text.Trim(), Cedula = txtCedula.Text.Trim(), Edad = (int)nudEdad.Value, Seguro = cboSeguro.Text, InformacionSeguro = txtInfoSeguro.Text.Trim(), Alergias = txtAlergias.Text.Trim(), ContactoEmergencia = txtContactoEmergencia.Text.Trim(), ResponsableMenor = txtTutor.Text.Trim(), Expediente = Datos.NuevoExpediente() };
        Datos.Pacientes.Add(p); txtExpediente.Text = p.Expediente; Refrescar(); MessageBox.Show("Paciente guardado correctamente.");
    }

    private void Editar()
    {
        var p = Seleccionado(); if (p == null) { Error("Seleccione un paciente de la lista o búsquelo por cédula antes de editar."); return; } if (nudEdad.Value < 18 && string.IsNullOrWhiteSpace(txtTutor.Text)) { Error("Para menores debe indicar el padre, madre o tutor."); return; }
        ActualizarPaciente(p); Refrescar();
        MessageBox.Show("La información del paciente fue actualizada correctamente.");
    }

    private void ActualizarPaciente(Paciente p)
    {
        p.Nombre = txtNombre.Text.Trim(); p.Apellido = txtApellido.Text.Trim(); p.Edad = (int)nudEdad.Value;
        p.Seguro = cboSeguro.Text; p.InformacionSeguro = txtInfoSeguro.Text.Trim(); p.Alergias = txtAlergias.Text.Trim();
        p.ContactoEmergencia = txtContactoEmergencia.Text.Trim(); p.ResponsableMenor = txtTutor.Text.Trim();
    }

    private void Buscar()
    {
        var p = Datos.Pacientes.FirstOrDefault(x => x.Cedula == txtCedula.Text.Trim()); if (p == null) { Error("Paciente no encontrado."); return; }
        pacienteSeleccionado = p; CargarEnFormulario(p);
    }

    private void Eliminar() { var p = Seleccionado(); if (p != null && MessageBox.Show("¿Eliminar el paciente?", "Confirmar", MessageBoxButtons.YesNo) == DialogResult.Yes) { Datos.Pacientes.Remove(p); pacienteSeleccionado = null; Refrescar(); } }
    private void Refrescar()
    {
        // Mantener el mismo origen evita que CurrencyManager quede con posición -1
        // al seleccionar una fila después de agregar, editar o eliminar pacientes.
        fuentePacientes.ResetBindings(false);
        if (dgvPacientes.Columns[nameof(Paciente.InformacionSeguro)] != null)
            dgvPacientes.Columns[nameof(Paciente.InformacionSeguro)].HeaderText = "Información del seguro";
        if (dgvPacientes.Columns[nameof(Paciente.ResponsableMenor)] != null)
            dgvPacientes.Columns[nameof(Paciente.ResponsableMenor)].HeaderText = "Padre / madre / tutor";
    }
}