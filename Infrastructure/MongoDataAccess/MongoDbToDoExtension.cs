using Domain.Entities;
using Domain.Results;
using MongoDB.Bson;
using MongoDB.Driver;


namespace Infrastructure.MongoDataAccess;

    public static class MongoDbToDoExtension
    {
        public static async Task<Result<ToDo>> AddOrUpdateAsync(
        this IMongoCollection<ToDo> collection,
        ToDo toDo)
        {
            if (string.IsNullOrWhiteSpace(toDo.Id))
            {
                await collection.InsertOneAsync(toDo);
            return Result.Success(toDo);
            }

            var filter = Builders<ToDo>.Filter.Eq(x => x.Id, toDo.Id);

            var update = Builders<ToDo>.Update
                .Set(x => x.Title, toDo.Title)
                .Set(x => x.IsCompleted, toDo.IsCompleted);

            var result = await collection.UpdateOneAsync(filter, update);

        if (result.MatchedCount == 0)
            return Result.Failure<ToDo>(new Error("404", "No upadate"));

            return Result.Success(toDo);
        }

    // ✅ Get all ToDos
    public static async Task<Result<List<ToDo>>> GeAllAsync(
            this IMongoCollection<ToDo> collection,CancellationToken cancellationToken)
        {
            var todos = await collection.Find(_ => true).ToListAsync(cancellationToken);
        
            if (todos == null || !todos.Any())
            {
                return Result.Failure<List<ToDo>>(new Error("404", "ToDo not found"));
            }
        
            return Result.Success(todos);
        }

    // ✅ Get by Id
    public static async Task<Result<ToDo>> GetByIdAsync(
        this IMongoCollection<ToDo> collection,
        string id,
        CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(id, out var objectId))
        {
            return Result.Failure<ToDo>(new Error("400", "Invalid ObjectId format"));
        }

        var filter = Builders<ToDo>.Filter.Eq("_id", objectId);
        var todo = await collection.Find(filter).FirstOrDefaultAsync(cancellationToken);

        return todo is null
            ? Result.Failure<ToDo>(new Error("404", "ToDo not found"))
            : Result.Success(todo);
    }


    // ✅ New: Delete ToDo by Id
    public static async Task<bool> DeleteByIdAsync(
         this IMongoCollection<ToDo> collection,
         string id,
         CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(id, out var objectId))
        {
            throw new ArgumentException("Invalid ObjectId format");
        }

        var filter = Builders<ToDo>.Filter.Eq("_id", objectId);

        var result = await collection.DeleteOneAsync(filter, cancellationToken);

        return result.DeletedCount > 0;
    }


}

