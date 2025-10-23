using AddressBookUtils.Classes;

namespace AddressBookUtils 
{
    public class AddressBook //in questo file definisco i metodi che saranno utili per l'app
    {
        List<Contact> _addressbook = new();

        public void ShowContacts()
        {
            if (_addressbook.Count == 0)
            {
                Console.WriteLine("La rubrica è vuota");
            }
            else
            {
                foreach (Contact c in _addressbook)
                {
                    Console.WriteLine(c.ToString());
                }
            }   
        }

        public void AddContact(Contact c)
        {
            _addressbook.Add(c);
        }

    }
}
