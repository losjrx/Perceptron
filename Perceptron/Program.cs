using Perceptron;

var amostras = new List<Amostra>
{
    new ("BACH", 0, 0, 0),
    new ("BEETHOVEN", 0, 1, 0),
    new ("EINSTEIN", 1, 0, 1),
    new ("KEPLER", 1, 1, 1),
};

var rede = new Neuronio(taxaAprendizagem: 0.1);