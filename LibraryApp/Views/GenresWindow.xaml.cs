using System.Linq;
using System.Windows;
using LibraryApp.Data;
using LibraryApp.Models;

namespace LibraryApp.Views
{
    public partial class GenresWindow : Window
    {
        private LibraryContext _context = new LibraryContext();

        public GenresWindow()
        {
            InitializeComponent();
            GenresDataGrid.SelectionChanged += GenresDataGrid_SelectionChanged;
            LoadGenres();
        }

        private void LoadGenres()
        {
            GenresDataGrid.ItemsSource = _context.Genres.ToList();
        }

        private void ClearFields()
        {
            NameTextBox.Clear();
            DescriptionTextBox.Clear();
        }

        private void GenresDataGrid_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            var selected = GenresDataGrid.SelectedItem as Genre;

            if (selected != null)
            {
                NameTextBox.Text = selected.Name;
                DescriptionTextBox.Text = selected.Description;
            }
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameTextBox.Text))
            {
                MessageBox.Show("Введите название жанра");
                return;
            }

            var genre = new Genre
            {
                Name = NameTextBox.Text,
                Description = DescriptionTextBox.Text
            };

            _context.Genres.Add(genre);
            _context.SaveChanges();
            LoadGenres();
            ClearFields();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            var selected = GenresDataGrid.SelectedItem as Genre;

            if (selected == null)
            {
                MessageBox.Show("Выберите жанр для изменения");
                return;
            }

            selected.Name = NameTextBox.Text;
            selected.Description = DescriptionTextBox.Text;

            _context.SaveChanges();
            LoadGenres();
            ClearFields();
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            var selected = GenresDataGrid.SelectedItem as Genre;

            if (selected == null)
            {
                MessageBox.Show("Выберите жанр");
                return;
            }

            var result = MessageBox.Show(
                "Удалить жанр?",
                "Подтверждение",
                MessageBoxButton.YesNo);

            if (result == MessageBoxResult.Yes)
            {
                _context.Genres.Remove(selected);
                _context.SaveChanges();
                LoadGenres();
                ClearFields();
            }
        }
    }
}
