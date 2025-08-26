using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Win32;

namespace GroceryStoreInventory
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("Current Inventory: ");
            Console.WriteLine("Apples: 50\n" + "Bananas: 30\n" + "Oranges: 20\n" + "Grapes: 40\n");


            int Apples = 50;
            int Bananas = 30;
            int Oranges = 20;
            int Grapes = 40;





            for (int i = 0; i < 50; i++) {
                Console.WriteLine("Enter the item sold (1=Apples, 2=Bananas, 3=Oranges, = 4=Grapes: ");
                int item = Convert.ToInt32(Console.ReadLine());

                int pick = item;
                switch (pick)
                {
                    case 1: Console.WriteLine($"Apples: {Apples} InStock. How many would you buy?");
                        int choice = Convert.ToInt32(Console.ReadLine());
                        Apples -= choice;
                        Console.WriteLine("Apples = " + Apples);
                        break;
                  case 2: Console.WriteLine($"Bananas = {Bananas}, How many you buy?");
                        int choice1 = Convert.ToInt32(Console.ReadLine());
                        Bananas -= choice1;
                        Console.WriteLine("Bananas = " + Bananas);
                        break;
                    case 3:
                        Console.WriteLine("Oranges = 20, How many you buy?");
                        int choice2 = Convert.ToInt32(Console.ReadLine());
                        Oranges -= choice2;
                        Console.WriteLine("Oranges = " + Oranges);
                        break;
                    case 4:
                        Console.WriteLine("Bananas = 30, How many you buy?");
                        int choice3 = Convert.ToInt32(Console.ReadLine());
                        Grapes -= choice3;
                        Console.WriteLine("Grapes = " + Grapes);
                        break;
                    default: Console.WriteLine("Invalid Selection");
                        break;

                }
            

            }


          



        }
    }
}
