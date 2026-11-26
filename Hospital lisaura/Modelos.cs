namespace Hospital_lisaura;

// Las clases de dominio representan objetos del sistema y encapsulan sus datos mediante propiedades.
public class Paciente
{
    private string nombre = ""; private string apellido = ""; private string cedula = "";
    public string Nombre { get => nombre; set => nombre = value; }
    public string Apellido { get => apellido; set => apellido = value; }
    public string Cedula { get => cedula; set => cedula = value; }
    public string Seguro { get; set; } = "";
    public string Alergias { get; set; } = "";
    public string ContactoEmergencia { get; set; } = "";
    public int Edad { get; set; }
    public string InformacionSeguro { get; set; } = "";
    public string ResponsableMenor { get; set; } = "";
    public string Expediente { get; set; } = "";
    public override string ToString() => $"{Nombre} {Apellido} ({Cedula})";
}

public class Ingreso { public Paciente Paciente { get; set; } = null!; public DateTime FechaIngreso { get; set; } public string Motivo { get; set; } = ""; public string Medico { get; set; } = ""; public bool Activo { get; set; } = true; public string Cama { get; set; } = ""; }
public class CitaMedica { public int Id { get; set; } public Paciente Paciente { get; set; } = null!; public string Medico { get; set; } = ""; public string Area { get; set; } = ""; public DateTime Fecha { get; set; } public string Estado { get; set; } = "Agendada"; }
public class ExpedienteClinico { public Paciente Paciente { get; set; } = null!; public List<string> Historial { get; set; } = []; }
public class Diagnostico { public Paciente Paciente { get; set; } = null!; public DateTime Fecha { get; set; } public string Descripcion { get; set; } = ""; public string Tratamiento { get; set; } = ""; }
public class Laboratorio { public int Id { get; set; } public Paciente Paciente { get; set; } = null!; public string TipoEstudio { get; set; } = ""; public string Resultado { get; set; } = "Pendiente"; public DateTime Fecha { get; set; } }
public class Habitacion { public string Numero { get; set; } = ""; public List<Cama> Camas { get; set; } = []; }
public class Cama { public string Numero { get; set; } = ""; public string Estado { get; set; } = "Libre"; public Paciente? Paciente { get; set; } public override string ToString() => Numero; }
public class Factura { public int Id { get; set; } public Paciente Paciente { get; set; } = null!; public decimal CostoHospitalizacion { get; set; } public decimal CostoLaboratorio { get; set; } public decimal CostoMedicamentos { get; set; } public decimal CoberturaSeguro { get; set; } public decimal Total => CostoHospitalizacion + CostoLaboratorio + CostoMedicamentos; public decimal MontoPaciente => Total - CoberturaSeguro; public DateTime Fecha { get; set; } }
public class SeguroMedico { public string Nombre { get; set; } = ""; public decimal Cobertura { get; set; } }
public class Emergencia { public int Id { get; set; } public Paciente Paciente { get; set; } = null!; public string Color { get; set; } = ""; public string Motivo { get; set; } = ""; public DateTime Fecha { get; set; } }

public class Consulta { public Paciente Paciente { get; set; } = null!; public DateTime Fecha { get; set; } public string Sintomas { get; set; } = ""; public string Temperatura { get; set; } = ""; public string Presion { get; set; } = ""; public string Peso { get; set; } = ""; public string Medico { get; set; } = ""; public string Diagnostico { get; set; } = ""; public string Tratamiento { get; set; } = ""; }
public class Alta { public Paciente Paciente { get; set; } = null!; public DateTime Fecha { get; set; } public string DiagnosticoFinal { get; set; } = ""; public string FirmaDoctorAlta { get; set; } = ""; public string FirmaPacienteResponsable { get; set; } = ""; }
