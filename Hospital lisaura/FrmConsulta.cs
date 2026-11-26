using System;
using System.Linq;

namespace Hospital_lisaura;

public partial class FrmConsulta : FormularioBase
{
    public FrmConsulta()
    {
        InitializeComponent();
        ConfigurarTabla(dgvConsultas);
        CargarPacientes(cboPaciente);
        btnGuardarConsulta.Click += (_, _) => Guardar();
        Refrescar();
    }

    private void Guardar()
    {
        if (cboPaciente.SelectedItem is not Paciente paciente)
        {
            Error("Seleccione el paciente atendido.");
            return;
        }

        var sintomas = rtbSintomas.Text.Trim();
        if (string.IsNullOrWhiteSpace(sintomas))
        {
            Error("Ingrese los síntomas y el motivo de la consulta.");
            rtbSintomas.Focus();
            return;
        }

        var medico = txtMedico.Text.Trim();
        if (string.IsNullOrWhiteSpace(medico))
        {
            Error("Ingrese el nombre del médico.");
            txtMedico.Focus();
            return;
        }

        if (!ValidarDecimalOpcional(txtTemperatura, "la temperatura") ||
            !ValidarDecimalOpcional(txtPeso, "el peso") ||
            !ValidarPresionOpcional())
        {
            return;
        }

        var consulta = new Consulta
        {
            Paciente = paciente,
            Fecha = DateTime.Now,
            Sintomas = sintomas,
            Temperatura = txtTemperatura.Text.Trim(),
            Presion = txtPresion.Text.Trim(),
            Peso = txtPeso.Text.Trim(),
            Medico = medico,
            Diagnostico = rtbDiagnostico.Text.Trim(),
            Tratamiento = rtbTratamiento.Text.Trim()
        };

        Datos.Consultas.Add(consulta);
        Datos.Diagnosticos.Add(new Diagnostico
        {
            Paciente = paciente,
            Fecha = consulta.Fecha,
            Descripcion = consulta.Diagnostico,
            Tratamiento = consulta.Tratamiento
        });

        LimpiarCampos();
        Refrescar();
        MessageBox.Show("Consulta guardada correctamente.", "Consulta médica", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private bool ValidarDecimalOpcional(TextBox campo, string descripcion)
    {
        if (string.IsNullOrWhiteSpace(campo.Text))
        {
            return true;
        }

        if (!decimal.TryParse(campo.Text.Trim(), out var valor) || valor < 0)
        {
            Error($"Ingrese un valor válido para {descripcion}.");
            campo.Focus();
            return false;
        }

        return true;
    }

    private bool ValidarPresionOpcional()
    {
        if (string.IsNullOrWhiteSpace(txtPresion.Text))
        {
            return true;
        }

        var partes = txtPresion.Text.Trim().Split('/', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (partes.Length != 2 ||
            !decimal.TryParse(partes[0], out var sistolica) ||
            !decimal.TryParse(partes[1], out var diastolica) ||
            sistolica <= 0 || diastolica <= 0)
        {
            Error("Ingrese la presión en formato sistólica/diastólica. Ejemplo: 120/80.");
            txtPresion.Focus();
            return false;
        }

        return true;
    }

    private void LimpiarCampos()
    {
        rtbSintomas.Clear();
        txtTemperatura.Clear();
        txtPresion.Clear();
        txtPeso.Clear();
        txtMedico.Clear();
        rtbDiagnostico.Clear();
        rtbTratamiento.Clear();
    }

    private void Refrescar()
    {
        ActualizarTabla(
            dgvConsultas,
            Datos.Consultas.Select(consulta => new
            {
                consulta.Paciente.Expediente,
                consulta.Fecha,
                consulta.Sintomas,
                consulta.Diagnostico,
                consulta.Tratamiento
            }).ToList());
    }
}