using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace ReadWriteApp.Pages
{
    /// <summary>
    /// Логика взаимодействия для AddEditBookPage.xaml
    /// </summary>
    public partial class AddEditBookPage : Page
    {
        private Books _currentBook;

        public AddEditBookPage(Books bookToEdit)
        {
            InitializeComponent();

            _currentBook = bookToEdit;

            if (_currentBook != null)
            {
                PageTitleText.Text = "Редактирование книги";
                BookNameTextBox.Text = _currentBook.BookName;
                ImageUrlTextBox.Text = _currentBook.ImageURL;
                DescriptionTextBox.Text = _currentBook.Description;
                ContentTextBox.Text = _currentBook.Text;
            }
        }

        private void SaveBook_Click(object sender, RoutedEventArgs e)
        {
            string name = BookNameTextBox.Text;
            string desc = DescriptionTextBox.Text;
            string imageUrl = ImageUrlTextBox.Text;
            string text = ContentTextBox.Text;

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(desc) || string.IsNullOrWhiteSpace(text))
            {
                MessageBox.Show("Заполните Название, Описание и Текст книги!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                if (_currentBook == null)
                {
                    var newBook = new Books
                    {
                        BookName = name,
                        Description = desc,
                        ImageURL = string.IsNullOrWhiteSpace(imageUrl) ? "нет обложки" : imageUrl,
                        Text = text,
                        UserId = Core.CurrentUser.ID,
                        IsFrozen = false
                    };

                    Core.context.Books.Add(newBook);
                }
                else
                {
                    _currentBook.BookName = name;
                    _currentBook.Description = desc;
                    _currentBook.ImageURL = string.IsNullOrWhiteSpace(imageUrl) ? "нет обложки" : imageUrl;
                    _currentBook.Text = text;
                }

                Core.context.SaveChanges();
                MessageBox.Show("Книга успешно сохранена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                NavigationService.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}");
            }
        }
        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}