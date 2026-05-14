# 📝 Gerenciador de Tarefas — ASP.NET Core

Aplicação web de gerenciamento de tarefas desenvolvida com **C#** e **ASP.NET Core MVC**, com interface moderna e responsiva.

## 📁 Estrutura

```
gerenciador-tarefas-web/
│
├── Controllers/
│   └── TarefasController.cs   # Recebe e processa as requisições HTTP
│
├── Models/
│   └── Tarefa.cs              # Modelo de dados
│
├── Services/
│   └── TarefaService.cs       # Lógica de negócio (CRUD)
│
├── Views/
│   └── Tarefas/
│       └── Index.cshtml       # Interface HTML + C# (Razor)
│
└── Program.cs                 # Configuração e inicialização
```

## 🛠️ Tecnologias

| Tecnologia       | Uso                          |
|------------------|------------------------------|
| `C#`             | Linguagem principal          |
| `ASP.NET Core`   | Framework web                |
| `Razor Views`    | Templates HTML com C#        |
| `HTML/CSS`       | Interface visual             |

## 🚀 Como Rodar

### Pré-requisitos
- [.NET 8 SDK](https://dotnet.microsoft.com/download)

```bash
git clone https://github.com/CaioBlanco/gerenciador-tarefas-web.git
cd gerenciador-tarefas-web
dotnet run
```

Acesse `http://localhost:5000` no navegador.

## 💻 Funcionalidades

- ➕ Adicionar tarefas com título e descrição
- ✅ Marcar tarefas como concluídas
- ❌ Remover tarefas
- 📊 Contador de pendentes e concluídas

## 👤 Autor

Feito por **Caio Blanco Schaidhauer** —
[LinkedIn](https://www.linkedin.com/in/caio-blanco-501267253/) ·
[GitHub](https://github.com/CaioBlanco)
