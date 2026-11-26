namespace Hospital_lisaura;

partial class FrmAltaPaciente
{
    private System.ComponentModel.IContainer components = null!;
    private GroupBox grpDatos = null!;
    private Label lblInstrucciones = null!;
    private Label lblPaciente = null!;
    private Label lblFechaAlta = null!;
    private Label lblDiagnostico = null!;
    private Label lblObservaciones = null!;
    private Label lblFirmaDoctor = null!;
    private Label lblFirmaSalida = null!;
    private ComboBox cboPaciente = null!;
    private DateTimePicker dtpFechaAlta = null!;
    private RichTextBox rtbDiagnosticoFinal = null!;
    private RichTextBox rtbObservaciones = null!;
    private TextBox txtFirmaDoctor = null!;
    private TextBox txtFirmaSalida = null!;
    private Button btnDarAlta = null!;
    private DataGridView dgvAltas = null!;
    private DataGridViewTextBoxColumn colExpediente = null!;
    private DataGridViewTextBoxColumn colPaciente = null!;
    private DataGridViewTextBoxColumn colFecha = null!;
    private DataGridViewTextBoxColumn colDiagnosticoFinal = null!;
    private DataGridViewTextBoxColumn colFirmaDoctor = null!;
    private DataGridViewTextBoxColumn colFirmaSalida = null!;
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
        lblFechaAlta = new Label();
        lblDiagnostico = new Label();
        lblObservaciones = new Label();
        lblFirmaDoctor = new Label();
        lblFirmaSalida = new Label();
        cboPaciente = new ComboBox();
        dtpFechaAlta = new DateTimePicker();
        rtbDiagnosticoFinal = new RichTextBox();
        rtbObservaciones = new RichTextBox();
        txtFirmaDoctor = new TextBox();
        txtFirmaSalida = new TextBox();
        btnDarAlta = new Button();
        dgvAltas = new DataGridView();
        colExpediente = new DataGridViewTextBoxColumn();
        colPaciente = new DataGridViewTextBoxColumn();
        colFecha = new DataGridViewTextBoxColumn();
        colDiagnosticoFinal = new DataGridViewTextBoxColumn();
        colFirmaDoctor = new DataGridViewTextBoxColumn();
        colFirmaSalida = new DataGridViewTextBoxColumn();
        tipCampos = new ToolTip(components);
        ((System.ComponentModel.ISupportInitialize)dgvAltas).BeginInit();
        grpDatos.SuspendLayout();
        SuspendLayout();
        // 
        // grpDatos
        // 
        grpDatos.Controls.Add(lblInstrucciones);
        grpDatos.Controls.Add(lblPaciente);
        grpDatos.Controls.Add(lblFechaAlta);
        grpDatos.Controls.Add(lblDiagnostico);
        grpDatos.Controls.Add(lblObservaciones);
        grpDatos.Controls.Add(lblFirmaDoctor);
        grpDatos.Controls.Add(lblFirmaSalida);
        grpDatos.Controls.Add(cboPaciente);
        grpDatos.Controls.Add(dtpFechaAlta);
        grpDatos.Controls.Add(rtbDiagnosticoFinal);
        grpDatos.Controls.Add(rtbObservaciones);
        grpDatos.Controls.Add(txtFirmaDoctor);
        grpDatos.Controls.Add(txtFirmaSalida);
        grpDatos.Controls.Add(btnDarAlta);
        grpDatos.Dock = DockStyle.Top;
        grpDatos.Location = new Point(12, 12);
        grpDatos.Name = "grpDatos";
        grpDatos.Size = new Size(926, 350);
        grpDatos.TabIndex = 0;
        grpDatos.TabStop = false;
        grpDatos.Text = "Cierre de atención, firmas y alta médica";
        // 
        // lblInstrucciones
        // 
        lblInstrucciones.ForeColor = Color.FromArgb(80, 95, 105);
        lblInstrucciones.Location = new Point(18, 25);
        lblInstrucciones.Name = "lblInstrucciones";
        lblInstrucciones.Size = new Size(870, 22);
        lblInstrucciones.TabIndex = 0;
        lblInstrucciones.Text = "Complete la condición de alta, la fecha, las observaciones y las dos firmas antes de cerrar la admisión.";
        // 
        // lblPaciente
        // 
        lblPaciente.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblPaciente.ForeColor = Color.FromArgb(21, 78, 121);
        lblPaciente.Location = new Point(18, 58);
        lblPaciente.Name = "lblPaciente";
        lblPaciente.Size = new Size(270, 20);
        lblPaciente.TabIndex = 1;
        lblPaciente.Text = "Paciente que recibe el alta*";
        // 
        // lblFechaAlta
        // 
        lblFechaAlta.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblFechaAlta.ForeColor = Color.FromArgb(21, 78, 121);
        lblFechaAlta.Location = new Point(315, 58);
        lblFechaAlta.Name = "lblFechaAlta";
        lblFechaAlta.Size = new Size(190, 20);
        lblFechaAlta.TabIndex = 2;
        lblFechaAlta.Text = "Fecha y hora de alta*";
        // 
        // lblDiagnostico
        // 
        lblDiagnostico.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblDiagnostico.ForeColor = Color.FromArgb(21, 78, 121);
        lblDiagnostico.Location = new Point(18, 125);
        lblDiagnostico.Name = "lblDiagnostico";
        lblDiagnostico.Size = new Size(350, 20);
        lblDiagnostico.TabIndex = 3;
        lblDiagnostico.Text = "Motivo o condición de alta*";
        // 
        // lblObservaciones
        // 
        lblObservaciones.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblObservaciones.ForeColor = Color.FromArgb(21, 78, 121);
        lblObservaciones.Location = new Point(390, 125);
        lblObservaciones.Name = "lblObservaciones";
        lblObservaciones.Size = new Size(300, 20);
        lblObservaciones.TabIndex = 4;
        lblObservaciones.Text = "Observaciones";
        // 
        // lblFirmaDoctor
        // 
        lblFirmaDoctor.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblFirmaDoctor.ForeColor = Color.FromArgb(21, 78, 121);
        lblFirmaDoctor.Location = new Point(18, 225);
        lblFirmaDoctor.Name = "lblFirmaDoctor";
        lblFirmaDoctor.Size = new Size(350, 20);
        lblFirmaDoctor.TabIndex = 5;
        lblFirmaDoctor.Text = "Firma del doctor que autoriza el alta*";
        // 
        // lblFirmaSalida
        // 
        lblFirmaSalida.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblFirmaSalida.ForeColor = Color.FromArgb(21, 78, 121);
        lblFirmaSalida.Location = new Point(390, 225);
        lblFirmaSalida.Name = "lblFirmaSalida";
        lblFirmaSalida.Size = new Size(350, 20);
        lblFirmaSalida.TabIndex = 6;
        lblFirmaSalida.Text = "Firma del paciente o responsable de salida*";
        // 
        // cboPaciente
        // 
        cboPaciente.DropDownStyle = ComboBoxStyle.DropDownList;
        cboPaciente.FormattingEnabled = true;
        cboPaciente.Location = new Point(18, 82);
        cboPaciente.Name = "cboPaciente";
        cboPaciente.Size = new Size(270, 25);
        cboPaciente.TabIndex = 7;
        tipCampos.SetToolTip(cboPaciente, "Seleccione el paciente cuya admisión debe cerrarse.");
        // 
        // dtpFechaAlta
        // 
        dtpFechaAlta.CustomFormat = "dd/MM/yyyy HH:mm";
        dtpFechaAlta.Format = DateTimePickerFormat.Custom;
        dtpFechaAlta.Location = new Point(315, 82);
        dtpFechaAlta.Name = "dtpFechaAlta";
        dtpFechaAlta.Size = new Size(190, 24);
        dtpFechaAlta.TabIndex = 8;
        tipCampos.SetToolTip(dtpFechaAlta, "Indique la fecha y hora en que se autoriza el alta.");
        // 
        // rtbDiagnosticoFinal
        // 
        rtbDiagnosticoFinal.Location = new Point(18, 149);
        rtbDiagnosticoFinal.Name = "rtbDiagnosticoFinal";
        rtbDiagnosticoFinal.Size = new Size(350, 62);
        rtbDiagnosticoFinal.TabIndex = 9;
        rtbDiagnosticoFinal.Text = "";
        tipCampos.SetToolTip(rtbDiagnosticoFinal, "Indique la condición clínica o motivo por el que se registra el alta.");
        // 
        // rtbObservaciones
        // 
        rtbObservaciones.Location = new Point(390, 149);
        rtbObservaciones.Name = "rtbObservaciones";
        rtbObservaciones.Size = new Size(350, 62);
        rtbObservaciones.TabIndex = 10;
        rtbObservaciones.Text = "";
        tipCampos.SetToolTip(rtbObservaciones, "Agregue recomendaciones, controles y observaciones de salida.");
        // 
        // txtFirmaDoctor
        // 
        txtFirmaDoctor.Location = new Point(18, 249);
        txtFirmaDoctor.MaxLength = 150;
        txtFirmaDoctor.Name = "txtFirmaDoctor";
        txtFirmaDoctor.Size = new Size(350, 24);
        txtFirmaDoctor.TabIndex = 11;
        tipCampos.SetToolTip(txtFirmaDoctor, "Escriba el nombre completo del doctor que autoriza el alta.");
        // 
        // txtFirmaSalida
        // 
        txtFirmaSalida.Location = new Point(390, 249);
        txtFirmaSalida.MaxLength = 150;
        txtFirmaSalida.Name = "txtFirmaSalida";
        txtFirmaSalida.Size = new Size(350, 24);
        txtFirmaSalida.TabIndex = 12;
        tipCampos.SetToolTip(txtFirmaSalida, "Escriba el nombre del paciente o responsable que confirma la salida.");
        // 
        // btnDarAlta
        // 
        btnDarAlta.Location = new Point(760, 175);
        btnDarAlta.Name = "btnDarAlta";
        btnDarAlta.Size = new Size(145, 42);
        btnDarAlta.TabIndex = 13;
        btnDarAlta.Text = "Registrar alta";
        btnDarAlta.UseVisualStyleBackColor = true;
        // 
        // dgvAltas
        // 
        dgvAltas.AllowUserToAddRows = false;
        dgvAltas.AllowUserToDeleteRows = false;
        dgvAltas.AutoGenerateColumns = false;
        dgvAltas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvAltas.Columns.AddRange(new DataGridViewColumn[] { colExpediente, colPaciente, colFecha, colDiagnosticoFinal, colFirmaDoctor, colFirmaSalida });
        dgvAltas.Dock = DockStyle.Fill;
        dgvAltas.Location = new Point(12, 362);
        dgvAltas.Name = "dgvAltas";
        dgvAltas.ReadOnly = true;
        dgvAltas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvAltas.Size = new Size(926, 276);
        dgvAltas.TabIndex = 1;
        // 
        // Columns
        // 
        colExpediente.DataPropertyName = "Expediente";
        colExpediente.HeaderText = "Expediente";
        colExpediente.Name = "colExpediente";
        colPaciente.DataPropertyName = "Paciente";
        colPaciente.HeaderText = "Paciente";
        colPaciente.Name = "colPaciente";
        colFecha.DataPropertyName = "Fecha";
        colFecha.HeaderText = "Fecha";
        colFecha.Name = "colFecha";
        colFecha.DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy HH:mm" };
        colDiagnosticoFinal.DataPropertyName = "DiagnosticoFinal";
        colDiagnosticoFinal.HeaderText = "Condición y observaciones";
        colDiagnosticoFinal.Name = "colDiagnosticoFinal";
        colFirmaDoctor.DataPropertyName = "FirmaDoctorAlta";
        colFirmaDoctor.HeaderText = "Firma doctor";
        colFirmaDoctor.Name = "colFirmaDoctor";
        colFirmaSalida.DataPropertyName = "FirmaPacienteResponsable";
        colFirmaSalida.HeaderText = "Firma salida";
        colFirmaSalida.Name = "colFirmaSalida";
        // 
        // FrmAltaPaciente
        // 
        AutoScaleDimensions = new SizeF(7F, 17F);
        ClientSize = new Size(950, 650);
        Controls.Add(dgvAltas);
        Controls.Add(grpDatos);
        Name = "FrmAltaPaciente";
        Text = "Alta del Paciente";
        ((System.ComponentModel.ISupportInitialize)dgvAltas).EndInit();
        grpDatos.ResumeLayout(false);
        ResumeLayout(false);
    }
}