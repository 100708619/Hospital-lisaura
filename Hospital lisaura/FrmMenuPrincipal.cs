namespace Hospital_lisaura;

// Formulario principal: coordina la navegación hacia cada módulo.
public partial class FrmMenuPrincipal : FormularioBase
{
    public FrmMenuPrincipal()
    {
        InitializeComponent();
        Load += (_, _) => { btnSalir.BackColor = Color.FromArgb(190, 65, 65); btnSalir.FlatAppearance.MouseOverBackColor = Color.FromArgb(165, 48, 48); };
        btnPacientes.Click += (_, _) => Abrir<FrmPacientes>(); btnAdmision.Click += (_, _) => Abrir<FrmAdmision>(); btnLaboratorio.Click += (_, _) => Abrir<FrmLaboratorio>(); btnImagenes.Click += (_, _) => Abrir<FrmImagenes>(); btnHabitaciones.Click += (_, _) => Abrir<FrmHabitaciones>(); btnTriaje.Click += (_, _) => Abrir<FrmTriaje>(); btnCitas.Click += (_, _) => Abrir<FrmCitas>(); btnConsulta.Click += (_, _) => Abrir<FrmConsulta>(); btnExpediente.Click += (_, _) => Abrir<FrmExpediente>(); btnAlta.Click += (_, _) => Abrir<FrmAltaPaciente>(); btnFacturacion.Click += (_, _) => Abrir<FrmFacturacion>(); btnSalir.Click += (_, _) => Close();
    }

    private static void Abrir<T>() where T : Form, new()
    {
        using var formulario = new T();
        formulario.ShowDialog();
    }

    private void btnImagenes_Click(object sender, EventArgs e)
    {

    }

    private void pnlEncabezado_Paint(object sender, PaintEventArgs e)
    {

    }

    private void btnSalir_Click(object sender, EventArgs e)
    {

    }

    private void tlpMenu_Paint(object sender, PaintEventArgs e)
    {

    }
}
