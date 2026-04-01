namespace calculadora_v2
{
    public partial class frmPrincipal : Form
    {
        double valorVisor = 0, valorHistorico = 0;
        string operacao = "";
        bool primeiraOperacao = true, botaoIgual = false;

        public frmPrincipal()
        {
            InitializeComponent();
        }

        private void ClicouBotao_Click(object sender, EventArgs e)
        {
            if (txtVisor.Text == "0")
            {
                txtVisor.Clear();
            }

            Button butaoClicado = (Button)sender;

            switch (butaoClicado.Name)
            {
                case "btn1":
                    txtVisor.Text += "1";
                    break;

                case "btn2":
                    txtVisor.Text += "2";
                    break;

                case "btn3":
                    txtVisor.Text += "3";
                    break;

                case "btn4":
                    txtVisor.Text += "4";
                    break;

                case "btn5":
                    txtVisor.Text += "5";
                    break;

                case "btn6":
                    txtVisor.Text += "6";
                    break;

                case "btn7":
                    txtVisor.Text += "7";
                    break;

                case "btn8":
                    txtVisor.Text += "8";
                    break;

                case "btn9":
                    txtVisor.Text += "9";
                    break;

                case "btn0":
                    txtVisor.Text += "0";
                    break;

                case "btnVirgula":
                    if (!txtVisor.Text.Contains(","))
                    {
                        if (txtVisor.Text == "")
                        {
                            txtVisor.Text = "0,";
                        }
                        else
                        {
                            txtVisor.Text += ",";
                        }
                    }
                    break;
                default:
                    break;
            }
        }

        private void btnApagar_Click(object sender, EventArgs e)
        {
            if (txtVisor.Text != "")
            {
                txtVisor.Text = txtVisor.Text.Remove(txtVisor.Text.Length - 1);

                if (txtVisor.Text == "")
                {
                    txtVisor.Text = "0";
                }
            }

        }

        private void btnC_Click(object sender, EventArgs e)
        {
            valorVisor = 0;
            valorHistorico = 0;
            operacao = "";
            primeiraOperacao = true;
            botaoIgual = false;
            txtVisor.Text = "0";
            txtHistorico.Clear();
        }

        private void btnCE_Click(object sender, EventArgs e)
        {
            valorVisor = 0;
            valorHistorico = 0;
            operacao = "";
            primeiraOperacao = true;
            botaoIgual = false;
            txtVisor.Text = "0";
            txtHistorico.Clear();
        }

        private void btnMais_Click(object sender, EventArgs e)
        {
            if (primeiraOperacao)
            {
                valorHistorico = Convert.ToDouble(txtVisor.Text);

                if (botaoIgual == false)
                {
                    txtHistorico.Text += txtVisor.Text;
                }
                txtVisor.Text = "";
                operacao = "+";
                primeiraOperacao = false;

            }
            else
            {
                valorVisor = Convert.ToDouble(txtVisor.Text);
                txtHistorico.Text += operacao + txtVisor.Text;
                //txtVisor.Text = Convert.ToString(valorHistorico + valorVisor);

                // instanciação da classe CalculoObjeto
                CalculoObjeto novoCalculo = new CalculoObjeto();

                // definindo propriedades
                novoCalculo.valorVisor = this.valorVisor;
                novoCalculo.valorHistorico = this.valorHistorico;
                novoCalculo.operacao = this.operacao;

                txtVisor.Text = Convert.ToString(novoCalculo.Calculo());

                operacao = "+";

                txtHistorico.Text += " = " + txtVisor.Text;
                valorHistorico = Convert.ToDouble(txtVisor.Text);
                txtVisor.Text = "0";
                operacao = "+";
            }
        }

        private void btnMenos_Click(object sender, EventArgs e)
        {
            if (primeiraOperacao)
            {
                valorHistorico = Convert.ToDouble(txtVisor.Text);

                if (botaoIgual == false)
                {
                    txtHistorico.Text += txtVisor.Text;
                }
                txtVisor.Text = "";
                operacao = "-";
                primeiraOperacao = false;

            }
            else
            {
                valorVisor = Convert.ToDouble(txtVisor.Text);
                txtHistorico.Text += operacao + txtVisor.Text;
                //txtVisor.Text = Convert.ToString(valorHistorico + valorVisor);

                // instanciação da classe CalculoObjeto
                CalculoObjeto novoCalculo = new CalculoObjeto();

                // definindo propriedades
                novoCalculo.valorVisor = this.valorVisor;
                novoCalculo.valorHistorico = this.valorHistorico;
                novoCalculo.operacao = this.operacao;

                txtVisor.Text = Convert.ToString(novoCalculo.Calculo());

                operacao = "-";

                txtHistorico.Text += " = " + txtVisor.Text;
                valorHistorico = Convert.ToDouble(txtVisor.Text);
                txtVisor.Text = "0";
                operacao = "-";
            }
        }

        private void button14_Click(object sender, EventArgs e)
        {
            if (primeiraOperacao)
            {
                valorHistorico = Convert.ToDouble(txtVisor.Text);

                if (botaoIgual == false)
                {
                    txtHistorico.Text += txtVisor.Text;
                }
                txtVisor.Text = "";
                operacao = "x";
                primeiraOperacao = false;

            }
            else
            {
                valorVisor = Convert.ToDouble(txtVisor.Text);
                txtHistorico.Text += operacao + txtVisor.Text;
                //txtVisor.Text = Convert.ToString(valorHistorico + valorVisor);

                // instanciação da classe CalculoObjeto
                CalculoObjeto novoCalculo = new CalculoObjeto();

                // definindo propriedades
                novoCalculo.valorVisor = this.valorVisor;
                novoCalculo.valorHistorico = this.valorHistorico;
                novoCalculo.operacao = this.operacao;

                txtVisor.Text = Convert.ToString(novoCalculo.Calculo());

                operacao = "x";

                txtHistorico.Text += " = " + txtVisor.Text;
                valorHistorico = Convert.ToDouble(txtVisor.Text);
                txtVisor.Text = "0";
                operacao = "x";
            }
        }

        private void btnDivisao_Click(object sender, EventArgs e)
        {
            if (primeiraOperacao)
            {
                valorHistorico = Convert.ToDouble(txtVisor.Text);

                if (botaoIgual == false)
                {
                    txtHistorico.Text += txtVisor.Text;
                }
                txtVisor.Text = "";
                operacao = "/";
                primeiraOperacao = false;

            }
            else
            {
                valorVisor = Convert.ToDouble(txtVisor.Text);
                txtHistorico.Text += operacao + txtVisor.Text;
                //txtVisor.Text = Convert.ToString(valorHistorico + valorVisor);

                // instanciação da classe CalculoObjeto
                CalculoObjeto novoCalculo = new CalculoObjeto();

                // definindo propriedades
                novoCalculo.valorVisor = this.valorVisor;
                novoCalculo.valorHistorico = this.valorHistorico;
                novoCalculo.operacao = this.operacao;

                txtVisor.Text = Convert.ToString(novoCalculo.Calculo());

                operacao = "/";

                txtHistorico.Text += " = " + txtVisor.Text;
                valorHistorico = Convert.ToDouble(txtVisor.Text);
                txtVisor.Text = "0";
                operacao = "/";
            }
        }

        private void btnIgual_Click(object sender, EventArgs e)
        {
            valorVisor = Convert.ToDouble(txtVisor.Text);

            // instanciando o CalculoObjeto
            CalculoObjeto novoCalculo = new CalculoObjeto();

            // definindo propriedades
            novoCalculo.valorVisor = this.valorVisor;
            novoCalculo.valorHistorico = this.valorHistorico;
            novoCalculo.operacao = this.operacao;


            txtHistorico.Text += operacao + txtVisor.Text;
            txtVisor.Text = Convert.ToString(novoCalculo.Calculo());
            txtHistorico.Text += " = " + txtVisor.Text;
            valorHistorico = Convert.ToDouble(txtVisor.Text);

            botaoIgual = true;
            primeiraOperacao = true;
        }

        private void label1_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Development by: Daniel Mota",
                "This is an Educational Program!",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
                );
        }
    }
}
