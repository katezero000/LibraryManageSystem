using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Data;
using CsvHelper;
using CsvHelper.Configuration;
using LibraryManageSystem.Model;
using LibraryManageSystem.Service;
using Microsoft.Win32;
using Prism.Commands;

namespace LibraryManageSystem.ViewModel
{
    public class BookManageViewModel : ViewModelBase
    {
        private readonly ILibraryService _libraryService;

        private string _searchText;
        public string SearchText
        {
            get => _searchText;
            set
            {
                if (SetProperty(ref _searchText, value))
                {
                    BooksView?.Refresh();
                }
            }
        }

        public ICollectionView BooksView { get; private set; }

        public ObservableCollection<Book> Books => _libraryService.Books;

        public DelegateCommand SearchCommand { get; private set; }
        public DelegateCommand ClearSearchCommand { get; private set; }
        public DelegateCommand AddBookCommand { get; private set; }
        public DelegateCommand<Book> EditBookCommand { get; private set; }
        public DelegateCommand<Book> DeleteBookCommand { get; private set; }
        public DelegateCommand ImportBooksCommand { get; private set; }
        public DelegateCommand ExportBooksCommand { get; private set; }
        public DelegateCommand GenerateRandomBooksCommand { get; private set; }

        public BookManageViewModel(ILibraryService libraryService)
        {
            _libraryService = libraryService;

            BooksView = new CollectionViewSource { Source = Books }.View;
            BooksView.Filter = FilterBook;

            SearchCommand = new DelegateCommand(ExecuteSearch);
            ClearSearchCommand = new DelegateCommand(ExecuteClearSearch);
            AddBookCommand = new DelegateCommand(AddBook);
            EditBookCommand = new DelegateCommand<Book>(EditBook);
            DeleteBookCommand = new DelegateCommand<Book>(DeleteBook);
            ImportBooksCommand = new DelegateCommand(ImportBooks);
            ExportBooksCommand = new DelegateCommand(ExportBooks);
            GenerateRandomBooksCommand = new DelegateCommand(GenerateRandomBooks);
        }

        private void ExecuteSearch()
        {
            BooksView.Refresh();
        }

        private void ExecuteClearSearch()
        {
            SearchText = string.Empty;
            BooksView.Refresh();
        }

        private bool FilterBook(object obj)
        {
            if (obj is Book book)
            {
                if (string.IsNullOrWhiteSpace(SearchText))
                    return true;

                return (book.Title?.Contains(SearchText, StringComparison.OrdinalIgnoreCase) == true) ||
                       (book.Author?.Contains(SearchText, StringComparison.OrdinalIgnoreCase) == true) ||
                       (book.Category?.Contains(SearchText, StringComparison.OrdinalIgnoreCase) == true) ||
                       (book.ISBN?.Contains(SearchText, StringComparison.OrdinalIgnoreCase) == true);
            }
            return false;
        }

        private void GenerateRandomBooks()
        {
            var random = new Random();
            var authors = new[] { "J.K. Rowling", "George R.R. Martin", "J.R.R. Tolkien", "Stephen King", "Isaac Asimov", "Agatha Christie", "Arthur C. Clarke" };
            var titles = new[] { "The Magic", "A Tale of", "Journey to", "Mystery of", "Secrets of", "The Last", "Chronicles of" };
            var nouns = new[] { "Ring", "Dragon", "Star", "Sword", "Kingdom", "Empire", "Galaxy" };
            var categories = new[] { "Fiction", "Non-Fiction", "Science", "History", "Technology" };

            for (int i = 0; i < 10; i++)
            {
                int copies = random.Next(1, 6);
                _libraryService.AddBook(new Book
                {
                    Title = $"{titles[random.Next(titles.Length)]} {nouns[random.Next(nouns.Length)]}",
                    Author = authors[random.Next(authors.Length)],
                    Category = categories[random.Next(categories.Length)],
                    ISBN = $"{random.Next(100, 999)}-{random.Next(100000000, 999999999)}",
                    TotalCopies = copies,
                    AvailableCopies = copies
                });
            }
        }

        private void DeleteBook(Book book)
        {
            if (book != null)
            {
                Books.Remove(book);
            }
        }

        private void AddBook()
        {
            var addWindow = new LibraryManageSystem.View.AddBookWindow();
            addWindow.Owner = Application.Current.MainWindow;
            if (addWindow.ShowDialog() == true)
            {
                _libraryService.AddBook(addWindow.NewBook);
            }
        }

        private void EditBook(Book book)
        {
            if (book != null)
            {
                var editWindow = new LibraryManageSystem.View.AddBookWindow(book);
                editWindow.Owner = Application.Current.MainWindow;
                if (editWindow.ShowDialog() == true)
                {
                    // The book properties are updated in the window, just save data
                    _libraryService.SaveData();
                    BooksView.Refresh();
                }
            }
        }

        private void ImportBooks()
        {
            var openFileDialog = new OpenFileDialog
            {
                Filter = "CSV Files (*.csv)|*.csv|All Files (*.*)|*.*",
                Title = "Import Books"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                try
                {
                    using (var reader = new StreamReader(openFileDialog.FileName))
                    using (var csv = new CsvReader(reader, System.Globalization.CultureInfo.InvariantCulture))
                    {
                        var records = csv.GetRecords<Book>().ToList();
                        foreach (var record in records)
                        {
                            _libraryService.AddBook(record);
                        }
                    }
                    MessageBox.Show("Books imported successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error importing books: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void ExportBooks()
        {
            var saveFileDialog = new SaveFileDialog
            {
                Filter = "CSV Files (*.csv)|*.csv|All Files (*.*)|*.*",
                Title = "Export Books",
                FileName = "Books.csv"
            };

            if (saveFileDialog.ShowDialog() == true)
            {
                try
                {
                    using (var writer = new StreamWriter(saveFileDialog.FileName))
                    using (var csv = new CsvWriter(writer, System.Globalization.CultureInfo.InvariantCulture))
                    {
                        csv.WriteRecords(Books);
                    }
                    MessageBox.Show("Books exported successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error exporting books: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}
