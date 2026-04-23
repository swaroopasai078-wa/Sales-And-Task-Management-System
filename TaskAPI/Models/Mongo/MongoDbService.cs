using MongoDB.Driver;
using SalesAndTasksManagement.API.Models.Mongo;

namespace SalesAndTasksManagement.API.Data
{
    public class MongoDbService
    {
        private readonly IMongoDatabase _db;

        public MongoDbService(IConfiguration config)
        {
            var client = new MongoClient(config["MongoSettings:ConnectionString"]);
            _db = client.GetDatabase(config["MongoSettings:DatabaseName"]);
        }

        public IMongoCollection<Review> Reviews => _db.GetCollection<Review>("Reviews");
        public IMongoCollection<Log> Logs => _db.GetCollection<Log>("Logs");
    }
}