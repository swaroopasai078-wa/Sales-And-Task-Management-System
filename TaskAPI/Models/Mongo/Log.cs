using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace SalesAndTasksManagement.API.Models.Mongo
{
    public class Log
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ? Id { get; set; }

        public string ? Message { get; set; }
        public string ? Level { get; set; } // Info, Error

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}