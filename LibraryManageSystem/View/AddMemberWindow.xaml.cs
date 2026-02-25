using System;
using System.Windows;
using LibraryManageSystem.Model;

namespace LibraryManageSystem.View
{
    public partial class AddMemberWindow : Window
    {
        public Member NewMember { get; private set; }
        private Member _editingMember;

        public AddMemberWindow(Member memberToEdit = null)
        {
            InitializeComponent();
            _editingMember = memberToEdit;

            if (_editingMember != null)
            {
                SetResourceReference(Window.TitleProperty, "Lang_EditMember");
                NameTextBox.Text = _editingMember.Name;
                PhoneTextBox.Text = _editingMember.Phone;
                EmailTextBox.Text = _editingMember.Email;
                MemberTypeComboBox.Text = _editingMember.MemberType;
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameTextBox.Text) || string.IsNullOrWhiteSpace(PhoneTextBox.Text) || string.IsNullOrWhiteSpace(EmailTextBox.Text))
            {
                MessageBox.Show("Please fill in all fields.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (_editingMember != null)
            {
                _editingMember.Name = NameTextBox.Text;
                _editingMember.Phone = PhoneTextBox.Text;
                _editingMember.Email = EmailTextBox.Text;
                _editingMember.MemberType = (MemberTypeComboBox.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Content.ToString() ?? "Regular";
            }
            else
            {
                NewMember = new Member
                {
                    Name = NameTextBox.Text,
                    Phone = PhoneTextBox.Text,
                    Email = EmailTextBox.Text,
                    MemberType = (MemberTypeComboBox.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Content.ToString() ?? "Regular",
                    JoinDate = DateTime.Now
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