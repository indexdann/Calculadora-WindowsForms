using System;
using System.Collections.Generic;
using System.Text;

namespace calculadora_v2
{
    public class CalculoObjeto : CalculoAbstrato
    {
        public override double valorVisor { set; get; }
        public override double valorHistorico { set; get; }
        public override double valorResultado { set; get; }
        public override string operacao { set; get; }

        public override double Calculo()
        {
            switch (operacao)
            {
                case "+":
                    valorResultado = valorHistorico + valorVisor;
                    break;

                case "-":
                    valorResultado = valorHistorico - valorVisor;
                    break;

                case "x":
                    valorResultado = valorHistorico * valorVisor;
                    break;

                case "/":
                    valorResultado = valorHistorico / valorVisor;
                    break;

                    default:
                    break;
            }

            return valorResultado;
        }
    }
}
 