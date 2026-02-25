using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
    public class MemberManageViewModel : ViewModelBase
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
                    MembersView?.Refresh();
                }
            }
        }

        public ICollectionView MembersView { get; private set; }

        public ObservableCollection<Member> Members => _libraryService.Members;

        public DelegateCommand SearchCommand { get; private set; }
        public DelegateCommand ClearSearchCommand { get; private set; }
        public DelegateCommand AddMemberCommand { get; private set; }
        public DelegateCommand<Member> EditMemberCommand { get; private set; }
        public DelegateCommand<Member> DeleteMemberCommand { get; private set; }
        public DelegateCommand ImportMembersCommand { get; private set; }
        public DelegateCommand ExportMembersCommand { get; private set; }
        public DelegateCommand GenerateRandomMembersCommand { get; private set; }

        public MemberManageViewModel(ILibraryService libraryService)
        {
            _libraryService = libraryService;

            MembersView = new CollectionViewSource { Source = Members }.View;
            MembersView.Filter = FilterMember;

            SearchCommand = new DelegateCommand(ExecuteSearch);
            ClearSearchCommand = new DelegateCommand(ExecuteClearSearch);
            AddMemberCommand = new DelegateCommand(AddMember);
            EditMemberCommand = new DelegateCommand<Member>(EditMember);
            DeleteMemberCommand = new DelegateCommand<Member>(DeleteMember);
            ImportMembersCommand = new DelegateCommand(ImportMembers);
            ExportMembersCommand = new DelegateCommand(ExportMembers);
            GenerateRandomMembersCommand = new DelegateCommand(GenerateRandomMembers);
        }

        private void ExecuteSearch()
        {
            MembersView.Refresh();
        }

        private void ExecuteClearSearch()
        {
            SearchText = string.Empty;
            MembersView.Refresh();
        }

        private bool FilterMember(object obj)
        {
            if (obj is Member member)
            {
                if (string.IsNullOrWhiteSpace(SearchText))
                    return true;

                return (member.Name?.Contains(SearchText, StringComparison.OrdinalIgnoreCase) == true) ||
                       (member.Email?.Contains(SearchText, StringComparison.OrdinalIgnoreCase) == true) ||
                       (member.MemberType?.Contains(SearchText, StringComparison.OrdinalIgnoreCase) == true) ||
                       (member.Phone?.Contains(SearchText, StringComparison.OrdinalIgnoreCase) == true);
            }
            return false;
        }

        private void GenerateRandomMembers()
        {
            var random = new Random();
            var firstNames = new[] { "James", "Mary", "John", "Patricia", "Robert", "Jennifer", "Michael", "Linda", "William", "Elizabeth" };
            var lastNames = new[] { "Smith", "Johnson", "Williams", "Brown", "Jones", "Garcia", "Miller", "Davis", "Rodriguez", "Martinez" };
            var memberTypes = new[] { "Regular", "Premium", "Student" };

            for (int i = 0; i < 10; i++)
            {
                var firstName = firstNames[random.Next(firstNames.Length)];
                var lastName = lastNames[random.Next(lastNames.Length)];
                _libraryService.AddMember(new Member
                {
                    Name = $"{firstName} {lastName}",
                    Phone = $"{random.Next(100, 999)}-{random.Next(100, 999)}-{random.Next(1000, 9999)}",
                    Email = $"{firstName.ToLower()}.{lastName.ToLower()}@example.com",
                    MemberType = memberTypes[random.Next(memberTypes.Length)],
                    JoinDate = DateTime.Now.AddDays(-random.Next(1, 365))
                });
            }
        }

        private void DeleteMember(Member member)
        {
            if (member != null)
            {
                Members.Remove(member);
            }
        }

        private void AddMember()
        {
            var addWindow = new LibraryManageSystem.View.AddMemberWindow();
            addWindow.Owner = Application.Current.MainWindow;
            if (addWindow.ShowDialog() == true)
            {
                _libraryService.AddMember(addWindow.NewMember);
            }
        }

        private void EditMember(Member member)
        {
            if (member != null)
            {
                var editWindow = new LibraryManageSystem.View.AddMemberWindow(member);
                editWindow.Owner = Application.Current.MainWindow;
                if (editWindow.ShowDialog() == true)
                {
                    _libraryService.SaveData();
                    MembersView.Refresh();
                }
            }
        }

        private void ImportMembers()
        {
            var openFileDialog = new OpenFileDialog
            {
                Filter = "CSV Files (*.csv)|*.csv|All Files (*.*)|*.*",
                Title = "Import Members"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                try
                {
                    using (var reader = new StreamReader(openFileDialog.FileName))
                    using (var csv = new CsvReader(reader, System.Globalization.CultureInfo.InvariantCulture))
                    {
                        var records = csv.GetRecords<Member>().ToList();
                        foreach (var record in records)
                        {
                            _libraryService.AddMember(record);
                        }
                    }
                    MessageBox.Show("Members imported successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error importing members: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void ExportMembers()
        {
            var saveFileDialog = new SaveFileDialog
            {
                Filter = "CSV Files (*.csv)|*.csv|All Files (*.*)|*.*",
                Title = "Export Members",
                FileName = "Members.csv"
            };

            if (saveFileDialog.ShowDialog() == true)
            {
                try
                {
                    using (var writer = new StreamWriter(saveFileDialog.FileName))
                    using (var csv = new CsvWriter(writer, System.Globalization.CultureInfo.InvariantCulture))
                    {
                        csv.WriteRecords(Members);
                    }
                    MessageBox.Show("Members exported successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error exporting members: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}
