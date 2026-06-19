using Application.Commands.AddOrUpdateToDoCommand;
using Application.Commands.DeleteToDoCommand;
using Application.Query.GetToDoByIdQuery;
using Application.Query.GetToDoQuery;
using Domain.Results;
using MediatR;

namespace Presentation.ToDo.Service
{
    public class ToDoService
    {
        private readonly IMediator mediator;
        public ToDoService(IMediator mediator)
        {
            this.mediator = mediator;
        }
        public Task<Domain.Results.Result<Domain.Entities.ToDo>> UpsertToDo(Domain.Entities.ToDo toDo,CancellationToken cancellationToken)
        {
           return this.mediator.Send(new AddOrUpdateToDoCommand(toDo),cancellationToken);
        }

        public Task<Result<List<Domain.Entities.ToDo>>> GetToDoResult(CancellationToken cancellationToken)
        {
            return this.mediator.Send(new GetToDoQuery(), cancellationToken);
        }

        public Task<Result<bool>> DeleteToDo(string id, CancellationToken cancellationToken)
        {
            return mediator.Send(new DeleteToDoCommand(id), cancellationToken);
        }

        public Task<Result<Domain.Entities.ToDo>> GetToDoById(string id, CancellationToken cancellationToken)
        {
            return  mediator.Send(new GetToDoByIdQuery(id), cancellationToken);
        }
   



    }
}
