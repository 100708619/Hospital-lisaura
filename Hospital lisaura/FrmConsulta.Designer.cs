namespace Hospital_lisaura;

partial class FrmConsulta
{
    private System.ComponentModel.IContainer components = null!;
    private GroupBox grpDatos = null!;
    private Label lblInstrucciones = null!;
    private Label lblPaciente = null!;
    private Label lblSintomas = null!;
    private Label lblTemperatura = null!;
    private Label lblPresion = null!;
    private Label lblPeso = null!;
    private Label lblMedico = null!;
    private Label lblDiagnostico = null!;
    private Label lblTratamiento = null!;
    private ComboBox cboPaciente = null!;
    private RichTextBox rtbSintomas = null!;
    private TextBox txtTemperatura = null!;
    private TextBox txtPresion = null!;
    private TextBox txtPeso = null!;
    private TextBox txtMedico = null!;
    private RichTextBox rtbDiagnostico = null!;
    private RichTextBox rtbTratamiento = null!;
    private Button btnGuardarConsulta = null!;
    private DataGridView dgvConsultas = null!;
    private DataGridViewTextBoxColumn colExpediente = null!;
    private DataGridViewTextBoxColumn colFecha = null!;
    private DataGridViewTextBoxColumn colSintomas = null!;
    private DataGridViewTextBoxColumn colDiagnostico = null!;
    private DataGridViewTextBoxColumn colTratamiento = null!;
    private ToolTip tipCampos = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        grpDatos = new GroupBox();
        lblInstrucciones = new Label();
        lblPaciente = new Label();
        lblSintomas = new Label();
        lblTemperatura = new Label();
        lblPresion = new Label();
        lblPeso = new Label();
        lblMedico = new Label();
        lblDiagnostico = new Label();
        lblTratamiento = new Label();
        cboPaciente = new ComboBox();
        rtbSintomas = new RichTextBox();
        txtTemperatura = new TextBox();
        txtPresion = new TextBox();
        txtPeso = new TextBox();
        txtMedico = new TextBox();
        rtbDiagnostico = new RichTextBox();
        rtbTratamiento = new RichTextBox();
        btnGuardarConsulta = new Button();
        dgvConsultas = new DataGridView();
        tipCampos = new ToolTip(components);
        grpDatos.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvConsultas).BeginInit();
        SuspendLayout();
        // 
        // grpDatos
        // 
        grpDatos.Controls.Add(lblInstrucciones);
        grpDatos.Controls.Add(lblPaciente);
        grpDatos.Controls.Add(lblSintomas);
        grpDatos.Controls.Add(lblTemperatura);
        grpDatos.Controls.Add(lblPresion);
        grpDatos.Controls.Add(lblPeso);
        grpDatos.Controls.Add(lblMedico);
        grpDatos.Controls.Add(lblDiagnostico);
        grpDatos.Controls.Add(lblTratamiento);
        grpDatos.Controls.Add(cboPaciente);
        grpDatos.Controls.Add(rtbSintomas);
        grpDatos.Controls.Add(txtTemperatura);
        grpDatos.Controls.Add(txtPresion);
        grpDatos.Controls.Add(txtPeso);
        grpDatos.Controls.Add(txtMedico);
        grpDatos.Controls.Add(rtbDiagnostico);
        grpDatos.Controls.Add(rtbTratamiento);
        grpDatos.Controls.Add(btnGuardarConsulta);
        grpDatos.Dock = DockStyle.Top;
        grpDatos.Location = new Point(12, 12);
        grpDatos.Name = "grpDatos";
        grpDatos.Size = new Size(826, 390);
        grpDatos.TabIndex = 0;
        grpDatos.TabStop = false;
        grpDatos.Text = "Información de la consulta médica";
        // 
        // lblInstrucciones
        // 
        lblInstrucciones.ForeColor = Color.FromArgb(80, 95, 105);
        lblInstrucciones.Location = new Point(18, 25);
        lblInstrucciones.Name = "lblInstrucciones";
        lblInstrucciones.Size = new Size(790, 22);
        lblInstrucciones.TabIndex = 0;
        lblInstrucciones.Text = "Registre los signos vitales y la valoración realizada por el personal médico. Use las unidades indicadas.";
        // 
        // lblPaciente
        // 
        lblPaciente.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblPaciente.ForeColor = Color.FromArgb(21, 78, 121);
        lblPaciente.Location = new Point(18, 58);
        lblPaciente.Name = "lblPaciente";
        lblPaciente.Size = new Size(230, 20);
        lblPaciente.TabIndex = 1;
        lblPaciente.Text = "Paciente atendido*";
        // 
        // lblSintomas
        // 
        lblSintomas.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblSintomas.ForeColor = Color.FromArgb(21, 78, 121);
        lblSintomas.Location = new Point(18, 155);
        lblSintomas.Name = "lblSintomas";
        lblSintomas.Size = new Size(285, 20);
        lblSintomas.TabIndex = 2;
        lblSintomas.Text = "Síntomas y motivo de consulta*";
        // 
        // lblTemperatura
        // 
        lblTemperatura.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblTemperatura.ForeColor = Color.FromArgb(21, 78, 121);
        lblTemperatura.Location = new Point(575, 58);
        lblTemperatura.Name = "lblTemperatura";
        lblTemperatura.Size = new Size(90, 20);
        lblTemperatura.TabIndex = 3;
        lblTemperatura.Text = "Temperatura (°C)";
        // 
        // lblPresion
        // 
        lblPresion.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        lblPresion.ForeColor = Color.FromArgb(21, 78, 121);
        lblPresion.Location = new Point(680, 58);
        lblPresion.Name = "lblPresion";
        lblPresion.Size = new Size(145, 20);
        lblPresion.TabIndex = 4;
        lblPresion.Text = "Presión arterial (mmHg)";
        // 
        // lblPeso
        // 
        lblPeso.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblPeso.ForeColor = Color.FromArgb(21, 78, 121);
        lblPeso.Location = new Point(680, 109);
        lblPeso.Name = "lblPeso";
        lblPeso.Size = new Size(110, 20);
        lblPeso.TabIndex = 5;
        lblPeso.Text = "Peso (kg)";
        // 
        // lblMedico
        // 
        lblMedico.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblMedico.ForeColor = Color.FromArgb(21, 78, 121);
        lblMedico.Location = new Point(269, 57);
        lblMedico.Name = "lblMedico";
        lblMedico.Size = new Size(300, 20);
        lblMedico.TabIndex = 6;
        lblMedico.Text = "Médico*";
        // 
        // lblDiagnostico
        // 
        lblDiagnostico.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblDiagnostico.ForeColor = Color.FromArgb(21, 78, 121);
        lblDiagnostico.Location = new Point(485, 155);
        lblDiagnostico.Name = "lblDiagnostico";
        lblDiagnostico.Size = new Size(320, 20);
        lblDiagnostico.TabIndex = 7;
        lblDiagnostico.Text = "Diagnóstico médico";
        // 
        // lblTratamiento
        // 
        lblTratamiento.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblTratamiento.ForeColor = Color.FromArgb(21, 78, 121);
        lblTratamiento.Location = new Point(18, 260);
        lblTratamiento.Name = "lblTratamiento";
        lblTratamiento.Size = new Size(450, 20);
        lblTratamiento.TabIndex = 8;
        lblTratamiento.Text = "Tratamiento e indicaciones";
        // 
        // cboPaciente
        // 
        cboPaciente.DropDownStyle = ComboBoxStyle.DropDownList;
        cboPaciente.FormattingEnabled = true;
        cboPaciente.Location = new Point(18, 82);
        cboPaciente.Name = "cboPaciente";
        cboPaciente.Size = new Size(230, 25);
        cboPaciente.TabIndex = 1;
        tipCampos.SetToolTip(cboPaciente, "Seleccione el paciente que está siendo atendido.");
        // 
        // rtbSintomas
        // 
        rtbSintomas.Location = new Point(18, 179);
        rtbSintomas.Name = "rtbSintomas";
        rtbSintomas.Size = new Size(450, 75);
        rtbSintomas.TabIndex = 2;
        rtbSintomas.Text = "";
        tipCampos.SetToolTip(rtbSintomas, "Ejemplo: tos desde hace 3 días, dolor abdominal o mareos.");
        // 
        // txtTemperatura
        // 
        txtTemperatura.Location = new Point(575, 82);
        txtTemperatura.MaxLength = 6;
        txtTemperatura.Name = "txtTemperatura";
        txtTemperatura.Size = new Size(90, 24);
        txtTemperatura.TabIndex = 3;
        tipCampos.SetToolTip(txtTemperatura, "Ingrese la temperatura en grados Celsius. Ejemplo: 37.5.");
        // 
        // txtPresion
        // 
        txtPresion.Location = new Point(680, 82);
        txtPresion.MaxLength = 15;
        txtPresion.Name = "txtPresion";
        txtPresion.Size = new Size(125, 24);
        txtPresion.TabIndex = 4;
        tipCampos.SetToolTip(txtPresion, "Ingrese sistólica/diastólica. Ejemplo: 120/80 mmHg.");
        // 
        // txtPeso
        // 
        txtPeso.Location = new Point(680, 132);
        txtPeso.MaxLength = 7;
        txtPeso.Name = "txtPeso";
        txtPeso.Size = new Size(110, 24);
        txtPeso.TabIndex = 5;
        tipCampos.SetToolTip(txtPeso, "Ingrese el peso actual en kilogramos. Ejemplo: 72.5.");
        // 
        // txtMedico
        // 
        txtMedico.Location = new Point(269, 83);
        txtMedico.MaxLength = 150;
        txtMedico.Name = "txtMedico";
        txtMedico.Size = new Size(300, 24);
        txtMedico.TabIndex = 6;
        tipCampos.SetToolTip(txtMedico, "Escriba el nombre del médico que realizó la consulta.");
        // 
        // rtbDiagnostico
        // 
        rtbDiagnostico.Location = new Point(485, 179);
        rtbDiagnostico.Name = "rtbDiagnostico";
        rtbDiagnostico.Size = new Size(320, 75);
        rtbDiagnostico.TabIndex = 7;
        rtbDiagnostico.Text = "";
        tipCampos.SetToolTip(rtbDiagnostico, "Escriba la conclusión médica de la consulta.");
        // 
        // rtbTratamiento
        // 
        rtbTratamiento.Location = new Point(18, 284);
        rtbTratamiento.Name = "rtbTratamiento";
        rtbTratamiento.Size = new Size(450, 75);
        rtbTratamiento.TabIndex = 8;
        rtbTratamiento.Text = "";
        tipCampos.SetToolTip(rtbTratamiento, "Indique medicamentos, dosis, recomendaciones y seguimiento.");
        // 
        // btnGuardarConsulta
        // 
        btnGuardarConsulta.Location = new Point(504, 284);
        btnGuardarConsulta.Name = "btnGuardarConsulta";
        btnGuardarConsulta.Size = new Size(175, 42);
        btnGuardarConsulta.TabIndex = 9;
        btnGuardarConsulta.Text = "Guardar consulta";
        btnGuardarConsulta.UseVisualStyleBackColor = true;
        // 
        // dgvConsultas
        // 
        dgvConsultas.AllowUserToAddRows = false;
        dgvConsultas.AllowUserToDeleteRows = false;
        dgvConsultas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvConsultas.Dock = DockStyle.Fill;
        dgvConsultas.Location = new Point(12, 402);
        dgvConsultas.Name = "dgvConsultas";
        dgvConsultas.ReadOnly = true;
        dgvConsultas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvConsultas.Size = new Size(826, 286);
        dgvConsultas.TabIndex = 10;
        // 
        // FrmConsulta
        // 
        AutoScaleDimensions = new SizeF(7F, 17F);
        ClientSize = new Size(850, 700);
        Controls.Add(dgvConsultas);
        Controls.Add(grpDatos);
        Name = "FrmConsulta";
        Text = "Consulta Médica y Diagnóstico";
        grpDatos.ResumeLayout(false);
        grpDatos.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvConsultas).EndInit();
        ResumeLayout(false);
    }
}