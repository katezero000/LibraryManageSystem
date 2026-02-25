using System.Windows;
using LibraryManageSystem.Model;

namespace LibraryManageSystem.View
{
    public partial class AddBookWindow : Window
    {
        public Book NewBook { get; private set; }
        private Book _editingBook;

        public AddBookWindow(Book bookToEdit = null)
        {
            InitializeComponent();
            _editingBook = bookToEdit;

            if (_editingBook != null)
            {
                SetResourceReference(Window.TitleProperty, "Lang_EditBook");
                TitleTextBox.Text = _editingBook.Title;
                AuthorTextBox.Text = _editingBook.Author;
                IsbnTextBox.Text = _editingBook.ISBN;
                CategoryComboBox.Text = _editingBook.Category;
                TotalCopiesTextBox.Text = _editingBook.TotalCopies.ToString();
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TitleTextBox.Text) || string.IsNullOrWhiteSpace(AuthorTextBox.Text) || string.IsNullOrWhiteSpace(IsbnTextBox.Text))
            {
                MessageBox.Show("Please fill in all fields.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(TotalCopiesTextBox.Text, out int totalCopies) || totalCopies < 1)
            {
                MessageBox.Show("Please enter a valid number for Total Copies.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (_editingBook != null)
            {
                int diff = totalCopies - _editingBook.TotalCopies;
                if (_editingBook.AvailableCopies + diff < 0)
                {
                    MessageBox.Show("Cannot reduce total copies below currently borrowed copies.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                _editingBook.Title = TitleTextBox.Text;
                _editingBook.Author = AuthorTextBox.Text;
                _editingBook.ISBN = IsbnTextBox.Text;
                _editingBook.Category = (CategoryComboBox.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Content.ToString() ?? "Fiction";
                _editingBook.TotalCopies = totalCopies;
                _editingBook.AvailableCopies += diff;
            }
            else
            {
                NewBook = new Book
                {
                    Title = TitleTextBox.Text,
                    Author = AuthorTextBox.Text,
                    ISBN = IsbnTextBox.Text,
                    Category = (CategoryComboBox.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Content.ToString() ?? "Fiction",
                    TotalCopies = totalCopies,
                    AvailableCopies = totalCopies
                };
            }

            DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}