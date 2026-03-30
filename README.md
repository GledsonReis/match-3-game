# 🎮 Match-3 Prototype (Unity)

Este é um protótipo de jogo estilo Match-3 desenvolvido na Unity, com foco em lógica de grid, detecção de matches, queda de peças e sistema de cascata.

## 🚀 Funcionalidades

- 🔁 Troca de peças (swap)
- ✅ Detecção de matches (horizontal e vertical)
- 💥 Destruição de peças
- ⬇️ Sistema de queda (gravidade)
- 🔄 Cascata automática (loop de matches)
- ⛔ Bloqueio de input durante processamento

## 🧠 Objetivo do projeto

Este projeto foi desenvolvido com o objetivo de estudar e implementar:

- Lógica de grid em jogos
- Corrotinas na Unity
- Sincronização de estados (destruição, queda, verificação)
- Estrutura base de jogos Match-3

## 🛠️ Tecnologias utilizadas

- Unity (C#)
- Sistema de Corrotinas
- Programação orientada a objetos

## 📦 Estrutura do projeto

```bash
Assets/
 ├── Scripts/
 │    ├── GameController.cs
 │    ├── Tile.cs
 │    ├── GridGenerator.cs
 │    └── PieceSpawner.cs
 ├── Prefabs/
 ├── Scenes/