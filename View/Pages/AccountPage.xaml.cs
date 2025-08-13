using DBConnect.API;
using DBConnect.Class;
using DBConnect.View.Cards;
using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace DBConnect.View.Pages
{
    /// <summary>
    /// Logique d'interaction pour AccountPage.xaml
    /// </summary>
    public partial class AccountPage : Page
    {
        public AccountPage()
        {
            InitializeComponent();
            DataContext = this;
            
            // Récup la liste des employers
            ShowEmployeAsync();

            // Ecouter la base de données
            MongoDBService.StartListning();
        }

        private async Task ShowEmployeAsync()
        {
            var collection = MongoDBService.EmployCollection;
            var cursor = await collection.FindAsync(new BsonDocument());
            while (await cursor.MoveNextAsync())
            {
                foreach (var doc in cursor.Current)
                {
                    EmployeCard newCard = new EmployeCard(
                        doc.Name.ToString() ?? "-",
                        doc.Role.ToString() ?? "-",
                        doc.Email.ToString() ?? "-"
                        );

                    EmployeListView.Children.Add(newCard);
                }
            }
        }

        private void Enregistrer_Click(object sender, RoutedEventArgs e)
        {
            var emp = new Employe()
            {
                Name = tb_Nom.Text,
                FirstName = tb_Prenom.Text,
                Adress = tb_Adresse.Text,
                Email = tb_Email.Text,
                RIB = double.TryParse(tb_Rib.Text, out var rib) ? rib : 0,
                Role = tb_Role.Text,
                Tel = tb_Rib.Text
            };

            CRUD.NewEmploye(emp);
        }
    }
}
