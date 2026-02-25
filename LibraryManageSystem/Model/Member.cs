using System;
using Prism.Mvvm;

namespace LibraryManageSystem.Model
{
    public class Member : BindableBase
    {
        private int _id;
        public int Id
        {
            get => _id;
            set => SetProperty(ref _id, value);
        }

        private string _name;
        public string Name
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }

        private string _phone;
        public string Phone
        {
            get => _phone;
            set => SetProperty(ref _phone, value);
        }

        private string _email;
        public string Email
        {
            get => _email;
            set => SetProperty(ref _email, value);
        }

        private string _memberType;
        public string MemberType
        {
            get => _memberType;
            set => SetProperty(ref _memberType, value);
        }

        private DateTime _joinDate;
        public DateTime JoinDate
        {
            get => _joinDate;
            set => SetProperty(ref _joinDate, value);
        }
    }
}