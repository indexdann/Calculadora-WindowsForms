using System;
using System.Collections.Generic;
using System.Text;

namespace calculadora_v2
{
    public abstract class CalculoAbstrato
    {
        public abstract double valorVisor { set; get; }
        public abstract double valorHistorico { set; get; }
        public abstract double valorResultado { set; get; }
        public abstract string operacao { set; get; }

        public abstract double Calculo();
    }
}
