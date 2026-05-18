using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace ReadWriteApp.Pages
{
    /// <summary>
    /// Логика взаимодействия для ReadBookPage.xaml
    /// </summary>
    public partial class ReadBookPage : Page
    {
        public ReadBookPage(Books bookToRead)
        {
            InitializeComponent();

            if (bookToRead != null)
            {
                BookTitleText.Text = bookToRead.BookName;
                BookContentText.Text = bookToRead.Text; 
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}