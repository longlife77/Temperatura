using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Temperatura
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnVerificarClima_Click(object sender, EventArgs e)
        {
            if (txbTemperatura.Text == "")
            {
                MessageBox.Show("Digite uma temperatura valida", "error!",
              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                double temperatura = double.Parse(txbTemperatura.Text);

                if (temperatura < 15 )
                {
                    pibTemperatura.Image = Properties.Resources.frio;
                    lblResultado.Text = $"{temperatura}°C É um clima frio {DateTime.Now}";
                }
                else if (temperatura < 30)
                {
                    pibTemperatura.Image = Properties.Resources.nuvem;
                    lblResultado.Text = $"{temperatura}°C É um clima Agradavel {DateTime.Now}";
                }
                else
                {
                    pibTemperatura.Image = Properties.Resources.sol;
                    lblResultado.Text = $"{temperatura}°C É um clima Quente {DateTime.Now}";
                }
            }
           
        }
    }
}
