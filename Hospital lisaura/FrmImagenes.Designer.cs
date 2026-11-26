using System.Drawing;
using System.Windows.Forms;

namespace Hospital_lisaura;

partial class FrmImagenes
{
    private System.ComponentModel.IContainer components = null!;
    private GroupBox grpDatos = null!;
    private Label lblInstrucciones = null!;
    private Label lblPaciente = null!;
    private Label lblTipoEstudio = null!;
    private Label lblResultado = null!;
    private ComboBox cboPaciente = null!;
    private ComboBox cboTipoEstudio = null!;
    private RichTextBox rtbResultado = null!;
    private Button btnSolicitar = null!;
    private Button btnGuardarResultado = null!;
    private DataGridView dgvEstudios = null!;
    private DataGridViewTextBoxColumn colId = null!;
    private DataGridViewTextBoxColumn colExpediente = null!;
    private DataGridViewTextBoxColumn colTipoEstudio = null!;
    private DataGridViewTextBoxColumn colResultado = null!;
    private DataGridViewTextBoxColumn colFecha = null!;
    private ToolTip tipCampos = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        grpDatos = new GroupBox();
        btnGuardarResultado = new Button();
        btnSolicitar = new Button();
        rtbResultado = new RichTextBox();
        cboTipoEstudio = new ComboBox();
        cboPaciente = new ComboBox();
        lblResultado = new Label();
        lblTipoEstudio = new Label();
        lblPaciente = new Label();
        lblInstrucciones = new Label();
        dgvEstudios = new DataGridView();
        colId = new DataGridViewTextBoxColumn();
        colExpediente = new DataGridViewTextBoxColumn();
        colTipoEstudio = new DataGridViewTextBoxColumn();
        colResultado = new DataGridViewTextBoxColumn();
        colFecha = new DataGridViewTextBoxColumn();
        tipCampos = new ToolTip(components);
        grpDatos.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvEstudios).BeginInit();
        SuspendLayout();
        // 
        // grpDatos
        // 
        grpDatos.Controls.Add(btnGuardarResultado);
        grpDatos.Controls.Add(btnSolicitar);
        grpDatos.Controls.Add(rtbResultado);
        grpDatos.Controls.Add(cboTipoEstudio);
        grpDatos.Controls.Add(cboPaciente);
        grpDatos.Controls.Add(lblResultado);
        grpDatos.Controls.Add(lblTipoEstudio);
        grpDatos.Controls.Add(lblPaciente);
        grpDatos.Controls.Add(lblInstrucciones);
        grpDatos.Dock = DockStyle.Top;
        grpDatos.Location = new Point(12, 14);
        grpDatos.Name = "grpDatos";
        grpDatos.Size = new Size(826, 266);
        grpDatos.TabIndex = 0;
        grpDatos.TabStop = false;
        grpDatos.Text = "Solicitud y resultado del estudio";
        // 
        // btnGuardarResultado
        // 
        btnGuardarResultado.BackColor = Color.FromArgb(0, 128, 145);
        btnGuardarResultado.FlatStyle = FlatStyle.Flat;
        btnGuardarResultado.ForeColor = Color.White;
        btnGuardarResultado.Location = new Point(180, 198);
        btnGuardarResultado.Name = "btnGuardarResultado";
        btnGuardarResultado.Size = new Size(150, 43);
        btnGuardarResultado.TabIndex = 8;
        btnGuardarResultado.Text = "Guardar resultado";
        tipCampos.SetToolTip(btnGuardarResultado, "Guarda el informe del estudio seleccionado.");
        btnGuardarResultado.UseVisualStyleBackColor = false;
        // 
        // btnSolicitar
        // 
        btnSolicitar.BackColor = Color.FromArgb(0, 128, 145);
        btnSolicitar.FlatStyle = FlatStyle.Flat;
        btnSolicitar.ForeColor = Color.White;
        btnSolicitar.Location = new Point(18, 198);
        btnSolicitar.Name = "btnSolicitar";
        btnSolicitar.Size = new Size(145, 43);
        btnSolicitar.TabIndex = 7;
        btnSolicitar.Text = "Solicitar estudio";
        tipCampos.SetToolTip(btnSolicitar, "Crea una solicitud de estudio de imagen.");
        btnSolicitar.UseVisualStyleBackColor = false;
        // 
        // rtbResultado
        // 
        rtbResultado.Location = new Point(475, 93);
        rtbResultado.Name = "rtbResultado";
        rtbResultado.Size = new Size(310, 84);
        rtbResultado.TabIndex = 6;
        rtbResultado.Text = "";
        tipCampos.SetToolTip(rtbResultado, "Escriba el informe médico del estudio.");
        // 
        // cboTipoEstudio
        // 
        cboTipoEstudio.DropDownStyle = ComboBoxStyle.DropDownList;
        cboTipoEstudio.FormattingEnabled = true;
        cboTipoEstudio.Items.AddRange(new object[] { "Rayos X", "Sonografía", "Resonancia", "Tomografía" });
        cboTipoEstudio.Location = new Point(260, 93);
        cboTipoEstudio.Name = "cboTipoEstudio";
        cboTipoEstudio.Size = new Size(195, 25);
        cboTipoEstudio.TabIndex = 5;
        tipCampos.SetToolTip(cboTipoEstudio, "Seleccione el tipo de estudio de imagen.");
        // 
        // cboPaciente
        // 
        cboPaciente.DropDownStyle = ComboBoxStyle.DropDownList;
        cboPaciente.FormattingEnabled = true;
        cboPaciente.Location = new Point(18, 93);
        cboPaciente.Name = "cboPaciente";
        cboPaciente.Size = new Size(220, 25);
        cboPaciente.TabIndex = 4;
        tipCampos.SetToolTip(cboPaciente, "Seleccione el paciente del estudio.");
        // 
        // lblResultado
        // 
        lblResultado.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblResultado.ForeColor = Color.FromArgb(21, 78, 121);
        lblResultado.Location = new Point(475, 66);
        lblResultado.Name = "lblResultado";
        lblResultado.Size = new Size(250, 23);
        lblResultado.TabIndex = 3;
        lblResultado.Text = "Resultado o informe médico";
        // 
        // lblTipoEstudio
        // 
        lblTipoEstudio.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblTipoEstudio.ForeColor = Color.FromArgb(21, 78, 121);
        lblTipoEstudio.Location = new Point(260, 66);
        lblTipoEstudio.Name = "lblTipoEstudio";
        lblTipoEstudio.Size = new Size(195, 23);
        lblTipoEstudio.TabIndex = 2;
        lblTipoEstudio.Text = "Tipo de estudio / imagen*";
        // 
        // lblPaciente
        // 
        lblPaciente.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblPaciente.ForeColor = Color.FromArgb(21, 78, 121);
        lblPaciente.Location = new Point(18, 66);
        lblPaciente.Name = "lblPaciente";
        lblPaciente.Size = new Size(220, 23);
        lblPaciente.TabIndex = 1;
        lblPaciente.Text = "Paciente del estudio*";
        // 
        // lblInstrucciones
        // 
        lblInstrucciones.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblInstrucciones.ForeColor = Color.FromArgb(70, 70, 70);
        lblInstrucciones.Location = new Point(18, 29);
        lblInstrucciones.Name = "lblInstrucciones";
        lblInstrucciones.Size = new Size(770, 23);
        lblInstrucciones.TabIndex = 0;
        lblInstrucciones.Text = "Primero seleccione el paciente y el estudio. Después de recibir el informe, escríbalo y pulse Guardar resultado.";
        // 
        // dgvEstudios
        // 
        dgvEstudios.AllowUserToAddRows = false;
        dgvEstudios.AllowUserToDeleteRows = false;
        dgvEstudios.AutoGenerateColumns = false;
        dgvEstudios.BackgroundColor = Color.White;
        dgvEstudios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvEstudios.Columns.AddRange(new DataGridViewColumn[] { colId, colExpediente, colTipoEstudio, colResultado, colFecha });
        dgvEstudios.Dock = DockStyle.Fill;
        dgvEstudios.Location = new Point(12, 280);
        dgvEstudios.Name = "dgvEstudios";
        dgvEstudios.ReadOnly = true;
        dgvEstudios.RowHeadersWidth = 51;
        dgvEstudios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvEstudios.Size = new Size(826, 352);
        dgvEstudios.TabIndex = 1;
        // 
        // colId
        // 
        colId.DataPropertyName = "Id";
        colId.HeaderText = "Id";
        colId.Name = "colId";
        colId.ReadOnly = true;
        colId.Width = 165;
        // 
        // colExpediente
        // 
        colExpediente.DataPropertyName = "Expediente";
        colExpediente.HeaderText = "Expediente";
        colExpediente.Name = "colExpediente";
        colExpediente.ReadOnly = true;
        colExpediente.Width = 165;
        // 
        // colTipoEstudio
        // 
        colTipoEstudio.DataPropertyName = "TipoEstudio";
        colTipoEstudio.HeaderText = "TipoEstudio";
        colTipoEstudio.Name = "colTipoEstudio";
        colTipoEstudio.ReadOnly = true;
        colTipoEstudio.Width = 165;
        // 
        // colResultado
        // 
        colResultado.DataPropertyName = "Resultado";
        colResultado.HeaderText = "Resultado";
        colResultado.Name = "colResultado";
        colResultado.ReadOnly = true;
        colResultado.Width = 165;
        // 
        // colFecha
        // 
        colFecha.DataPropertyName = "Fecha";
        colFecha.HeaderText = "Fecha";
        colFecha.Name = "colFecha";
        colFecha.ReadOnly = true;
        colFecha.Width = 165;
        // 
        // FrmImagenes
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(850, 650);
        Controls.Add(dgvEstudios);
        Controls.Add(grpDatos);
        MinimumSize = new Size(700, 500);
        Name = "FrmImagenes";
        Text = "Imágenes Médicas";
        grpDatos.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvEstudios).EndInit();
        ResumeLayout(false);
    }
}