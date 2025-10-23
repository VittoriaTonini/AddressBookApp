using AddressBookUtils;
using AddressBookUtils.Classes;
using AddressBookUtils.Enums;
using AddressBookUtils.Structs;

namespace AddressBookApp
{
    internal class Program
    {
        static void Main(string[] args)

        {
            AddressBook addressbook = new AddressBook(); //creazione di una variabile di tipo AddressBook

            var dataGenerator = new DataGenerator();
            var data = dataGenerator.Generate(3);

            foreach (var item in data)
            {
                addressbook.AddContact(item);
            }

            bool continua = true;

            while (continua)
            {
                Console.WriteLine("Seleziona 1 per visualizzare i contatti presenti in rubrica, 2 per aggiungere nuovi contatti, 3 per uscire");
                string? choice = Console.ReadLine();

                if (choice == "1")
                {
                    addressbook.ShowContacts();   
                }
                else if (choice == "2")
                {
                    int ContactNum = 0;
                    Console.WriteLine("Quanti contatti vuoi inserire?");
                    
                    ContactNum = Convert.ToInt32(Console.ReadLine());
                    for (int i = 0; i < ContactNum; i++)
                    {
                        Console.WriteLine("Inserisci il nome:");
                        string? name = Console.ReadLine();
                        Console.WriteLine("Inserisci il cognome:");
                        string? surname = Console.ReadLine();
                        Console.WriteLine("Inserisci il numero di telefono:");
                        string? numTel = Console.ReadLine();
                        Console.WriteLine("Inserisci l'email:");
                        string? email = Console.ReadLine();
                        Console.WriteLine("Inserisci la via:");
                        string? street = Console.ReadLine();
                        Console.WriteLine("Inserisci la città:");
                        string? city = Console.ReadLine();
                        Console.WriteLine("Inserisci il CAP:");
                        string? zipcode = Console.ReadLine();
                        Console.WriteLine($"Inserisci il tipo di contatto: {string.Join(", ", Enum.GetNames(typeof(ContactType)))}");
                        Enum.TryParse(typeof(ContactType), Console.ReadLine(), out var result);

                        Address newAddress = new Address { Street = street, City = city, ZipCode = zipcode};
                        Contact newContact = new Contact { Name = name, Surname = surname, Number = numTel, Email = email, Address = newAddress, Type = (ContactType)result! };
                        addressbook.AddContact(newContact);

                        Console.WriteLine("Elenco aggiornato dei contatti:");
                        addressbook.ShowContacts();
                    }
                }
                else if (choice == "3")
                {
                    continua = false;
                }
                else
                {
                    Console.WriteLine("Scelta non valida.");
                }
            }
        }
    }
}
