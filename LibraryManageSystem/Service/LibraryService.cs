using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text.Json;
using LibraryManageSystem.Model;

namespace LibraryManageSystem.Service
{
    public class LibraryService : ILibraryService
    {
        private const string DataFolder = "Data";
        private const string BooksFile = "Data/books.json";
        private const string MembersFile = "Data/members.json";
        private const string RecordsFile = "Data/records.json";
        private const string UsersFile = "Data/users.json";

        public ObservableCollection<Book> Books { get; private set; } = new ObservableCollection<Book>();
        public ObservableCollection<Member> Members { get; private set; } = new ObservableCollection<Member>();
        public ObservableCollection<BorrowRecord> BorrowRecords { get; private set; } = new ObservableCollection<BorrowRecord>();
        public ObservableCollection<User> Users { get; private set; } = new ObservableCollection<User>();

        public LibraryService()
        {
            LoadData();

            AttachCollectionChangedHandlers(Books);
            AttachCollectionChangedHandlers(Members);
            AttachCollectionChangedHandlers(BorrowRecords);
            AttachCollectionChangedHandlers(Users);
        }

        private void AttachCollectionChangedHandlers<T>(ObservableCollection<T> collection) where T : INotifyPropertyChanged
        {
            collection.CollectionChanged += (s, e) =>
            {
                SaveData();
                if (e.NewItems != null)
                {
                    foreach (INotifyPropertyChanged item in e.NewItems)
                    {
                        item.PropertyChanged += Item_PropertyChanged;
                    }
                }
                if (e.OldItems != null)
                {
                    foreach (INotifyPropertyChanged item in e.OldItems)
                    {
                        item.PropertyChanged -= Item_PropertyChanged;
                    }
                }
            };

            foreach (var item in collection)
            {
                item.PropertyChanged += Item_PropertyChanged;
            }
        }

        private void Item_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            SaveData();
        }

        public void AddBook(Book book)
        {
            book.Id = Books.Count > 0 ? Books.Max(b => b.Id) + 1 : 1;
            Books.Add(book);
        }

        public void AddMember(Member member)
        {
            member.Id = Members.Count > 0 ? Members.Max(m => m.Id) + 1 : 1;
            Members.Add(member);
        }

        public bool BorrowBook(int memberId, int bookId)
        {
            var member = Members.FirstOrDefault(m => m.Id == memberId);
            var book = Books.FirstOrDefault(b => b.Id == bookId);

            if (member == null || book == null || book.AvailableCopies <= 0)
            {
                return false;
            }

            book.AvailableCopies--;

            var record = new BorrowRecord
            {
                Id = BorrowRecords.Count > 0 ? BorrowRecords.Max(r => r.Id) + 1 : 1,
                MemberId = member.Id,
                MemberName = member.Name,
                BookId = book.Id,
                BookTitle = book.Title,
                BorrowDate = DateTime.Now,
                DueDate = DateTime.Now.AddDays(14),
                Status = "Borrowed"
            };

            BorrowRecords.Add(record);
            SaveData();
            return true;
        }

        public bool ReturnBook(int recordId)
        {
            var record = BorrowRecords.FirstOrDefault(r => r.Id == recordId);
            if (record == null || record.Status == "Returned" || record.Status == "Lost")
            {
                return false;
            }

            var book = Books.FirstOrDefault(b => b.Id == record.BookId);
            if (book != null)
            {
                book.AvailableCopies++;
            }

            record.Status = "Returned";
            SaveData();
            return true;
        }

        public bool MarkBookLost(int recordId)
        {
            var record = BorrowRecords.FirstOrDefault(r => r.Id == recordId);
            if (record == null || record.Status == "Returned" || record.Status == "Lost")
            {
                return false;
            }

            var book = Books.FirstOrDefault(b => b.Id == record.BookId);
            if (book != null)
            {
                book.TotalCopies--;
            }

            record.Status = "Lost";
            SaveData();
            return true;
        }

        public void SaveData()
        {
            if (!Directory.Exists(DataFolder))
            {
                Directory.CreateDirectory(DataFolder);
            }

            var options = new JsonSerializerOptions { WriteIndented = true };
            File.WriteAllText(BooksFile, JsonSerializer.Serialize(Books, options));
            File.WriteAllText(MembersFile, JsonSerializer.Serialize(Members, options));
            File.WriteAllText(RecordsFile, JsonSerializer.Serialize(BorrowRecords, options));
            File.WriteAllText(UsersFile, JsonSerializer.Serialize(Users, options));
        }

        private void LoadData()
        {
            if (File.Exists(BooksFile))
            {
                var booksJson = File.ReadAllText(BooksFile);
                var books = JsonSerializer.Deserialize<ObservableCollection<Book>>(booksJson);
                if (books != null)
                {
                    foreach (var book in books)
                    {
                        if (book.TotalCopies == 0 && !string.IsNullOrEmpty(book.Status))
                        {
                            book.TotalCopies = 1;
                            book.AvailableCopies = book.Status == "Available" ? 1 : 0;
                        }
                    }
                    Books = books;
                }
            }

            if (File.Exists(MembersFile))
            {
                var membersJson = File.ReadAllText(MembersFile);
                var members = JsonSerializer.Deserialize<ObservableCollection<Member>>(membersJson);
                if (members != null) Members = members;
            }

            if (File.Exists(RecordsFile))
            {
                var recordsJson = File.ReadAllText(RecordsFile);
                var records = JsonSerializer.Deserialize<ObservableCollection<BorrowRecord>>(recordsJson);
                if (records != null) BorrowRecords = records;
            }

            if (File.Exists(UsersFile))
            {
                var usersJson = File.ReadAllText(UsersFile);
                var users = JsonSerializer.Deserialize<ObservableCollection<User>>(usersJson);
                if (users != null) Users = users;
            }

            if (Users.Count == 0)
            {
                // Create default admin user
                Users.Add(new User { Username = "admin", PasswordHash = "admin", Role = "Admin" });
                SaveData();
            }
        }
    }
}