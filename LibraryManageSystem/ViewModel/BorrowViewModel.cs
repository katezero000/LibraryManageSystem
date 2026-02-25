using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;
using LibraryManageSystem.Model;
using LibraryManageSystem.Service;
using Prism.Commands;

namespace LibraryManageSystem.ViewModel
{
    public class BorrowViewModel : ViewModelBase
    {
        private readonly ILibraryService _libraryService;

        public ObservableCollection<BorrowRecord> BorrowRecords => _libraryService.BorrowRecords;
        public ObservableCollection<Member> Members => _libraryService.Members;

        public ICollectionView SortedBorrowRecords { get; private set; }
        public ICollectionView AvailableBooks { get; private set; }

        private Member _selectedMember;
        public Member SelectedMember
        {
            get { return _selectedMember; }
            set 
            { 
                SetProperty(ref _selectedMember, value); 
                BorrowCommand.RaiseCanExecuteChanged();
            }
        }

        private Book _selectedBook;
        public Book SelectedBook
        {
            get { return _selectedBook; }
            set 
            { 
                SetProperty(ref _selectedBook, value); 
                BorrowCommand.RaiseCanExecuteChanged();
            }
        }

        public DelegateCommand BorrowCommand { get; private set; }

        public BorrowViewModel(ILibraryService libraryService)
        {
            _libraryService = libraryService;
            BorrowCommand = new DelegateCommand(BorrowBook, CanBorrowBook);

            SortedBorrowRecords = new CollectionViewSource { Source = BorrowRecords }.View;
            SortedBorrowRecords.SortDescriptions.Add(new SortDescription("BorrowDate", ListSortDirection.Descending));

            AvailableBooks = new CollectionViewSource { Source = _libraryService.Books }.View;
            AvailableBooks.Filter = book => book is Book b && b.AvailableCopies > 0;

            _libraryService.Books.CollectionChanged += BooksCollectionChanged;
            foreach (var book in _libraryService.Books)
            {
                book.PropertyChanged += BookPropertyChanged;
            }
        }

        private void BooksCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            if (e.NewItems != null)
            {
                foreach (Book book in e.NewItems)
                {
                    book.PropertyChanged += BookPropertyChanged;
                }
            }

            if (e.OldItems != null)
            {
                foreach (Book book in e.OldItems)
                {
                    book.PropertyChanged -= BookPropertyChanged;
                }
            }

            AvailableBooks.Refresh();
        }

        private void BookPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(Book.AvailableCopies))
            {
                AvailableBooks.Refresh();
            }
        }

        private bool CanBorrowBook()
        {
            return SelectedMember != null && SelectedBook != null;
        }

        private void BorrowBook()
        {
            var hasOverdueBooks = _libraryService.BorrowRecords.Any(r => r.MemberId == SelectedMember.Id && r.Status == "Borrowed" && r.DueDate < DateTime.Now);
            if (hasOverdueBooks)
            {
                MessageBox.Show("This member has overdue books. Please return them before borrowing new ones.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var borrowedCount = _libraryService.BorrowRecords.Count(r => r.MemberId == SelectedMember.Id && r.Status == "Borrowed");
            if (borrowedCount >= 5)
            {
                MessageBox.Show("This member has reached the maximum limit of 5 borrowed books.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (_libraryService.BorrowBook(SelectedMember.Id, SelectedBook.Id))
            {
                MessageBox.Show("Book borrowed successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                SelectedMember = null;
                SelectedBook = null;
            }
            else
            {
                MessageBox.Show("Failed to borrow book. Please check Member and Book, and ensure the book is available.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
