using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace ReadWriteApp.Pages
{
    /// <summary>
    /// Логика взаимодействия для ListsPage.xaml
    /// </summary>
    public partial class ListsPage : Page
    {
        private bool _isInitialized = false;

        public ListsPage()
        {
            InitializeComponent();
            InitFilters();
        }

        private void InitFilters()
        {
            var statuses = Core.context.BookStatuses.ToList();
            StatusComboBox.ItemsSource = statuses;
            StatusComboBox.DisplayMemberPath = "Status";
            StatusComboBox.SelectedValuePath = "ID";
            if (statuses.Count > 0) StatusComboBox.SelectedIndex = 0;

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
            if (Core.CurrentUser == null) return;

            var query = Core.context.ReadingLists.Where(rl => rl.UserId == Core.CurrentUser.ID);

            if (StatusComboBox.SelectedValue != null)
            {
                int statusId = (int)StatusComboBox.SelectedValue;
                query = query.Where(rl => rl.BookStatusId == statusId);
            }

            string search = SearchTextBox.Text.Trim().ToLower();
            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(rl => rl.Books.BookName.ToLower().Contains(search) ||
                                          rl.Books.Users.Nickname.ToLower().Contains(search));
            }

            if (GenreComboBox.SelectedValue != null && (int)GenreComboBox.SelectedValue != 0)
            {
                int genreId = (int)GenreComboBox.SelectedValue;
                query = query.Where(rl => rl.Books.BooksGenres.Any(bg => bg.GenreId == genreId));
            }

            var resultList = query.ToList();

            if (SortComboBox.SelectedIndex == 1) 
            {
                resultList = resultList.OrderBy(rl => rl.Books.BookName).ToList();
            }
            else if (SortComboBox.SelectedIndex == 2) 
            {
                resultList = resultList.OrderByDescending(rl => rl.Books.BookName).ToList();
            }
            else if (SortComboBox.SelectedIndex == 3) 
            {
                resultList = resultList.OrderByDescending(rl => rl.Books.Reviews.Any() ? rl.Books.Reviews.Average(r => r.Rating) : 0).ToList();
            }
            else if (SortComboBox.SelectedIndex == 4) 
            {
                resultList = resultList.OrderBy(rl => rl.Books.Reviews.Any() ? rl.Books.Reviews.Average(r => r.Rating) : 0).ToList();
            }

            BooksItemsControl.ItemsSource = resultList;
        }

        private void OpenBook_Click(object sender, RoutedEventArgs e)
        {
            int bookId = (int)((Button)sender).Tag;
            var selectedBook = Core.context.Books.FirstOrDefault(b => b.ID == bookId);
            if (selectedBook != null)
            {
                NavigationService.Navigate(new BookPage(selectedBook));
            }
        }

        private void MoveComboBox_Loaded(object sender, RoutedEventArgs e)
        {
            ComboBox cmb = sender as ComboBox;
            if (cmb == null) return;

            cmb.SelectionChanged -= MoveBook_SelectionChanged;

            cmb.ItemsSource = Core.context.BookStatuses.ToList();
            cmb.DisplayMemberPath = "Status";
            cmb.SelectedValuePath = "ID";

            var currentItem = cmb.DataContext as ReadingLists;
            if (currentItem != null)
            {
                cmb.SelectedValue = currentItem.BookStatusId; 
            }

            cmb.SelectionChanged += MoveBook_SelectionChanged;
        }

        private void MoveBook_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ComboBox cmb = sender as ComboBox;
            if (cmb == null || cmb.SelectedValue == null) return;

            var currentItem = cmb.DataContext as ReadingLists;
            if (currentItem != null)
            {
                int newStatusId = (int)cmb.SelectedValue;

                var dbRecord = Core.context.ReadingLists.FirstOrDefault(rl => rl.ID == currentItem.ID);
                if (dbRecord != null)
                {
                    dbRecord.BookStatusId = newStatusId;
                    Core.context.SaveChanges();

                    MessageBox.Show("Книга успешно перемещена!", "Библиотека обновлена", MessageBoxButton.OK, MessageBoxImage.Information);

                    LoadBooks();
                }
            }
        }
    }
}