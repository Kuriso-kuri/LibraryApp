using System;
using System.Linq;
using System.Windows;
using LibraryApp.Data;
using LibraryApp.Models;

namespace LibraryApp.Views
{
    public partial class AuthorsWindow : Window
    {
        private LibraryContext _context = new LibraryContext();

        public AuthorsWindow()
        {
            InitializeComponent();
            AuthorsDataGrid.SelectionChanged += AuthorsDataGrid_SelectionChanged;
            LoadAuthors();
        }

        private void LoadAuthors()
        {
            AuthorsDataGrid.ItemsSource = _context.Authors.ToList();
        }

        private void ClearFields()
        {
            FirstNameTextBox.Clear();
            LastNameTextBox.Clear();
            CountryTextBox.Clear();
            BirthDatePicker.SelectedDate = null;
        }

        private void AuthorsDataGrid_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            var selected = AuthorsDataGrid.SelectedItem as Author;

            if (selected != null)
            {
                FirstNameTextBox.Text = selected.FirstName;
                LastNameTextBox.Text = selected.LastName;
                CountryTextBox.Text = selected.Country;
                BirthDatePicker.SelectedDate = selected.BirthDate;
            }
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(FirstNameTextBox.Text) ||
                string.IsNullOrWhiteSpace(LastNameTextBox.Text))
            {
                MessageBox.Show("Введите имя и фамилию");
                return;
            }

            var author = new Author
            {
                FirstName = FirstNameTextBox.Text,
                LastName = LastNameTextBox.Text,
                Country = CountryTextBox.Text,
                BirthDate = BirthDatePicker.SelectedDate ?? DateTime.Now
            };

            _context.Authors.Add(author);
            _context.SaveChanges();

            LoadAuthors();
            ClearFields();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            var selected = AuthorsDataGrid.SelectedItem as Author;

            if (selected == null)
            {
                MessageBox.Show("Выберите автора для изменения");
                return;
            }

            selected.FirstName = FirstNameTextBox.Text;
            selected.LastName = LastNameTextBox.Text;
            selected.Country = CountryTextBox.Text;
            selected.BirthDate = BirthDatePicker.SelectedDate ?? selected.BirthDate;

            _context.SaveChanges();
            LoadAuthors();
            ClearFields();
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            var selected = AuthorsDataGrid.SelectedItem as Author;

            if (selected == null)
            {
                MessageBox.Show("Выберите автора");
                return;
            }

            var result = MessageBox.Show(
                "Удалить автора?",
                "Подтверждение",
                MessageBoxButton.YesNo);

            if (result == MessageBoxResult.Yes)
            {
                _context.Authors.Remove(selected);
                _context.SaveChanges();
                LoadAuthors();
                ClearFields();
            }
        }
    }
}