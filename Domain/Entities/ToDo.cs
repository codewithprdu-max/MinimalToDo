using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;
namespace Domain.Entities
{
    public class ToDo
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = default!;

        public string Title { get; set; } = default!;
        public bool IsCompleted { get; set; }
    }
}
