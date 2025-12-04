using MongoConsol.Data;
using MongoConsol.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MongoConsol
{
    public class Menu
    {
        public Menu()
        {

        }


        public static async Task Show()
        {
            MongoCrud Service = new MongoCrud("Users");

            Console.WriteLine("Welcome to the MongoDB Console Application!");
            Console.WriteLine("Please select an option:");
            Console.WriteLine("1. Add User");
            Console.WriteLine("2. View Users");
            Console.WriteLine("3. Update User");
            Console.WriteLine("4. Delete User");
            Console.WriteLine("5. Exit");

            var userInput = Console.ReadLine();

            switch(userInput)
            {
                case "1":
                    Console.Write("Enter street: ");
                    var Street = Console.ReadLine();

                    Console.Write("\nEnter City: ");
                    var City = Console.ReadLine();

                    Console.Write("\nEnter state:");
                    var State = Console.ReadLine();

                    Console.WriteLine("\nEnter zipcode: ");
                    var ZipCode = Console.ReadLine();
                    Adress newAdress = new(Street, City, State, ZipCode);





                    Console.Write("\n\nEnter Name: ");
                    string Name = Console.ReadLine();

                     

                    Console.Write("\nEnter Age: ");
                    int Age = int.Parse(Console.ReadLine());

                    UserModel u1 = new(Name, newAdress, Age);


                    await Service.AddUser("UserCollection",u1);
                    Console.WriteLine($"{Name} has now been added");
                    break;


                case "2":
                    var users = await Service.GetUserModels("UserCollection");
                    foreach(var u in users)
                    {
                        Console.WriteLine($"{u.Name} {u.Age}");
                    }
                    break;

                case "3":

                    break;
            }
        }

        
    }
}
