using Perceptron;

var amostras = new List<Amostra>
{
    new ("BACH", 0, 0, 0),
    new ("BEETHOVEN", 0, 1, 0),
    new ("EINSTEIN", 1, 0, 1),
    new ("KEPLER", 1, 1, 1),
};

var rede = new Neuronio(taxaAprendizagem: 0.1);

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
    }
}

Titulo("1 - Treinamento passo a passo");
Console.WriteLine("Ordem: " + string.Join(" => ", ordemTreino.Select(x => x.nome)));
Console.WriteLine("Passos iniciais: wb = 1 | w1 = 0 | w2 = 0 | Taxa de aprendizagem = 1 | Bias = +1");

rede.mostrarPassos = true;


///////////////////////////////////////////////////////////////

static List<Amostra> LerOrdem(string[] nomes, List<Amostra> amostras)
{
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