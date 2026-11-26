namespace Hospital_lisaura;

partial class FrmExpediente
{
    private System.ComponentModel.IContainer components = null!;
    private GroupBox grpDatos = null!;
    private Label lblInstrucciones = null!;
    private Label lblPaciente = null!;
    private Label lblHistorial = null!;
    private ComboBox cboPaciente = null!;
    private RichTextBox rtbHistorial = null!;
    private Button btnConsultar = null!;
    private DataGridView dgvHistorial = null!;
    private DataGridViewTextBoxColumn colTipo = null!;
    private DataGridViewTextBoxColumn colFecha = null!;
    private DataGridViewTextBoxColumn colDetalle = null!;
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
        lblHistorial = new Label();
        cboPaciente = new ComboBox();
        rtbHistorial = new RichTextBox();
        btnConsultar = new Button();
        dgvHistorial = new DataGridView();
        colTipo = new DataGridViewTextBoxColumn();
        colFecha = new DataGridViewTextBoxColumn();
        colDetalle = new DataGridViewTextBoxColumn();
        tipCampos = new ToolTip(components);
        ((System.ComponentModel.ISupportInitialize)dgvHistorial).BeginInit();
        grpDatos.SuspendLayout();
        SuspendLayout();
        // 
        // grpDatos
        // 
        grpDatos.Controls.Add(lblInstrucciones);
        grpDatos.Controls.Add(lblPaciente);
        grpDatos.Controls.Add(lblHistorial);
        grpDatos.Controls.Add(cboPaciente);
        grpDatos.Controls.Add(rtbHistorial);
        grpDatos.Controls.Add(btnConsultar);
        grpDatos.Dock = DockStyle.Top;
        grpDatos.Location = new Point(12, 12);
        grpDatos.Name = "grpDatos";
        grpDatos.Size = new Size(826, 190);
        grpDatos.TabIndex = 0;
        grpDatos.TabStop = false;
        grpDatos.Text = "Consulta del expediente clínico";
        // 
        // lblInstrucciones
        // 
        lblInstrucciones.ForeColor = Color.FromArgb(80, 95, 105);
        lblInstrucciones.Location = new Point(18, 25);
        lblInstrucciones.Name = "lblInstrucciones";
        lblInstrucciones.Size = new Size(780, 22);
        lblInstrucciones.TabIndex = 0;
        lblInstrucciones.Text = "Seleccione un paciente para consultar su historial. Esta pantalla es de solo lectura y no elimina registros clínicos.";
        // 
        // lblPaciente
        // 
        lblPaciente.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblPaciente.ForeColor = Color.FromArgb(21, 78, 121);
        lblPaciente.Location = new Point(18, 58);
        lblPaciente.Name = "lblPaciente";
        lblPaciente.Size = new Size(280, 20);
        lblPaciente.TabIndex = 1;
        lblPaciente.Text = "Paciente cuyo expediente desea consultar*";
        // 
        // lblHistorial
        // 
        lblHistorial.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblHistorial.ForeColor = Color.FromArgb(21, 78, 121);
        lblHistorial.Location = new Point(330, 58);
        lblHistorial.Name = "lblHistorial";
        lblHistorial.Size = new Size(330, 20);
        lblHistorial.TabIndex = 2;
        lblHistorial.Text = "Resumen del expediente";
        // 
        // cboPaciente
        // 
        cboPaciente.DropDownStyle = ComboBoxStyle.DropDownList;
        cboPaciente.FormattingEnabled = true;
        cboPaciente.Location = new Point(18, 82);
        cboPaciente.Name = "cboPaciente";
        cboPaciente.Size = new Size(280, 25);
        cboPaciente.TabIndex = 3;
        tipCampos.SetToolTip(cboPaciente, "Seleccione el paciente para ver consultas, ingresos, estudios, diagnósticos y tratamientos.");
        // 
        // rtbHistorial
        // 
        rtbHistorial.BackColor = Color.White;
        rtbHistorial.Location = new Point(330, 82);
        rtbHistorial.Name = "rtbHistorial";
        rtbHistorial.ReadOnly = true;
        rtbHistorial.Size = new Size(330, 65);
        rtbHistorial.TabIndex = 4;
        rtbHistorial.Text = "";
        tipCampos.SetToolTip(rtbHistorial, "Muestra un resumen y la cantidad de registros encontrados.");
        // 
        // btnConsultar
        // 
        btnConsultar.Location = new Point(680, 90);
        btnConsultar.Name = "btnConsultar";
        btnConsultar.Size = new Size(125, 38);
        btnConsultar.TabIndex = 5;
        btnConsultar.Text = "Consultar";
        btnConsultar.UseVisualStyleBackColor = true;
        tipCampos.SetToolTip(btnConsultar, "Carga todos los antecedentes disponibles del paciente seleccionado.");
        // 
        // dgvHistorial
        // 
        dgvHistorial.AllowUserToAddRows = false;
        dgvHistorial.AllowUserToDeleteRows = false;
        dgvHistorial.AutoGenerateColumns = false;
        dgvHistorial.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvHistorial.Columns.AddRange(new DataGridViewColumn[] { colTipo, colFecha, colDetalle });
        dgvHistorial.Dock = DockStyle.Fill;
        dgvHistorial.Location = new Point(12, 202);
        dgvHistorial.Name = "dgvHistorial";
        dgvHistorial.ReadOnly = true;
        dgvHistorial.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvHistorial.Size = new Size(826, 356);
        dgvHistorial.TabIndex = 1;
        // 
        // colTipo
        // 
        colTipo.DataPropertyName = "Tipo";
        colTipo.HeaderText = "Tipo";
        colTipo.Name = "colTipo";
        // 
        // colFecha
        // 
        colFecha.DataPropertyName = "Fecha";
        colFecha.HeaderText = "Fecha";
        colFecha.Name = "colFecha";
        colFecha.DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy HH:mm" };
        // 
        // colDetalle
        // 
        colDetalle.DataPropertyName = "Detalle";
        colDetalle.HeaderText = "Detalle";
        colDetalle.Name = "colDetalle";
        // 
        // FrmExpediente
        // 
        AutoScaleDimensions = new SizeF(7F, 17F);
        ClientSize = new Size(850, 570);
        Controls.Add(dgvHistorial);
        Controls.Add(grpDatos);
        Name = "FrmExpediente";
        Text = "Expediente Clínico";
        ((System.ComponentModel.ISupportInitialize)dgvHistorial).EndInit();
        grpDatos.ResumeLayout(false);
        ResumeLayout(false);
    }
}