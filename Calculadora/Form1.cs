using Calculadora;
using System;
using System.Windows.Forms;

namespace Calculadora
{
    public partial class Form1 : Form
    {
        double valor1 = 0;
        double valor2 = 0;
        string operacao = "";

        public Form1()
        {
            InitializeComponent();
        }

        private void btnNumero_Click(object sender, EventArgs e)
        {
            Button botao = (Button)sender;

            if (txtVisor.Text == "0" || operacao != "" && valor2 == 0)
            {
                if (operacao != "" && txtVisor.Text == valor1.ToString())
                {
                    txtVisor.Text = "";
                }
                else if (operacao == "" && txtVisor.Text == "0")
                {
                    txtVisor.Text = "";
                }
            }

            txtVisor.Text += botao.Text;
        }

        private void btnOperacao_Click(object sender, EventArgs e)
        {
            if (txtVisor.Text != "")
            {
                Button botao = (Button)sender;

                valor1 = double.Parse(txtVisor.Text);
                operacao = botao.Text;
                valor2 = 0;
            }
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            txtVisor.Text = "0";
            valor1 = 0;
            valor2 = 0;
            operacao = "";
        }

        private void btnRaiz_Click(object sender, EventArgs e)
        {
            if (txtVisor.Text != "")
            {
                valor1 = double.Parse(txtVisor.Text);
                double resultado = Math.Sqrt(valor1);
                txtVisor.Text = resultado.ToString();
                operacao = "";
            }
        }

        private void btnIgual_Click(object sender, EventArgs e)
        {
            if (txtVisor.Text != "" && operacao != "")
            {
                valor2 = double.Parse(txtVisor.Text);
                double resultado = 0;

                switch (operacao)
                {
                    case "+":
                        resultado = valor1 + valor2;
                        break;
                    case "-":
                        resultado = valor1 - valor2;
                        break;
                    case "x":
                        resultado = valor1 * valor2;
                        break;
                    case "/":
                        if (valor2 == 0)
                        {
                            MessageBox.Show("Não é possível dividir por zero!");
                            return;
                        }
                        resultado = valor1 / valor2;
                        break;
                    case "x^y":
                        resultado = Math.Pow(valor1, valor2);
                        break;
                }

                txtVisor.Text = resultado.ToString();
                valor1 = resultado;
                operacao = "";
            }
        }

        private void sobreToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormSobre formSobre = new FormSobre();
            formSobre.ShowDialog();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}