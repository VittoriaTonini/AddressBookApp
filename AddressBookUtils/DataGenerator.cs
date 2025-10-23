using AddressBookUtils.Classes;
using AddressBookUtils.Enums;
using AddressBookUtils.Structs;
using Bogus;

namespace AddressBookUtils
{
    public class DataGenerator : Faker<Contact>
    {
        public DataGenerator() 
        {
            RuleFor(c => c.Name, setter => setter.Name.FirstName());
            RuleFor(c => c.Surname, setter => setter.Name.LastName());
            RuleFor(c => c.Number, setter => setter.Phone.PhoneNumber());
            RuleFor(c => c.Email, setter => setter.Internet.Email());
            RuleFor(c => c.Address, setter => new Address() { Street = setter.Address.StreetAddress(), City = setter.Address.City(), ZipCode = setter.Address.ZipCode() });
            RuleFor(c => c.Type, setter => setter.PickRandom(ContactType.Other, ContactType.Home, ContactType.Friend, ContactType.Relative, ContactType.Work));
        }
    }
}
