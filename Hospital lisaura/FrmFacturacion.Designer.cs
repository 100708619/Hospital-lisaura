namespace Hospital_lisaura;

partial class FrmFacturacion
{
    private System.ComponentModel.IContainer components = null!;
    private GroupBox grpDatos = null!;
    private Label lblInstrucciones = null!;
    private Label lblPaciente = null!;
    private Label lblHosp = null!;
    private Label lblLab = null!;
    private Label lblMedicamentos = null!;
    private Label lblTotal = null!;
    private Label lblCobertura = null!;
    private Label lblMonto = null!;
    private ComboBox cboPaciente = null!;
    private TextBox txtCostoHospitalizacion = null!;
    private TextBox txtCostoLaboratorio = null!;
    private TextBox txtCostoMedicamentos = null!;
    private TextBox txtTotal = null!;
    private TextBox txtCoberturaSeguro = null!;
    private TextBox txtMontoPaciente = null!;
    private Button btnCalcular = null!;
    private Button btnGuardarFactura = null!;
    private DataGridView dgvFacturas = null!;
    private DataGridViewTextBoxColumn colId = null!;
    private DataGridViewTextBoxColumn colExpediente = null!;
    private DataGridViewTextBoxColumn colCostoHosp = null!;
    private DataGridViewTextBoxColumn colCostoLabo = null!;
    private DataGridViewTextBoxColumn colCostoMedi = null!;
    private DataGridViewTextBoxColumn colTotal = null!;
    private DataGridViewTextBoxColumn colCobertura = null!;
    private DataGridViewTextBoxColumn colMontoPaciente = null!;
    private DataGridViewTextBoxColumn colFecha = null!;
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
        lblHosp = new Label();
        lblLab = new Label();
        lblMedicamentos = new Label();
        lblTotal = new Label();
        lblCobertura = new Label();
        lblMonto = new Label();
        cboPaciente = new ComboBox();
        txtCostoHospitalizacion = new TextBox();
        txtCostoLaboratorio = new TextBox();
        txtCostoMedicamentos = new TextBox();
        txtTotal = new TextBox();
        txtCoberturaSeguro = new TextBox();
        txtMontoPaciente = new TextBox();
        btnCalcular = new Button();
        btnGuardarFactura = new Button();
        dgvFacturas = new DataGridView();
        tipCampos = new ToolTip(components);
        grpDatos.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvFacturas).BeginInit();
        SuspendLayout();
        // 
        // grpDatos
        // 
        grpDatos.Controls.Add(lblInstrucciones);
        grpDatos.Controls.Add(lblPaciente);
        grpDatos.Controls.Add(lblHosp);
        grpDatos.Controls.Add(lblLab);
        grpDatos.Controls.Add(lblMedicamentos);
        grpDatos.Controls.Add(lblTotal);
        grpDatos.Controls.Add(lblCobertura);
        grpDatos.Controls.Add(lblMonto);
        grpDatos.Controls.Add(cboPaciente);
        grpDatos.Controls.Add(txtCostoHospitalizacion);
        grpDatos.Controls.Add(txtCostoLaboratorio);
        grpDatos.Controls.Add(txtCostoMedicamentos);
        grpDatos.Controls.Add(txtTotal);
        grpDatos.Controls.Add(txtCoberturaSeguro);
        grpDatos.Controls.Add(txtMontoPaciente);
        grpDatos.Controls.Add(btnCalcular);
        grpDatos.Controls.Add(btnGuardarFactura);
        grpDatos.Dock = DockStyle.Top;
        grpDatos.Location = new Point(12, 12);
        grpDatos.Name = "grpDatos";
        grpDatos.Size = new Size(826, 270);
        grpDatos.TabIndex = 0;
        grpDatos.TabStop = false;
        grpDatos.Text = "Desglose de costos y cobertura";
        // 
        // lblInstrucciones
        // 
        lblInstrucciones.ForeColor = Color.FromArgb(80, 95, 105);
        lblInstrucciones.Location = new Point(18, 25);
        lblInstrucciones.Name = "lblInstrucciones";
        lblInstrucciones.Size = new Size(790, 22);
        lblInstrucciones.TabIndex = 0;
        lblInstrucciones.Text = "Ingrese los importes en la moneda local, sin símbolos. El total y el monto del paciente se calculan automáticamente.";
        // 
        // labels
        // 
        lblPaciente.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblPaciente.ForeColor = Color.FromArgb(21, 78, 121);
        lblPaciente.Location = new Point(18, 55);
        lblPaciente.Name = "lblPaciente";
        lblPaciente.Size = new Size(240, 20);
        lblPaciente.TabIndex = 1;
        lblPaciente.Text = "Paciente de la factura*";
        lblHosp.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblHosp.ForeColor = Color.FromArgb(21, 78, 121);
        lblHosp.Location = new Point(285, 55);
        lblHosp.Name = "lblHosp";
        lblHosp.Size = new Size(160, 20);
        lblHosp.TabIndex = 2;
        lblHosp.Text = "Costo de hospitalización";
        lblLab.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblLab.ForeColor = Color.FromArgb(21, 78, 121);
        lblLab.Location = new Point(455, 55);
        lblLab.Name = "lblLab";
        lblLab.Size = new Size(190, 20);
        lblLab.TabIndex = 3;
        lblLab.Text = "Costo de laboratorio e imágenes";
        lblMedicamentos.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblMedicamentos.ForeColor = Color.FromArgb(21, 78, 121);
        lblMedicamentos.Location = new Point(650, 55);
        lblMedicamentos.Name = "lblMedicamentos";
        lblMedicamentos.Size = new Size(160, 20);
        lblMedicamentos.TabIndex = 4;
        lblMedicamentos.Text = "Costo de medicamentos";
        lblTotal.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblTotal.ForeColor = Color.FromArgb(21, 78, 121);
        lblTotal.Location = new Point(285, 125);
        lblTotal.Name = "lblTotal";
        lblTotal.Size = new Size(160, 20);
        lblTotal.TabIndex = 5;
        lblTotal.Text = "Total de servicios";
        lblCobertura.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblCobertura.ForeColor = Color.FromArgb(21, 78, 121);
        lblCobertura.Location = new Point(455, 125);
        lblCobertura.Name = "lblCobertura";
        lblCobertura.Size = new Size(190, 20);
        lblCobertura.TabIndex = 6;
        lblCobertura.Text = "Cobertura del seguro";
        lblMonto.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblMonto.ForeColor = Color.FromArgb(21, 78, 121);
        lblMonto.Location = new Point(650, 125);
        lblMonto.Name = "lblMonto";
        lblMonto.Size = new Size(160, 20);
        lblMonto.TabIndex = 7;
        lblMonto.Text = "Monto a pagar por paciente";
        // 
        // cboPaciente
        // 
        cboPaciente.DropDownStyle = ComboBoxStyle.DropDownList;
        cboPaciente.FormattingEnabled = true;
        cboPaciente.Location = new Point(18, 78);
        cboPaciente.Name = "cboPaciente";
        cboPaciente.Size = new Size(240, 25);
        cboPaciente.TabIndex = 1;
        tipCampos.SetToolTip(cboPaciente, "Seleccione el paciente al que corresponde la factura.");
        // 
        // txtCostoHospitalizacion
        // 
        txtCostoHospitalizacion.Location = new Point(285, 78);
        txtCostoHospitalizacion.MaxLength = 12;
        txtCostoHospitalizacion.Name = "txtCostoHospitalizacion";
        txtCostoHospitalizacion.PlaceholderText = "Ej.: 1500.00";
        txtCostoHospitalizacion.Size = new Size(160, 24);
        txtCostoHospitalizacion.TabIndex = 2;
        tipCampos.SetToolTip(txtCostoHospitalizacion, "Valor de habitación, cama y servicios de hospitalización.");
        // 
        // txtCostoLaboratorio
        // 
        txtCostoLaboratorio.Location = new Point(455, 78);
        txtCostoLaboratorio.MaxLength = 12;
        txtCostoLaboratorio.Name = "txtCostoLaboratorio";
        txtCostoLaboratorio.PlaceholderText = "Ej.: 350.00";
        txtCostoLaboratorio.Size = new Size(160, 24);
        txtCostoLaboratorio.TabIndex = 3;
        tipCampos.SetToolTip(txtCostoLaboratorio, "Suma de análisis clínicos y estudios de imágenes.");
        // 
        // txtCostoMedicamentos
        // 
        txtCostoMedicamentos.Location = new Point(650, 78);
        txtCostoMedicamentos.MaxLength = 12;
        txtCostoMedicamentos.Name = "txtCostoMedicamentos";
        txtCostoMedicamentos.PlaceholderText = "Ej.: 200.00";
        txtCostoMedicamentos.Size = new Size(160, 24);
        txtCostoMedicamentos.TabIndex = 4;
        tipCampos.SetToolTip(txtCostoMedicamentos, "Total de medicamentos y suministros cobrados.");
        // 
        // txtTotal
        // 
        txtTotal.BackColor = Color.FromArgb(235, 239, 242);
        txtTotal.Location = new Point(285, 148);
        txtTotal.Name = "txtTotal";
        txtTotal.PlaceholderText = "Calculado";
        txtTotal.ReadOnly = true;
        txtTotal.Size = new Size(160, 24);
        txtTotal.TabIndex = 5;
        tipCampos.SetToolTip(txtTotal, "Suma de hospitalización, laboratorio y medicamentos.");
        // 
        // txtCoberturaSeguro
        // 
        txtCoberturaSeguro.Location = new Point(455, 148);
        txtCoberturaSeguro.MaxLength = 12;
        txtCoberturaSeguro.Name = "txtCoberturaSeguro";
        txtCoberturaSeguro.PlaceholderText = "Ej.: 500.00 o 0";
        txtCoberturaSeguro.Size = new Size(160, 24);
        txtCoberturaSeguro.TabIndex = 6;
        tipCampos.SetToolTip(txtCoberturaSeguro, "Importe que cubre la aseguradora; escriba 0 si es particular.");
        // 
        // txtMontoPaciente
        // 
        txtMontoPaciente.BackColor = Color.FromArgb(235, 239, 242);
        txtMontoPaciente.Location = new Point(650, 148);
        txtMontoPaciente.Name = "txtMontoPaciente";
        txtMontoPaciente.PlaceholderText = "Calculado";
        txtMontoPaciente.ReadOnly = true;
        txtMontoPaciente.Size = new Size(160, 24);
        txtMontoPaciente.TabIndex = 7;
        tipCampos.SetToolTip(txtMontoPaciente, "Total menos la cobertura del seguro.");
        // 
        // btnCalcular
        // 
        btnCalcular.Location = new Point(18, 145);
        btnCalcular.Name = "btnCalcular";
        btnCalcular.Size = new Size(145, 38);
        btnCalcular.TabIndex = 8;
        btnCalcular.Text = "Calcular desglose";
        btnCalcular.UseVisualStyleBackColor = true;
        // 
        // btnGuardarFactura
        // 
        btnGuardarFactura.Location = new Point(18, 195);
        btnGuardarFactura.Name = "btnGuardarFactura";
        btnGuardarFactura.Size = new Size(145, 38);
        btnGuardarFactura.TabIndex = 9;
        btnGuardarFactura.Text = "Guardar factura";
        btnGuardarFactura.UseVisualStyleBackColor = true;
        // 
        // dgvFacturas
        // 
        dgvFacturas.AllowUserToAddRows = false;
        dgvFacturas.AllowUserToDeleteRows = false;
        dgvFacturas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvFacturas.Dock = DockStyle.Fill;
        dgvFacturas.Location = new Point(12, 282);
        dgvFacturas.Name = "dgvFacturas";
        dgvFacturas.ReadOnly = true;
        dgvFacturas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvFacturas.Size = new Size(826, 316);
        dgvFacturas.TabIndex = 10;
        // 
        // FrmFacturacion
        // 
        AutoScaleDimensions = new SizeF(7F, 17F);
        ClientSize = new Size(850, 610);
        Controls.Add(dgvFacturas);
        Controls.Add(grpDatos);
        Name = "FrmFacturacion";
        Text = "Facturación";
        grpDatos.ResumeLayout(false);
        grpDatos.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvFacturas).EndInit();
        ResumeLayout(false);
    }

    private static Label Etiqueta(string texto, int left, int top, int width) => new()
    {
        Text = texto,
        Left = left,
        Top = top,
        Width = width,
        Height = 20,
        Font = new Font("Segoe UI", 9F, FontStyle.Bold),
        ForeColor = Color.FromArgb(21, 78, 121)
    };
}