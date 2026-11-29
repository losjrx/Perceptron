using Perceptron;

var amostras = new List<Amostra>
{
    new ("BACH", 0, 0, 0),
    new ("BEETHOVEN", 0, 1, 0),
    new ("EINSTEIN", 1, 0, 1),
    new ("KEPLER", 1, 1, 1),
};

var rede = new Neuronio(taxaAprendizagem: 1);

List<Amostra> ordemTreino = amostras;

if(args.Length > 0)
{
    try
    {
        ordemTreino = LerOrdem(args, amostras);
    }
    catch (ArgumentException e)
    {
        Console.WriteLine(e.Message);
        Console.WriteLine("Correto: dotnet run -- BACH BEETHOVEN EINSTEIN KEPLER (em qualquer ordem)");
        return;
    }
}

Titulo("1 - Treinamento passo a passo");
Console.WriteLine("Ordem: " + string.Join(" => ", ordemTreino.Select(x => x.nome)));
Console.WriteLine("Passos iniciais: wb = 0 | w1 = 0 | w2 = 0 | Taxa de aprendizagem = 1 | Bias = +1");

rede.mostrarPassos = true;
var resultado = rede.Treinar(ordemTreino);
rede.mostrarPassos = false;

Console.WriteLine();
Console.WriteLine(resultado.convergiu ? 
    $"Treinamento concluído em {resultado.epocas} épocas, com {resultado.correcoes} correções de pesos."
    : $"Não convergiu após {resultado.epocas} época(s)");
Console.WriteLine($"PESOS FINAIS: wb = {resultado.wb} | w1 = {resultado.w1} | w2 = {resultado.w2}");


///////////// Teste da rede

Titulo("2 - Teste da rede treinada");
foreach(var amostra in amostras)
{
    var saida = rede.Classificar(amostra.N1, amostra.N2);
    string classe = saida == 1 ? "CIENTISTA" : "MÚSICO";
    string status = saida == amostra.SaidaDesejada ? "OK" : "ERRO";
    Console.WriteLine($"{amostra.nome,-10} ({amostra.N1}{amostra.N2}) -> {saida} = {classe,-10} [{status}]");
}

///////////////////////////////////////////////////////////////

static List<Amostra> LerOrdem(string[] nomes, List<Amostra> amostras)
{
    if (nomes.Length != amostras.Count)
        throw new ArgumentException(
            $"informe exatamente {amostras.Count} indivíduos (recebidos: {nomes.Length}).");

    var ordem = new List<Amostra>();
    foreach(var nome in nomes)
    {
        var amostra = amostras.FirstOrDefault(a => a.nome.Equals(nome, StringComparison.OrdinalIgnoreCase))
                        ?? throw new ArgumentException($"indivíduo '{nome}' não existe.");
        ordem.Add(amostra);
    }
    return ordem;
}

static void Titulo(string texto)
{
    Console.WriteLine();
    Console.WriteLine(new string('=', 70));
    Console.WriteLine(texto);
    Console.WriteLine(new string('=', 70));
}