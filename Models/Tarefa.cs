// Models/Tarefa.cs
// Representa uma tarefa no sistema — mesma ideia do projeto console,
// mas agora vai aparecer numa interface web bonita!

namespace GerenciadorTarefasWeb.Models
{
    public class Tarefa
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public bool Concluida { get; set; }
        public DateTime DataCriacao { get; set; } = DateTime.Now;
    }
}
