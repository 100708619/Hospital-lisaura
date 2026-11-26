namespace Hospital_lisaura;

partial class FrmHabitaciones
{
    private System.ComponentModel.IContainer components = null!;
    private GroupBox grpDatos = null!;
    private Label lblHabitacion = null!;
    private Label lblCama = null!;
    private Label lblPaciente = null!;
    private ComboBox cboHabitacion = null!;
    private ComboBox cboCama = null!;
    private ComboBox cboPaciente = null!;
    private Button btnAsignar = null!;
    private Button btnEnviarLimpieza = null!;
    private Button btnMarcarLimpia = null!;
    private DataGridView dgvHabitaciones = null!;
    private DataGridViewTextBoxColumn colHabitacion = null!;
    private DataGridViewTextBoxColumn colCama = null!;
    private DataGridViewTextBoxColumn colEstado = null!;
    private DataGridViewTextBoxColumn colPaciente = null!;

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
        lblHabitacion = new Label();
        lblCama = new Label();
        lblPaciente = new Label();
        cboHabitacion = new ComboBox();
        cboCama = new ComboBox();
        cboPaciente = new ComboBox();
        btnAsignar = new Button();
        btnEnviarLimpieza = new Button();
        btnMarcarLimpia = new Button();
        dgvHabitaciones = new DataGridView();
        colHabitacion = new DataGridViewTextBoxColumn();
        colCama = new DataGridViewTextBoxColumn();
        colEstado = new DataGridViewTextBoxColumn();
        colPaciente = new DataGridViewTextBoxColumn();
        ((System.ComponentModel.ISupportInitialize)dgvHabitaciones).BeginInit();
        grpDatos.SuspendLayout();
        SuspendLayout();
        // 
        // grpDatos
        // 
        grpDatos.Controls.Add(lblHabitacion);
        grpDatos.Controls.Add(lblCama);
        grpDatos.Controls.Add(lblPaciente);
        grpDatos.Controls.Add(cboHabitacion);
        grpDatos.Controls.Add(cboCama);
        grpDatos.Controls.Add(cboPaciente);
        grpDatos.Controls.Add(btnAsignar);
        grpDatos.Controls.Add(btnEnviarLimpieza);
        grpDatos.Controls.Add(btnMarcarLimpia);
        grpDatos.Dock = DockStyle.Top;
        grpDatos.Location = new Point(12, 12);
        grpDatos.Name = "grpDatos";
        grpDatos.Size = new Size(826, 155);
        grpDatos.TabIndex = 0;
        grpDatos.TabStop = false;
        grpDatos.Text = "Gestión de camas";
        // 
        // lblHabitacion
        // 
        lblHabitacion.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblHabitacion.ForeColor = Color.FromArgb(21, 78, 121);
        lblHabitacion.Location = new Point(15, 25);
        lblHabitacion.Name = "lblHabitacion";
        lblHabitacion.Size = new Size(170, 20);
        lblHabitacion.TabIndex = 0;
        lblHabitacion.Text = "Habitación*";
        // 
        // lblCama
        // 
        lblCama.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblCama.ForeColor = Color.FromArgb(21, 78, 121);
        lblCama.Location = new Point(200, 25);
        lblCama.Name = "lblCama";
        lblCama.Size = new Size(170, 20);
        lblCama.TabIndex = 1;
        lblCama.Text = "Cama*";
        // 
        // lblPaciente
        // 
        lblPaciente.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblPaciente.ForeColor = Color.FromArgb(21, 78, 121);
        lblPaciente.Location = new Point(15, 70);
        lblPaciente.Name = "lblPaciente";
        lblPaciente.Size = new Size(340, 20);
        lblPaciente.TabIndex = 2;
        lblPaciente.Text = "Paciente para asignar";
        // 
        // cboHabitacion
        // 
        cboHabitacion.DropDownStyle = ComboBoxStyle.DropDownList;
        cboHabitacion.FormattingEnabled = true;
        cboHabitacion.Location = new Point(15, 45);
        cboHabitacion.Name = "cboHabitacion";
        cboHabitacion.Size = new Size(170, 25);
        cboHabitacion.TabIndex = 3;
        // 
        // cboCama
        // 
        cboCama.DropDownStyle = ComboBoxStyle.DropDownList;
        cboCama.FormattingEnabled = true;
        cboCama.Location = new Point(200, 45);
        cboCama.Name = "cboCama";
        cboCama.Size = new Size(170, 25);
        cboCama.TabIndex = 4;
        // 
        // cboPaciente
        // 
        cboPaciente.DropDownStyle = ComboBoxStyle.DropDownList;
        cboPaciente.FormattingEnabled = true;
        cboPaciente.Location = new Point(15, 90);
        cboPaciente.Name = "cboPaciente";
        cboPaciente.Size = new Size(340, 25);
        cboPaciente.TabIndex = 5;
        // 
        // btnAsignar
        // 
        btnAsignar.Location = new Point(365, 82);
        btnAsignar.Name = "btnAsignar";
        btnAsignar.Size = new Size(110, 38);
        btnAsignar.TabIndex = 6;
        btnAsignar.Text = "Asignar";
        btnAsignar.UseVisualStyleBackColor = true;
        // 
        // btnEnviarLimpieza
        // 
        btnEnviarLimpieza.Location = new Point(485, 82);
        btnEnviarLimpieza.Name = "btnEnviarLimpieza";
        btnEnviarLimpieza.Size = new Size(150, 38);
        btnEnviarLimpieza.TabIndex = 7;
        btnEnviarLimpieza.Text = "Enviar a limpieza";
        btnEnviarLimpieza.UseVisualStyleBackColor = true;
        // 
        // btnMarcarLimpia
        // 
        btnMarcarLimpia.Location = new Point(645, 82);
        btnMarcarLimpia.Name = "btnMarcarLimpia";
        btnMarcarLimpia.Size = new Size(160, 38);
        btnMarcarLimpia.TabIndex = 8;
        btnMarcarLimpia.Text = "Marcar como limpia";
        btnMarcarLimpia.UseVisualStyleBackColor = true;
        // 
        // dgvHabitaciones
        // 
        dgvHabitaciones.AllowUserToAddRows = false;
        dgvHabitaciones.AllowUserToDeleteRows = false;
        dgvHabitaciones.AutoGenerateColumns = false;
        dgvHabitaciones.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvHabitaciones.Columns.AddRange(new DataGridViewColumn[] { colHabitacion, colCama, colEstado, colPaciente });
        dgvHabitaciones.Dock = DockStyle.Fill;
        dgvHabitaciones.Location = new Point(12, 167);
        dgvHabitaciones.Name = "dgvHabitaciones";
        dgvHabitaciones.ReadOnly = true;
        dgvHabitaciones.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvHabitaciones.Size = new Size(826, 321);
        dgvHabitaciones.TabIndex = 1;
        // 
        // colHabitacion
        // 
        colHabitacion.DataPropertyName = "Habitacion";
        colHabitacion.HeaderText = "Habitacion";
        colHabitacion.Name = "colHabitacion";
        // 
        // colCama
        // 
        colCama.DataPropertyName = "Cama";
        colCama.HeaderText = "Cama";
        colCama.Name = "colCama";
        // 
        // colEstado
        // 
        colEstado.DataPropertyName = "Estado";
        colEstado.HeaderText = "Estado";
        colEstado.Name = "colEstado";
        // 
        // colPaciente
        // 
        colPaciente.DataPropertyName = "Paciente";
        colPaciente.HeaderText = "Paciente";
        colPaciente.Name = "colPaciente";
        // 
        // FrmHabitaciones
        // 
        AutoScaleDimensions = new SizeF(7F, 17F);
        ClientSize = new Size(850, 500);
        Controls.Add(dgvHabitaciones);
        Controls.Add(grpDatos);
        Name = "FrmHabitaciones";
        Text = "Habitaciones y Camas";
        ((System.ComponentModel.ISupportInitialize)dgvHabitaciones).EndInit();
        grpDatos.ResumeLayout(false);
        ResumeLayout(false);
    }
}
