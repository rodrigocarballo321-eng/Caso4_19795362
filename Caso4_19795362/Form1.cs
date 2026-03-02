using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Caso4_19795362
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        double totalMonto = 0;
        int conteoFacturas = 0;

        private void label2_Click(object sender, EventArgs e)
        {

        }
        private void LimpiarCampos()
        {
            textBox1.Clear();
            txtNumFact.Clear();
            txtFechaFact.Clear();
            txtMontoFact.Clear();
            txtNumFact.Focus();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            //agarramos los datos ingresados en los textboxs
            string numFactura = txtNumFact.Text;
            string fechaFact = txtFechaFact.Text;
            string montoStr = txtMontoFact.Text;

            //validamos los dato ingresados, en dado caso que no esten llenos todo los campos, le enviara un mensaje
            if (string.IsNullOrEmpty(numFactura) || string.IsNullOrEmpty(montoStr))
            {
                MessageBox.Show("Por favor, complete los datos de la factura.");
                return;
            }

            //convertimos el monto a numeros y los agregamos al lv
            if (double.TryParse(montoStr, out double monto))
            {
                //Crea la fila para el ListView (lvFacturas)
                ListViewItem fila = new ListViewItem(numFactura);
                fila.SubItems.Add(fechaFact);
                fila.SubItems.Add(monto.ToString("C2")); //Este es el formato a moneda
                lvFacturas.Items.Add(fila);

                //se actualizan los calculos
                conteoFacturas++;
                totalMonto += monto;

                //colocamos una comision cualquiera, este se puede ajustar
                double comision = totalMonto * 0.03;

                //esto hace que se muestren en lo labels de abaojo
                lblTotalFact.Text = conteoFacturas.ToString();
                lblTotalSub.Text = totalMonto.ToString("C2");
                lblComision.Text = comision.ToString("C2");

                //limpia los campos para que podamos ingresar un nuevo registro
                LimpiarCampos();
            }

                //en dado caso ingresa una letra le enviara el mensaje de abajo
            else
            {
                MessageBox.Show("El monto debe ser un valor numérico.");
            }
        }

                //hace que limpie todos los campos 
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            textBox1.Clear(); // Limpia el nombre del vendedor
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //esta parte es para que muestre la fecha actual en el lblFecha

            lblFecha.Text = DateTime.Now.ToShortDateString();
        }
    }
}
