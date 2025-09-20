using System.Net.Http.Headers;
using Microsoft.AspNetCore.Mvc.ApplicationParts;
using Microsoft.AspNetCore.Mvc.TagHelpers;

var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

var tarefas = new List<Tarefa>();
var porximoId = 1;

//get /tarefas - lista todas as tarefas

app.MapGet("/tarefas", () =>
{
    return Results.Ok(tarefas);
});

//get /tarefas/ - {id} - buscar tarefa por id

app.MapGet("/tarefas/ {id:int}", (int id) =>
{
    Tarefa tarefaEncontrada = null;
    foreach (var tarefa in tarefas)
    {
        if (tarefa.Id == id)
        {
            tarefaEncontrada = tarefa;
            return Results.Ok(tarefaEncontrada);
        }

    }
    return Results.NotFound($"Tarefa com id {id} não encontrada");
});

//put /tarefas/ id atualizar tarefa existente

app.MapPut("/tarefas/ {id:int}", (int id, Tarefa tarefaAtualizada) =>
{
    var tarefaExistente = tarefas.FirstOrDefault(tarefa => tarefa.Id == id);
    if (tarefaExistente == null)
        return Results.NotFound($"Tarefa com id {id} não encontrada");
    tarefaExistente.Titulo = tarefaAtualizada.Titulo;
    tarefaExistente.Descricao = tarefaAtualizada.Descricao;
    tarefaExistente.Concluida = tarefaAtualizada.Concluida;
    return Results.Ok(tarefaAtualizada);
});

//Post /tarefas criar tarefas

app.MapPost("/tarefas", (Tarefa novaTarefa) =>
{
    //Validação Basicas
    if (string.IsNullOrEmpty(novaTarefa.Titulo))
        return Results.BadRequest($"O titulo é obrigatorio");
    //configurar propriedades automaticas
    novaTarefa.Id = porximoId++;
    novaTarefa.DataCriacao = DateTime.Now;
    novaTarefa.Concluida = false;
    return Results.Created($"/tarefas/{novaTarefa.Id}", novaTarefa);
});

//Delete /tarefa/id - excluir a tarefa

app.MapDelete("/tarefa/{id:int}", (int id) =>
{
    var tarefa = tarefas.FirstOrDefault(t => t.Id == id);
    if (tarefa == null)
        return Results.NotFound($"Tarefa com id {id} não encontrada");
    tarefas.Remove(tarefa);
    return Results.NoContent();
});


if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();



app.Run();


