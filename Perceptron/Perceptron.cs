using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Perceptron
{
    public record Amostra(string nome, int N1, int N2, int SaidaDesejada);

    public record ResultadoTreinamento(bool convergiu, int epocas, int apresentacoes, int correcoes, double wb, double w1, double w2);

    public class Neuronio
    {
        private const int bias = 1;
        public double wb { get; private set; }
        public double w1 { get; private set; }
        public double w2 { get; private set; }
        public double taxaAprendizagem { get; }


        public bool mostrarPassos { get; set; }

        public Neuronio(double taxaAprendizagem = 1.0)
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

        public ResultadoTreinamento Treinar(IReadOnlyList<Amostra> amostras, int maxEpocas = 100)
        {
            ZerarPesos();

            int epoca = 0;
            int apresentacoes = 0;
            int correcoes = 0;
            bool teveErro = true;

            while(teveErro && epoca < maxEpocas)
            {
                epoca++;
                teveErro = false;

                if (mostrarPassos)
                {
                    Console.WriteLine($"\n--- Época {epoca} ---");
                }

                foreach (var amostra in amostras)
                {
                    apresentacoes++;

                    double soma = Somatorio(amostra.N1 , amostra.N2);
                    int saida = Saida(soma);
                    int erro = amostra.SaidaDesejada - saida;

                    if (mostrarPassos)
                    {
                        Console.WriteLine($"{amostra.nome,-10} N1 = {amostra.N1} N2 = {amostra.N2} |" +
                            $"Soma = {soma,3} Saída = {saida} Desejada = {amostra.SaidaDesejada} Erro = {erro,2} |");
                    }

                    //SEM ERRO, VAI PARA O PRÓXIMO
                    if(saida == 0)
                    {
                        if (mostrarPassos)
                        {
                            Console.WriteLine("OK, manter pesos.");
                            continue;
                        }
                    }

                    //SAÍDA INCORRETA => Wnovo = Wanterior + (erro * taxaAprendizagem * sinalEntrada)
                    teveErro = true;
                    correcoes++;

                    wb = wb + (erro * taxaAprendizagem * bias);
                    w1 = w1+ (erro * taxaAprendizagem * amostra.N1);
                    w2 = w2 + (erro * taxaAprendizagem * amostra.N2);

                    if (mostrarPassos)
                    {
                        Console.WriteLine($"Corrige -> Wb = {wb,2} W1 = {w1,2} W2 = {w2,2}");
                    }
                }
            }
            return new ResultadoTreinamento(!teveErro, epoca, apresentacoes, correcoes, wb, w1, w2);
        }
    }
}

