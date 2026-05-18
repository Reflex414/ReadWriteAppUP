using System.Windows;
using ReadWriteApp.Pages;

namespace ReadWriteApp
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new AuthPage());
        }

        public void ShowSidebar()
        {
            Sidebar.Visibility = Visibility.Visible;

            var user = Core.CurrentUser;
            if (user != null)
            {
                if (user.IsFrozen == true)
                {
                    FrozenBtn.Visibility = Visibility.Visible; 

                    CatalogBtn.Visibility = Visibility.Collapsed;
                    ListsBtn.Visibility = Visibility.Collapsed;
                    AuthorBtn.Visibility = Visibility.Collapsed;
                    AdminBtn.Visibility = Visibility.Collapsed;

                    MainFrame.Navigate(new ProfilePage());
                }
                else
                {
                    CatalogBtn.Visibility = Visibility.Visible;
                    ListsBtn.Visibility = Visibility.Visible;

                    if (user.RoleId == 2 || user.RoleId == 3) AuthorBtn.Visibility = Visibility.Visible;
                    if (user.RoleId == 3) AdminBtn.Visibility = Visibility.Visible;

                    MainFrame.Navigate(new CatalogPage());
                }
            }
        }

        private void NavCatalog_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new CatalogPage());
        }

        private void NavProfile_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new ProfilePage());
        }

        private void NavLists_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new ListsPage());
        }

        private void NavAuthor_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new AuthorPage());
        }

        private void NavAdmin_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new AdminPage());
        }
    }
}