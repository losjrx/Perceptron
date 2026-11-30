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

////////////////// Questão 1 \\\\\\\\\\\\\\\\\\\\\

Titulo("3 - Questão 1: Treinamento em todas as ordens possíveis (4!)");
Console.WriteLine($"{"#",3}  {"Ordem de apresentação",-22} {"Épocas",6} {"Apresent.",9} {"Correções",9}  {"Pesos finais (Wb, W1, W2)",-26} {"Classifica tudo?"}");

var resultados = new List<(List<Amostra> ordem, ResultadoTreinamento resultado, bool acertaTudo)>();
int n = 0;

foreach(var ordem in Permutacoes(amostras))
{
    n++;
    var res = rede.Treinar(ordem);
    var acertaTudo = amostras.All(a => rede.Classificar(a.N1, a.N2) == a.SaidaDesejada);
    resultados.Add((ordem, res, acertaTudo));

    string nomes = string.Join(",", ordem.Select(a => a.nome[..3]));
    string pesos = $"({res.wb:0.##}, {res.w1:0.##}, {res.w2:0.##})";
    Console.WriteLine($"{n,3}  {nomes,-22} {res.epocas,6} {res.apresentacoes,9} {res.correcoes,9}  {pesos,-26} {(acertaTudo ? "sim" : "NÃO")}");
}

int convergiram = resultados.Count(r => r.resultado.convergiu);
int acertaramTudo = resultados.Count(r => r.acertaTudo);
var correcoesDistintas = resultados.Select(r => r.resultado.correcoes).Distinct().OrderBy(c => c).ToList();
var gruposPesos = resultados
    .GroupBy(r => (r.resultado.wb, r.resultado.w1, r.resultado.w2))
    .OrderByDescending(g => g.Count())
    .ToList();

Console.WriteLine();
Console.WriteLine($"Ordens que convergiram: {convergiram} de {resultados.Count}");
Console.WriteLine($"Ordens que classificam os {amostras.Count} corretamente: {acertaramTudo} de {resultados.Count}");
Console.WriteLine($"Épocas: mín {resultados.Min(r => r.resultado.epocas)} | máx {resultados.Max(r => r.resultado.epocas)}");
Console.WriteLine($"Quantidades de correções observadas: {string.Join(", ", correcoesDistintas)}");
Console.WriteLine($"Conjuntos de pesos finais diferentes: {gruposPesos.Count}");
foreach (var g in gruposPesos)
{
    Console.WriteLine($"  ({g.Key.wb:0.##}, {g.Key.w1:0.##}, {g.Key.w2:0.##}): {g.Count()} ordem(ns)");
}

static IEnumerable<List<T>> Permutacoes<T>(List<T> itens)
{
    if (itens.Count <= 1)
    {
        yield return new List<T>(itens);
        yield break;
    }

    for (int i = 0; i < itens.Count; i++)
    {
        var restante = new List<T>(itens);
        restante.RemoveAt(i);

        foreach (var perm in Permutacoes(restante))
        {
            perm.Insert(0, itens[i]);
            yield return perm;
        }
    }
}


////////////////// Questão 2 \\\\\\\\\\\\\\\\\\\\\

Titulo("4 - Questão 2: Número máximo de iterações");

int maxCorrecoes = resultados.Max(r => r.resultado.correcoes);
int minCorrecoes = resultados.Min(r => r.resultado.correcoes);
int maxEpocas = resultados.Max(r => r.resultado.epocas);
int minEpocas = resultados.Min(r => r.resultado.epocas);
var pioresOrdens = resultados.Where(r => r.resultado.correcoes == maxCorrecoes).ToList();

Console.WriteLine($"{"Correções de pesos (mín | máx):",-40} {minCorrecoes} | {maxCorrecoes}");
Console.WriteLine($"{"Épocas, incluindo a final sem erro:",-40} {minEpocas} | {maxEpocas}");
Console.WriteLine($"{"Apresentações de entrada (máx):",-40} {maxEpocas * amostras.Count} ({maxEpocas} épocas x {amostras.Count} amostras)");

Console.WriteLine();
Console.WriteLine($"Ordens com o máximo de {maxCorrecoes} correções ({pioresOrdens.Count} de {resultados.Count}):");
foreach (var p in pioresOrdens)
{
    Console.WriteLine($"  {string.Join(" -> ", p.ordem.Select(a => a.nome)),-42} {p.resultado.epocas} épocas");
}

//////////////////////////////////////////////////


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