using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace ReadWriteApp.Pages
{
    /// <summary>
    /// Логика взаимодействия для AuthorPage.xaml
    /// </summary>
    public partial class AuthorPage : Page
    {
        public AuthorPage()
        {
            InitializeComponent();
            LoadAuthorBooks();
        }

        private void LoadAuthorBooks()
        {
            int currentUserId = Core.CurrentUser.ID;
            var myBooks = Core.context.Books.Where(b => b.UserId == currentUserId).ToList();
            AuthorBooksList.ItemsSource = myBooks;
        }

        private void AddBook_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddEditBookPage(null));
        }

        private void EditBook_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            if (btn != null)
            {
                int bookId = (int)btn.Tag;
                var selectedBook = Core.context.Books.FirstOrDefault(b => b.ID == bookId);

                if (selectedBook != null)
                {
                    NavigationService.Navigate(new AddEditBookPage(selectedBook));
                }
            }
        }

        private void AppealFreeze_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            if (btn != null)
            {
                int bookId = (int)btn.Tag;

                bool alreadyApplied = Core.context.UnfreezeApplications
                    .Any(a => a.UserId == Core.CurrentUser.ID && a.TargetTypeId == 2 && a.TargetBookId == bookId && a.Status == "Pending");

                if (alreadyApplied)
                {
                    MessageBox.Show("Вы уже подали заявку на разморозку этой книги.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                var request = new UnfreezeApplications
                {
                    UserId = Core.CurrentUser.ID,
                    TargetTypeId = 2,
                    TargetBookId = bookId,
                    Reason = "Прошу разморозить мою книгу, нарушения устранены.",
                    ApplicationDate = DateTime.Now,
                    Status = "Pending"
                };

                Core.context.UnfreezeApplications.Add(request);
                Core.context.SaveChanges();

                MessageBox.Show("Заявка на разморозку книги отправлена администратору.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}