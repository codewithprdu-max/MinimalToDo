using Domain.Entities;
using Domain.Results;
using Infrastructure.MongoDataAccess;
using MediatR;
using MongoDB.Driver;

namespace Application.Query.GetToDoQuery
{
    public class GetToDoQueryHandler : IRequestHandler<GetToDoQuery, Result<List<ToDo>>>
    {
        private readonly IMongoCollection<ToDo> _toDoCollection;
        public GetToDoQueryHandler(IMongoDatabase database)
        {
            _toDoCollection = database.GetCollection<ToDo>(nameof(ToDo));
        }
        public async Task<Result<List<ToDo>>> Handle(GetToDoQuery request, CancellationToken cancellationToken)
        {
            var toDo = await _toDoCollection.GeAllAsync(cancellationToken);
            return toDo;
        }
    }
}
