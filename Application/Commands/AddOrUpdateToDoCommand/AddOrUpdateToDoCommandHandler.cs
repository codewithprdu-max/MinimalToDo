using Domain.Entities;
using Domain.Results;
using Infrastructure.MongoDataAccess;
using MediatR;
using MongoDB.Driver;


namespace Application.Commands.AddOrUpdateToDoCommand;

public class AddOrUpdateToDoCommandHandler : IRequestHandler<AddOrUpdateToDoCommand, Result<ToDo>>
{
    private readonly IMongoCollection<ToDo> _collection;

    public AddOrUpdateToDoCommandHandler(IMongoDatabase database)
    {
        _collection = database.GetCollection<ToDo>(nameof(ToDo));
    }

    public async Task<Result<ToDo>> Handle(AddOrUpdateToDoCommand request, CancellationToken cancellationToken)
    {
        return await _collection.AddOrUpdateAsync(request.ToDo);
    }
}
