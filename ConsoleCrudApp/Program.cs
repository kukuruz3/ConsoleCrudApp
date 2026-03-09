using ConsoleCrudApp.ADO;
using ConsoleCrudApp.EF;

var ado = new UserAdoRepository();
var ef = new UserEfRepository();

while (true)
{
    Console.Clear();

    Console.WriteLine("1 - Show users (ADO.NET)");
    Console.WriteLine("2 - Show users (Entity Framework)");
    Console.WriteLine("3 - Add user (ADO.NET)");
    Console.WriteLine("4 - Add user (Entity Framework)");
    Console.WriteLine("5 - Delete user (ADO.NET)");
    Console.WriteLine("6 - Delete user (Entity Framework)");
    Console.WriteLine("0 - Exit");

    Console.WriteLine();
    Console.Write("Choose option: ");

    string? choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            ShowUsers(ado.GetUsers());
            break;

        case "2":
            ShowUsers(ef.GetUsers());
            break;

        case "3":
            AddUserAdo();
            break;

        case "4":
            AddUserEf();
            break;

        case "5":
            DeleteUserAdo();
            break;

        case "6":
            DeleteUserEf();
            break;

        case "0":
            return;

        default:
            Console.WriteLine("Invalid option");
            break;
    }

    Console.WriteLine();
    Console.WriteLine("Press any key to continue...");
    Console.ReadKey();
}

void ShowUsers(List<User> users)
{
    if (users.Count == 0)
    {
        Console.WriteLine("No users found");
        return;
    }

    Console.WriteLine();
    Console.WriteLine("ID   Name        Email");

    foreach (var user in users)
    {
        Console.WriteLine($"{user.Id}   {user.Name}   {user.Email}");
    }
}

void AddUserAdo()
{
    Console.Write("Name: ");
    string? name = Console.ReadLine();

    Console.Write("Email: ");
    string? email = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email))
    {
        Console.WriteLine("Invalid input");
        return;
    }

    ado.AddUser(new User
    {
        Name = name,
        Email = email
    });

    Console.WriteLine("User added successfully");
}

void AddUserEf()
{
    Console.Write("Name: ");
    string? name = Console.ReadLine();

    Console.Write("Email: ");
    string? email = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email))
    {
        Console.WriteLine("Invalid input");
        return;
    }

    ef.AddUser(new User
    {
        Name = name,
        Email = email
    });

    Console.WriteLine("User added successfully");
}

void DeleteUserAdo()
{
    Console.Write("User ID: ");

    if (int.TryParse(Console.ReadLine(), out int id))
    {
        ado.DeleteUser(id);
        Console.WriteLine("User deleted");
    }
    else
    {
        Console.WriteLine("Invalid ID");
    }
}

void DeleteUserEf()
{
    Console.Write("User ID: ");

    if (int.TryParse(Console.ReadLine(), out int id))
    {
        ef.DeleteUser(id);
        Console.WriteLine("User deleted");
    }
    else
    {
        Console.WriteLine("Invalid ID");
    }
}