using System;

public class Contact {
    public int indvID;
    public string first_name;
    public string last_name;
    public int phoneID;
    string phone_number;
    string phone_type;
    int address_id;
    string street_address;
    string city;
    string state;
    string zip;
    int email_id;
    string email;

    public class NewIndividualID {
        // search database for next available indv ID (starting at 1001)
        for (int i=1001; i < 2000; i++) {
            if (/*sql query for matching individual ID "i" on the Kennesaw.Individual table*/) {
                continue;
            } else {
                //add it to the current object
                this.indvID = i;
            }
        }
        
    }

    public class AddToIDTable {
        //sql to add contact to Kennesaw.Individual
        this.indvID;
        this.first_name;
        this.last_name;
    }
    public class AddToPhoneTable {
        //sql to add contact to Kennesaw.PhoneNumber
        this.phone_number;
        this.phone_type;
    }
    public class AddToAddressTable {
        //sql to add contact to Kennesaw.IndividualAddress??
        this.street_address;
        this.city;
        this.state;
        this.zip;
    }
    public class AddToEmailTable {
        //sql to add contact to Kennesaw.Email
        this.string email;
    }
    public class TableQuery (string search) {
        string searchQuery = search;
        //sql for query across all tables using join
    }
    
    public class EditIDTable {
        //sql to overwrite variables in Kennesaw.Individual using UPDATE
        this.indvID;
        this.first_name;
        this.last_name;
    }
    public class EditPhoneTable {
        //sql to overwrite variables in Kennesaw.PhoneNumber using UPDATE
        this.phone_number;
        this.phone_type;
    }
    public class EditAddressTable {
        //sql to overwrite variables in Kennesaw.IndividualAddress using UPDATE
        this.street_address;
        this.city;
        this.state;
        this.zip;
    }
    public class EditEmailTable {
        //sql to overwrite variables in Kennesaw.Email using UPDATE
        this.string email;
    }
    public class RemoveContact (int removeID) {
        int indvID = removeID;
        //sql to remove item in ALL tables using indvID as identifier
    
    }
}

public class Program {
    public static void menu () {
        Console.WriteLine("1. Read Contacts");
        Console.WriteLine("2. Add Contact");
        Console.WriteLine("3. Edit Contact");
        Console.WriteLine("4. Remove Contact");
        Console.WriteLine("5. Search Contacts");
        Console.WriteLine("6. Quit");
    }
    public static void Main(string[] args) {

        bool active = true;

        menu();
        Console.WriteLine("Select Option: ");
        int choice = int.Parse(Console.ReadLine());

        while (active) {
            switch (choice) {
                case 1:
                    Console.WriteLine("View which table?");
                    Console.WriteLine("1. Individuals (Names Only)");
                    Console.WriteLine("2. Phone Book");
                    Console.WriteLine("3. Address Book");
                    Console.WriteLine("4. E-Mail Address Book");
                    
                    Console.WriteLine("Select Option: ");
                    int subchoice = int.Parse(Console.ReadLine());

                    switch (subchoice) {
                        case 1:
                            //code for importing individuals table view
                            break;
                        case 2:
                            //code for phone number table view
                            break;
                        case 3: 
                            //code for inmporting address table view
                            break;
                        case 4: 
                            // code fr imporitng email table view
                            break;
                        default:
                            Console.WriteLine("Invalid Option");    
                            Console.WriteLine("Select Option: ");
                            subchoice = int.Parse(Console.ReadLine());
                            break;
                        
                    }
                    break;
                case 2: 
                    Console.WriteLine("New Contact");
                    Contact newContact = new Contact();
                    newContact.NewIndividualID();
                    
                    Console.WriteLine("First Name: ");
                    newContact.first_name = Console.ReadLine();
                    Console.WriteLine("Last Name: ");
                    newContact.last_name = Console.ReadLine();
                    newContact.AddToIDTable();
                    
                    Console.WriteLine("Add Phone Number? Y/N");
                    char phone_choice = Convert.ToChar(Console.ReadLine());
                    if (choice == 'Y') {
                        Console.WriteLine("Phone Number: ");
                        newContact.phone_number = Console.ReadLine();
                        Console.WriteLine("Phone Type: ");
                        newContact.phone_type = Console.ReadLine();

                        newContact.AddToPhoneTable();
                    }
                    else if (choice =='N') {
                        continue;
                    }
                    else {
                        Console.WriteLine("Invalid Option");
                        Console.WriteLine("Add Phone Number? Y/N");
                        phone_choice = Convert.ToChar(Console.ReadLine());
                    }

                    Console.WriteLine("Add Address? Y/N");
                    char add_choice = Convert.ToChar(Console.ReadLine());
                    if (add_choice == 'Y') {
                        Console.WriteLine("Street Address: ");
                        newContact.street_address = Console.ReadLine();
                        Console.WriteLine("City: ");
                        newContact.city = Console.ReadLine();
                        Console.WriteLine("State (AA): ");
                        newContact.state = Console.ReadLine();
                        Console.WriteLine("ZIP: ");
                        newContact.zip = Console.ReadLine();

                        newContact.AddToAddressTable();
                    }
                    else if (add_choice =='N') {
                        continue;
                    }
                    else {
                        Console.WriteLine("Invalid Option");
                        Console.WriteLine("Add Address? Y/N");
                        phone_choice = Convert.ToChar(Console.ReadLine());
                    }

                    Console.WriteLine("Add E-Mail? Y/N");
                    char email_choice = Convert.ToChar(Console.ReadLine());
                    if (email_choice == 'Y') {
                        Console.WriteLine("E-Mail: ");
                        newContact.email = Console.ReadLine();

                        newContact.AddToEmailTable();
                    }
                    else if (choice =='N') {
                        continue;
                    }
                    else {
                        Console.WriteLine("Invalid Option");
                        Console.WriteLine("Add Email? Y/N");
                        phone_choice = Convert.ToChar(Console.ReadLine());
                    }

                    Console.WriteLine("Contact Added");
                                        
                    break;
                case 3:
                    Console.WriteLine("Edit Contact");
                    Console.WriteLine("Enter ID of contact to edit:");
                    int editID = int.Parse(Console.ReadLine());

                    Contact editContact = new Contact();
                    editContact.indvID = editID;

                    Console.WriteLine("Select Option");
                    Console.WriteLine("1. Edit Name");
                    Console.WriteLine("2. Edit Phone");
                    Console.WriteLine("3. Edit Address");
                    Console.WriteLine("4. Edit E-Mail");
                    int subchoice = int.Parse(Console.ReadLine());

                    switch (subchoice) {
                        case 1:
                            Console.WriteLine("Editing Name");
                            Console.WriteLine("First Name: ");
                            editContact.first_name = Console.ReadLine();
                            Console.WriteLine("Last Name: ");
                            editContact.last_name = Console.ReadLine();
                            
                            editContact.EditIDTable();
                            break;
                        case 2:
                            Console.WriteLine("Editing Phone Number");
                            Console.WriteLine("Phone Number: ");
                            editContact.phone_number = Console.ReadLine();
                            Console.WriteLine("Phone Type: ");
                            editContact.phone_type = Console.ReadLine();
    
                            editContact.EditPhoneTable();
                            break;
                        case 3: 
                            Console.WriteLine("Editing Address");
                            Console.WriteLine("Street Address: ");
                            editContact.street_address = Console.ReadLine();
                            Console.WriteLine("City: ");
                            editContact.city = Console.ReadLine();
                            Console.WriteLine("State (AA): ");
                            editContact.state = Console.ReadLine();
                            Console.WriteLine("ZIP: ");
                            editContact.zip = Console.ReadLine();
    
                            editContact.EditAddressTable();
                            break;
                        case 4: 
                            Console.WriteLine("Editing E-Mail");
                            Console.WriteLine("E-Mail: ");
                            editContact.email = Console.ReadLine();
    
                            editContact.EditEmailTable();
                            break;
                        default:
                            Console.WriteLine("Invalid Option");    
                            Console.WriteLine("Select Option: ");
                            subchoice = int.Parse(Console.ReadLine());
                            break;
                    break;
                case 4:
                    Console.WriteLine("Remove Contact");
                    Console.WriteLine("Enter ID of contact to remove:");
                    int removeID = int.Parse(Console.ReadLine());

                    Console.WriteLine("Removed Contact using ID "+removeID);
                    break;
                case 5: 
                    Console.WriteLine("Search Contacts");
                    Console.WriteLine("Enter search query:");
                    string searchQuery = Console.ReadLine();

                    TableQuery(searchQuery);
                    break;
                default: 
                    Console.WriteLine("Invalid Option");    
                    Console.WriteLine("Select Option: ");
                    break;
            }
            menu();
            Console.WriteLine("Select Option: ");
            choice = int.Parse(Console.ReadLine());
            if (choice == 6) {
                Console.WriteLine("Shutting off...");
                active = false;
            }
        }
    }
}
