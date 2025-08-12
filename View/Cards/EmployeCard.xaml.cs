using System;
using System.Collections.Generic;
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

namespace DBConnect.View.Cards
{
    /// <summary>
    /// Logique d'interaction pour EmployeCard.xaml
    /// </summary>
    public partial class EmployeCard : UserControl
    {
        public string Nom { get; set; }
        public int Age { get; set; }
        public string Email { get; set; }
        public EmployeCard(string nom, int age, string email)
        {
            InitializeComponent();
            DataContext = this;
            Nom = nom;
            Age = age;
            Email = email;
        }
    }
}
