namespace Hospital_lisaura;

partial class FrmAdmision
{
    private System.ComponentModel.IContainer components = null!;
    private GroupBox grpDatos = null!;
    private Label lblInstrucciones = null!;
    private Label lblPaciente = null!;
    private Label lblFechaIngreso = null!;
    private Label lblMotivo = null!;
    private Label lblMedico = null!;
    private ComboBox cboPaciente = null!;
    private DateTimePicker dtpFechaIngreso = null!;
    private TextBox txtMotivo = null!;
    private ComboBox cboMedico = null!;
    private Button btnRegistrarIngreso = null!;
    private DataGridView dgvIngresos = null!;
    private DataGridViewTextBoxColumn colExpediente = null!;
    private DataGridViewTextBoxColumn colPaciente = null!;
    private DataGridViewTextBoxColumn colFechaIngreso = null!;
    private DataGridViewTextBoxColumn colMotivo = null!;
    private DataGridViewTextBoxColumn colMedico = null!;
    private DataGridViewTextBoxColumn colEstado = null!;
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
        lblFechaIngreso = new Label();
        lblMotivo = new Label();
        lblMedico = new Label();
        cboPaciente = new ComboBox();
        dtpFechaIngreso = new DateTimePicker();
        txtMotivo = new TextBox();
        cboMedico = new ComboBox();
        btnRegistrarIngreso = new Button();
        dgvIngresos = new DataGridView();
        colExpediente = new DataGridViewTextBoxColumn();
        colPaciente = new DataGridViewTextBoxColumn();
        colFechaIngreso = new DataGridViewTextBoxColumn();
        colMotivo = new DataGridViewTextBoxColumn();
        colMedico = new DataGridViewTextBoxColumn();
        colEstado = new DataGridViewTextBoxColumn();
        tipCampos = new ToolTip(components);
        ((System.ComponentModel.ISupportInitialize)dgvIngresos).BeginInit();
        grpDatos.SuspendLayout();
        SuspendLayout();
        // 
        // grpDatos
        // 
        grpDatos.Controls.Add(lblInstrucciones);
        grpDatos.Controls.Add(lblPaciente);
        grpDatos.Controls.Add(lblFechaIngreso);
        grpDatos.Controls.Add(lblMotivo);
        grpDatos.Controls.Add(lblMedico);
        grpDatos.Controls.Add(cboPaciente);
        grpDatos.Controls.Add(dtpFechaIngreso);
        grpDatos.Controls.Add(txtMotivo);
        grpDatos.Controls.Add(cboMedico);
        grpDatos.Controls.Add(btnRegistrarIngreso);
        grpDatos.Dock = DockStyle.Top;
        grpDatos.Location = new Point(12, 12);
        grpDatos.Name = "grpDatos";
        grpDatos.Size = new Size(826, 190);
        grpDatos.TabIndex = 0;
        grpDatos.TabStop = false;
        grpDatos.Text = "Datos de la admisión";
        // 
        // lblInstrucciones
        // 
        lblInstrucciones.ForeColor = Color.FromArgb(80, 95, 105);
        lblInstrucciones.Location = new Point(18, 25);
        lblInstrucciones.Name = "lblInstrucciones";
        lblInstrucciones.Size = new Size(780, 22);
        lblInstrucciones.TabIndex = 0;
        lblInstrucciones.Text = "Seleccione el paciente y registre el motivo clínico de la admisión y el médico responsable.";
        // 
        // lblPaciente
        // 
        lblPaciente.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblPaciente.ForeColor = Color.FromArgb(21, 78, 121);
        lblPaciente.Location = new Point(18, 55);
        lblPaciente.Name = "lblPaciente";
        lblPaciente.Size = new Size(195, 20);
        lblPaciente.TabIndex = 1;
        lblPaciente.Text = "Paciente que será admitido*";
        // 
        // lblFechaIngreso
        // 
        lblFechaIngreso.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblFechaIngreso.ForeColor = Color.FromArgb(21, 78, 121);
        lblFechaIngreso.Location = new Point(235, 55);
        lblFechaIngreso.Name = "lblFechaIngreso";
        lblFechaIngreso.Size = new Size(190, 20);
        lblFechaIngreso.TabIndex = 2;
        lblFechaIngreso.Text = "Fecha y hora de ingreso*";
        // 
        // lblMotivo
        // 
        lblMotivo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblMotivo.ForeColor = Color.FromArgb(21, 78, 121);
        lblMotivo.Location = new Point(445, 55);
        lblMotivo.Name = "lblMotivo";
        lblMotivo.Size = new Size(330, 20);
        lblMotivo.TabIndex = 3;
        lblMotivo.Text = "Motivo de la admisión*";
        // 
        // lblMedico
        // 
        lblMedico.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblMedico.ForeColor = Color.FromArgb(21, 78, 121);
        lblMedico.Location = new Point(18, 115);
        lblMedico.Name = "lblMedico";
        lblMedico.Size = new Size(195, 20);
        lblMedico.TabIndex = 4;
        lblMedico.Text = "Médico responsable*";
        // 
        // cboPaciente
        // 
        cboPaciente.DropDownStyle = ComboBoxStyle.DropDownList;
        cboPaciente.FormattingEnabled = true;
        cboPaciente.Location = new Point(18, 78);
        cboPaciente.Name = "cboPaciente";
        cboPaciente.Size = new Size(195, 25);
        cboPaciente.TabIndex = 5;
        tipCampos.SetToolTip(cboPaciente, "Seleccione al paciente previamente registrado en Gestión de Pacientes.");
        // 
        // dtpFechaIngreso
        // 
        dtpFechaIngreso.CustomFormat = "dd/MM/yyyy HH:mm";
        dtpFechaIngreso.Format = DateTimePickerFormat.Custom;
        dtpFechaIngreso.Location = new Point(235, 78);
        dtpFechaIngreso.Name = "dtpFechaIngreso";
        dtpFechaIngreso.Size = new Size(190, 24);
        dtpFechaIngreso.TabIndex = 6;
        tipCampos.SetToolTip(dtpFechaIngreso, "Indique la fecha y hora en que inicia la admisión.");
        // 
        // txtMotivo
        // 
        txtMotivo.Location = new Point(445, 78);
        txtMotivo.MaxLength = 250;
        txtMotivo.Name = "txtMotivo";
        txtMotivo.Size = new Size(330, 24);
        txtMotivo.TabIndex = 7;
        tipCampos.SetToolTip(txtMotivo, "Ejemplo: dolor abdominal, fiebre, accidente o cirugía programada.");
        // 
        // cboMedico
        // 
        cboMedico.DropDownStyle = ComboBoxStyle.DropDownList;
        cboMedico.FormattingEnabled = true;
        cboMedico.Location = new Point(18, 138);
        cboMedico.Name = "cboMedico";
        cboMedico.Size = new Size(195, 25);
        cboMedico.TabIndex = 8;
        tipCampos.SetToolTip(cboMedico, "Seleccione el profesional que asume la responsabilidad del ingreso.");
        // 
        // btnRegistrarIngreso
        // 
        btnRegistrarIngreso.Location = new Point(235, 132);
        btnRegistrarIngreso.Name = "btnRegistrarIngreso";
        btnRegistrarIngreso.Size = new Size(150, 38);
        btnRegistrarIngreso.TabIndex = 9;
        btnRegistrarIngreso.Text = "Registrar admisión";
        btnRegistrarIngreso.UseVisualStyleBackColor = true;
        // 
        // dgvIngresos
        // 
        dgvIngresos.AllowUserToAddRows = false;
        dgvIngresos.AllowUserToDeleteRows = false;
        dgvIngresos.AutoGenerateColumns = false;
        dgvIngresos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvIngresos.Columns.AddRange(new DataGridViewColumn[] { colExpediente, colPaciente, colFechaIngreso, colMotivo, colMedico, colEstado });
        dgvIngresos.Dock = DockStyle.Fill;
        dgvIngresos.Location = new Point(12, 202);
        dgvIngresos.Name = "dgvIngresos";
        dgvIngresos.ReadOnly = true;
        dgvIngresos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvIngresos.Size = new Size(826, 306);
        dgvIngresos.TabIndex = 1;
        // 
        // colExpediente
        // 
        colExpediente.DataPropertyName = "Expediente";
        colExpediente.HeaderText = "Expediente";
        colExpediente.Name = "colExpediente";
        // 
        // colPaciente
        // 
        colPaciente.DataPropertyName = "Paciente";
        colPaciente.HeaderText = "Paciente";
        colPaciente.Name = "colPaciente";
        // 
        // colFechaIngreso
        // 
        colFechaIngreso.DataPropertyName = "FechaIngreso";
        colFechaIngreso.HeaderText = "FechaIngreso";
        colFechaIngreso.Name = "colFechaIngreso";
        colFechaIngreso.DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy HH:mm" };
        // 
        // colMotivo
        // 
        colMotivo.DataPropertyName = "Motivo";
        colMotivo.HeaderText = "Motivo";
        colMotivo.Name = "colMotivo";
        // 
        // colMedico
        // 
        colMedico.DataPropertyName = "Medico";
        colMedico.HeaderText = "Medico";
        colMedico.Name = "colMedico";
        // 
        // colEstado
        // 
        colEstado.DataPropertyName = "Estado";
        colEstado.HeaderText = "Estado";
        colEstado.Name = "colEstado";
        // 
        // FrmAdmision
        // 
        AutoScaleDimensions = new SizeF(7F, 17F);
        ClientSize = new Size(850, 520);
        Controls.Add(dgvIngresos);
        Controls.Add(grpDatos);
        Name = "FrmAdmision";
        Text = "Admisión de Pacientes";
        ((System.ComponentModel.ISupportInitialize)dgvIngresos).EndInit();
        grpDatos.ResumeLayout(false);
        grpDatos.PerformLayout();
        ResumeLayout(false);
    }
}