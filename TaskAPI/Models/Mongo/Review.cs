using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace SalesAndTasksManagement.API.Models.Mongo
{
    public class Review
    {
        [BsonId]
        public ObjectId Id { get; set; }

        public string ? UserName { get; set; }
        public string ? Comment { get; set; }
    }
}