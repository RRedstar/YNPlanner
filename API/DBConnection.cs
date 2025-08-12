
using DBConnect.Controller;
using DBConnect.View.Cards;
using MongoDB.Bson;
using MongoDB.Driver;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows;

namespace DBConnect.API
{
    internal class DBConnection
    {
        public static IMongoCollection<BsonDocument> EmployCollection;
        private static string connectionUri;

        public static async Task Connect(string user="redstar", string password = "WPA2psk")
        {

            // Préparer le lien de la connection
            connectionUri = $"mongodb+srv://{user}:{password}@ynplanner.me086bl.mongodb.net/?retryWrites=true&w=majority&appName=YNPlanner";
            string hometest = $"mongodb+srv://{user}:{password}@tilyinscrits.puoso.mongodb.net/?retryWrites=true&w=majority&appName=TilyInscrits";

            // Choisir la version stable de l'API
            var settings = MongoClientSettings.FromConnectionString(hometest);
            
            settings.ServerApi = new ServerApi(ServerApiVersion.V1);

            // Créer un nouveau client et se connecter au serveur
            var client = new MongoClient(settings);

            // Récup ou créer la base de données
            var database = client.GetDatabase("YNPLANNER");

            // Cibler une collection
            EmployCollection = database.GetCollection<BsonDocument>("Employe");

            #region insert test
            //// Initialiser un document
            //var document = new BsonDocument
            //{
            //    { "name", "Rado" },
            //    { "age", 25 },
            //    { "createdAt", DateTime.UtcNow }
            //};

            //await collection.InsertOneAsync(document);
            //Debug.WriteLine("Document inséré");

            //// Accéder au document
            //var documents = await collection.Find(new BsonDocument()).ToListAsync();
            //foreach (var doc in documents)
            //{
            //    Debug.WriteLine(doc.ToString());
            //}
            #endregion

        }

        public static async Task StartListning()
        {
            var cursor = await EmployCollection.WatchAsync();

            while (await cursor.MoveNextAsync())
            {
                foreach (var change in cursor.Current)
                {
                    switch (change.OperationType)
                    {
                        case ChangeStreamOperationType.Insert:
                            HandleEmployeInsert(change.FullDocument);
                            break;

                        default:
                            break;
                    }
                }
            }
        }

        private static void HandleEmployeInsert(BsonDocument doc)
        {
            Debug.WriteLine("Insert reçu:");
            Debug.WriteLine(doc.ToJson());

            EmployeCard newCard = new EmployeCard(
                        doc["name"].ToString() ?? "-",
                        doc["age"].ToInt32(),
                        doc["email"].ToString() ?? "-"
                        );

            var page = MainController.accountPage;

            page.EmployeListView.Children.Add(newCard);
        }
    }
}
