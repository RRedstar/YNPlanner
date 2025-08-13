using DBConnect.API;
using DBConnect.Controller;
using DBConnect.View.Pages;
using MaterialDesignThemes.Wpf;
using System.Diagnostics;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;


namespace DBConnect
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            var db = new MongoDBService();

            InitializeComponent();
            this.StateChanged += MainWindow_StateChanged;
            UpdateMaximizeIcon();
        }
        

        private void Btn_Connect(object sender, RoutedEventArgs e)
        {
            
        }

        private void Bdr_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
            {
                this.DragMove();
            }
        }

        #region Window control
        private void Minimize_MouseUp(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton != MouseButton.Left) return;
            SystemCommands.MinimizeWindow(this);
        }

        private void Maximize_MouseUp(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton != MouseButton.Left) return;

            UpdateMaximizeIcon();

            // Utiliser SystemCommands pour un comportement natif complet
            if (this.WindowState == WindowState.Maximized)
            {
                SystemCommands.RestoreWindow(this);
            }
            else
            {
                SystemCommands.MaximizeWindow(this);
            }

        }

        private void Close_MouseUp(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton != MouseButton.Left) return;
            SystemCommands.CloseWindow(this);
        }

        private void MainWindow_StateChanged(object? sender, EventArgs e)
        {
            UpdateMaximizeIcon();
        }

        private void UpdateMaximizeIcon()
        {
            // Vérifier que PackIconKind contient bien ces valeurs dans ta version
            if (MaximizeIcon != null)
            {
                MaximizeIcon.Kind = this.WindowState == WindowState.Maximized
                    ? PackIconKind.WindowRestore   // icône "restaurer"
                    : PackIconKind.WindowMaximize; // icône "maximiser"
            }
        }
        #endregion

        private void Employe_MouseUp(object sender, MouseButtonEventArgs e)
        {
            Debug.WriteLine(MongoDBService.EmployCollection == null);
            MainController.accountPage = MainController.accountPage ?? new AccountPage();
            PagePresenter.Content = MainController.accountPage;
        }

        private void Planning_MouseUp(object sender, MouseButtonEventArgs e)
        {
            MainController.planningPage = MainController.planningPage ?? new PlanningPage();
            PagePresenter.Content = MainController.planningPage;
        }

        private void SaveLocal_MouseUp(object sender, MouseButtonEventArgs e)
        {

        }
    }
}