using DBConnect.API;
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
            DBConnection.StartListning();
        }

        private async Task ShowEmployeAsync()
        {
            var collection = DBConnection.EmployCollection;
            var cursor = await collection.FindAsync(new BsonDocument());
            while (await cursor.MoveNextAsync())
            {
                foreach (var doc in cursor.Current)
                {
                    EmployeCard newCard = new EmployeCard(
                        doc["name"].ToString() ?? "-",
                        doc["age"].ToInt32(),
                        doc["email"].ToString() ?? "-"
                        );

                    EmployeListView.Children.Add(newCard);
                }
            }
        }
    }
}
