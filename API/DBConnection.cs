
using DBConnect.Class;
using DBConnect.Controller;
using DBConnect.View.Cards;
using MongoDB.Bson;
using MongoDB.Driver;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows;

namespace DBConnect.API
{
    internal class MongoDBService
    {
        public static IMongoCollection<Employe> EmployCollection;

        public MongoDBService()
        {
            // Préparer le lien de la connection
            string connectionUri = $"mongodb+srv://redstar:WPA2psk@ynplanner.me086bl.mongodb.net/?retryWrites=true&w=majority&appName=YNPlanner";
            string hometest = $"mongodb+srv://redstar:WPA2psk@tilyinscrits.puoso.mongodb.net/?retryWrites=true&w=majority&appName=TilyInscrits";

            // Choisir la version stable de l'API
            var settings = MongoClientSettings.FromConnectionString(hometest);

            settings.ServerApi = new ServerApi(ServerApiVersion.V1);

            // Créer un nouveau client et se connecter au serveur
            var client = new MongoClient(settings);

            // Récup ou créer la base de données
            var database = client.GetDatabase("YNPLANNER");

            // Cibler une collection
            EmployCollection = database.GetCollection<Employe>("Employe");
        }

        public static async Task StartListning()
        {
            var pipeline = new EmptyPipelineDefinition<ChangeStreamDocument<Employe>>()
            .Match(new BsonDocument {
                { "operationType", new BsonDocument { { "$in", new BsonArray { "insert", "update", "replace", "delete" } } } }
            });

            var options = new ChangeStreamOptions
            {
                FullDocument = ChangeStreamFullDocumentOption.UpdateLookup
            };

            var cursor = await EmployCollection.WatchAsync(pipeline, options);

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

        private static void HandleEmployeInsert(Employe doc)
        {
            Debug.WriteLine("Insert reçu:");
            Debug.WriteLine(doc.ToJson());

            EmployeCard newCard = new EmployeCard(
                        doc.Name ?? "-",
                        doc.FirstName ?? "-",
                        doc.Email ?? "-"
                        );

            var page = MainController.accountPage;

            page.EmployeListView.Children.Add(newCard);
        }
    }

    internal class CRUD
    {
        #region Employe
        public static void NewEmploye(Employe e)
        {
            MongoDBService.EmployCollection.InsertOne(e);
        }
        #endregion
    }
}
