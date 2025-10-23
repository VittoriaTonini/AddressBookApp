using AddressBookUtils.Enums;
using AddressBookUtils.Structs;
using System.Drawing;

namespace AddressBookUtils.Classes
{
    public class Contact
    {
        public string? Name { get; set; }
        public string? Surname { get; set; }
        public string? Number { get; set; }
        public string? Email { get; set; }
        public Address? Address { get; set; } //struct definita nel file Address.cs
        public ContactType? Type { get; set; } //enum definito nel file Type.cs

        public override string ToString()
        {
            return $"{Name}, {Surname}, {Number}, {Email}, {Address}, {Type}";
        }
    }
}
