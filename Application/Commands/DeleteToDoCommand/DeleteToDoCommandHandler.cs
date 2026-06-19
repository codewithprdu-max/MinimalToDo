using Domain.Entities;
using Domain.Results;
using Infrastructure.MongoDataAccess;
using MediatR;
using MongoDB.Driver;

namespace Application.Commands.DeleteToDoCommand
{
    public class DeleteToDoCommandHandler : IRequestHandler<DeleteToDoCommand,Result<bool>>
    {
        private readonly IMongoCollection<ToDo> _collection;

        public DeleteToDoCommandHandler(IMongoDatabase database)
        {
            _collection = database.GetCollection<ToDo>(nameof(ToDo));
        }

        public async Task<Result<bool>> Handle(DeleteToDoCommand request, CancellationToken cancellationToken)
        {
            return await _collection.DeleteByIdAsync(request.Id, cancellationToken);
        }
    }
}
