using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace BookManagment_Aplication
{
    // Main Windows Forms view — handles all UI interactions for the book management app
    public partial class Form1 : Form
    {
        private readonly BookService _service = new BookService();
        private List<Book> _books = new List<Book>();
        // Tracks which book is currently selected in the list (-1 means no selection)
        private int _currentIndex = -1;

        public Form1()
        {
            InitializeComponent();
            SetReadOnly(false);
        }

        private void LoadBooks()
        {
            try
            {
                _books = _service.GetAll();
                lstBooks.Items.Clear();
                foreach (var b in _books)
                    lstBooks.Items.Add($"{b.Title,-30} {b.Author,-20} {b.Genre,-15} {b.Pages}");

                if (_books.Count == 0)
                    MessageBox.Show("No records found in the database.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to connect to MongoDB:\n" + ex.Message);
            }
        }

        private void lstBooks_SelectedIndexChanged(object sender, EventArgs e)
        {
            int i = lstBooks.SelectedIndex;
            if (i < 0 || i >= _books.Count) return;

            _currentIndex = i;
            ShowBook(_books[i]);
        }

        private void ShowBook(Book book)
        {
            txtTitle.Text  = book.Title;
            txtAuthor.Text = book.Author;
            txtGenre.Text  = book.Genre;
            txtYear.Text   = book.Pages;
            SetReadOnly(true); // lock fields — existing record selected
        }

        private void ClearFields()
        {
            txtTitle.Text = txtAuthor.Text = txtGenre.Text = txtYear.Text = string.Empty;
            _currentIndex = -1;
            lstBooks.ClearSelected();
            SetReadOnly(false); // unlock fields — ready for a new record
        }

        private void SetReadOnly(bool value)
        {
            txtTitle.ReadOnly  = value;
            txtAuthor.ReadOnly = value;
            txtGenre.ReadOnly  = value;
            txtYear.ReadOnly   = value;
        }

        private void btnRead_Click(object sender, EventArgs e)
        {
            ClearFields();
            LoadBooks();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (_currentIndex < 0)
            {
                MessageBox.Show("Please select a record from the list.");
                return;
            }
            SetReadOnly(false);
            txtTitle.Focus();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_currentIndex < 0 || string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Please select a record from the list to delete.");
                return;
            }

            var confirm = MessageBox.Show(
                $"Delete \"{txtTitle.Text}\"?",
                "Confirm",
                MessageBoxButtons.YesNo);

            if (confirm != DialogResult.Yes) return;

            try
            {
                _service.Delete(txtTitle.Text);
                ClearFields();
                LoadBooks();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting record:\n" + ex.Message);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Title field is required.");
                return;
            }

            var book = new Book
            {
                Title  = txtTitle.Text.Trim(),
                Author = txtAuthor.Text.Trim(),
                Genre  = txtGenre.Text.Trim(),
                Pages  = txtYear.Text.Trim()
            };

            try
            {
                if (_currentIndex >= 0 && _currentIndex < _books.Count)
                {
                    book.Id = _books[_currentIndex].Id;
                    _service.Update(book);
                }
                else
                {
                    _service.Insert(book);
                }
                ClearFields();
                LoadBooks();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving record:\n" + ex.Message);
            }
        }
    }
}
