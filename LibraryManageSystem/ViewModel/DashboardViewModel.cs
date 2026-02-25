using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using LibraryManageSystem.Model;
using LibraryManageSystem.Service;

namespace LibraryManageSystem.ViewModel
{
    public class DashboardViewModel : ViewModelBase
    {
        private readonly ILibraryService _libraryService;

        private int _totalBooks;
        public int TotalBooks
        {
            get => _totalBooks;
            set => SetProperty(ref _totalBooks, value);
        }

        private int _totalMembers;
        public int TotalMembers
        {
            get => _totalMembers;
            set => SetProperty(ref _totalMembers, value);
        }

        private int _booksBorrowed;
        public int BooksBorrowed
        {
            get => _booksBorrowed;
            set => SetProperty(ref _booksBorrowed, value);
        }

        private int _booksAvailable;
        public int BooksAvailable
        {
            get => _booksAvailable;
            set => SetProperty(ref _booksAvailable, value);
        }

        private int _overdueBooks;
        public int OverdueBooks
        {
            get => _overdueBooks;
            set => SetProperty(ref _overdueBooks, value);
        }

        private double _totalFines;
        public double TotalFines
        {
            get => _totalFines;
            set => SetProperty(ref _totalFines, value);
        }

        public DashboardViewModel(ILibraryService libraryService)
        {
            _libraryService = libraryService;

            UpdateStatistics();

            _libraryService.Books.CollectionChanged += OnCollectionChanged;
            _libraryService.Members.CollectionChanged += OnCollectionChanged;
            _libraryService.BorrowRecords.CollectionChanged += OnCollectionChanged;

            foreach (var book in _libraryService.Books)
            {
                book.PropertyChanged += OnItemPropertyChanged;
            }
        }

        private void OnCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            if (e.NewItems != null)
            {
                foreach (var item in e.NewItems)
                {
                    if (item is INotifyPropertyChanged notifyItem)
                    {
                        notifyItem.PropertyChanged += OnItemPropertyChanged;
                    }
                }
            }

            if (e.OldItems != null)
            {
                foreach (var item in e.OldItems)
                {
                    if (item is INotifyPropertyChanged notifyItem)
                    {
                        notifyItem.PropertyChanged -= OnItemPropertyChanged;
                    }
                }
            }

            UpdateStatistics();
        }

        private void OnItemPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            UpdateStatistics();
        }

        private void UpdateStatistics()
        {
            TotalBooks = _libraryService.Books.Sum(b => b.TotalCopies);
            TotalMembers = _libraryService.Members.Count;
            BooksAvailable = _libraryService.Books.Sum(b => b.AvailableCopies);
            BooksBorrowed = TotalBooks - BooksAvailable;
            OverdueBooks = _libraryService.BorrowRecords.Count(r => r.Status == "Borrowed" && r.DueDate < System.DateTime.Now);
            TotalFines = _libraryService.BorrowRecords.Sum(r => r.FineAmount);
        }
    }
}
