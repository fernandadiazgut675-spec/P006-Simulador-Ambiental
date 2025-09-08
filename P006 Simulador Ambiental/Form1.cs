using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace P006_Simulador_Ambiental
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            picImagenOk.Visible = false;
            picImagePeligro.Visible = false;
        }

        private void btnVerificar_Click(object sender, EventArgs e)
        {
            // Leer valores ingresados
            double temperatura, voltaje, humedad;
            bool tempValida = double.TryParse(txtTemperatura.Text, out temperatura);
            bool voltValido = double.TryParse(txtVoltaje.Text, out voltaje);
            bool humValida = double.TryParse(txtHumedad.Text, out humedad);

            if (!tempValida || !voltValido || !humValida)
            {
                MessageBox.Show("Ingresa valores numéricos válidos.");
                return;
            }

            // Verificar rangos
            bool tempOk = temperatura >= 18 && temperatura <= 27;
            bool voltOk = voltaje >= 110 && voltaje <= 127;
            bool humOk = humedad >= 40 && humedad <= 60;


            // Mostrar estados individuales
            lblTempEstado.Text = tempOk ? " Seguro" : " Fuera de rango";
            lblVoltEstado.Text = voltOk ? " Seguro" : " Fuera de rango";
            lblHumedadEstado.Text = humOk ? " Seguro" : " Fuera de rango";

            // Estado general
            if (tempOk && voltOk && humOk)
            {
                txtEstadoGeneral.Text = " Todo correcto"; 
                picImagenOk.Visible = true;
            }
            else
            {
                txtEstadoGeneral.Text = " Riesgo detectado";
                picImagePeligro.Visible = true;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
