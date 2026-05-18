using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace ReadWriteApp.Pages
{
    /// <summary>
    /// Логика взаимодействия для CatalogPage.xaml
    /// </summary>
    public partial class CatalogPage : Page
    {
        private bool _isInitialized = false;

        public CatalogPage()
        {
            InitializeComponent();
            InitFilters();
        }

        private void InitFilters()
        {
            var genres = Core.context.Genres.ToList();
            genres.Insert(0, new Genres { ID = 0, GenreName = "Все жанры", Description = "" });
            GenreComboBox.ItemsSource = genres;
            GenreComboBox.DisplayMemberPath = "GenreName";
            GenreComboBox.SelectedValuePath = "ID";
            GenreComboBox.SelectedIndex = 0;

            SortComboBox.SelectedIndex = 0;

            _isInitialized = true;
            LoadBooks();
        }

        private void FilterChanged(object sender, object e)
        {
            if (!_isInitialized) return;
            LoadBooks();
        }

        private void LoadBooks()
        {
            var query = Core.context.Books.Where(b => b.IsFrozen == false);

            string search = SearchTextBox.Text.Trim().ToLower();
            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(b => b.BookName.ToLower().Contains(search) ||
                                         b.Users.Nickname.ToLower().Contains(search));
            }

            if (GenreComboBox.SelectedValue != null && (int)GenreComboBox.SelectedValue != 0)
            {
                int genreId = (int)GenreComboBox.SelectedValue;
                query = query.Where(b => b.BooksGenres.Any(bg => bg.GenreId == genreId));
            }

            var resultList = query.ToList();

            if (SortComboBox.SelectedIndex == 1) 
            {
                resultList = resultList.OrderBy(b => b.BookName).ToList();
            }
            else if (SortComboBox.SelectedIndex == 2) 
            {
                resultList = resultList.OrderByDescending(b => b.BookName).ToList();
            }
            else if (SortComboBox.SelectedIndex == 3) 
            {
                resultList = resultList.OrderByDescending(b => b.Reviews.Any() ? b.Reviews.Average(r => r.Rating) : 0).ToList();
            }
            else if (SortComboBox.SelectedIndex == 4) 
            {
                resultList = resultList.OrderBy(b => b.Reviews.Any() ? b.Reviews.Average(r => r.Rating) : 0).ToList();
            }

            BooksItemsControl.ItemsSource = resultList;
        }

        private void OpenBook_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            if (btn != null && btn.Tag != null)
            {
                int bookId = (int)btn.Tag;
                var selectedBook = Core.context.Books.FirstOrDefault(b => b.ID == bookId);

                if (selectedBook != null)
                {
                    NavigationService.Navigate(new BookPage(selectedBook));
                }
            }
        }


        private void AddToListComboBox_Loaded(object sender, RoutedEventArgs e)
        {
            ComboBox cmb = sender as ComboBox;
            if (cmb == null) return;

            cmb.SelectionChanged -= AddToListComboBox_SelectionChanged;

            var statuses = Core.context.BookStatuses.ToList();
            cmb.ItemsSource = statuses;
            cmb.DisplayMemberPath = "Status";
            cmb.SelectedValuePath = "ID";

            var currentBook = cmb.DataContext as Books;
            if (currentBook != null && Core.CurrentUser != null)
            {
                var existingRecord = Core.context.ReadingLists.FirstOrDefault(rl => rl.UserId == Core.CurrentUser.ID && rl.BookId == currentBook.ID);
                if (existingRecord != null)
                {
                    cmb.SelectedValue = existingRecord.BookStatusId; 
                }
            }

            cmb.SelectionChanged += AddToListComboBox_SelectionChanged;
        }

        private void AddToListComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ComboBox cmb = sender as ComboBox;
            if (cmb == null || cmb.SelectedValue == null) return;

            var currentBook = cmb.DataContext as Books;
            if (currentBook != null && Core.CurrentUser != null)
            {
                int newStatusId = (int)cmb.SelectedValue;

                var dbRecord = Core.context.ReadingLists.FirstOrDefault(rl => rl.UserId == Core.CurrentUser.ID && rl.BookId == currentBook.ID);

                if (dbRecord != null)
                {
                    dbRecord.BookStatusId = newStatusId;
                }
                else
                {
                    var newListRecord = new ReadingLists
                    {
                        UserId = Core.CurrentUser.ID,
                        BookId = currentBook.ID,
                        BookStatusId = newStatusId,
                        AddedDate = DateTime.Now
                    };
                    Core.context.ReadingLists.Add(newListRecord);
                }

                Core.context.SaveChanges();
                MessageBox.Show("Книга добавлена в ваш список!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}