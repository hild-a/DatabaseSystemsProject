using System;
using System.Collections.Generic;
using System.Data;
using System.Configuration;
using Microsoft.Data.SqlClient;

public class Contact
{
    //variables
    public int indvID;
    public string first_name;
    public string last_name;
    public int phone_id;
    public string phone_number;
    public string phone_type;
    public int address_id;
    public string street_address;
    public string city;
    public string state_code;
    public string zip_code;
    public int email_id;
    public string email_address;

    //connection string
    private static readonly string connectionString = "Server=localhost\\SQLEXPRESS;Database=PhoneBookDB;Trusted_Connection=True;TrustServerCertificate=True;";
    public void NewIndividualID()
    {

        using SqlConnection connection = new(connectionString);
        {
            // search database for next available indv ID (starting at 1001)
            for (int i = 1001; i < 2000; i++)
            {
                string query = "SELECT individual_id FROM Kennesaw.Individual WHERE individual_id = @indvID";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@indvID", i);
                    connection.Open();
                    int pullID = Convert.ToInt32(command.ExecuteScalar());  // will be null if no row
                    connection.Close();
                    if (pullID == i)
                    {
                        continue;
                    }
                    else
                    {
                        this.indvID = i;
                    }
                }

            }

        }
    }

    public void AddToIDTable()
    {

        using SqlConnection connection = new(connectionString);
        string query = @" INSERT INTO Kennesaw.Individual (first_name, last_name) VALUES (@firstName, @lastName); SELECT CAST(SCOPE_IDENTITY() AS INT);";

        using SqlCommand command = new(query, connection);
        command.Parameters.AddWithValue("@firstName", this.first_name);
        command.Parameters.AddWithValue("@lastName", this.last_name);

        connection.Open();
        int newId = Convert.ToInt32(command.ExecuteScalar());
        connection.Close();

        if (newId > 0)
        {
            this.indvID = newId;
            Console.WriteLine($"Contact Added (ID: {this.indvID})");
        }
    }
    public void AddToPhoneTable()
    {
        using SqlConnection connection = new(connectionString);
        string query = @" INSERT INTO Kennesaw.PhoneNumber (individual_id, phone_number, phone_type) VALUES (@indvID, @phoneNum, @phoneType);";

        using SqlCommand command = new(query, connection);
        command.Parameters.AddWithValue("@indvID", this.indvID);
        command.Parameters.AddWithValue("@phoneNum", this.phone_number);
        command.Parameters.AddWithValue("@phoneType", this.phone_type);

        connection.Open();
        int rows = command.ExecuteNonQuery();
        if (rows > 0)
        {
            Console.WriteLine("Phone Number Added");
        }
    }

    public void AddToAddressTable()
    {
        using SqlConnection connection = new(connectionString);
        connection.Open();
        using SqlTransaction transaction = connection.BeginTransaction();

        try
        {
            //Insert into Kennesaw.Address and get the generated address_id
            string insertAddressQuery = @" INSERT INTO Kennesaw.Address (street_address, city, state_code, zip_code) VALUES (@street, @city, @state, @zip); SELECT CAST(SCOPE_IDENTITY() AS INT);";

            int newAddressId;
            using (SqlCommand addressCmd = new(insertAddressQuery, connection, transaction))
            {
                addressCmd.Parameters.AddWithValue("@street", this.street_address ?? "");
                addressCmd.Parameters.AddWithValue("@city", this.city ?? "");
                addressCmd.Parameters.AddWithValue("@state", (this.state_code ?? "").Trim().ToUpper());
                addressCmd.Parameters.AddWithValue("@zip", (this.zip_code ?? "").Trim());

                newAddressId = Convert.ToInt32(addressCmd.ExecuteScalar());
            }

            //Link the individual and the new address in Kennesaw.IndividualAddress
            string linkQuery = @" INSERT INTO Kennesaw.IndividualAddress (individual_id, address_id) VALUES (@indvID, @addressID);";

            using (SqlCommand linkCmd = new(linkQuery, connection, transaction))
            {
                linkCmd.Parameters.AddWithValue("@indvID", this.indvID);
                linkCmd.Parameters.AddWithValue("@addressID", newAddressId);
                linkCmd.ExecuteNonQuery();
            }

            transaction.Commit();
            this.address_id = newAddressId;
            Console.WriteLine("Address Added");
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public void AddToEmailTable()
    {
        using SqlConnection connection = new(connectionString);
        string query = @" INSERT INTO Kennesaw.EmailAddress (individual_id, email) VALUES (@indvID, @email);";

        using SqlCommand command = new(query, connection);
        command.Parameters.AddWithValue("@indvID", this.indvID);
        command.Parameters.AddWithValue("@email", this.email_address);

        connection.Open();
        int rows = command.ExecuteNonQuery();
        if (rows > 0)
        {
            Console.WriteLine("E-Mail Added");
        }
    }


    public void EditIDTable()
    {
        using SqlConnection connection = new(connectionString);
        string query = @" UPDATE Kennesaw.Individual SET first_name = @firstName, last_name = @lastName WHERE individual_id = @indvID;";

        using SqlCommand command = new(query, connection);
        command.Parameters.AddWithValue("@indvID", this.indvID);
        command.Parameters.AddWithValue("@firstName", this.first_name);
        command.Parameters.AddWithValue("@lastName", this.last_name);

        connection.Open();
        int rows = command.ExecuteNonQuery();
        if (rows > 0)
        {
            Console.WriteLine("Contact Updated");
        }
    }

    public void EditPhoneTable()
    {
        using SqlConnection connection = new(connectionString);
        string query = @" UPDATE Kennesaw.PhoneNumber SET phone_number = @phoneNum, phone_type = @phoneTypeWHERE individual_id = @indvID AND phone_id = @phoneID;";

        using SqlCommand command = new(query, connection);
        command.Parameters.AddWithValue("@phoneID", this.phone_id);
        command.Parameters.AddWithValue("@indvID", this.indvID);
        command.Parameters.AddWithValue("@phoneNum", this.phone_number);
        command.Parameters.AddWithValue("@phoneType", this.phone_type);

        connection.Open();
        int rows = command.ExecuteNonQuery();
        if (rows > 0)
        {
            Console.WriteLine("Phone Updated");
        }
    }

    public void EditAddressTable()
    {
        using SqlConnection connection = new(connectionString);
        string query = @" UPDATE Kennesaw.IndividualAddress
        SET street_address = @street, city = @city, state_code = @state, zip_code = @zip
        WHERE individual_id = @indvID AND address_id = @addressID;";

        using SqlCommand command = new(query, connection);
        command.Parameters.AddWithValue("@addressID", this.address_id);
        command.Parameters.AddWithValue("@indvID", this.indvID);
        command.Parameters.AddWithValue("@street", this.street_address);
        command.Parameters.AddWithValue("@city", this.city);
        command.Parameters.AddWithValue("@state", this.state_code);
        command.Parameters.AddWithValue("@zip", this.zip_code);

        connection.Open();
        int rows = command.ExecuteNonQuery();
        if (rows > 0)
        {
            Console.WriteLine("Address Updated");
        }
    }

    public void EditEmailTable()
    {
        using SqlConnection connection = new(connectionString);
        string query = @" UPDATE Kennesaw.EmailAddress SET email = @email WHERE individual_id = @indvID AND email_id = @emailID;";

        using SqlCommand command = new(query, connection);
        command.Parameters.AddWithValue("@emailID", this.email_id);
        command.Parameters.AddWithValue("@indvID", this.indvID);
        command.Parameters.AddWithValue("@email", this.email_address);

        connection.Open();
        int rows = command.ExecuteNonQuery();
        if (rows > 0)
        {
            Console.WriteLine("E-Mail Updated");
        }
    }

}

public class Program
{
    //connection string
    private static readonly string connectionString = "Server=localhost\\SQLEXPRESS;Database=PhoneBookDB;Trusted_Connection=True;TrustServerCertificate=True;";

    private static void VerifyDatabaseConnection()
    {
        try
        {
            using SqlConnection connection = new(connectionString);
            connection.Open();

            using SqlCommand command = new("SELECT DB_NAME();", connection);
            object? currentDb = command.ExecuteScalar();

            Console.WriteLine($"Connected to SQL Server database: {currentDb}");
        }
        catch (SqlException ex)
        {
            Console.WriteLine($"Database connection failed: {ex.Message}");
            Environment.Exit(1);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unexpected error while connecting: {ex.Message}");
            Environment.Exit(1);
        }
    }
    public static void IndividualTableView()
    {
        List<Contact> tableView = new List<Contact>();
        using SqlConnection connection = new(connectionString);
        {
            //printing the individuals table to the console
            string query = "SELECT individual_id, first_name, last_name FROM Kennesaw.Individual;";

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                connection.Open();
                using (SqlDataReader objectReader = command.ExecuteReader())
                {
                    while (objectReader.Read())
                    {
                        Contact tableContact = new Contact();
                        tableContact.indvID = Convert.ToInt32(objectReader["individual_id"]);
                        tableContact.first_name = objectReader["first_name"].ToString();
                        tableContact.last_name = objectReader["last_name"].ToString();
                        tableView.Add(tableContact);
                    }

                    connection.Close();
                }
            }

            foreach (var contact in tableView)
            {
                Console.WriteLine(string.Format("Individual ID: {0} Name: {1} {2}", contact.indvID, contact.first_name, contact.last_name));
            }
        }
    }
    public static void PhoneTableView()
    {

        using SqlConnection connection = new(connectionString);
        {
            // printing the phone table to the console 
            string query = "SELECT individual_id, phone_id, phone_number, phone_type FROM Kennesaw.PhoneNumber;";
            List<Contact> tableView = new List<Contact>();
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                connection.Open();
                using (SqlDataReader objectReader = command.ExecuteReader())
                {
                    while (objectReader.Read())
                    {
                        Contact tableContact = new Contact();
                        tableContact.indvID = Convert.ToInt32(objectReader["individual_id"]);
                        tableContact.phone_id = Convert.ToInt32(objectReader["phone_id"]);
                        tableContact.phone_number = objectReader["phone_number"].ToString();
                        tableContact.phone_type = objectReader["phone_type"].ToString();
                        tableView.Add(tableContact);
                    }

                    connection.Close();
                }
            }
            foreach (var contact in tableView)
            {
                Console.WriteLine(string.Format("Individual ID: {0}; Phone Entry ID: {1}; Phone: {2} ({3})", contact.indvID, contact.phone_id, contact.phone_number, contact.phone_type));
            }
        }
    }
    public static void AddressTableView()
    {

        using SqlConnection connection = new(connectionString);
        {
            //printing the address table to the console
            string query = "SELECT individual_id, address_id, street_address, city, state_code, zip_code FROM Kennesaw.Address;";
            List<Contact> tableView = new List<Contact>();
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                connection.Open();
                using (SqlDataReader objectReader = command.ExecuteReader())
                {
                    while (objectReader.Read())
                    {
                        Contact tableContact = new Contact();
                        tableContact.indvID = Convert.ToInt32(objectReader["individual_id"]);
                        tableContact.address_id = Convert.ToInt32(objectReader["address_id"]);
                        tableContact.street_address = objectReader["street_address"].ToString();
                        tableContact.city = objectReader["city"].ToString();
                        tableContact.state_code = objectReader["state_code"].ToString();
                        tableContact.zip_code = objectReader["zip_code"].ToString();
                        tableView.Add(tableContact);
                    }

                    connection.Close();
                }
            }
            foreach (var contact in tableView)
            {
                Console.WriteLine(string.Format("ID: {0}; Address Entry ID: {1}; Address: {2} {3},{4} {5}", contact.indvID, contact.address_id, contact.street_address, contact.city, contact.state_code, contact.zip_code));
            }
        }
    }
    public static void EmailTableView()
    {

        using SqlConnection connection = new(connectionString);
        {
            //printing the email table to the console
            string query = "SELECT individual_id, email_id, email FROM Kennesaw.Email;";
            List<Contact> tableView = new List<Contact>();
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                connection.Open();
                using (SqlDataReader objectReader = command.ExecuteReader())
                {
                    while (objectReader.Read())
                    {
                        Contact tableContact = new Contact();
                        tableContact.indvID = Convert.ToInt32(objectReader["individual_id"]);
                        tableContact.indvID = Convert.ToInt32(objectReader["email_id"]);
                        tableContact.email_address = objectReader["email"].ToString();
                        tableView.Add(tableContact);
                    }

                    connection.Close();
                }
            }
            foreach (var contact in tableView)
            {
                Console.WriteLine(string.Format("ID: {0}; E-Mail Entry ID: {1}; E-Mail: {2}", contact.indvID, contact.email_id, contact.email_address));
            }
        }
    }

    public static void RemoveContact(int removeID_argument)
    {

        using SqlConnection connection = new(connectionString);
        {
            //delete contact from all tables
            int removeID = removeID_argument;
            string query = "DELETE FROM Kennesaw.EmailAddress WHERE individual_id = @indvID";
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@indvID", removeID);
                connection.Open();
                int rows = command.ExecuteNonQuery();
                bool complete = rows > 0;
                if (complete)
                {
                    Console.WriteLine("Deleted Contact from E-Mail Book");
                }
                connection.Close();
            }
            query = "DELETE FROM Kennesaw.IndividualAddress WHERE individual_id = @indvID";
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@indvID", removeID);
                connection.Open();
                int rows = command.ExecuteNonQuery();
                bool complete = rows > 0;
                if (complete)
                {
                    Console.WriteLine("Deleted Contact from Address Book");
                }
                connection.Close();
            }
            query = "DELETE FROM Kennesaw.PhoneNumber WHERE individual_id = @indvID";
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@indvID", removeID);
                connection.Open();
                int rows = command.ExecuteNonQuery();
                bool complete = rows > 0;
                if (complete)
                {
                    Console.WriteLine("Deleted Contact from Phone Book");
                }
                connection.Close();
            }
            query = "DELETE FROM Kennesaw.Individual WHERE individual_id = @indvID";
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@indvID", removeID);
                connection.Open();
                int rows = command.ExecuteNonQuery();
                bool complete = rows > 0;
                if (complete)
                {
                    Console.WriteLine("Deleted Contact using ID " + removeID);
                }
                connection.Close();
            }

        }
    }

    public static void TableSearch(string searchTerm)
    {

        using SqlConnection connection = new(connectionString);
        {
            //search term
            string search_term = searchTerm;
            //printing the results to the console
            List<Contact> results = new List<Contact>();
            string query = "SELECT * FROM (SELECT i.individual_id, i.first_name, i.last_name, p.phone_number, p.phone_type, a.street_address, a.city, a.state_code, a.zip_code, e.email FROM Kennesaw.Individual AS i INNER JOIN Kennesaw.PhoneNumber AS p ON i.individual_id = p.individual_id INNER JOIN Kennesaw.Address AS a ON i.individual_id = a.individual_id INNER JOIN Kennesaw.EmailAddress AS e ON i.individual_id = e.individual_id) WHERE @val IN (i.individual_id, i.first_name, i.last_name, p.phone_number, p.phone_type, a.street_address, a.city, a.state_code, a.zip_code, e.email)";
            //query uses a join and searches all strings from all tables
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@val", search_term);
                connection.Open();
                using (SqlDataReader objectReader = command.ExecuteReader())
                {
                    while (objectReader.Read())
                    {
                        Contact matchingContact = new Contact();
                        matchingContact.indvID = Convert.ToInt32(objectReader["i.individual_id"]);
                        matchingContact.first_name = objectReader["i.first_name"].ToString();
                        matchingContact.last_name = objectReader["i.last_name"].ToString();
                        matchingContact.phone_number = objectReader["p.phone_number"].ToString();
                        matchingContact.phone_type = objectReader["p.phone_type"].ToString();
                        matchingContact.street_address = objectReader["a.street_address"].ToString();
                        matchingContact.city = objectReader["a.city"].ToString();
                        matchingContact.state_code = objectReader["a.state_code"].ToString();
                        matchingContact.zip_code = objectReader["a.zip_code"].ToString();
                        matchingContact.email_address = objectReader["e.email"].ToString();
                        results.Add(matchingContact);
                    }

                    connection.Close();
                }
            }
            foreach (var match in results)
            {
                Console.WriteLine(string.Format("Individual ID: {0} Name: {1} {2}; Phone: {3} ({4}); Address: {5} {6},{7} {8}; E-Mail: {9}", match.indvID, match.first_name, match.last_name, match.phone_number, match.phone_type, match.street_address, match.city, match.state_code, match.zip_code, match.email_address));
            }
        }
    }

    public static void menu()
    {
        Console.WriteLine("1. Read Contacts");
        Console.WriteLine("2. Add Contact");
        Console.WriteLine("3. Edit Contact");
        Console.WriteLine("4. Remove Contact");
        Console.WriteLine("5. Search Contacts");
        Console.WriteLine("6. Join Report");
        Console.WriteLine("7. Quit");
    }
    public static void Main(string[] args)
    {
        VerifyDatabaseConnection();
        bool active = true;

        menu();
        Console.WriteLine("Select Option: ");
        int choice = int.Parse(Console.ReadLine());

        while (active)
        {
            switch (choice)
            {
                case 1:
                    Console.WriteLine("View which table?");
                    Console.WriteLine("1. Individuals (Names Only)");
                    Console.WriteLine("2. Phone Book");
                    Console.WriteLine("3. Address Book");
                    Console.WriteLine("4. E-Mail Address Book");

                    Console.WriteLine("Select Option: ");
                    int subchoice = int.Parse(Console.ReadLine());

                    if (subchoice == 1)
                    {
                        IndividualTableView();
                    }
                    else if (subchoice == 2)
                    {
                        PhoneTableView();
                    }
                    else if (subchoice == 3)
                    {
                        AddressTableView();
                    }
                    else if (subchoice == 4)
                    {
                        EmailTableView();
                    }
                    else
                    {
                        Console.WriteLine("Invalid Option");
                        Console.WriteLine("View which table?");
                        Console.WriteLine("1. Individuals (Names Only)");
                        Console.WriteLine("2. Phone Book");
                        Console.WriteLine("3. Address Book");
                        Console.WriteLine("4. E-Mail Address Book");
                        Console.WriteLine("Select Option: ");
                        subchoice = int.Parse(Console.ReadLine());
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
                    string phone_choice = (Console.ReadLine() ?? "").Trim().ToUpper();
                    if (phone_choice == "Y")
                    {
                        Console.WriteLine("Phone Number: ");
                        newContact.phone_number = Console.ReadLine();
                        Console.WriteLine("Phone Type: ");
                        newContact.phone_type = Console.ReadLine();

                        newContact.AddToPhoneTable();
                    }
                    else if (phone_choice != "N")
                    {
                        Console.WriteLine("Invalid Option");
                    }
                   

                    Console.WriteLine("Add Address? Y/N");
                    string add_choice = (Console.ReadLine() ?? "").Trim().ToUpper();
                    if (add_choice == "Y")
                    {
                        Console.WriteLine("Street Address: ");
                        newContact.street_address = Console.ReadLine();
                        Console.WriteLine("City: ");
                        newContact.city = Console.ReadLine();
                        Console.WriteLine("State (AA): ");
                        newContact.state_code = Console.ReadLine();
                        Console.WriteLine("ZIP: ");
                        newContact.zip_code = Console.ReadLine();

                        newContact.AddToAddressTable();
                    }
                    else if (add_choice != "N")
                    {
                        Console.WriteLine("Invalid Option");
                    }
                  
                    Console.WriteLine("Add E-Mail? Y/N");
                    string email_choice = (Console.ReadLine() ?? "").Trim().ToUpper();
                    if (email_choice == "Y")
                    {
                        Console.WriteLine("E-Mail: ");
                        newContact.email_address = Console.ReadLine();

                        newContact.AddToEmailTable();
                    }
                    else if (email_choice != "N")
                    {
                        Console.WriteLine("Invalid Option");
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
                    int sub_choice = int.Parse(Console.ReadLine());

                    if (sub_choice == 1)
                    {
                        Console.WriteLine("Editing Name");
                        Console.WriteLine("First Name: ");
                        editContact.first_name = Console.ReadLine();
                        Console.WriteLine("Last Name: ");
                        editContact.last_name = Console.ReadLine();

                        editContact.EditIDTable();
                    }
                    else if (sub_choice == 2)
                    {
                        Console.WriteLine("Editing Phone Number");
                        Console.WriteLine("Enter Phone ID to Edit");
                        editContact.phone_id = int.Parse(Console.ReadLine());
                        Console.WriteLine("Overwrite Phone Number: ");
                        editContact.phone_number = Console.ReadLine();
                        Console.WriteLine("Overwrite Phone Type: ");
                        editContact.phone_type = Console.ReadLine();

                        editContact.EditPhoneTable();
                    }
                    else if (sub_choice == 3)
                    {
                        Console.WriteLine("Editing Address");
                        Console.WriteLine("Street Address: ");
                        editContact.street_address = Console.ReadLine();
                        Console.WriteLine("City: ");
                        editContact.city = Console.ReadLine();
                        Console.WriteLine("State (AA): ");
                        editContact.state_code = Console.ReadLine();
                        Console.WriteLine("ZIP: ");
                        editContact.zip_code = Console.ReadLine();

                        editContact.EditAddressTable();
                    }
                    else if (sub_choice == 4)
                    {
                        Console.WriteLine("Editing E-Mail");
                        Console.WriteLine("E-Mail: ");
                        editContact.email_address = Console.ReadLine();

                        editContact.EditEmailTable();
                    }
                    else
                    {
                        Console.WriteLine("Invalid Option");
                        Console.WriteLine("1. Edit Name");
                        Console.WriteLine("2. Edit Phone");
                        Console.WriteLine("3. Edit Address");
                        Console.WriteLine("4. Edit E-Mail");
                        Console.WriteLine("Select Option: ");
                        subchoice = int.Parse(Console.ReadLine());
                    }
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

                    TableSearch(searchQuery);
                    break;
                case 6:
                    Console.WriteLine("Full Contact Join Report");
                    JoinReportView();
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
            if (choice == 7)
            {
                Console.WriteLine("Shutting off...");
                active = false;
            }
        }
    }
    public static void JoinReportView()
    {
        using SqlConnection connection = new(connectionString);
        string query = @"
        SELECT
            i.individual_id,
            i.first_name,
            i.last_name,
            COUNT(DISTINCT p.phone_id) AS total_phones,
            COUNT(DISTINCT e.email_id) AS total_emails,
            COUNT(DISTINCT ia.address_id) AS total_addresses
        FROM Kennesaw.Individual AS i
        LEFT JOIN Kennesaw.PhoneNumber AS p
            ON i.individual_id = p.individual_id
        LEFT JOIN Kennesaw.EmailAddress AS e
            ON i.individual_id = e.individual_id
        LEFT JOIN Kennesaw.IndividualAddress AS ia
            ON i.individual_id = ia.individual_id
        GROUP BY
            i.individual_id,
            i.first_name,
            i.last_name
        ORDER BY
            i.last_name,
            i.first_name;";

        using SqlCommand command = new(query, connection);
        connection.Open();
        using SqlDataReader reader = command.ExecuteReader();

        while (reader.Read())
        {
            int id = Convert.ToInt32(reader["individual_id"]);
            string firstName = reader["first_name"]?.ToString() ?? "";
            string lastName = reader["last_name"]?.ToString() ?? "";
            int totalPhones = Convert.ToInt32(reader["total_phones"]);
            int totalEmails = Convert.ToInt32(reader["total_emails"]);
            int totalAddresses = Convert.ToInt32(reader["total_addresses"]);

            Console.WriteLine($"ID: {id} | Name: {lastName}, {firstName} | Phones: {totalPhones} | Emails: {totalEmails} | Addresses: {totalAddresses}");
        }
    }
}
