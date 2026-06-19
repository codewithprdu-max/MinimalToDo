using Application.Commands.DeleteToDoCommand;
using Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using MongoDB.Bson;
using MongoDB.Driver;
using Presentation.ToDo.Service;

namespace Presentation.ToDo.Endpoints;

public static class ToDoEndpoints
{
    public static IEndpointRouteBuilder MapToDoEndpoints(this IEndpointRouteBuilder app)
    {
        // Other endpoints
        app.MapGet("/todos", async ([FromServices] ToDoService toDoService, CancellationToken ct) =>
        {
            var result = await toDoService.GetToDoResult(ct);
            return result.IsSuccess ? Results.Ok(result.Value()) : Results.BadRequest(result.Error);
        });

        // AddOrUpdate endpoint
        app.MapPost("/todos/addorupdate",
            async (
                [FromBody] Domain.Entities.ToDo  toDo,
                [FromServices] ToDoService toDoService, CancellationToken ct) =>
        {
            var result = await toDoService.UpsertToDo(toDo, ct);

            if (result.IsSuccess)
            {
                if (string.IsNullOrWhiteSpace(result!.Value()!.Id))
                {
                    return Results.Created($"/todos/{result.Value()?.Id}", result.Value());
                }
                else
                {
                    return Results.Ok(result.Value());
                }
            }

            return Results.BadRequest(result.Error);
        });

        // Delete endpoint
        app.MapDelete("/todos/{id}", async (string id, [FromServices] ToDoService toDoService, CancellationToken ct) =>
        {
                var filter = Builders<Domain.Entities.ToDo>.Filter.Eq(j => j.Id, id);

                var result = await toDoService.DeleteToDo(id,ct);

                if (result.IsFailure)
                {
                    return Results.NotFound("ToDo not found");
                }

                return Results.Ok($"Deleted: {id}");
        });
        // ✅ GET by Id endpoint
        app.MapGet("/todos/{id}", async (string id, [FromServices] ToDoService toDoService, CancellationToken ct) =>
        {
            var result = await toDoService.GetToDoById(id, ct);

            if (result.IsFailure)
                return Results.NotFound(result.Error);

            return Results.Ok(result.Value);
        });


        return app;
    }
}