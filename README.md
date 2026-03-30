# 📄 README - Jogo Pedra, Papel e Tesoura em C#

## 🎮 Descrição

Este projeto é uma implementação em C# do clássico jogo **Pedra, Papel e Tesoura**, executado no console.

O jogo permite dois modos:
- 👤 Jogador vs Computador  
- 👥 Jogador vs Jogador  

Além disso, possui um sistema de menu interativo e validação de entradas.

---

## 🚀 Funcionalidades

- Menu principal interativo
- Dois modos de jogo
- Validação de entradas do usuário
- Geração de jogadas aleatórias para o computador
- Sistema de vitória, derrota e empate
- Opção de sair ou voltar ao menu

---

## 🧠 Lógica do Jogo

As regras seguem o padrão tradicional:

| Jogada        | Vence de        |
|--------------|----------------|
| Pedra (1)     | Tesoura (3)    |
| Papel (2)     | Pedra (1)      |
| Tesoura (3)   | Papel (2)      |

---

## 🏗️ Estrutura do Código

### 🔹 Classe `Program`

Classe principal que contém toda a lógica do jogo.

---

### 🔹 Método `Main()`

Responsável por controlar o fluxo do programa.

#### Variáveis principais:

| Variável   | Descrição |
|------------|----------|
| jogador1   | Escolha do jogador 1 |
| jogador2   | Escolha do jogador 2 |
| escolha    | Opção do menu |
| verifica   | Controla o loop principal |
| random     | Gera valores aleatórios |

#### Funcionamento:

1. Exibe mensagem de boas-vindas
2. Mostra o menu principal
3. Recebe a escolha do usuário
4. Chama o método `Jogar()`
5. Encerra o jogo quando o usuário escolhe sair

---

### 🔹 Método `Jogar()`

```csharp
public int Jogar(int jogador1, int jogador2, int escolha, Random random)
```

Responsável por executar uma rodada do jogo.

#### Parâmetros:

| Parâmetro | Descrição |
|----------|----------|
| jogador1 | Escolha do jogador 1 |
| jogador2 | Escolha do jogador 2 |
| escolha  | Define o modo de jogo |
| random   | Gerador de números aleatórios |

---

## 🔄 Fluxo do Método `Jogar`

### 1. Verificação inicial
- Se o usuário escolheu sair (`3`), o método retorna `3`.

---

### 2. Escolha do Jogador 1
Menu exibido:

```
1 - Pedra
2 - Papel
3 - Tesoura
4 - Voltar
```

- Valida a entrada
- Se escolher `4`, retorna ao menu principal

---

### 3. Definição do Jogador 2

#### 🤖 Contra o computador:
- Escolha aleatória entre 1 e 3

#### 👥 Contra outro jogador:
- Segundo jogador escolhe manualmente
- Também com validação de entrada

---

### 4. Verificação do Resultado

```csharp
if(jogador1 == jogador2)
```
➡️ Empate

```csharp
else if ((jogador1 == 1 && jogador2 == 3) || (jogador1 == 2 && jogador2 == 1) || (jogador1 == 3 && jogador2 == 2))
```
➡️ Jogador 1 vence

```csharp
else
```
➡️ Jogador 2 vence

---

### 5. Retorno

| Valor retornado | Significado |
|----------------|------------|
| 1              | Continua o jogo |
| 3              | Volta ou encerra o jogo |

---

## 🧪 Validação de Entrada

O programa garante que apenas valores válidos sejam aceitos:

```csharp
while (escolha < 1 || escolha > 4);
```

E utiliza:

```csharp
char.GetNumericValue(Console.ReadKey(true).KeyChar);
```

Para capturar a entrada do usuário.

---

## ▶️ Como Executar

1. Compile o código em um ambiente C# (Visual Studio, VS Code ou .NET CLI)
2. Execute o programa
3. Escolha o modo de jogo
4. Divirta-se 🎉

---

## 💡 Melhorias Futuras

- Placar de pontuação
- Interface gráfica (GUI)
- Histórico de partidas
