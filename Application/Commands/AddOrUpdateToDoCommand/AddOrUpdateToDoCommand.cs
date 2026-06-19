using Domain.Entities;
using Domain.Results;
using MediatR;


namespace Application.Commands.AddOrUpdateToDoCommand;

public record AddOrUpdateToDoCommand : IRequest<Result<ToDo>>
{
    public AddOrUpdateToDoCommand(ToDo toDo)
    {
        ToDo = toDo;
    }
    public ToDo ToDo{ get; set; }
}