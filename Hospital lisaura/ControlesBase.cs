using System.Drawing;

namespace Hospital_lisaura;

// Clase base: reutiliza estilos y operaciones comunes en todos los formularios (herencia).
public class FormularioBase : Form
{
    private readonly Dictionary<DataGridView, BindingSource> fuentesTablas = [];
    protected static readonly Color AzulInstitucional = Color.FromArgb(21, 78, 121);
    protected static readonly Color AzulAccion = Color.FromArgb(0, 121, 140);
    protected static readonly Color FondoAplicacion = Color.FromArgb(242, 246, 249);
    protected static readonly Color GrisBorde = Color.FromArgb(210, 220, 228);
    protected readonly DatosHospital Datos = DatosHospital.Instancia;
    public FormularioBase()
    {
        Font = new Font("Segoe UI", 9.5F); BackColor = FondoAplicacion; ForeColor = Color.FromArgb(45, 55, 65);
        StartPosition = FormStartPosition.CenterScreen; AutoScaleMode = AutoScaleMode.Font;
        MinimumSize = new Size(780, 480); Padding = new Padding(12); DoubleBuffered = true;
        Load += (_, _) =>
        {
            if (GetType().Name != nameof(FrmMenuPrincipal)) CrearCabecera();
            AplicarEstilo(Controls);
        };
    }
    protected void EstilizarBoton(Button boton)
    { boton.BackColor = AzulAccion; boton.ForeColor = Color.White; boton.FlatStyle = FlatStyle.Flat; boton.FlatAppearance.BorderSize = 0; boton.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 98, 113); boton.Cursor = Cursors.Hand; boton.Font = new Font(Font, FontStyle.Bold); boton.Height = 38; boton.Padding = new Padding(8, 0, 8, 0); }
    protected void ConfigurarTabla(DataGridView tabla)
    { tabla.ReadOnly = true; tabla.AllowUserToAddRows = false; tabla.AllowUserToDeleteRows = false; tabla.AllowUserToResizeRows = false; tabla.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; tabla.SelectionMode = DataGridViewSelectionMode.FullRowSelect; tabla.MultiSelect = false; tabla.BackgroundColor = Color.White; tabla.BorderStyle = BorderStyle.None; tabla.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal; tabla.GridColor = Color.FromArgb(230, 235, 239); tabla.RowHeadersVisible = false; tabla.EnableHeadersVisualStyles = false; tabla.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle { BackColor = AzulInstitucional, ForeColor = Color.White, Font = new Font("Segoe UI", 9F, FontStyle.Bold), SelectionBackColor = AzulInstitucional }; tabla.DefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.White, ForeColor = Color.FromArgb(45, 55, 65), SelectionBackColor = Color.FromArgb(218, 237, 241), SelectionForeColor = Color.FromArgb(20, 50, 65), Padding = new Padding(5, 3, 5, 3) }; tabla.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(248, 251, 252) }; }
    protected void ActualizarTabla(DataGridView tabla, object datos)
    {
        if (!fuentesTablas.TryGetValue(tabla, out var fuente))
        {
            fuente = new BindingSource();
            fuentesTablas[tabla] = fuente;
            tabla.DataSource = fuente;
        }

        fuente.DataSource = datos;
        fuente.ResetBindings(false);
        tabla.ClearSelection();
    }
    protected void CargarPacientes(ComboBox combo) { combo.DataSource = null; combo.DataSource = Datos.Pacientes; combo.DisplayMember = nameof(Paciente.Nombre); }
    protected static void Error(string mensaje) => MessageBox.Show(mensaje, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    private void CrearCabecera()
    {
        var cabecera = new Panel { Dock = DockStyle.Top, Height = 62, BackColor = AzulInstitucional, Padding = new Padding(18, 8, 18, 6), Name = "pnlCabeceraInstitucional" };
        var titulo = new Label { Dock = DockStyle.Top, Height = 27, Text = Text.ToUpperInvariant(), ForeColor = Color.White, Font = new Font("Segoe UI", 12F, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft };
        var subtitulo = new Label { Dock = DockStyle.Fill, Text = "Sistema de Control Hospitalario", ForeColor = Color.FromArgb(215, 232, 240), Font = new Font("Segoe UI", 8.5F), TextAlign = ContentAlignment.MiddleLeft };
        cabecera.Controls.Add(subtitulo); cabecera.Controls.Add(titulo);
        var controlesExistentes = Controls.Cast<Control>().ToArray();
        Controls.Clear();
        var contenido = new Panel { Dock = DockStyle.Fill, Name = "pnlContenido", AutoScroll = true, BackColor = FondoAplicacion };
        contenido.Controls.AddRange(controlesExistentes);
        Controls.Add(contenido); Controls.Add(cabecera);
    }
    private void AplicarEstilo(Control.ControlCollection controles)
    {
        foreach (Control control in controles)
        {
            if (control is GroupBox grupo) { grupo.ForeColor = AzulInstitucional; grupo.Font = new Font(Font, FontStyle.Bold); grupo.Padding = new Padding(10, 22, 10, 10); }
            else if (control is TextBox texto) { texto.BorderStyle = BorderStyle.FixedSingle; texto.BackColor = Color.White; }
            else if (control is ComboBox combo) { combo.FlatStyle = FlatStyle.Flat; combo.BackColor = Color.White; }
            else if (control is Button boton) EstilizarBoton(boton);
            else if (control is DataGridView tabla) ConfigurarTabla(tabla);
            if (control.HasChildren) AplicarEstilo(control.Controls);
        }
    }
}
