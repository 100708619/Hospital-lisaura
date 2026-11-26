namespace Hospital_lisaura;

// Repositorio en memoria: centraliza los objetos y mantiene la información mientras la aplicación está abierta.
public sealed class DatosHospital
{
    private static readonly Lazy<DatosHospital> instancia = new(() => new DatosHospital());
    public static DatosHospital Instancia => instancia.Value;
    private DatosHospital()
    {
        for (int h = 1; h <= 5; h++)
        {
            var habitacion = new Habitacion { Numero = $"H-{h:000}" };
            for (int c = 1; c <= 2; c++) habitacion.Camas.Add(new Cama { Numero = $"{habitacion.Numero}-C{c}" });
            Habitaciones.Add(habitacion);
        }
    }
    public List<Paciente> Pacientes { get; } = [];
    public List<Ingreso> Ingresos { get; } = [];
    public List<Laboratorio> Estudios { get; } = [];
    public List<Habitacion> Habitaciones { get; } = [];
    public List<Emergencia> Emergencias { get; } = [];
    public List<CitaMedica> Citas { get; } = [];
    public List<Consulta> Consultas { get; } = [];
    public List<Diagnostico> Diagnosticos { get; } = [];
    public List<Alta> Altas { get; } = [];
    public List<Factura> Facturas { get; } = [];
    public int SiguienteEstudio => Estudios.Count + 1;
    public int SiguienteCita => Citas.Count + 1;
    public int SiguienteEmergencia => Emergencias.Count + 1;
    public int SiguienteFactura => Facturas.Count + 1;
    public string NuevoExpediente() => $"EXP-{Pacientes.Count + 1:00000}";
    public bool TieneIngresoActivo(Paciente paciente) => Ingresos.Any(i => i.Paciente == paciente && i.Activo);
    public IEnumerable<Cama> Camas => Habitaciones.SelectMany(h => h.Camas);
    public void LiberarCama(Paciente paciente)
    {
        var cama = Camas.FirstOrDefault(c => c.Paciente == paciente);
        if (cama != null) { cama.Paciente = null; cama.Estado = "Libre"; }
    }
}
