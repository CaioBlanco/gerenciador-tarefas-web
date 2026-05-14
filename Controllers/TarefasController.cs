// Controllers/TarefasController.cs
// O Controller recebe as requisições HTTP e decide o que fazer com elas.
// Cada método aqui corresponde a uma ação do usuário na interface.

using Microsoft.AspNetCore.Mvc;
using GerenciadorTarefasWeb.Services;

namespace GerenciadorTarefasWeb.Controllers
{
    [Route("tarefas")]
    public class TarefasController : Controller
    {
        private readonly TarefaService _servico;

        // O ASP.NET injeta o TarefaService automaticamente aqui
        public TarefasController(TarefaService servico)
        {
            _servico = servico;
        }

        // GET /tarefas → página principal com a lista
        [HttpGet("")]
        public IActionResult Index()
        {
            var tarefas = _servico.ListarTodas();
            var (total, concluidas, pendentes) = _servico.Estatisticas();

            // Passa os dados para a View via ViewBag
            ViewBag.Total = total;
            ViewBag.Concluidas = concluidas;
            ViewBag.Pendentes = pendentes;

            return View(tarefas);
        }

        // POST /tarefas/adicionar → cria uma nova tarefa
        [HttpPost("adicionar")]
        public IActionResult Adicionar(string titulo, string descricao)
        {
            if (!string.IsNullOrWhiteSpace(titulo))
                _servico.Adicionar(titulo.Trim(), descricao?.Trim() ?? "");

            return RedirectToAction("Index");
        }

        // POST /tarefas/concluir/5 → marca a tarefa 5 como concluída
        [HttpPost("concluir/{id}")]
        public IActionResult Concluir(int id)
        {
            _servico.Concluir(id);
            return RedirectToAction("Index");
        }

        // POST /tarefas/remover/5 → remove a tarefa 5
        [HttpPost("remover/{id}")]
        public IActionResult Remover(int id)
        {
            _servico.Remover(id);
            return RedirectToAction("Index");
        }
    }
}
