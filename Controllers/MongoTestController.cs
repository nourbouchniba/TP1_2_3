
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using MongoDB.Driver;

namespace TP2.Controllers
{
    public class MongoTestController : Controller
    {
        private readonly IMongoClient _client;

        public MongoTestController(IMongoClient client)
        {
            _client = client;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                await _client.GetDatabase("admin")
                    .RunCommandAsync<BsonDocument>(
                        new BsonDocument("ping", 1));

                return Content("MongoDB connection successful!");
            }
            catch (Exception ex)
            {
                return Content("MongoDB error: " + ex.Message);
            }
        }
    }
}

