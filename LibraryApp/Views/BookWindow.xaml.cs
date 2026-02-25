using System;
using System.Linq;
using System.Windows;
using LibraryApp.Data;
using LibraryApp.Models;

namespace LibraryApp.Views
{
    public partial class BookWindow : Window
    {
        private LibraryContext _context = new LibraryContext();
        private Book _book;

        public BookWindow(Book? book = null)
        {
            InitializeComponent();

            AuthorComboBox.ItemsSource = _context.Authors.ToList();
            AuthorComboBox.DisplayMemberPath = "LastName";
            AuthorComboBox.SelectedValuePath = "Id";

            GenreComboBox.ItemsSource = _context.Genres.ToList();
            GenreComboBox.DisplayMemberPath = "Name";
            GenreComboBox.SelectedValuePath = "Id";

            if (book != null)
            {
                _book = book;

                TitleTextBox.Text = _book.Title;
                YearTextBox.Text = _book.PublishYear.ToString();
                IsbnTextBox.Text = _book.ISBN;
                QuantityTextBox.Text = _book.QuantityInStock.ToString();

                AuthorComboBox.SelectedValue = _book.AuthorId;
                GenreComboBox.SelectedValue = _book.GenreId;
            }
            else
            {
                _book = new Book();
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TitleTextBox.Text) ||
                AuthorComboBox.SelectedValue == null ||
                GenreComboBox.SelectedValue == null)
            {
                MessageBox.Show("Заполните обязательные поля");
                return;
            }

            try
            {
                _book.Title = TitleTextBox.Text;
                if (!int.TryParse(YearTextBox.Text, out int year))
                {
                    MessageBox.Show("Введите корректный год");
                    return;
                }

                if (!int.TryParse(QuantityTextBox.Text, out int quantity))
                {
                    MessageBox.Show("Введите корректное количество");
                    return;
                }

                _book.PublishYear = year;
                _book.QuantityInStock = quantity;
                _book.ISBN = IsbnTextBox.Text;
                _book.AuthorId = (int)AuthorComboBox.SelectedValue;
                _book.GenreId = (int)GenreComboBox.SelectedValue;

                if (_book.Id == 0)
                    _context.Books.Add(_book);
                else
                    _context.Books.Update(_book);

                _context.SaveChanges();

                DialogResult = true;
                Close();
            }
            catch
            {
                MessageBox.Show("Ошибка ввода данных");
            }
        }
    }
}