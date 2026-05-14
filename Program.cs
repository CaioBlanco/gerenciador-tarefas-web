// Program.cs
// Configura e inicia o servidor web ASP.NET Core.

using GerenciadorTarefasWeb.Services;

var builder = WebApplication.CreateBuilder(args);

// Registra os serviços necessários
builder.Services.AddControllersWithViews();

// Singleton: uma única instância do TarefaService para toda a aplicação
// Assim as tarefas ficam salvas enquanto o servidor estiver rodando
builder.Services.AddSingleton<TarefaService>();

var app = builder.Build();

// Configura o pipeline de requisições HTTP
app.UseStaticFiles();
app.UseRouting();

// Rota padrão: acessa /tarefas ao abrir o app
app.MapGet("/", context => {
    context.Response.Redirect("/tarefas");
    return Task.CompletedTask;
});

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Tarefas}/{action=Index}/{id?}"
);

app.Run();
