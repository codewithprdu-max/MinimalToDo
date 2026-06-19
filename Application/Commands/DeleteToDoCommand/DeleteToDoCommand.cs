using Domain.Results;
using MediatR;

namespace Application.Commands.DeleteToDoCommand
{
    public record  DeleteToDoCommand : IRequest<Result<bool>>
    {
        public string Id { get; set; }
        public DeleteToDoCommand(string id) => Id = id;
    }
}
