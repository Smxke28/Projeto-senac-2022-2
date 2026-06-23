[README-senac-2-login.md](https://github.com/user-attachments/files/29230252/README-senac-2-login.md)
#  Sistema de Login — Windows Forms

Sistema de autenticação com tela de cadastro e loading animado, desenvolvido em C# com Windows Forms durante o curso de Programador de Sistemas no SENAC em 2022.

## Funcionalidades

- Tela de cadastro com campos de usuário
- **Progress bar** animada simulando carregamento do sistema
- Navegação entre múltiplas telas (Form1 → Form2 → Form3)
- Timer para controle da animação de progresso

##  Tecnologias

![C#](https://img.shields.io/badge/C%23-239120?style=flat&logo=c-sharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET_Framework-512BD4?style=flat&logo=dotnet&logoColor=white)
![Windows Forms](https://img.shields.io/badge/Windows_Forms-0078D4?style=flat&logo=windows&logoColor=white)

##  Como executar

1. Clone o repositório
2. Abra `Tela_cadastro.sln` no Visual Studio
3. Execute com `F5`

##  Estrutura

```
├── Program.cs
├── Form1.cs    ← tela de cadastro + progress bar
├── Form2.cs    ← tela de login
├── Form3.cs    ← tela principal
└── Tela_cadastro.sln
```
