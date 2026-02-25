using System;
using Prism.Mvvm;

namespace LibraryManageSystem.Model
{
    public class Book : BindableBase
    {
        private int _id;
        public int Id
        {
            get => _id;
            set => SetProperty(ref _id, value);
        }

        private string _title;
        public string Title
        {
            get => _title;
            set => SetProperty(ref _title, value);
        }

        private string _author;
        public string Author
        {
            get => _author;
            set => SetProperty(ref _author, value);
        }

        private string _isbn;
        public string ISBN
        {
            get => _isbn;
            set => SetProperty(ref _isbn, value);
        }

        private string _category;
        public string Category
        {
            get => _category;
            set => SetProperty(ref _category, value);
        }

        private int _totalCopies;
        public int TotalCopies
        {
            get => _totalCopies;
            set => SetProperty(ref _totalCopies, value);
        }

        private int _availableCopies;
        public int AvailableCopies
        {
            get => _availableCopies;
            set => SetProperty(ref _availableCopies, value);
        }

        // For backward compatibility with existing JSON data
        public string Status { get; set; }
    }
}