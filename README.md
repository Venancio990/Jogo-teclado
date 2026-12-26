# Teclado Amaldicionario

Um roguelite de palavras para PC em que o teclado é a sua build. Digite palavras, encaixe keycaps amaldiçoadas nas teclas e monte combos até quebrar o jogo.

> **Status:** protótipo, bem no começo. Por enquanto dá para digitar uma palavra e ver quantos pontos ela vale.

## Como o jogo vai funcionar

1. Cada rodada tem uma meta de pontos e poucas palavras para alcançá-la.
2. Cada letra vale 1 ponto, e palavra usada queima: não vale de novo na mesma partida.
3. Começar a palavra com a última letra da anterior aumenta o combo (x1, x2, x3...). Se não começar, o combo volta para x1.
4. Bater a meta rende molas, a moeda do jogo, para gastar na loja entre as rodadas.
5. As keycaps compradas mudam o que cada tecla faz.
6. A última rodada é um chefe, com relógio.

Exemplo de combo: ARARA (x1), AMOR (x2), RATO (x3), OVO (x4) = 37 pontos.

Acentos são ignorados na conferência: CORAÇÃO e CORACAO são a mesma palavra, e Ç vale como C.

## Progresso do protótipo

- [x] Digitar uma palavra e contar os pontos
- [ ] Confirmar com Enter, conferir no dicionário e queimar a palavra
- [ ] Combo
- [ ] 5 rodadas com meta, limite de palavras e derrota
- [ ] Chefe com relógio
- [ ] Molas e loja
- [ ] 5 keycaps

## Ideias para depois do protótipo

- Upgrades de keycap e switches
- Itens de mesa que mudam a partida toda: deskmat, refrigerante, miojo, coiled cable
- Chefe de combo obrigatório
- Pixel art e sons de teclado
- Versão em inglês
- Demo para baixar no itch.io e, depois, Steam

## Tecnologias

- [Godot 4.8](https://godotengine.org), versão .NET
- C# com .NET 10

## Como rodar

1. Instale o [.NET 10 SDK](https://dotnet.microsoft.com/download).
2. Baixe o Godot 4.8 na versão **.NET**. A versão normal não roda C#.
3. Clone este repositório.
4. No Godot, clique em **Importar** e escolha o arquivo `project.godot`.
5. Abra a cena `Main1.tscn` e aperte **F6**.

## Estrutura

```
├── Main1.tscn         tela principal
├── main.cs            o que a tela faz
├── logica/
│   └── Pontuacao.cs   regra dos pontos
└── project.godot      configuração do projeto
```

As regras do jogo ficam em `logica/` e não dependem da tela. Os scripts de tela só chamam as regras e mostram o resultado.
