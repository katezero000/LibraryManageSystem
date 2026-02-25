using System;
using Prism.Mvvm;

namespace LibraryManageSystem.Model
{
    public class BorrowRecord : BindableBase
    {
        private int _id;
        private int _memberId;
        private string _memberName;
        private int _bookId;
        private string _bookTitle;
        private DateTime _borrowDate;
        private DateTime _dueDate;
        private string _status; // "Borrowed", "Returned"

        public int Id
        {
            get => _id;
            set => SetProperty(ref _id, value);
        }

        public int MemberId
        {
            get => _memberId;
            set => SetProperty(ref _memberId, value);
        }

        public string MemberName
        {
            get => _memberName;
            set => SetProperty(ref _memberName, value);
        }

        public int BookId
        {
            get => _bookId;
            set => SetProperty(ref _bookId, value);
        }

        public string BookTitle
        {
            get => _bookTitle;
            set => SetProperty(ref _bookTitle, value);
        }

        public DateTime BorrowDate
        {
            get => _borrowDate;
            set => SetProperty(ref _borrowDate, value);
        }

        public DateTime DueDate
        {
            get => _dueDate;
            set 
            { 
                SetProperty(ref _dueDate, value); 
                RaisePropertyChanged(nameof(IsOverdue));
            }
        }

        public string Status
        {
            get => _status;
            set 
            { 
                SetProperty(ref _status, value); 
                RaisePropertyChanged(nameof(IsOverdue));
            }
        }

        private double _fineAmount;
        public double FineAmount
        {
            get => _fineAmount;
            set => SetProperty(ref _fineAmount, value);
        }

        public bool IsOverdue => Status == "Borrowed" && DueDate < DateTime.Now;
    }
}