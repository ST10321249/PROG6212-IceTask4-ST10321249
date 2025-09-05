using System;
using System.Globalization;
using System.Linq;
using System.Windows;
using Bookstore_IceTask.Data;
using Bookstore_IceTask.Models;
using Microsoft.EntityFrameworkCore;

namespace Bookstore_IceTask
{
    public partial class MainWindow : Window
    {
        private readonly BookstoreContext _context = new BookstoreContext();

        public MainWindow()
        {
            InitializeComponent();
            RefreshGrid();
            this.Closing += (_, __) => _context.Dispose();
        }


        private void RefreshGrid()
        {
            BooksGrid.ItemsSource = _context.Books.AsNoTracking().OrderBy(b => b.Id).ToList();
        }

        private void AddBook_Click(object sender, RoutedEventArgs e)
        {
            string title = TitleBox.Text?.Trim() ?? "";
            string author = AuthorBox.Text?.Trim() ?? "";
            string priceText = PriceBox.Text?.Trim() ?? "";
            string stockText = StockBox.Text?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(title))
            {
                MessageBox.Show("Title is required."); TitleBox.Focus(); return;
            }
            if (string.IsNullOrWhiteSpace(author))
            {
                MessageBox.Show("Author is required."); AuthorBox.Focus(); return;
            }
            if (!decimal.TryParse(priceText, NumberStyles.Number, CultureInfo.CurrentCulture, out var price) || price < 0)
            {
                MessageBox.Show("Enter a valid non-negative Price."); PriceBox.Focus(); return;
            }
            if (!int.TryParse(stockText, NumberStyles.Integer, CultureInfo.CurrentCulture, out var stock) || stock < 0)
            {
                MessageBox.Show("Enter a valid non-negative Stock."); StockBox.Focus(); return;
            }

            try
            {
                var book = new Book { Title = title, Author = author, Price = price, Stock = stock };
                _context.Books.Add(book);
                _context.SaveChanges();
                TitleBox.Text = AuthorBox.Text = PriceBox.Text = StockBox.Text = "";
                RefreshGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding book: {ex.Message}");
            }
        }

        private void DeleteBook_Click(object sender, RoutedEventArgs e)
        {
            if (BooksGrid.SelectedItem is not Book selected)
            {
                MessageBox.Show("Select a book to delete."); return;
            }

            var confirm = MessageBox.Show($"Delete '{selected.Title}'?", "Confirm", MessageBoxButton.YesNo);
            if (confirm != MessageBoxResult.Yes) return;

            try
            {
                _context.Attach(selected);
                _context.Books.Remove(selected);
                _context.SaveChanges();
                RefreshGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting book: {ex.Message}");
            }
        }
    }
}
