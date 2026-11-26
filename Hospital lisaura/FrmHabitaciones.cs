namespace Hospital_lisaura;

public partial class FrmHabitaciones : FormularioBase
{
    public FrmHabitaciones()
    {
        InitializeComponent();
        ConfigurarTabla(dgvHabitaciones);
        CargarPacientes(cboPaciente);
        cboHabitacion.DataSource = Datos.Habitaciones;
        cboHabitacion.DisplayMember = nameof(Habitacion.Numero);
        cboHabitacion.SelectedIndexChanged += (_, _) => CargarCamas();
        btnAsignar.Click += (_, _) => Asignar();
        btnEnviarLimpieza.Click += (_, _) => EnviarALimpieza();
        btnMarcarLimpia.Click += (_, _) => MarcarLimpia();
        CargarCamas();
        Refrescar();
    }

    private void CargarCamas()
    {
        if (cboHabitacion.SelectedItem is Habitacion habitacion)
        {
            cboCama.DataSource = null;
            cboCama.DataSource = habitacion.Camas;
            cboCama.DisplayMember = nameof(Cama.Numero);
        }
        else
        {
            cboCama.DataSource = null;
        }
    }

    private Cama? CamaActual() => cboCama.SelectedItem as Cama;

    private void Asignar()
    {
        if (CamaActual() is not Cama cama)
        {
            Error("Seleccione una cama.");
            return;
        }

        if (cama.Estado != "Libre")
        {
            Error("Solo se pueden asignar camas libres.");
            return;
        }

        if (cboPaciente.SelectedItem is not Paciente paciente)
        {
            Error("Seleccione un paciente registrado.");
            return;
        }

        if (Datos.Camas.Any(c => c.Paciente == paciente))
        {
            Error("El paciente ya tiene una cama asignada.");
            return;
        }

        cama.Paciente = paciente;
        cama.Estado = "Ocupada";
        Refrescar();
        MessageBox.Show("Cama asignada correctamente.", "Habitaciones", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void EnviarALimpieza()
    {
        if (CamaActual() is not Cama cama)
        {
            Error("Seleccione una cama.");
            return;
        }

        if (cama.Paciente != null || cama.Estado == "Ocupada")
        {
            Error("No se puede enviar a limpieza una cama ocupada.");
            return;
        }

        if (cama.Estado == "En limpieza")
        {
            Error("La cama ya está en limpieza.");
            return;
        }

        cama.Estado = "En limpieza";
        Refrescar();
        MessageBox.Show("La cama fue enviada a limpieza.", "Habitaciones", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void MarcarLimpia()
    {
        if (CamaActual() is not Cama cama)
        {
            Error("Seleccione una cama.");
            return;
        }

        if (cama.Estado != "En limpieza")
        {
            Error("Seleccione una cama que esté en limpieza.");
            return;
        }

        cama.Estado = "Libre";
        cama.Paciente = null;
        Refrescar();
        MessageBox.Show("La cama está disponible.", "Habitaciones", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void Refrescar()
    {
        ActualizarTabla(
            dgvHabitaciones,
            Datos.Camas.Select(cama => new
            {
                Habitacion = cama.Numero[..5],
                Cama = cama.Numero,
                cama.Estado,
                Paciente = cama.Paciente == null
                    ? "-"
                    : $"{cama.Paciente.Nombre} {cama.Paciente.Apellido}"
            }).ToList());
    }
}
