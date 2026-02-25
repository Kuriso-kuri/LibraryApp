using System.Linq;
using LibraryApp.Views;
using System.Windows;
using Microsoft.EntityFrameworkCore;
using LibraryApp.Data;
using LibraryApp.Models;

namespace LibraryApp
{
    public partial class MainWindow : Window
    {
        private LibraryContext _context = new LibraryContext();

        public MainWindow()
        {
            InitializeComponent();
            LoadBooks();
            LoadFilters();
        }

        private void LoadBooks()
        {
            BooksDataGrid.ItemsSource = _context.Books
                .Include(b => b.Author)
                .Include(b => b.Genre)
                .ToList();
        }

        private void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            string searchText = SearchTextBox.Text.ToLower();

            BooksDataGrid.ItemsSource = _context.Books
                .Include(b => b.Author)
                .Include(b => b.Genre)
                .Where(b => b.Title.ToLower().Contains(searchText))
                .ToList();
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            var window = new BookWindow();

            if (window.ShowDialog() == true)
                LoadBooks();
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            var selectedBook = BooksDataGrid.SelectedItem as Book;

            if (selectedBook == null)
            {
                MessageBox.Show("Выберите книгу для редактирования");
                return;
            }

            var window = new BookWindow(selectedBook);

            if (window.ShowDialog() == true)
                LoadBooks();
        }

        private void GenresButton_Click(object sender, RoutedEventArgs e)
        {
            var window = new GenresWindow();
            window.ShowDialog();

            LoadFilters();
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            var selectedBook = BooksDataGrid.SelectedItem as Book;

            if (selectedBook == null)
            {
                MessageBox.Show("Выберите книгу для удаления");
                return;
            }

            var result = MessageBox.Show(
                "Удалить выбранную книгу?",
                "Подтверждение",
                MessageBoxButton.YesNo);

            if (result == MessageBoxResult.Yes)
            {
                var bookFromDb = _context.Books.FirstOrDefault(b => b.Id == selectedBook.Id);

                if (bookFromDb != null)
                {
                    _context.Books.Remove(bookFromDb);
                    _context.SaveChanges();
                    LoadBooks();
                }
                else
                {
                    MessageBox.Show("Книга уже была удалена.");
                    LoadBooks();
                }
            }
        }

        private void AuthorsButton_Click(object sender, RoutedEventArgs e)
        {
            var window = new AuthorsWindow();
            window.ShowDialog();

            LoadFilters();
        }

        private void LoadFilters()
        {
            AuthorFilterComboBox.ItemsSource = _context.Authors.ToList();
            AuthorFilterComboBox.DisplayMemberPath = "LastName";
            AuthorFilterComboBox.SelectedValuePath = "Id";

            GenreFilterComboBox.ItemsSource = _context.Genres.ToList();
            GenreFilterComboBox.DisplayMemberPath = "Name";
            GenreFilterComboBox.SelectedValuePath = "Id";
        }

        private void Filter_Changed(object sender, RoutedEventArgs e)
        {
            var query = _context.Books
                .Include(b => b.Author)
                .Include(b => b.Genre)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(SearchTextBox.Text))
            {
                string search = SearchTextBox.Text.ToLower();
                query = query.Where(b => b.Title.ToLower().Contains(search));
            }

            if (AuthorFilterComboBox.SelectedValue != null)
            {
                int authorId = (int)AuthorFilterComboBox.SelectedValue;
                query = query.Where(b => b.AuthorId == authorId);
            }

            if (GenreFilterComboBox.SelectedValue != null)
            {
                int genreId = (int)GenreFilterComboBox.SelectedValue;
                query = query.Where(b => b.GenreId == genreId);
            }

            BooksDataGrid.ItemsSource = query.ToList();
        }

        private void ResetFilters_Click(object sender, RoutedEventArgs e)
        {
            SearchTextBox.Clear();
            AuthorFilterComboBox.SelectedIndex = -1;
            GenreFilterComboBox.SelectedIndex = -1;
            LoadBooks();
        }
    }
}