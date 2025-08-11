
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows;
using MongoDB.Bson;
using MongoDB.Driver;

namespace DBConnect.API
{
    internal class DBConnection
    {
        private static string connectionUri;

        public static async Task Connect(string user="redstar", string password = "WPA2psk")
        {

            // Préparer le lien de la connection
            connectionUri = $"mongodb+srv://{user}:{password}@ynplanner.me086bl.mongodb.net/?retryWrites=true&w=majority&appName=YNPlanner";

            // Choisir la version stable de l'API
            var settings = MongoClientSettings.FromConnectionString(connectionUri);
            
            settings.ServerApi = new ServerApi(ServerApiVersion.V1);

            // Créer un nouveau client et se connecter au serveur
            var client = new MongoClient(settings);

            // Récup ou créer la base de données
            var database = client.GetDatabase("planner");

            // Cibler une collection
            var collection = database.GetCollection<BsonDocument>("Personnel");

            //// Initialiser un document
            //var document = new BsonDocument
            //{
            //    { "name", "Rado" },
            //    { "age", 25 },
            //    { "createdAt", DateTime.UtcNow }
            //};

            //await collection.InsertOneAsync(document);
            //Debug.WriteLine("Document inséré");

            // Accéder au document
            var documents = await collection.Find(new BsonDocument()).ToListAsync();
            foreach (var doc in documents)
            {
                Debug.WriteLine(doc.ToString());
            }

        }
    }
}
