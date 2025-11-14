using EntityFrameworkAssigment2.LibrarySystem.Function;
using EntityFremWorkAssigment2.LibrarySystem.Context;

namespace EntityFremWorkAssigment2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ApplicationDbContext context = new ApplicationDbContext();
            AddFunction addFunction = new AddFunction(context);
            context.Database.EnsureCreated();


            bool exit = false;

            while (!exit)
            {
                Console.WriteLine("\n--- Library Management ---");
                Console.WriteLine("1. Add Library Branch");
                Console.WriteLine("2. Add Library Member");
                Console.WriteLine("3. Add Book");
                Console.WriteLine("4. Add Author");
                Console.WriteLine("5. Add Transaction");
                Console.WriteLine("0. Exit");
                Console.Write("Select: ");
                var input = Console.ReadLine();

                switch (input)
                {
                    case "1":
                        addFunction.AddBranch();
                        break;
                    case "2":
                        addFunction.AddMember();
                        break;
                    case "3":
                        addFunction.AddBook();
                        break;
                    case "4":
                        addFunction.AddAuthor();
                        break;
                    case "5":
                        addFunction.AddTransaction();
                        break;
                    case "0":
                        exit = true;
                        break;
                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                    }
                }
        }
    }
}
