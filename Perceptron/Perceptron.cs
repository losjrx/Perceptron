using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Perceptron
{
    public record Amostra(string nome, int N1, int N2, int SaidaDesejada);

    public class Neuronio
    {
        private const int bias = 1;
        public double wb { get; private set; }
        public double w1 { get; private set; }
        public double w2 { get; private set; }
        public double taxaAprendizagem { get; }


        public bool mostrarPassos { get; set; }

        public Perceptron(double taxaAprendizagem = 1.0)
        {
            this.taxaAprendizagem = taxaAprendizagem;
            ZerarPesos();
        }

        public void ZerarPesos()
        {
            wb = 0;
            w1 = 0;
            w2 = 0;
        }

        public double Somatorio(int n1, int n2)
        {
            return (bias * wb) + (n1 * wb) + (n2 * w2);
        }

        public int Saida(double soma)
        {
            return soma > 0 ? 1 : 0;
        }

        public int Classificar(int n1, int n2)
        {
            var soma = Somatorio(n1, n2);
            return Saida(soma);
        }
    }
}

