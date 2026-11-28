using System;
using System.Data;
using System.Data.SqlClient;

string connectionString = "Server=localhost;Database=kennesaw_database;Trusted_Connection=True;TrustServerCertificate=True;";

using SqlConnection connection = new(connectionString);

public class Contact {
	//variables
	int indvID;
    string first_name;
    string last_name;
    int phoneID;
    string phone_number;
    string phone_type;
    int address_id;
    string street_address;
    string city;	
    string state_code;
    string zip_code;
    int email_id;
    string email_address;

    public class NewIndividualID {
        // search database for next available indv ID (starting at 1001)
        for (int i=1001; i < 2000; i++) {
			string query = "SELECT individual_id FROM Kennesaw.Individual WHERE individual_id = @indvID";
			using (SqlCommand command = new SqlCommand(query, connection) ) {
				command.Parameters.Add("@indvID").Value = i;
				connection.Open();
				int pullID = (sqlCommand.ExecuteScalar() as int) ?? 0;  // will be null if no row
				connection.Close();
				if (pullID == null) {
					this.indvID = i;
				} else {
					continue;
				}
			}
			           
        }
        
    }

    public class AddToIDTable {
		//adding contact to the individual table
        string query = "INSERT INTO Kennesaw.Individual (individual_id, first_name, last_name) VALUES (@indvID, @firstName, @lastName)";
			
			using (SqlCommand command = new SqlCommand(query, connection) ) {
				command.Parameters.Add("@indvID").Value = this.indvID;
				command.Parameters.Add("@firstName").Value = this.first_name;
				command.Parameters.Add("@lastName").Value = this.last_name;
				connection.Open();
				bool complete = command.ExecuteNonQuery();
				if (complete) {
					Console.WriteLine("Contact Added");
				}
				connection.Close();
			}
    }
    public class AddToPhoneTable {
		//adding phone id
		for (int i=1; i < 20; i++) {
			string query = "SELECT phone_id FROM Kennesaw.PhoneNumber WHERE phone_id = @phoneID";
			using (SqlCommand command = new SqlCommand(query, connection) ) {
				command.Parameters.Add("@phoneID").Value = i;
				connection.Open();
				int pullID = (sqlCommand.ExecuteScalar() as int) ?? 0;  // will be null if no row
				connection.Close();
				if (pullID == null) {
					this.phoneID = i;
				} else {
					continue;
				}
			}
			           
        }
		//adding to phone table using phone id (above) && indiviudual id
        string query = "INSERT INTO Kennesaw.PhoneNumber (phone_id, individual_id, phone_number, phone_type) VALUES (@phoneID, @indvID, @phoneNum, @phoneType)";
			
			using (SqlCommand command = new SqlCommand(query, connection) ) {
				command.Parameters.Add("@phoneID").Value = this.phone_ID;
				command.Parameters.Add("@indvID").Value = this.indvID;
				command.Parameters.Add("@phoneNum").Value = this.phone_number;
				command.Parameters.Add("@phoneType").Value = this.phone_type;
				connection.Open();
				bool complete = command.ExecuteNonQuery();
				if (complete) {
					Console.WriteLine("Phone Added");
				}
				connection.Close();
			}
    }
    public class AddToAddressTable {
		//adding address id
		for (int i=1; i < 20; i++) {
			string query = "SELECT address_id FROM Kennesaw.PhoneNumber WHERE address_id = @addressID";
			using (SqlCommand command = new SqlCommand(query, connection) ) {
				command.Parameters.Add("@addressID").Value = i;
				connection.Open();
				int pullID = (sqlCommand.ExecuteScalar() as int) ?? 0;  // will be null if no row
				connection.Close();
				if (pullID == null) {
					this.address_id = i;
				} else {
					continue;
				}
			}
			           
        }
		//adding to address table using address id (above) && individual id
        string query = "INSERT INTO Kennesaw.Address (address_id, individual_id, street_address, city, state_code, zip_code) VALUES (@addressID, @indvID, @street, @city, @state, @zip)";
			
			using (SqlCommand command = new SqlCommand(query, connection) ) {
				command.Parameters.Add("@addressID").Value = this.address_id;
				command.Parameters.Add("@indvID").Value = this.indvID;
				command.Parameters.Add("@street_address").Value = this.street_address;
				command.Parameters.Add("@city").Value = this.city;
				command.Parameters.Add("@state").Value = this.state;
				command.Parameters.Add("@zip").Value = this.zip;
				connection.Open();
				bool complete = command.ExecuteNonQuery();
				if (complete) {
					Console.WriteLine("Address Added");
				}
				connection.Close();
			}
    }
    public class AddToEmailTable {
		//adding email id
		for (int i=1; i < 20; i++) {
			string query = "SELECT email_id FROM Kennesaw.PhoneNumber WHERE email_id = @emailID";
			using (SqlCommand command = new SqlCommand(query, connection) ) {
				command.Parameters.Add("@emailID").Value = i;
				connection.Open();
				int pullID = (sqlCommand.ExecuteScalar() as int) ?? 0;  // will be null if no row
				connection.Close();
				if (pullID == null) {
					this.email_id = i;
				} else {
					continue;
				}
			}
			           
        }
		//adding to email table using email id (above) && individual id
        string query = "INSERT INTO Kennesaw.EmailAddress (email_id, individual_id, email) VALUES (@emailID, @indvID, @email)";
			
			using (SqlCommand command = new SqlCommand(query, connection) ) {
				command.Parameters.Add("@emailID").Value = this.email_id;
				command.Parameters.Add("@indvID").Value = this.indvID;
				command.Parameters.Add("@email").Value = this.email;
				connection.Open();
				bool complete = command.ExecuteNonQuery();
				if (complete) {
					Console.WriteLine("E-Mail Added");
				}
				connection.Close();
			}
    }
    public class IndividualTableView () {
		//printing the individuals table to the console
		string query = "SELECT individual_id, first_name, last_name FROM Kennesaw.Individual;";
		var List<Contact> tableView = new List<Contact>();
		using (SqlCommand command = new SqlCommand(query, connection) {
			using (SqlDataReader objectReader = command.ExecuteReader())
                {
                    while (objectReader.Read())
                    {    
						Contact tableContact = new Contact();
						tableContact.indvID = int.Parse(objectReader["individual_id"]);
						tableContact.first_name = objectReader["first_name"].ToString();
						tableContact.last_name = ojectReader["last_name"]
						tableView.Add(tableContact);
                    }

                    myConnection.Close();
                }
		}
		foreach (var contact in tableView) {
			Console.WriteLine(string.Format("Individual ID: {0} Name: {1} {2}", contact.indvID, contact.first_name, contact.last_name));
		}
    }
	
	public class PhoneTableView () {
		// printing the phone table to the console 
		string query = "SELECT individual_id, phone_id, phone_number, phone_type FROM Kennesaw.PhoneNumbers;";
		var List<Contact> tableView = new List<Contact>();
		using (SqlCommand command = new SqlCommand(query, connection) {
			using (SqlDataReader objectReader = command.ExecuteReader())
                {
                    while (objectReader.Read())
                    {    
						Contact tableContact = new Contact();
						tableContact.indvID = int.Parse(objectReader["individual_id"]);
						tableContact.phone_id = int.Parse(objectReader["phone_id"]);
						tableContact.phone_number = ojectReader["phone_number"].ToString();
						tableContact.phone_type = objectReader["phone_type"].ToString();
						tableView.Add(tableContact);
                    }

                    myConnection.Close();
                }
		}
		foreach (var contact in tableView) {
			Console.WriteLine(string.Format("Individual ID: {0}; Phone Entry ID: {1}; Phone: {2} ({3})", contact.indvID, contact.phone_id, contact.phone_number, contact.phone_type));
		}
    }
	
	public class AddressTableView () {
		//printing the address table to the console
		string query = "SELECT individual_id, address_id, street_address, city, state_code, zip_code FROM Kennesaw.Address;";
		var List<Contact> tableView = new List<Contact>();
		using (SqlCommand command = new SqlCommand(query, connection) {
			using (SqlDataReader objectReader = command.ExecuteReader())
                {
                    while (objectReader.Read())
                    {    
						Contact tableContact = new Contact();
						tableContact.indvID = int.Parse(objectReader["individual_id"]);
						tableContact.address_id = int.Parse(objectReader["address_id"]);
						tableContact.street_address = objectReader["street_address"].ToString();
						tableContact.city = objectReader["city"].ToString();
						tableContact.state = objectReader["state_code"].ToString();
						tableContact.zip = objectReader["zip_code"].ToString();
						tableView.Add(tableContact);
                    }

                    myConnection.Close();
                }
		}
		foreach (var contact in tableView) {
			Console.WriteLine(string.Format("ID: {0}; Address Entry ID: {1}; Address: {2} {3},{4} {5}", contact.indvID, contact.address_id, contact.street_address, contact.city, contact.state, contact.zip));
		}
    }
	
	public class EmailTableView () {
		//printing the email table to the console
		string query = "SELECT individual_id, email_id, email FROM Kennesaw.Email;";
		var List<Contact> tableView = new List<Contact>();
		using (SqlCommand command = new SqlCommand(query, connection) {
			using (SqlDataReader objectReader = command.ExecuteReader())
                {
                    while (objectReader.Read())
                    {    
						Contact tableContact = new Contact();
						tableContact.indvID = int.Parse(objectReader["individual_id"]);
						tableContact.indvID = int.Parse(objectReader["email_id"]);
						tableContact.email = objectReader["email"].ToString();
						tableView.Add(tableContact);
                    }

                    myConnection.Close();
                }
		}
		foreach (var contact in tableView) {
			Console.WriteLine(string.Format("ID: {0}; E-Mail Entry ID: {1}; E-Mail: {2}", contact.indvID, contact.email_id, contact.email));
		}
    }
	
	public class TableSearch (string searchTerm) {
		//search term
		string search_term = searchTerm
		//printing the results to the console
		var List<Contact> results = new List<Contact>();
		string query = "SELECT * FROM (SELECT i.individual_id, i.first_name, i.last_name, p.phone_number, p.phone_type, a.street_address, a.city, a.state_code, a.zip_code, e.email FROM Kennesaw.Individual AS i INNER JOIN Kennesaw.PhoneNumber AS p ON i.individual_id = p.individual_id INNER JOIN Kennesaw.Address AS a ON i.individual_id = a.individual_id INNER JOIN Kennesaw.EmailAddress AS e ON i.individual_id = e.individual_id) WHERE '@val' IN (i.individual_id, i.first_name, i.last_name, p.phone_number, p.phone_type, a.street_address, a.city, a.state_code, a.zip_code, e.email)";
		//query uses a join and searches all strings from all tables
		using (SqlCommand command = new SqlCommand(query, connection) {
			command.Parameters.Add("@val").Value = search_term;
			using (SqlDataReader objectReader = command.ExecuteReader())
                {
                    while (objectReader.Read())
                    {    
						Contact matchingContact = new Contact();
						matchingContact.indvID = int.Parse(objectReader["i.individual_id"]);
						matchingContact.first_name = objectReader["i.first_name"].ToString();
						matchingContact.last_name = ojectReader["i.last_name"].ToString();
						matchingContact.phone_number = ojectReader["p.phone_number"].ToString();
						matchingContact.phone_type = objectReader["p.phone_type"].ToString();
						matchingContact.street_address = objectReader["a.street_address"].ToString();
						matchingContact.city = objectReader["a.city"].ToString();
						matchingContact.state = objectReader["a.state_code"].ToString();
						matchingContact.zip = objectReader["a.zip_code"].ToString();
						matchingContact.email = objectReader["e.email"].ToString();
						results.Add(matchingContact);
                    }

                    myConnection.Close();
                }
		}
		foreach (var match in results) {
			Console.WriteLine(string.Format("Individual ID: {0} Name: {1} {2}; Phone: {3} ({4}); Address: {5} {6},{7} {8}; E-Mail: {9}", match.indvID, match.first_name, match.last_name, match.phone_number, match.phone_type, match.street_address, match.city, match.state, match.zip, match.email));
		}
	}	
    
    public class EditIDTable {
		//update on individuals table
        string query = "UPDATE Kennesaw.Individual SET first_name = @firstName, last_name = @lastName WHERE individual_id = @indvID";
			
			using (SqlCommand command = new SqlCommand(query, connection) ) {
				command.Parameters.Add("@indvID").Value = this.indvID;
				command.Parameters.Add("@firstName").Value = this.first_name;
				command.Parameters.Add("@lastName").Value = this.last_name;
				connection.Open();
				bool complete = command.ExecuteNonQuery();
				if (complete) {
					Console.WriteLine("Contact Updated");
				}
				connection.Close();
			}
    }
    public class EditPhoneTable {
		//update on the phone table
        string query = "UPDATE Kennesaw.PhoneNumber SET phone_number = @phoneNum, phone_type = @phoneType WHERE individual_id = @indvID AND phone_id = @phoneID";
			
			using (SqlCommand command = new SqlCommand(query, connection) ) {
				command.Parameters.Add("@phoneID").Value = this.phone_ID;
				command.Parameters.Add("@indvID").Value = this.indvID;
				command.Parameters.Add("@phoneNum").Value = this.phone_number;
				command.Parameters.Add("@phoneType").Value = this.phone_type;
				connection.Open();
				bool complete = command.ExecuteNonQuery();
				if (complete) {
					Console.WriteLine("Phone Updated");
				}
				connection.Close();
			}
    }
    public class EditAddressTable {
		//update on the address table
        string query = "UPDATE Kennesaw.Address SET street_address = @street, city = @city, state_code = @state, zip_code = @zip WHERE individual_id = @indvID AND address_id = @addressID";
			
			using (SqlCommand command = new SqlCommand(query, connection) ) {
				command.Parameters.Add("@addressID").Value = this.address_id;
				command.Parameters.Add("@indvID").Value = this.indvID;
				command.Parameters.Add("@street_address").Value = this.street_address;
				command.Parameters.Add("@city").Value = this.city;
				command.Parameters.Add("@state").Value = this.state;
				command.Parameters.Add("@zip").Value = this.zip;
				connection.Open();
				bool complete = command.ExecuteNonQuery();
				if (complete) {
					Console.WriteLine("Address Updated");
				}
				connection.Close();
			}
    }
    public class EditEmailTable {
        //update on the email table
		string query = "UPDATE Kennesaw.EmailAddress SET email = @email WHERE individual_id = @indvID AND email_id = @emailID";
		using (SqlCommand command = new SqlCommand(query, connection) ) {
				command.Parameters.Add("@emailID").Value = this.email_id;
				command.Parameters.Add("@indvID").Value = this.indvID;
				command.Parameters.Add("@email").Value = this.email;
				connection.Open();
				bool complete = command.ExecuteNonQuery();
				if (complete) {
					Console.WriteLine("E-Mail Updated");
				}
				connection.Close();
			}
    }
    public class RemoveContact (int removeID_argument) {
		//delete contact from all tables
        int removeID = removeID_argument;
        string query = "DELETE FROM Kennesaw.EmailAddress WHERE individual_id = @indvID";
		using (SqlCommand command = new SqlCommand(query, connection) ) {
				command.Parameters.Add("@indvID").Value = removeID;
				connection.Open();
				bool complete = command.ExecuteNonQuery();
				if (complete) {
					Console.WriteLine("Deleted Contact from E-Mail Book");
				}
				connection.Close();
			}
		query = "DELETE FROM Kennesaw.Address WHERE individual_id = @indvID";
		using (SqlCommand command = new SqlCommand(query, connection) ) {
				command.Parameters.Add("@indvID").Value = removeID;
				connection.Open();
				bool complete = command.ExecuteNonQuery();
				if (complete) {
					Console.WriteLine("Deleted Contact from Address Book");
				}
				connection.Close();
			}
		query = "DELETE FROM Kennesaw.PhoneNumber WHERE individual_id = @indvID";
		using (SqlCommand command = new SqlCommand(query, connection) ) {
				command.Parameters.Add("@indvID").Value = removeID;
				connection.Open();
				bool complete = command.ExecuteNonQuery();
				if (complete) {
					Console.WriteLine("Deleted Contact from Phone Book");
				}
				connection.Close();
			}
		query = "DELETE FROM Kennesaw.Individual WHERE individual_id = @indvID";
		using (SqlCommand command = new SqlCommand(query, connection) ) {
				command.Parameters.Add("@indvID").Value = removeID;
				connection.Open();
				bool complete = command.ExecuteNonQuery();
				if (complete) {
					Console.WriteLine("Deleted Contact using ID "+removeID);
				}
				connection.Close();
			}
    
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
                    int sub_choice = int.Parse(Console.ReadLine());

                    switch (subchoice) {
                        case 1:
                            IndividualTableView();
                            break;
                        case 2:
                            PhoneTableView();
                            break;
                        case 3: 
                            AddressTableView();
                            break;
                        case 4: 
                            EmailTableView();
                            break;
                        default:
                            Console.WriteLine("Invalid Option");    
                            Console.WriteLine("Select Option: ");
                            subchoice = Console.ReadLine();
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
							Console.WriteLine("Enter Phone ID to Edit");
							editContact.phone_id = int.Parse(Console.ReadLine());
                            Console.WriteLine("Overwrite Phone Number: ");
                            editContact.phone_number = Console.ReadLine();
                            Console.WriteLine("Overwrite Phone Type: ");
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
							Console.WriteLine("1. Edit Name");
							Console.WriteLine("2. Edit Phone");
							Console.WriteLine("3. Edit Address");
							Console.WriteLine("4. Edit E-Mail");							
                            Console.WriteLine("Select Option: ");
                            subchoice = int.Parse(Console.ReadLine());
                            break;
                    break;
                case 4:
                    Console.WriteLine("Remove Contact");
                    Console.WriteLine("Enter ID of contact to remove:");
                    int removeID = int.Parse(Console.ReadLine());
					RemoveContact(removeID);
                    
                    break;
                case 5: 
                    Console.WriteLine("Search Contacts");
                    Console.WriteLine("Enter search query:");
                    string searchQuery = Console.ReadLine();

                    TableQuery(searchQuery);
                    break;
                default: 
                    Console.WriteLine("Invalid Option"); 
					menu();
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
