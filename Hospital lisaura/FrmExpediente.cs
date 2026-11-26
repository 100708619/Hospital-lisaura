namespace Hospital_lisaura;

public partial class FrmExpediente : FormularioBase
{
    public FrmExpediente()
    {
        InitializeComponent();
        ConfigurarTabla(dgvHistorial);
        CargarPacientes(cboPaciente);
        btnConsultar.Click += (_, _) => Consultar();
    }

    private void Consultar()
    {
        if (cboPaciente.SelectedItem is not Paciente paciente)
        {
            Error("Seleccione un paciente para consultar su expediente.");
            return;
        }

        var filas = new List<object>();
        filas.AddRange(Datos.Consultas
            .Where(consulta => consulta.Paciente == paciente)
            .Select(consulta => new
            {
                Tipo = "Consulta",
                Fecha = consulta.Fecha,
                Detalle = $"Síntomas: {consulta.Sintomas} | Diagnóstico: {consulta.Diagnostico} | Tratamiento: {consulta.Tratamiento}"
            }));
        filas.AddRange(Datos.Ingresos
            .Where(ingreso => ingreso.Paciente == paciente)
            .Select(ingreso => new
            {
                Tipo = "Ingreso",
                Fecha = ingreso.FechaIngreso,
                Detalle = $"Motivo: {ingreso.Motivo} | Médico: {ingreso.Medico}"
            }));
        filas.AddRange(Datos.Estudios
            .Where(estudio => estudio.Paciente == paciente)
            .Select(estudio => new
            {
                Tipo = "Estudio",
                Fecha = estudio.Fecha,
                Detalle = $"{estudio.TipoEstudio}: {estudio.Resultado}"
            }));

        ActualizarTabla(dgvHistorial, filas);
        rtbHistorial.Text = $"Expediente {paciente.Expediente}{Environment.NewLine}" +
                            $"Paciente: {paciente.Nombre} {paciente.Apellido}{Environment.NewLine}" +
                            $"Registros encontrados: {filas.Count}{Environment.NewLine}" +
                            "Los registros clínicos no se eliminan.";
    }
}
