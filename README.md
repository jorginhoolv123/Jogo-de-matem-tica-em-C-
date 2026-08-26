# Jogo de Matemática em C#

## Descrição
Este é um jogo de matemática simples desenvolvido em C#.  
O jogador pratica operações básicas (adição, subtração e multiplicação) enquanto acumula pontos e tenta não perder todas as vidas.

O jogo termina quando o jogador **alcança 10 pontos** (vitória) ou **perde 5 vidas** (derrota).

---

## Regras do Jogo
1. Escolha a operação desejada:
   - `1` → Adição
   - `2` → Multiplicação
   - `3` → Subtração
   - `4` → Divisão
     
2. O jogo gera dois números aleatórios entre 1 e 100.
3. Digite o resultado da operação.
4. Acerto: ganha 1 ponto.  
5. Erro: perde 1 vida.  
6. O jogo continua até atingir 10 pontos ou perder todas as vidas.

---

## Como Rodar
1. Instale o [.NET SDK](https://dotnet.microsoft.com/download).
2. Abra o projeto no Visual Studio Code ou outra IDE compatível.
3. No terminal, rode:
```bash
dotnet run
