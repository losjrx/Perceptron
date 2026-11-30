# Perceptron: classificando músicos e cientistas

> Trabalho da disciplina **Inteligência Computacional**, do curso de **Sistemas de Informação**.
>
> **Aluno(a):** Lauis de Oliveira e Silva Junior · **Professor(a):** Celso Gonçalves Camilo Junior

Este projeto implementa, em C# (.NET 8), um **Perceptron de um único neurônio**, o modelo de rede neural proposto por Frank Rosenblatt em 1958. A rede aprende a separar quatro personalidades em duas classes, **Músico** e **Cientista**, a partir de dois sinais de entrada binários.

Além do treinamento passo a passo, o programa responde a duas questões:

1. O que acontece quando o treinamento é feito em **todas as 24 ordens possíveis** de apresentação das amostras?
2. Qual é o **número máximo de iterações** necessárias para a rede aprender?

---

## Sumário

- [O problema](#o-problema)
- [O Perceptron](#o-perceptron)
- [Como os cálculos são feitos](#como-os-cálculos-são-feitos)
- [O algoritmo de treinamento](#o-algoritmo-de-treinamento)
- [Estrutura do código](#estrutura-do-código)
- [Como executar](#como-executar)
- [Resultados](#resultados)
  - [Treinamento passo a passo](#1-treinamento-passo-a-passo)
  - [Teste da rede treinada](#2-teste-da-rede-treinada)
  - [Questão 1: todas as ordens possíveis](#questão-1-treinamento-em-todas-as-ordens-possíveis)
  - [Questão 2: número máximo de iterações](#questão-2-número-máximo-de-iterações)
- [Conclusões](#conclusões)
- [Referências](#referências)

---

## O problema

Cada indivíduo é descrito por dois sinais binários, **N1** e **N2**, e tem uma saída desejada: **0 para Músico** e **1 para Cientista**.

| Indivíduo | N1 | N2 | Saída desejada | Classe |
|---|:-:|:-:|:-:|---|
| BACH      | 0 | 0 | 0 | Músico    |
| BEETHOVEN | 0 | 1 | 0 | Músico    |
| EINSTEIN  | 1 | 0 | 1 | Cientista |
| KEPLER    | 1 | 1 | 1 | Cientista |

Só de olhar a tabela, dá para ver que **N1 sozinho já define a classe**: N1 = 0 é músico e N1 = 1 é cientista. Isso quer dizer que o problema é **linearmente separável**, ou seja, uma única reta consegue separar as duas classes no plano N1 × N2. Essa é a condição para que o Perceptron consiga aprender.

---

## O Perceptron

![Diagrama do Perceptron](docs/img/perceptron.svg)

O neurônio tem quatro partes:

| Parte | Papel |
|---|---|
| **Entradas** (N1, N2) | Os sinais que descrevem o indivíduo. |
| **Bias** (+1) | Uma entrada fixa em +1. O peso dela (wb) desloca a fronteira de decisão, para que ela não precise passar pela origem. |
| **Pesos** (wb, w1, w2) | A "memória" da rede. Começam em 0 e são ajustados durante o treinamento. |
| **Função de ativação** | Uma função **degrau**: se a soma for maior que zero, a saída é 1. Caso contrário, é 0. |

---

## Como os cálculos são feitos

### 1. Soma ponderada

Cada entrada é multiplicada pelo seu peso, e os resultados são somados:

```
s = (+1)·wb + N1·w1 + N2·w2
```

No código, em `Neuronio.Somatorio`:

```csharp
return (bias * wb) + (n1 * w1) + (n2 * w2);
```

### 2. Saída (função degrau)

```
y = 1  se s > 0
y = 0  se s ≤ 0
```

A comparação é **estritamente maior que zero**. Por isso, uma soma exatamente igual a 0 dá saída 0 (Músico). Esse detalhe vai ser importante mais adiante.

### 3. Erro

```
erro = saída desejada − saída obtida
```

| Desejada | Obtida | Erro | O que significa |
|:-:|:-:|:-:|---|
| 0 | 0 |  0 | Acertou |
| 1 | 1 |  0 | Acertou |
| 1 | 0 | +1 | A soma ficou baixa demais: os pesos precisam **subir** |
| 0 | 1 | −1 | A soma ficou alta demais: os pesos precisam **descer** |

### 4. Regra de aprendizagem (correção dos pesos)

Quando há erro, **cada peso** é ajustado pela regra do Perceptron:

```
w_novo = w_anterior + η · erro · x
```

- **η** é a taxa de aprendizagem. Neste trabalho, η = 1.
- **x** é o sinal da entrada ligada àquele peso: +1 para o bias, N1 para w1 e N2 para w2.

Na prática, **só mudam os pesos das entradas que estavam ativas**. Se N2 = 0, o termo `erro · N2` é zero e w2 fica como estava.

### Exemplo numérico

Primeira correção da execução padrão. Os pesos estão em zero e a amostra é **EINSTEIN** (N1 = 1, N2 = 0, desejada = 1):

```
s     = (+1)·0 + 1·0 + 0·0 = 0
y     = 0              (porque 0 não é > 0)
erro  = 1 − 0 = +1     → precisa corrigir

wb = 0 + 1·(+1)·(+1) = 1
w1 = 0 + 1·(+1)·1    = 1
w2 = 0 + 1·(+1)·0    = 0     (N2 = 0, então w2 não muda)
```

Com os novos pesos (1, 1, 0), a soma para EINSTEIN passa a ser 2, e ele é classificado corretamente.

---

## O algoritmo de treinamento

![Fluxograma do treinamento](docs/img/treinamento.svg)

- **Época:** uma passada completa pelas 4 amostras.
- **Apresentação:** cada vez que uma amostra é mostrada à rede. Uma época tem 4 apresentações.
- **Correção:** cada vez que os pesos são alterados porque houve erro.
- **Convergência:** o treinamento termina quando uma época inteira passa **sem nenhum erro**. Essa última época, sem correções, também entra na contagem de épocas.
- **Limite de segurança:** se a rede não convergir em `maxEpocas` (100), o treinamento para e informa que não convergiu. Isso evita um laço infinito caso o problema não seja linearmente separável.

---

## Estrutura do código

```
Perceptron/
├── Perceptron.cs   → records Amostra e ResultadoTreinamento, e a classe Neuronio
└── Program.cs      → dados, treinamento passo a passo, teste, Questões 1 e 2
```

| Elemento | Responsabilidade |
|---|---|
| `record Amostra(nome, N1, N2, SaidaDesejada)` | Representa um indivíduo do conjunto de treino. |
| `record ResultadoTreinamento(...)` | Guarda se convergiu, épocas, apresentações, correções e os pesos finais. |
| `Neuronio.Somatorio(n1, n2)` | Calcula a soma ponderada `s`. |
| `Neuronio.Saida(soma)` | Aplica a função degrau. |
| `Neuronio.Classificar(n1, n2)` | Soma + degrau: usa a rede já treinada. |
| `Neuronio.Treinar(amostras, maxEpocas)` | Zera os pesos e executa o algoritmo de treinamento. |
| `Neuronio.mostrarPassos` | Quando ligado, imprime cada cálculo e cada correção. |
| `Permutacoes(lista)` | Gera recursivamente as 4! = 24 ordens das amostras. |
| `LerOrdem(args, amostras)` | Lê a ordem de treino passada pela linha de comando. |

---

## Como executar

Pré-requisito: [.NET 8 SDK](https://dotnet.microsoft.com/download).

Para rodar na ordem padrão (BACH → BEETHOVEN → EINSTEIN → KEPLER):

```powershell
dotnet run --project Perceptron
```

Para escolher outra ordem no treinamento passo a passo, informe os 4 nomes em qualquer ordem. Maiúsculas e minúsculas tanto faz:

```powershell
dotnet run --project Perceptron -- KEPLER EINSTEIN BEETHOVEN BACH
```

Se a quantidade de nomes estiver errada ou algum nome não existir, o programa mostra o erro e o uso correto.

---

## Resultados

Todos os resultados abaixo usam **pesos iniciais zerados** e **taxa de aprendizagem η = 1**.

### 1. Treinamento passo a passo

Ordem padrão: BACH → BEETHOVEN → EINSTEIN → KEPLER.

| Época | Amostra | Soma | Saída | Desejada | Erro | Pesos depois (wb, w1, w2) |
|:-:|---|:-:|:-:|:-:|:-:|---|
| 1 | BACH      | 0 | 0 | 0 |  0 | (0, 0, 0) |
| 1 | BEETHOVEN | 0 | 0 | 0 |  0 | (0, 0, 0) |
| 1 | EINSTEIN  | 0 | 0 | 1 | **+1** | **(1, 1, 0)** |
| 1 | KEPLER    | 2 | 1 | 1 |  0 | (1, 1, 0) |
| 2 | BACH      | 1 | 1 | 0 | **−1** | **(0, 1, 0)** |
| 2 | BEETHOVEN | 0 | 0 | 0 |  0 | (0, 1, 0) |
| 2 | EINSTEIN  | 1 | 1 | 1 |  0 | (0, 1, 0) |
| 2 | KEPLER    | 1 | 1 | 1 |  0 | (0, 1, 0) |
| 3 | _todas_   | — | — | — |  0 | (0, 1, 0) |

**Resultado:** convergiu em **3 épocas** com **2 correções**. Pesos finais: **wb = 0, w1 = 1, w2 = 0**.

O que aconteceu:
1. **EINSTEIN** errou porque a soma era 0. A correção aumentou wb e w1.
2. Com wb = 1, **BACH** (que tem entradas 0 e 0) passou a ter soma 1 e foi classificado como cientista. A correção devolveu wb para 0.
3. Na época 3, nenhuma amostra errou, e o treinamento terminou.

A rede final usa **apenas N1** (w1 = 1). O peso w2 = 0 mostra que ela "descobriu" que N2 não ajuda a separar as classes.

### 2. Teste da rede treinada

| Indivíduo | Entradas | Soma | Saída | Classe | Resultado |
|---|:-:|:-:|:-:|---|:-:|
| BACH      | 0 0 | 0 | 0 | Músico    | OK |
| BEETHOVEN | 0 1 | 0 | 0 | Músico    | OK |
| EINSTEIN  | 1 0 | 1 | 1 | Cientista | OK |
| KEPLER    | 1 1 | 1 | 1 | Cientista | OK |

### Questão 1: treinamento em todas as ordens possíveis

> _Treinar a rede em todas as 4! = 24 ordens de apresentação e comparar os resultados._

O programa gera as 24 permutações com a função recursiva `Permutacoes` e treina a rede do zero em cada uma. Depois de cada treino, testa se a rede acerta as 4 amostras.

| # | Ordem | Épocas | Apresent. | Correções | Pesos finais (wb, w1, w2) | Acerta tudo? |
|--:|---|:-:|:-:|:-:|---|:-:|
|  1 | BAC, BEE, EIN, KEP | 3 | 12 | 2 | (0, 1, 0)  | sim |
|  2 | BAC, BEE, KEP, EIN | 4 | 16 | 5 | (−1, 2, 0) | sim |
|  3 | BAC, EIN, BEE, KEP | 3 | 12 | 4 | (0, 2, 0)  | sim |
|  4 | BAC, EIN, KEP, BEE | 3 | 12 | 4 | (0, 2, −1) | sim |
|  5 | BAC, KEP, BEE, EIN | 2 |  8 | 2 | (0, 1, 0)  | sim |
|  6 | BAC, KEP, EIN, BEE | 2 |  8 | 2 | (0, 1, 0)  | sim |
|  7 | BEE, BAC, EIN, KEP | 4 | 16 | 4 | (0, 2, −1) | sim |
|  8 | BEE, BAC, KEP, EIN | 3 | 12 | 2 | (0, 1, 0)  | sim |
|  9 | BEE, EIN, BAC, KEP | 2 |  8 | 2 | (0, 1, 0)  | sim |
| 10 | BEE, EIN, KEP, BAC | 2 |  8 | 2 | (0, 1, 0)  | sim |
| 11 | BEE, KEP, BAC, EIN | 4 | 16 | 5 | (−1, 2, 0) | sim |
| 12 | BEE, KEP, EIN, BAC | 4 | 16 | 5 | (−1, 2, 0) | sim |
| 13 | EIN, BAC, BEE, KEP | 2 |  8 | 2 | (0, 1, 0)  | sim |
| 14 | EIN, BAC, KEP, BEE | 2 |  8 | 2 | (0, 1, 0)  | sim |
| 15 | EIN, BEE, BAC, KEP | 3 | 12 | 4 | (0, 2, −1) | sim |
| 16 | EIN, BEE, KEP, BAC | 2 |  8 | 4 | (0, 2, 0)  | sim |
| 17 | EIN, KEP, BAC, BEE | 2 |  8 | 2 | (0, 1, 0)  | sim |
| 18 | EIN, KEP, BEE, BAC | 3 | 12 | 4 | (0, 2, −1) | sim |
| 19 | KEP, BAC, BEE, EIN | 2 |  8 | 4 | (0, 2, 0)  | sim |
| 20 | KEP, BAC, EIN, BEE | 3 | 12 | 5 | (−1, 2, 0) | sim |
| 21 | KEP, BEE, BAC, EIN | 2 |  8 | 2 | (0, 1, 0)  | sim |
| 22 | KEP, BEE, EIN, BAC | 2 |  8 | 2 | (0, 1, 0)  | sim |
| 23 | KEP, EIN, BAC, BEE | 3 | 12 | 5 | (−1, 2, 0) | sim |
| 24 | KEP, EIN, BEE, BAC | 2 |  8 | 2 | (0, 1, 0)  | sim |

**Resumo:**

- **24 de 24** ordens convergiram, e **24 de 24** classificam as 4 amostras corretamente.
- As épocas variaram de **2 a 4**, e as correções foram **2, 4 ou 5**.
- Apareceram **4 conjuntos diferentes de pesos finais**:

| Pesos finais (wb, w1, w2) | Ordens | Fronteira de decisão (s = 0) |
|---|:-:|---|
| (0, 1, 0)  | 12 | N1 = 0 |
| (−1, 2, 0) |  5 | 2·N1 − 1 = 0, ou seja, N1 = 0,5 |
| (0, 2, −1) |  4 | 2·N1 − N2 = 0, ou seja, N2 = 2·N1 |
| (0, 2, 0)  |  3 | N1 = 0 (mesma reta do primeiro, com pesos em outra escala) |

![Fronteiras de decisão](docs/img/fronteiras.svg)

**Interpretação:**

- **A ordem não muda se a rede aprende, mas muda o que ela aprende.** Todas as ordens chegaram a uma solução correta, como garante o **Teorema de Convergência do Perceptron** para problemas linearmente separáveis. Mas cada ordem leva a rede por um caminho diferente de correções, e ela para na **primeira** solução que funciona, não na "melhor".
- **Existem infinitas retas que separam as classes.** O Perceptron encontra uma delas, e qual delas depende da ordem dos exemplos.
- **A solução (−1, 2, 0) é a mais "folgada".** A fronteira fica em N1 = 0,5, exatamente no meio entre as duas classes. Já nas soluções com fronteira em N1 = 0, BACH e BEETHOVEN ficam **em cima da reta** (soma = 0). Eles só são classificados como músicos porque a função degrau usa `s > 0`. Se a regra fosse `s ≥ 0`, essas mesmas redes errariam os dois músicos. Na solução (0, 2, −1), BACH também fica exatamente sobre a reta.
- **A solução (0, 2, −1) usa N2,** mesmo sem precisar dele: ela inclina a reta, mas continua separando as classes corretamente.

### Questão 2: número máximo de iterações

> _Qual é o número máximo de iterações necessárias para a rede aprender?_

"Iteração" pode ser medida de três formas. O programa calcula todas a partir dos resultados da Questão 1:

| Medida | Mínimo | **Máximo** |
|---|:-:|:-:|
| Correções de pesos | 2 | **5** |
| Épocas, incluindo a final sem erro | 2 | **4** |
| Apresentações de entrada (épocas × 4) | 8 | **16** |

![Distribuição de correções e épocas](docs/img/distribuicao.svg)

**Resposta:** no pior caso, a rede precisa de **5 correções de pesos**, ao longo de **até 4 épocas** (**16 apresentações** de sinais de entrada).

Cinco ordens empatam no máximo de 5 correções:

| Ordem | Épocas |
|---|:-:|
| BACH → BEETHOVEN → KEPLER → EINSTEIN | 4 |
| BEETHOVEN → KEPLER → BACH → EINSTEIN | 4 |
| BEETHOVEN → KEPLER → EINSTEIN → BACH | 4 |
| KEPLER → BACH → EINSTEIN → BEETHOVEN | 3 |
| KEPLER → EINSTEIN → BACH → BEETHOVEN | 3 |

Duas dessas ordens terminam em apenas 3 épocas. Isso mostra que **mais correções não significam necessariamente mais épocas**: depende de como os erros se distribuem dentro de cada época.

**Por que essas ordens são as piores?** Em todas elas, **KEPLER (1, 1) é a primeira amostra a gerar erro**. Como KEPLER tem N2 = 1, a primeira correção também aumenta w2, dando à rede a ideia errada de que N2 indica "cientista". Depois, a rede gasta correções extras com BEETHOVEN (0, 1) e BACH (0, 0) para desfazer isso.

Veja o pior caso, BACH → BEETHOVEN → KEPLER → EINSTEIN:

| Época | Amostra que errou | Erro | Pesos depois (wb, w1, w2) |
|:-:|---|:-:|---|
| 1 | KEPLER    | +1 | (1, 1, 1)  |
| 2 | BACH      | −1 | (0, 1, 1)  |
| 2 | BEETHOVEN | −1 | (−1, 1, 0) |
| 2 | KEPLER    | +1 | (0, 2, 1)  |
| 3 | BEETHOVEN | −1 | (−1, 2, 0) |
| 4 | _nenhuma_ |  — | (−1, 2, 0) |

KEPLER errar primeiro é **necessário, mas não suficiente** para o pior caso. Na ordem #5 (BACH → KEPLER → BEETHOVEN → EINSTEIN), KEPLER também erra primeiro, mas BEETHOVEN vem logo em seguida. Uma única correção dele (erro −1 com bias = 1 e N2 = 1) zera wb e w2 de uma vez e chega direto em (0, 1, 0), com só 2 correções no total. No pior caso, BACH é corrigido antes de BEETHOVEN, e a rede "desfaz" o bias e o w2 em etapas separadas.

Já quando **EINSTEIN (1, 0)** é o primeiro a errar, a correção mexe só em wb e w1, que é a direção certa. Nenhuma dessas 12 ordens passa de 4 correções.

> **Observação:** esse máximo foi **medido** nas 24 ordens, com pesos iniciais zerados e η = 1. Não é um limite teórico. Com outra taxa de aprendizagem ou outros pesos iniciais, os números podem mudar.

---

## Conclusões

- O Perceptron de um neurônio resolve o problema porque as classes são **linearmente separáveis**.
- A **ordem de apresentação** não impede a convergência, mas muda o **número de iterações** (de 2 a 5 correções) e os **pesos finais** (4 soluções diferentes).
- A rede para na primeira solução que acerta todas as amostras, que **nem sempre tem a maior margem** de separação. Algumas soluções deixam amostras exatamente sobre a fronteira.
- A **primeira amostra a errar** tem grande influência no caminho do treinamento. Quando ela ativa uma entrada irrelevante (N2), o treinamento demora mais.

---

## Referências

- ROSENBLATT, F. The perceptron: a probabilistic model for information storage and organization in the brain. **Psychological Review**, v. 65, n. 6, p. 386–408, 1958.
- HAYKIN, S. **Redes neurais: princípios e prática**. 2. ed. Porto Alegre: Bookman, 2001.
