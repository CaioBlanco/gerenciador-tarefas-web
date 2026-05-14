// Services/TarefaService.cs
// Toda a lógica de negócio fica aqui, separada da interface.
// O ASP.NET injeta esse serviço automaticamente onde precisarmos (Dependency Injection).

using GerenciadorTarefasWeb.Models;

namespace GerenciadorTarefasWeb.Services
{
    // Singleton: uma única instância compartilhada por toda a aplicação
    // Isso faz as tarefas persistirem enquanto o servidor estiver rodando
    public class TarefaService
    {
        private readonly List<Tarefa> _tarefas = new();
        private int _proximoId = 1;

        public List<Tarefa> ListarTodas() => _tarefas.ToList();

        public Tarefa? BuscarPorId(int id) =>
            _tarefas.FirstOrDefault(t => t.Id == id);

        public Tarefa Adicionar(string titulo, string descricao)
        {
            var tarefa = new Tarefa
            {
                Id = _proximoId++,
                Titulo = titulo,
                Descricao = descricao,
            };
            _tarefas.Add(tarefa);
            return tarefa;
        }

        public bool Concluir(int id)
        {
            var tarefa = BuscarPorId(id);
            if (tarefa == null) return false;
            tarefa.Concluida = true;
            return true;
        }

        public bool Remover(int id)
        {
            var tarefa = BuscarPorId(id);
            if (tarefa == null) return false;
            _tarefas.Remove(tarefa);
            return true;
        }

        public (int total, int concluidas, int pendentes) Estatisticas()
        {
            int total = _tarefas.Count;
            int concluidas = _tarefas.Count(t => t.Concluida);
            return (total, concluidas, total - concluidas);
        }
    }
}
