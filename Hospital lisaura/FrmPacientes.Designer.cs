using System.Drawing;
using System.Windows.Forms;

namespace Hospital_lisaura;

partial class FrmPacientes
{
    private System.ComponentModel.IContainer components = null!;
    private GroupBox grpDatos = null!;
    private Label lblInstrucciones = null!;
    private Label lblNombre = null!;
    private Label lblApellido = null!;
    private Label lblCedula = null!;
    private Label lblEdad = null!;
    private Label lblSeguro = null!;
    private Label lblInfoSeguro = null!;
    private Label lblAlergias = null!;
    private Label lblContactoEmergencia = null!;
    private Label lblTutor = null!;
    private Label lblExpediente = null!;
    private TextBox txtNombre = null!;
    private TextBox txtApellido = null!;
    private TextBox txtCedula = null!;
    private NumericUpDown nudEdad = null!;
    private ComboBox cboSeguro = null!;
    private TextBox txtInfoSeguro = null!;
    private TextBox txtAlergias = null!;
    private TextBox txtContactoEmergencia = null!;
    private TextBox txtTutor = null!;
    private TextBox txtExpediente = null!;
    private Button btnGuardar = null!;
    private Button btnEditar = null!;
    private Button btnBuscar = null!;
    private Button btnEliminar = null!;
    private DataGridView dgvPacientes = null!;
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
        lblInstrucciones = new Label();
        lblNombre = new Label();
        lblApellido = new Label();
        lblCedula = new Label();
        lblEdad = new Label();
        lblSeguro = new Label();
        lblInfoSeguro = new Label();
        lblAlergias = new Label();
        lblContactoEmergencia = new Label();
        lblTutor = new Label();
        lblExpediente = new Label();
        txtNombre = new TextBox();
        txtApellido = new TextBox();
        txtCedula = new TextBox();
        nudEdad = new NumericUpDown();
        cboSeguro = new ComboBox();
        txtInfoSeguro = new TextBox();
        txtAlergias = new TextBox();
        txtContactoEmergencia = new TextBox();
        txtTutor = new TextBox();
        txtExpediente = new TextBox();
        btnGuardar = new Button();
        btnEditar = new Button();
        btnBuscar = new Button();
        btnEliminar = new Button();
        dgvPacientes = new DataGridView();
        tipCampos = new ToolTip(components);
        grpDatos.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)nudEdad).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvPacientes).BeginInit();
        SuspendLayout();
        // 
        // grpDatos
        // 
        grpDatos.Controls.Add(lblInstrucciones);
        grpDatos.Controls.Add(lblNombre);
        grpDatos.Controls.Add(lblApellido);
        grpDatos.Controls.Add(lblCedula);
        grpDatos.Controls.Add(lblEdad);
        grpDatos.Controls.Add(lblSeguro);
        grpDatos.Controls.Add(lblInfoSeguro);
        grpDatos.Controls.Add(lblAlergias);
        grpDatos.Controls.Add(lblContactoEmergencia);
        grpDatos.Controls.Add(lblTutor);
        grpDatos.Controls.Add(lblExpediente);
        grpDatos.Controls.Add(txtNombre);
        grpDatos.Controls.Add(txtApellido);
        grpDatos.Controls.Add(txtCedula);
        grpDatos.Controls.Add(nudEdad);
        grpDatos.Controls.Add(cboSeguro);
        grpDatos.Controls.Add(txtInfoSeguro);
        grpDatos.Controls.Add(txtAlergias);
        grpDatos.Controls.Add(txtContactoEmergencia);
        grpDatos.Controls.Add(txtTutor);
        grpDatos.Controls.Add(txtExpediente);
        grpDatos.Controls.Add(btnGuardar);
        grpDatos.Controls.Add(btnEditar);
        grpDatos.Controls.Add(btnBuscar);
        grpDatos.Controls.Add(btnEliminar);
        grpDatos.Dock = DockStyle.Top;
        grpDatos.Location = new Point(12, 14);
        grpDatos.Name = "grpDatos";
        grpDatos.Size = new Size(926, 453);
        grpDatos.TabIndex = 0;
        grpDatos.TabStop = false;
        grpDatos.Text = "Registro completo del paciente";
        // 
        // lblInstrucciones
        // 
        lblInstrucciones.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblInstrucciones.ForeColor = Color.FromArgb(80, 95, 105);
        lblInstrucciones.Location = new Point(18, 28);
        lblInstrucciones.Name = "lblInstrucciones";
        lblInstrucciones.Size = new Size(880, 25);
        lblInstrucciones.TabIndex = 0;
        lblInstrucciones.Text = "Complete la identificación, edad, cobertura médica y contacto familiar. Para menores de edad, el tutor es obligatorio.";
        lblInstrucciones.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // lblNombre
        // 
        lblNombre.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblNombre.ForeColor = Color.FromArgb(21, 78, 121);
        lblNombre.Location = new Point(18, 62);
        lblNombre.Name = "lblNombre";
        lblNombre.Size = new Size(205, 23);
        lblNombre.TabIndex = 1;
        lblNombre.Text = "Nombres*";
        // 
        // lblApellido
        // 
        lblApellido.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblApellido.ForeColor = Color.FromArgb(21, 78, 121);
        lblApellido.Location = new Point(245, 62);
        lblApellido.Name = "lblApellido";
        lblApellido.Size = new Size(205, 23);
        lblApellido.TabIndex = 2;
        lblApellido.Text = "Apellidos*";
        // 
        // lblCedula
        // 
        lblCedula.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblCedula.ForeColor = Color.FromArgb(21, 78, 121);
        lblCedula.Location = new Point(472, 62);
        lblCedula.Name = "lblCedula";
        lblCedula.Size = new Size(235, 23);
        lblCedula.TabIndex = 3;
        lblCedula.Text = "Cédula de identidad* (11 dígitos)";
        // 
        // lblEdad
        // 
        lblEdad.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblEdad.ForeColor = Color.FromArgb(21, 78, 121);
        lblEdad.Location = new Point(730, 62);
        lblEdad.Name = "lblEdad";
        lblEdad.Size = new Size(100, 23);
        lblEdad.TabIndex = 4;
        lblEdad.Text = "Edad (años)*";
        // 
        // lblSeguro
        // 
        lblSeguro.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblSeguro.ForeColor = Color.FromArgb(21, 78, 121);
        lblSeguro.Location = new Point(18, 142);
        lblSeguro.Name = "lblSeguro";
        lblSeguro.Size = new Size(205, 23);
        lblSeguro.TabIndex = 5;
        lblSeguro.Text = "Aseguradora médica";
        // 
        // lblInfoSeguro
        // 
        lblInfoSeguro.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblInfoSeguro.ForeColor = Color.FromArgb(21, 78, 121);
        lblInfoSeguro.Location = new Point(245, 142);
        lblInfoSeguro.Name = "lblInfoSeguro";
        lblInfoSeguro.Size = new Size(205, 23);
        lblInfoSeguro.TabIndex = 6;
        lblInfoSeguro.Text = "Plan / número de afiliado";
        // 
        // lblAlergias
        // 
        lblAlergias.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblAlergias.ForeColor = Color.FromArgb(21, 78, 121);
        lblAlergias.Location = new Point(472, 142);
        lblAlergias.Name = "lblAlergias";
        lblAlergias.Size = new Size(180, 23);
        lblAlergias.TabIndex = 7;
        lblAlergias.Text = "Alergias conocidas";
        // 
        // lblContactoEmergencia
        // 
        lblContactoEmergencia.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblContactoEmergencia.ForeColor = Color.FromArgb(21, 78, 121);
        lblContactoEmergencia.Location = new Point(18, 221);
        lblContactoEmergencia.Name = "lblContactoEmergencia";
        lblContactoEmergencia.Size = new Size(205, 23);
        lblContactoEmergencia.TabIndex = 8;
        lblContactoEmergencia.Text = "Contacto de emergencia";
        // 
        // lblTutor
        // 
        lblTutor.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblTutor.ForeColor = Color.FromArgb(21, 78, 121);
        lblTutor.Location = new Point(245, 221);
        lblTutor.Name = "lblTutor";
        lblTutor.Size = new Size(400, 23);
        lblTutor.TabIndex = 9;
        lblTutor.Text = "Padre, madre o tutor (menor de 18 años)";
        // 
        // lblExpediente
        // 
        lblExpediente.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblExpediente.ForeColor = Color.FromArgb(21, 78, 121);
        lblExpediente.Location = new Point(680, 221);
        lblExpediente.Name = "lblExpediente";
        lblExpediente.Size = new Size(180, 23);
        lblExpediente.TabIndex = 10;
        lblExpediente.Text = "Número de expediente (automático)";
        // 
        // txtNombre
        // 
        txtNombre.Location = new Point(18, 88);
        txtNombre.MaxLength = 80;
        txtNombre.Name = "txtNombre";
        txtNombre.Size = new Size(205, 24);
        txtNombre.TabIndex = 11;
        // 
        // txtApellido
        // 
        txtApellido.Location = new Point(245, 88);
        txtApellido.MaxLength = 80;
        txtApellido.Name = "txtApellido";
        txtApellido.Size = new Size(205, 24);
        txtApellido.TabIndex = 12;
        // 
        // txtCedula
        // 
        txtCedula.Location = new Point(472, 88);
        txtCedula.MaxLength = 11;
        txtCedula.Name = "txtCedula";
        txtCedula.Size = new Size(235, 24);
        txtCedula.TabIndex = 13;
        tipCampos.SetToolTip(txtCedula, "Solo se aceptan números y exactamente 11 dígitos.");
        // 
        // nudEdad
        // 
        nudEdad.Location = new Point(730, 88);
        nudEdad.Maximum = new decimal(new int[] { 130, 0, 0, 0 });
        nudEdad.Name = "nudEdad";
        nudEdad.Size = new Size(100, 24);
        nudEdad.TabIndex = 14;
        tipCampos.SetToolTip(nudEdad, "Ingrese la edad en años cumplidos.");
        nudEdad.Value = new decimal(new int[] { 18, 0, 0, 0 });
        // 
        // cboSeguro
        // 
        cboSeguro.DropDownStyle = ComboBoxStyle.DropDownList;
        cboSeguro.FormattingEnabled = true;
        cboSeguro.Items.AddRange(new object[] { "Particular / Sin seguro", "SeNaSa", "SeNaSa contributivo", "ARS SEMMA", "ARS CMD", "ARS Plan Salud Banco Central", "ARS ASEMAP", "ARS Semunased", "ARS Universal", "MAPFRE Salud ARS", "ARS Monumental", "ARS Reservas (grupo Banreservas)", "ARS Futuro", "ARS Yunén", "ARS Renacer", "ARS Abel González", "ARS GMA (Grupo Médico Asociado)", "ARS Meta Salud", "ARS SIMAG", "ARS Asistanet" });
        cboSeguro.Location = new Point(18, 168);
        cboSeguro.Name = "cboSeguro";
        cboSeguro.Size = new Size(205, 25);
        cboSeguro.TabIndex = 15;
        // 
        // txtInfoSeguro
        // 
        txtInfoSeguro.Location = new Point(245, 168);
        txtInfoSeguro.MaxLength = 120;
        txtInfoSeguro.Name = "txtInfoSeguro";
        txtInfoSeguro.Size = new Size(205, 24);
        txtInfoSeguro.TabIndex = 16;
        // 
        // txtAlergias
        // 
        txtAlergias.Location = new Point(472, 168);
        txtAlergias.MaxLength = 150;
        txtAlergias.Name = "txtAlergias";
        txtAlergias.Size = new Size(180, 24);
        txtAlergias.TabIndex = 17;
        // 
        // txtContactoEmergencia
        // 
        txtContactoEmergencia.Location = new Point(18, 247);
        txtContactoEmergencia.MaxLength = 150;
        txtContactoEmergencia.Name = "txtContactoEmergencia";
        txtContactoEmergencia.Size = new Size(205, 24);
        txtContactoEmergencia.TabIndex = 18;
        // 
        // txtTutor
        // 
        txtTutor.Location = new Point(245, 247);
        txtTutor.MaxLength = 180;
        txtTutor.Name = "txtTutor";
        txtTutor.Size = new Size(400, 24);
        txtTutor.TabIndex = 19;
        tipCampos.SetToolTip(txtTutor, "Para menores: indique el padre, madre o tutor.");
        // 
        // txtExpediente
        // 
        txtExpediente.BackColor = Color.FromArgb(235, 239, 242);
        txtExpediente.Location = new Point(680, 247);
        txtExpediente.Name = "txtExpediente";
        txtExpediente.ReadOnly = true;
        txtExpediente.Size = new Size(180, 24);
        txtExpediente.TabIndex = 20;
        // 
        // btnGuardar
        // 
        btnGuardar.BackColor = Color.FromArgb(0, 121, 140);
        btnGuardar.FlatAppearance.BorderSize = 0;
        btnGuardar.FlatStyle = FlatStyle.Flat;
        btnGuardar.ForeColor = Color.White;
        btnGuardar.Location = new Point(680, 292);
        btnGuardar.Name = "btnGuardar";
        btnGuardar.Size = new Size(145, 43);
        btnGuardar.TabIndex = 21;
        btnGuardar.Text = "Guardar paciente";
        btnGuardar.UseVisualStyleBackColor = false;
        // 
        // btnEditar
        // 
        btnEditar.BackColor = Color.FromArgb(0, 121, 140);
        btnEditar.FlatAppearance.BorderSize = 0;
        btnEditar.FlatStyle = FlatStyle.Flat;
        btnEditar.ForeColor = Color.White;
        btnEditar.Location = new Point(680, 343);
        btnEditar.Name = "btnEditar";
        btnEditar.Size = new Size(145, 43);
        btnEditar.TabIndex = 22;
        btnEditar.Text = "Editar datos";
        btnEditar.UseVisualStyleBackColor = false;
        // 
        // btnBuscar
        // 
        btnBuscar.BackColor = Color.FromArgb(0, 121, 140);
        btnBuscar.FlatAppearance.BorderSize = 0;
        btnBuscar.FlatStyle = FlatStyle.Flat;
        btnBuscar.ForeColor = Color.White;
        btnBuscar.Location = new Point(18, 377);
        btnBuscar.Name = "btnBuscar";
        btnBuscar.Size = new Size(145, 43);
        btnBuscar.TabIndex = 23;
        btnBuscar.Text = "Buscar por cédula";
        btnBuscar.UseVisualStyleBackColor = false;
        // 
        // btnEliminar
        // 
        btnEliminar.BackColor = Color.FromArgb(0, 121, 140);
        btnEliminar.FlatAppearance.BorderSize = 0;
        btnEliminar.FlatStyle = FlatStyle.Flat;
        btnEliminar.ForeColor = Color.White;
        btnEliminar.Location = new Point(173, 377);
        btnEliminar.Name = "btnEliminar";
        btnEliminar.Size = new Size(145, 43);
        btnEliminar.TabIndex = 24;
        btnEliminar.Text = "Eliminar registro";
        btnEliminar.UseVisualStyleBackColor = false;
        // 
        // dgvPacientes
        // 
        dgvPacientes.AllowUserToAddRows = false;
        dgvPacientes.AllowUserToDeleteRows = false;
        dgvPacientes.BackgroundColor = Color.White;
        dgvPacientes.Dock = DockStyle.Fill;
        dgvPacientes.Location = new Point(12, 467);
        dgvPacientes.MultiSelect = false;
        dgvPacientes.Name = "dgvPacientes";
        dgvPacientes.ReadOnly = true;
        dgvPacientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvPacientes.Size = new Size(926, 268);
        dgvPacientes.TabIndex = 1;
        tipCampos.SetToolTip(dgvPacientes, "Haga clic en una fila para cargar el paciente y editar su información.");
        // 
        // FrmPacientes
        // 
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(242, 246, 249);
        ClientSize = new Size(950, 749);
        Controls.Add(dgvPacientes);
        Controls.Add(grpDatos);
        MinimumSize = new Size(780, 539);
        Name = "FrmPacientes";
        Padding = new Padding(12, 14, 12, 14);
        Text = "Gestión de Pacientes";
        grpDatos.ResumeLayout(false);
        grpDatos.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)nudEdad).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvPacientes).EndInit();
        ResumeLayout(false);
    }
}