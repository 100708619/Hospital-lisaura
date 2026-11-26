using System.Drawing;
using System.Windows.Forms;

namespace Hospital_lisaura;

partial class FrmMenuPrincipal
{
    private System.ComponentModel.IContainer components = null!;
    private Panel pnlEncabezado = null!;
    private TableLayoutPanel tlpMenu = null!;
    private Label lblTitulo = null!;
    private Label lblSubtitulo = null!;
    private Button btnPacientes = null!;
    private Button btnAdmision = null!;
    private Button btnLaboratorio = null!;
    private Button btnImagenes = null!;
    private Button btnHabitaciones = null!;
    private Button btnTriaje = null!;
    private Button btnCitas = null!;
    private Button btnConsulta = null!;
    private Button btnExpediente = null!;
    private Button btnAlta = null!;
    private Button btnFacturacion = null!;
    private Button btnSalir = null!;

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
        pnlEncabezado = new Panel();
        lblTitulo = new Label();
        lblSubtitulo = new Label();
        tlpMenu = new TableLayoutPanel();
        btnAdmision = new Button();
        btnPacientes = new Button();
        btnImagenes = new Button();
        btnHabitaciones = new Button();
        btnTriaje = new Button();
        btnCitas = new Button();
        btnConsulta = new Button();
        btnExpediente = new Button();
        btnAlta = new Button();
        btnFacturacion = new Button();
        btnSalir = new Button();
        btnLaboratorio = new Button();
        pnlEncabezado.SuspendLayout();
        tlpMenu.SuspendLayout();
        SuspendLayout();
        // 
        // pnlEncabezado
        // 
        pnlEncabezado.BackColor = Color.White;
        pnlEncabezado.Controls.Add(lblTitulo);
        pnlEncabezado.Controls.Add(lblSubtitulo);
        pnlEncabezado.Dock = DockStyle.Top;
        pnlEncabezado.Location = new Point(12, 14);
        pnlEncabezado.Name = "pnlEncabezado";
        pnlEncabezado.Size = new Size(826, 119);
        pnlEncabezado.TabIndex = 0;
        pnlEncabezado.Paint += pnlEncabezado_Paint;
        // 
        // lblTitulo
        // 
        lblTitulo.Dock = DockStyle.Top;
        lblTitulo.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        lblTitulo.ForeColor = Color.FromArgb(25, 75, 110);
        lblTitulo.Location = new Point(0, 39);
        lblTitulo.Name = "lblTitulo";
        lblTitulo.Size = new Size(826, 66);
        lblTitulo.TabIndex = 0;
        lblTitulo.Text = "SISTEMA DE CONTROL HOSPITALARIO";
        lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblSubtitulo
        // 
        lblSubtitulo.Dock = DockStyle.Top;
        lblSubtitulo.Font = new Font("Segoe UI", 10F);
        lblSubtitulo.ForeColor = Color.FromArgb(90, 105, 115);
        lblSubtitulo.Location = new Point(0, 0);
        lblSubtitulo.Name = "lblSubtitulo";
        lblSubtitulo.Size = new Size(826, 39);
        lblSubtitulo.TabIndex = 1;
        lblSubtitulo.Text = "Panel principal  •  Gestión integral de pacientes y servicios";
        lblSubtitulo.TextAlign = ContentAlignment.TopCenter;
        // 
        // tlpMenu
        // 
        tlpMenu.BackColor = Color.FromArgb(245, 248, 250);
        tlpMenu.ColumnCount = 2;
        tlpMenu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tlpMenu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tlpMenu.Controls.Add(btnAdmision, 1, 0);
        tlpMenu.Controls.Add(btnPacientes, 0, 0);
        tlpMenu.Controls.Add(btnImagenes, 0, 1);
        tlpMenu.Controls.Add(btnHabitaciones, 1, 1);
        tlpMenu.Controls.Add(btnTriaje, 0, 2);
        tlpMenu.Controls.Add(btnCitas, 1, 2);
        tlpMenu.Controls.Add(btnConsulta, 0, 3);
        tlpMenu.Controls.Add(btnExpediente, 1, 3);
        tlpMenu.Controls.Add(btnAlta, 0, 4);
        tlpMenu.Controls.Add(btnFacturacion, 1, 4);
        tlpMenu.Controls.Add(btnSalir, 0, 5);
        tlpMenu.Dock = DockStyle.Fill;
        tlpMenu.Location = new Point(12, 195);
        tlpMenu.Name = "tlpMenu";
        tlpMenu.Padding = new Padding(55, 23, 55, 51);
        tlpMenu.RowCount = 6;
        tlpMenu.RowStyles.Add(new RowStyle(SizeType.Percent, 16.6667F));
        tlpMenu.RowStyles.Add(new RowStyle(SizeType.Percent, 16.6667F));
        tlpMenu.RowStyles.Add(new RowStyle(SizeType.Percent, 16.6667F));
        tlpMenu.RowStyles.Add(new RowStyle(SizeType.Percent, 16.6667F));
        tlpMenu.RowStyles.Add(new RowStyle(SizeType.Percent, 16.6667F));
        tlpMenu.RowStyles.Add(new RowStyle(SizeType.Percent, 16.6667F));
        tlpMenu.Size = new Size(826, 540);
        tlpMenu.TabIndex = 2;
        tlpMenu.Paint += tlpMenu_Paint;
        // 
        // btnAdmision
        // 
        btnAdmision.BackColor = Color.FromArgb(0, 121, 140);
        btnAdmision.Dock = DockStyle.Fill;
        btnAdmision.FlatAppearance.BorderSize = 0;
        btnAdmision.FlatStyle = FlatStyle.Flat;
        btnAdmision.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnAdmision.ForeColor = Color.White;
        btnAdmision.Location = new Point(421, 31);
        btnAdmision.Margin = new Padding(8);
        btnAdmision.Name = "btnAdmision";
        btnAdmision.Size = new Size(342, 61);
        btnAdmision.TabIndex = 1;
        btnAdmision.Text = "2. Admisión de Pacientes";
        btnAdmision.UseVisualStyleBackColor = false;
        // 
        // btnPacientes
        // 
        btnPacientes.BackColor = Color.FromArgb(0, 121, 140);
        btnPacientes.Dock = DockStyle.Fill;
        btnPacientes.FlatAppearance.BorderSize = 0;
        btnPacientes.FlatStyle = FlatStyle.Flat;
        btnPacientes.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnPacientes.ForeColor = Color.White;
        btnPacientes.Location = new Point(63, 31);
        btnPacientes.Margin = new Padding(8);
        btnPacientes.Name = "btnPacientes";
        btnPacientes.Size = new Size(342, 61);
        btnPacientes.TabIndex = 0;
        btnPacientes.Text = "1. Gestión de Pacientes";
        btnPacientes.UseVisualStyleBackColor = false;
        // 
        // btnImagenes
        // 
        btnImagenes.BackColor = Color.FromArgb(0, 121, 140);
        btnImagenes.Dock = DockStyle.Fill;
        btnImagenes.FlatAppearance.BorderSize = 0;
        btnImagenes.FlatStyle = FlatStyle.Flat;
        btnImagenes.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnImagenes.ForeColor = Color.White;
        btnImagenes.Location = new Point(421, 108);
        btnImagenes.Margin = new Padding(8);
        btnImagenes.Name = "btnImagenes";
        btnImagenes.Size = new Size(342, 61);
        btnImagenes.TabIndex = 3;
        btnImagenes.Text = "3. Laboratorio e Imágenes Médicas";
        btnImagenes.UseVisualStyleBackColor = false;
        btnImagenes.Click += btnImagenes_Click;
        // 
        // btnHabitaciones
        // 
        btnHabitaciones.BackColor = Color.FromArgb(0, 121, 140);
        btnHabitaciones.Dock = DockStyle.Fill;
        btnHabitaciones.FlatAppearance.BorderSize = 0;
        btnHabitaciones.FlatStyle = FlatStyle.Flat;
        btnHabitaciones.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnHabitaciones.ForeColor = Color.White;
        btnHabitaciones.Location = new Point(63, 185);
        btnHabitaciones.Margin = new Padding(8);
        btnHabitaciones.Name = "btnHabitaciones";
        btnHabitaciones.Size = new Size(342, 61);
        btnHabitaciones.TabIndex = 4;
        btnHabitaciones.Text = "4. Habitaciones y Camas";
        btnHabitaciones.UseVisualStyleBackColor = false;
        // 
        // btnTriaje
        // 
        btnTriaje.BackColor = Color.FromArgb(0, 121, 140);
        btnTriaje.Dock = DockStyle.Fill;
        btnTriaje.FlatAppearance.BorderSize = 0;
        btnTriaje.FlatStyle = FlatStyle.Flat;
        btnTriaje.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnTriaje.ForeColor = Color.White;
        btnTriaje.Location = new Point(421, 185);
        btnTriaje.Margin = new Padding(8);
        btnTriaje.Name = "btnTriaje";
        btnTriaje.Size = new Size(342, 61);
        btnTriaje.TabIndex = 5;
        btnTriaje.Text = "5. Triaje de Emergencias";
        btnTriaje.UseVisualStyleBackColor = false;
        // 
        // btnCitas
        // 
        btnCitas.BackColor = Color.FromArgb(0, 121, 140);
        btnCitas.Dock = DockStyle.Fill;
        btnCitas.FlatAppearance.BorderSize = 0;
        btnCitas.FlatStyle = FlatStyle.Flat;
        btnCitas.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnCitas.ForeColor = Color.White;
        btnCitas.Location = new Point(63, 262);
        btnCitas.Margin = new Padding(8);
        btnCitas.Name = "btnCitas";
        btnCitas.Size = new Size(342, 61);
        btnCitas.TabIndex = 6;
        btnCitas.Text = "6. Citas Médicas";
        btnCitas.UseVisualStyleBackColor = false;
        // 
        // btnConsulta
        // 
        btnConsulta.BackColor = Color.FromArgb(0, 121, 140);
        btnConsulta.Dock = DockStyle.Fill;
        btnConsulta.FlatAppearance.BorderSize = 0;
        btnConsulta.FlatStyle = FlatStyle.Flat;
        btnConsulta.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnConsulta.ForeColor = Color.White;
        btnConsulta.Location = new Point(421, 262);
        btnConsulta.Margin = new Padding(8);
        btnConsulta.Name = "btnConsulta";
        btnConsulta.Size = new Size(342, 61);
        btnConsulta.TabIndex = 7;
        btnConsulta.Text = "7. Consulta Médica";
        btnConsulta.UseVisualStyleBackColor = false;
        // 
        // btnExpediente
        // 
        btnExpediente.BackColor = Color.FromArgb(0, 121, 140);
        btnExpediente.Dock = DockStyle.Fill;
        btnExpediente.FlatAppearance.BorderSize = 0;
        btnExpediente.FlatStyle = FlatStyle.Flat;
        btnExpediente.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnExpediente.ForeColor = Color.White;
        btnExpediente.Location = new Point(63, 339);
        btnExpediente.Margin = new Padding(8);
        btnExpediente.Name = "btnExpediente";
        btnExpediente.Size = new Size(342, 61);
        btnExpediente.TabIndex = 8;
        btnExpediente.Text = "8. Expediente Clínico";
        btnExpediente.UseVisualStyleBackColor = false;
        // 
        // btnAlta
        // 
        btnAlta.BackColor = Color.FromArgb(0, 121, 140);
        btnAlta.Dock = DockStyle.Fill;
        btnAlta.FlatAppearance.BorderSize = 0;
        btnAlta.FlatStyle = FlatStyle.Flat;
        btnAlta.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnAlta.ForeColor = Color.White;
        btnAlta.Location = new Point(421, 339);
        btnAlta.Margin = new Padding(8);
        btnAlta.Name = "btnAlta";
        btnAlta.Size = new Size(342, 61);
        btnAlta.TabIndex = 9;
        btnAlta.Text = "9. Alta del Paciente";
        btnAlta.UseVisualStyleBackColor = false;
        // 
        // btnFacturacion
        // 
        btnFacturacion.BackColor = Color.FromArgb(0, 121, 140);
        btnFacturacion.Dock = DockStyle.Fill;
        btnFacturacion.FlatAppearance.BorderSize = 0;
        btnFacturacion.FlatStyle = FlatStyle.Flat;
        btnFacturacion.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnFacturacion.ForeColor = Color.White;
        btnFacturacion.Location = new Point(63, 416);
        btnFacturacion.Margin = new Padding(8);
        btnFacturacion.Name = "btnFacturacion";
        btnFacturacion.Size = new Size(342, 65);
        btnFacturacion.TabIndex = 10;
        btnFacturacion.Text = "10. Facturación";
        btnFacturacion.UseVisualStyleBackColor = false;
        // 
        // btnSalir
        // 
        btnSalir.BackColor = Color.FromArgb(194, 64, 64);
        btnSalir.Dock = DockStyle.Fill;
        btnSalir.FlatAppearance.BorderSize = 0;
        btnSalir.FlatStyle = FlatStyle.Flat;
        btnSalir.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnSalir.ForeColor = Color.White;
        btnSalir.Location = new Point(421, 416);
        btnSalir.Margin = new Padding(8);
        btnSalir.Name = "btnSalir";
        btnSalir.Size = new Size(342, 65);
        btnSalir.TabIndex = 11;
        btnSalir.Text = "11. Salir";
        btnSalir.UseVisualStyleBackColor = false;
        btnSalir.Click += btnSalir_Click;
        // 
        // btnLaboratorio
        // 
        btnLaboratorio.BackColor = Color.FromArgb(0, 121, 140);
        btnLaboratorio.Dock = DockStyle.Fill;
        btnLaboratorio.FlatAppearance.BorderSize = 0;
        btnLaboratorio.FlatStyle = FlatStyle.Flat;
        btnLaboratorio.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnLaboratorio.ForeColor = Color.White;
        btnLaboratorio.Location = new Point(63, 108);
        btnLaboratorio.Margin = new Padding(8);
        btnLaboratorio.Name = "btnLaboratorio";
        btnLaboratorio.Size = new Size(342, 61);
        btnLaboratorio.TabIndex = 2;
        btnLaboratorio.Text = "3. Laboratorio";
        btnLaboratorio.UseVisualStyleBackColor = false;
        // 
        // FrmMenuPrincipal
        // 
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(245, 248, 250);
        ClientSize = new Size(850, 749);
        Controls.Add(tlpMenu);
        Controls.Add(pnlEncabezado);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        MinimumSize = new Size(780, 539);
        Name = "FrmMenuPrincipal";
        Padding = new Padding(12, 14, 12, 14);
        Text = "Sistema de Control Hospitalario";
        pnlEncabezado.ResumeLayout(false);
        tlpMenu.ResumeLayout(false);
        ResumeLayout(false);
    }

}