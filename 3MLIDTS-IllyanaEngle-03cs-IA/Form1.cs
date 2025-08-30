using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3MLIDTS_IllyanaEngle_03cs_IA
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            // Verificar cuál textbox tiene valor y realizar la conversión
            if (!string.IsNullOrWhiteSpace(txtCelsius.Text))
            {
                if (float.TryParse(txtCelsius.Text, out float Ce))
                {
                    txtFahrenheit.Text = (Ce * 9f / 5f + 32).ToString("F2");
                    txtKelvin.Text = (Ce + 273.15f).ToString("F2");
                }
                else
                {
                    MessageBox.Show("Ingrese un valor numérico válido en Celsius.");
                }
            }
            else if (!string.IsNullOrWhiteSpace(txtFahrenheit.Text))
            {
                if (float.TryParse(txtFahrenheit.Text, out float Fa))
                {
                    float Ce = (Fa - 32) * 5f / 9f;
                    txtCelsius.Text = Ce.ToString("F2");
                    txtKelvin.Text = (Ce + 273.15f).ToString("F2");
                }
                else
                {
                    MessageBox.Show("Ingrese un valor numérico válido en Fahrenheit.");
                }
            }
            else if (!string.IsNullOrWhiteSpace(txtKelvin.Text))
            {
                if (float.TryParse(txtKelvin.Text, out float Ke))
                {
                    float Ce = Ke - 273.15f;
                    txtCelsius.Text = Ce.ToString("F2");
                    txtFahrenheit.Text = (Ce * 9f / 5f + 32).ToString("F2");
                }
                else
                {
                    MessageBox.Show("Ingrese un valor numérico válido en Kelvin.");
                }
            }
            else
            {
                MessageBox.Show("Ingrese un valor para el cálculo de la temperatura.");
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtCelsius.Clear();
            txtFahrenheit.Clear();
            txtKelvin.Clear();
        }
    }
}
