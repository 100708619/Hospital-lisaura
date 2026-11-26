namespace Hospital_lisaura;
public partial class FrmTriaje : FormularioBase
{
    public FrmTriaje()
    {
        InitializeComponent();

        if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime)
        {
            return;
        }

        ConfigurarTabla(dgvEmergencias);
        CargarPacientes(cboPaciente);
        cboPaciente.SelectedIndexChanged += (_, _) => CopiarPacienteSeleccionado();
        btnRegistrar.Click += (_, _) => Registrar();
        Refrescar();
    }
    private void CopiarPacienteSeleccionado(){if(cboPaciente.SelectedItem is Paciente p)txtNombrePaciente.Text=$"{p.Nombre} {p.Apellido}";}
    private void Registrar(){
        if(string.IsNullOrWhiteSpace(txtNombrePaciente.Text)&&cboPaciente.SelectedItem is not Paciente){Error("Escriba el nombre del paciente o selecciónelo de la lista.");return;}
        if(string.IsNullOrWhiteSpace(cboColor.Text)||string.IsNullOrWhiteSpace(txtMotivo.Text)){Error("Seleccione el color de prioridad e indique el motivo de atención.");return;}
        var nombre=txtNombrePaciente.Text.Trim();var p=Datos.Pacientes.FirstOrDefault(x=>$"{x.Nombre} {x.Apellido}".Equals(nombre,StringComparison.OrdinalIgnoreCase));
        if(p==null&&cboPaciente.SelectedItem is Paciente seleccionado)p=seleccionado;
        if(p==null){p=new Paciente{Nombre=nombre,Expediente=Datos.NuevoExpediente()};Datos.Pacientes.Add(p);CargarPacientes(cboPaciente);}
        Datos.Emergencias.Add(new Emergencia{Id=Datos.SiguienteEmergencia,Paciente=p,Color=cboColor.Text,Motivo=txtMotivo.Text.Trim(),Fecha=DateTime.Now});Refrescar();MessageBox.Show("Triaje registrado correctamente.","Emergencias",MessageBoxButtons.OK,MessageBoxIcon.Information);
    }
    private int Prioridad(string c)=>c switch{"Rojo"=>1,"Naranja"=>2,"Amarillo"=>3,"Verde"=>4,_=>5};
    private void Refrescar(){ActualizarTabla(dgvEmergencias,Datos.Emergencias.OrderBy(e=>Prioridad(e.Color)).Select(e=>new{e.Id,Paciente=e.Paciente.Nombre,e.Color,e.Motivo,e.Fecha}).ToList());}
}
