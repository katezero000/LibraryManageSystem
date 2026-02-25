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
    public class ReturnViewModel : ViewModelBase
    {
        private readonly ILibraryService _libraryService;

        public ObservableCollection<BorrowRecord> BorrowRecords => _libraryService.BorrowRecords;

        public ICollectionView PendingBorrowRecords { get; }

        private string _searchText;
        public string SearchText
        {
            get { return _searchText; }
            set
            {
                if (SetProperty(ref _searchText, value))
                {
                    PendingBorrowRecords.Refresh();
                }
            }
        }

        private int _recordId;
        public int RecordId
        {
            get { return _recordId; }
            set { SetProperty(ref _recordId, value); }
        }

        public DelegateCommand ReturnCommand { get; private set; }
        public DelegateCommand<BorrowRecord> ReturnRecordCommand { get; private set; }
        public DelegateCommand<BorrowRecord> MarkLostCommand { get; private set; }

        public ReturnViewModel(ILibraryService libraryService)
        {
            _libraryService = libraryService;
            ReturnCommand = new DelegateCommand(ReturnBook);
            ReturnRecordCommand = new DelegateCommand<BorrowRecord>(ReturnRecord);
            MarkLostCommand = new DelegateCommand<BorrowRecord>(MarkLost);

            PendingBorrowRecords = new CollectionViewSource { Source = _libraryService.BorrowRecords }.View;
            PendingBorrowRecords.Filter = FilterRecords;

            _libraryService.BorrowRecords.CollectionChanged += BorrowRecordsCollectionChanged;
            foreach (var record in _libraryService.BorrowRecords)
            {
                record.PropertyChanged += BorrowRecordPropertyChanged;
            }
        }

        private bool FilterRecords(object obj)
        {
            if (obj is BorrowRecord record && record.Status == "Borrowed")
            {
                if (string.IsNullOrWhiteSpace(SearchText))
                    return true;

                return record.MemberName.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                       record.BookTitle.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                       record.Id.ToString() == SearchText;
            }
            return false;
        }

        private void BorrowRecordsCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            if (e.NewItems != null)
            {
                foreach (BorrowRecord record in e.NewItems)
                {
                    record.PropertyChanged += BorrowRecordPropertyChanged;
                }
            }

            if (e.OldItems != null)
            {
                foreach (BorrowRecord record in e.OldItems)
                {
                    record.PropertyChanged -= BorrowRecordPropertyChanged;
                }
            }

            PendingBorrowRecords.Refresh();
        }

        private void BorrowRecordPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(BorrowRecord.Status))
            {
                PendingBorrowRecords.Refresh();
            }
        }

        private void ReturnBook()
        {
            var record = _libraryService.BorrowRecords.FirstOrDefault(r => r.Id == RecordId && r.Status == "Borrowed");
            if (record != null)
            {
                ProcessReturn(record);
                RecordId = 0;
            }
            else
            {
                MessageBox.Show("Failed to return book. Please check Record ID.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ReturnRecord(BorrowRecord record)
        {
            if (record != null)
            {
                ProcessReturn(record);
            }
        }

        private void ProcessReturn(BorrowRecord record)
        {
            if (record.DueDate < DateTime.Now)
            {
                var daysOverdue = (DateTime.Now - record.DueDate).Days;
                var fine = daysOverdue * 1.5; // Example fine calculation
                var result = MessageBox.Show($"This book is overdue by {daysOverdue} days. A fine of ${fine:F2} is required.\n\nProceed with return?", "Overdue Book", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (result != MessageBoxResult.Yes)
                {
                    return;
                }
                record.FineAmount = fine;
            }

            if (_libraryService.ReturnBook(record.Id))
            {
                MessageBox.Show("Book returned successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Failed to return book.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void MarkLost(BorrowRecord record)
        {
            if (record != null)
            {
                var result = MessageBox.Show($"Are you sure you want to mark '{record.BookTitle}' as lost? This will decrease the total copies of the book.", "Mark as Lost", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (result == MessageBoxResult.Yes)
                {
                    if (_libraryService.MarkBookLost(record.Id))
                    {
                        MessageBox.Show("Book marked as lost successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        MessageBox.Show("Failed to mark book as lost.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }
    }
}
