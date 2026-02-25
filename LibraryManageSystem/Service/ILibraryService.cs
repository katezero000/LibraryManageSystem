using System.Collections.ObjectModel;
using LibraryManageSystem.Model;

namespace LibraryManageSystem.Service
{
    public interface ILibraryService
    {
        ObservableCollection<Book> Books { get; }
        ObservableCollection<Member> Members { get; }
        ObservableCollection<BorrowRecord> BorrowRecords { get; }
        ObservableCollection<User> Users { get; }

        void AddBook(Book book);
        void AddMember(Member member);
        bool BorrowBook(int memberId, int bookId);
        bool ReturnBook(int recordId);
        bool MarkBookLost(int recordId);
        void SaveData();
    }
}