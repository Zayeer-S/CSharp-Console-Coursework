using System;
using System.Collections.Generic;
using System.Linq;

namespace ConsoleApp
{
    class Program
    {
        private static bool continueRunning = true;

        private static List<Product> productList = new List<Product>();

        class Product
        {
            public string Name { get; set; }
            public decimal Cost { get; set; }
            public int Quantity { get; set; }
            public string Category { get; set; }

            public Product(string name, decimal cost, int quantity, string category)
            {
                Name = name;
                Cost = cost;
                Quantity = quantity;
                Category = category;
            }
        }

        static void Main(string[] args)
        {
            System.Console.Clear();

            while (continueRunning)
            {
                PrintMainMenu();
                MainMenuSelection();
            }

            System.Console.WriteLine("\n");
            System.Console.WriteLine("Goodbye!");
        }

        private static void PrintMainMenu()
        {
            System.Console.WriteLine("\n");
            System.Console.WriteLine("Choose one of the following options by inputing 'a', 'b', 'c' or 'q':");
            System.Console.WriteLine("-----------------------------------");
            System.Console.WriteLine("a) Energy Calculator");
            System.Console.WriteLine("b) Products List");
            System.Console.WriteLine("c) Character Encoder");
            System.Console.WriteLine("q) End the program");
            System.Console.WriteLine("\n");
        }

        private static void MainMenuSelection()
        {
            string input = GetValidMenuChoice(
                new[] { "a", "b", "c", "q" },
                "Invalid choice, enter only the values 'a', 'b', 'c', or 'q'."
                );

            switch (input)
            {
                case "a":
                    EnergyCalculator();
                    break;

                case "b":
                    ShowProductMenu();
                    ProductMenuSelection();
                    break;

                case "c":
                    CharacterEncoder();
                    break;

                case "q":
                    continueRunning = false;
                    break;
            }
        }

        /* TEST BLOCK FOR EnergyCalculator()
         *
         * Input: Washing Machine, 5.02, 1
         * Output: The daily energy use for your Washing Machine is 5.0 kWh.
         *         The monthly energy use for your Washing Machine is 150.6 kWh.
         *         The yearly energy use for your Washing Machine is 1832.3 kWh.
         *
         * Input: Kettle, 12, 25
         * Output:  A day can't have more than 24 hours. Please enter a value less than or equal to 24.
         *
         * Input: Fridge, 1.2, 20.5
         * Output: The daily energy use for your Fridge is 24.6 kWh.
         *      The monthly energy use for your Fridge is 738.0 kWh.
         *      The yearly energy use for your Fridge is 8979.0 kWh.
         *
         */
        private static void EnergyCalculator()
        {
            // The entire implementation of the calculator is in this function as it is too small to break up into smaller functions

            System.Console.WriteLine("\n");
            string applianceName = ValidateStringInput("Enter the appliance's name: ");
            decimal powerRating = ValidateDecimalInput("Enter the appliance's power rating (in kWh): ");
            decimal hoursPerDay = ValidateDecimalInput("Enter the number of hours per day the appliance is used: ");

            if (hoursPerDay > 24)
            {
                System.Console.WriteLine("\n");
                System.Console.WriteLine("A day can't have more than 24 hours. Please enter a value less than or equal to 24.");
                return;
            }
            else
            {
                decimal dailyEnergyUsage = powerRating * hoursPerDay;
                decimal monthlyEnergyUsage = dailyEnergyUsage * 30;
                decimal yearlyEnergyUsage = dailyEnergyUsage * 365;

                System.Console.WriteLine("\n");
                System.Console.WriteLine($"The daily energy use for your {applianceName} is {dailyEnergyUsage:F1} kWh.");
                System.Console.WriteLine($"The monthly energy use for your {applianceName} is {monthlyEnergyUsage:F1} kWh.");
                System.Console.WriteLine($"The yearly energy use for your {applianceName} is {yearlyEnergyUsage:F1} kWh.");
                System.Console.WriteLine("\n");
            }
        }

        /* TEST BLOCK FOR Products List
         * 
         * Input for "Fruit & Vegetables": Kiwi, 0.25, 20
         * Output: Total number of items: 20
         *         Item names: Kiwi
         *         Total cost of items: £5.00
         * 
         * Input for "Fruit & Vegetables": Organic Bananas, 3, 5
         * Output: Total number of items: 25
         *         Item names: Kiwi, Organic Bananas
         *         Total cost of items: £20.00
         * 
         * Input for "Bakery": Bun, 0.79, 12
         * Output: Total number of items: 12
         *         Item names: Bun
         *         Total cost of items: £9.48
         * 
         * Input for "Bakery": Croissant, 1, 13.5
         * Output: Invalid input. Please enter a valid positive integer.
         *         Enter the quantity of items:
         *         (the user is re-prompted and 13 is inserted instead of 13.5)
         *         
         *         Output when the error is corrected: Total number of items: 25
         *                                             Item names: Bun, Croissant
         *                                             Total cost of items: £22.48
         * 
         * Input for "Dairy": Milk, 0.5, 10
         * Output: Total number of items: 10
         *         Item names: Milk
         *         Total cost of items: £5.00
         *
         * Output when "All" is selected: Total number of items: 60
         *                                Item names: Kiwi, Organic Bananas, Bun, Croissant, Milk
         *                                Total cost of items: £47.48
         * 
         */
        private static void ShowProductMenu()
        {
            System.Console.WriteLine("\n");
            System.Console.WriteLine("Please select one of the following options by inserting 'a', 'b' or 'c': ");
            System.Console.WriteLine("-----------------------------------");
            System.Console.WriteLine("a) Add a product to a category");
            System.Console.WriteLine("b) View all products of a category ");
            System.Console.WriteLine("c) Go back to the main menu");
            System.Console.WriteLine("\n");
        }

        private static void ProductMenuSelection()
        {
            // this displays the main menu of the product list and handles user selection

            string input = GetValidMenuChoice(
                new[] { "a", "b", "c" },
                "Invalid choice, enter only the values 'a', 'b' or 'c'"
                );

            switch (input)
            {
                case ("a"):
                    PrintAdditionMenuCategories();
                    HandleAdditionOfProducts();
                    break;

                case ("b"):
                    PrintListMenuCategories();
                    HandleListingOfCategories();
                    break;

                case ("c"):
                    return;
            }
        }

        private static void PrintAdditionMenuCategories()
        {
            System.Console.WriteLine("\n");
            System.Console.WriteLine("Please select product category by inserting 'a', 'b' or 'c':");
            System.Console.WriteLine("-----------------------------------");
            System.Console.WriteLine("a) Fruit & Vegetables");
            System.Console.WriteLine("b) Bakery");
            System.Console.WriteLine("c) Dairy");
            System.Console.WriteLine("\n");
        }

        private static void HandleAdditionOfProducts()
        {
            string input = GetValidMenuChoice(
                new[] { "a", "b", "c" },
                "Invalid choice, enter only the values 'a', 'b' or 'c'"
                );

            // GetValidMenuChoice handles null values so no need of implementing handling of null values here
            string selectedCategory = input switch
            {
                "a" => "Fruit & Vegetables",
                "b" => "Bakery",
                "c" => "Dairy",
            };

            System.Console.WriteLine("\n");
            System.Console.WriteLine($"Category selected is: {selectedCategory}");
            System.Console.WriteLine("-----------------------------------");
            string name = ValidateStringInput("Enter the name of the product: ");
            decimal cost = ValidateDecimalInput("Enter the cost of one unit: ");
            int quantity = ValidateIntegerInput("Enter the quantity of items: ");

            Product newProduct = new Product(name, cost, quantity, selectedCategory);
            productList.Add(newProduct);
        }
        private static void PrintListMenuCategories()
        {
            System.Console.WriteLine("\n");
            System.Console.WriteLine("Please select product category:");
            System.Console.WriteLine("-----------------------------------");
            System.Console.WriteLine("a) Fruit & Vegetables");
            System.Console.WriteLine("b) Bakery");
            System.Console.WriteLine("c) Dairy");
            System.Console.WriteLine("d) All");
            System.Console.WriteLine("\n");
        }

        private static void HandleListingOfCategories()
        {
            string input = GetValidMenuChoice(
                new[] { "a", "b", "c", "d" },
                "Invalid choice, enter only the values 'a', 'b', 'c' or 'd'"
                );

            // GetValidMenuChoice handles null values so no need of implementing handling of null values here
            string selectedCategory = input switch
            {
                "a" => "Fruit & Vegetables",
                "b" => "Bakery",
                "c" => "Dairy",
                "d" => "All",
            };

            FilterByCategoryAndPrint(selectedCategory);
        }

        private static void FilterByCategoryAndPrint(string selectedCategory)
        {
            // this method lists the products in a single category and is able to list the products in all categories
            System.Console.WriteLine("\n");
            System.Console.WriteLine($"Selected category: {selectedCategory}");
            System.Console.WriteLine("-----------------------------------");

            List<Product> filteredProducts = new List<Product>();

            if (selectedCategory.Equals("All"))
            {
                filteredProducts = productList;
            }
            else
            {
                foreach (var product in productList)
                {
                    if (product.Category.Equals(selectedCategory))
                    {
                        filteredProducts.Add(product);
                    }
                }
            }

            if (filteredProducts.Count == 0)
            {
                System.Console.WriteLine("\n");
                System.Console.WriteLine($"No products found in {selectedCategory}");
                return;
            }

            int totalQuantity = 0;
            decimal totalCost = 0;
            List<string> itemNames = new List<string>();

            foreach (var product in filteredProducts)
            {
                totalQuantity += product.Quantity;
                totalCost += product.Cost * product.Quantity;
                itemNames.Add(product.Name);
            }

            System.Console.WriteLine("\n");
            System.Console.WriteLine($"Total number of items: {totalQuantity}");
            System.Console.WriteLine($"Item names: {string.Join(", ", itemNames)}");
            System.Console.WriteLine($"Total cost of items: {totalCost:C}");
        }

        /* TEST BLOCK FOR CharacterEncoder()
         * 
         * Input: A
         * Output: 00001
         * 
         * Input: SKA ASD
         * Output: Invalid character detected (e.g. a space)
         * 
         * Input: AZIASND
         * Output: 00001 11010 01001 00001 10011 01110 00100
         * 
         * Input: auwAsD
         * Output: 00001 10101 10111 00001 10011 00100
         * 
         */

        private static void CharacterEncoder()
        {
            System.Console.WriteLine("\n");
            string input = (ValidateStringInput("Please enter your text to be encoded: ")).ToUpper();

            Dictionary<char, string> encodingTable = new Dictionary<char, string>
                {
                    {'A', "00001"}, {'B', "00010"}, {'C', "00011"}, {'D', "00100"}, {'E', "00101"},
                    {'F', "00110"}, {'G', "00111"}, {'H', "01000"}, {'I', "01001"}, {'J', "01010"},
                    {'K', "01011"}, {'L', "01100"}, {'M', "01101"}, {'N', "01110"}, {'O', "01111"},
                    {'P', "10000"}, {'Q', "10001"}, {'R', "10010"}, {'S', "10011"}, {'T', "10100"},
                    {'U', "10101"}, {'V', "10110"}, {'W', "10111"}, {'X', "11000"}, {'Y', "11001"},
                    {'Z', "11010"}
                };

            List<string> encodedCharacters = new List<string>();

            // add the string from the dictionary to encodedCharacters wherever the input and dictionary have identical characters
            foreach (char c in input)
            {
                if (encodingTable.ContainsKey(c))
                {
                    encodedCharacters.Add(encodingTable[c]);
                }
                else
                {
                    System.Console.WriteLine("Invalid character detected (e.g. a space).");
                    return;
                }
            }

            System.Console.WriteLine("\n");
            System.Console.WriteLine("Encoded result: " + string.Join(" ", encodedCharacters));
        }



        private static string GetValidMenuChoice(string[] validChoices, string errorMessage)
        {
            while (true)
            {
                // input can be null but we reject null values in the if else statement

                string? input = System.Console.ReadLine()?.ToLower();

                if (validChoices.Contains(input) && !string.IsNullOrEmpty(input))
                {
                    return input;
                }
                else
                {
                    System.Console.WriteLine(errorMessage);
                }
            }
        }

        private static string ValidateStringInput(string prompt)
        {
            // input can be null but we reject null values in the if else statement

            string? input;

            while (true)
            {
                System.Console.WriteLine(prompt);

                input = System.Console.ReadLine();

                if (!string.IsNullOrEmpty(input))
                {
                    break;
                }
                else
                {
                    System.Console.WriteLine("Invalid input. Input cannot be empty. Please enter text.");
                }
            }
            return input;
        }


        private static decimal ValidateDecimalInput(string prompt)
        {
            // input can be null but we reject null values in the if else statement

            decimal result;

            while (true)
            {
                System.Console.WriteLine(prompt);
                string? input = System.Console.ReadLine();

                if (decimal.TryParse(input, out result) && result >= 0)
                {
                    break;
                }
                else
                {
                    System.Console.WriteLine("Invalid input. Please enter a valid positive decimal number.");
                }
            }
            return result;
        }

        private static int ValidateIntegerInput(string prompt)
        {
            // input can be null but we reject null values in the if else statement

            int result;

            while (true)
            {
                System.Console.WriteLine(prompt);
                string? input = System.Console.ReadLine();

                if (int.TryParse(input, out result) && result >= 0)
                {
                    break;
                }
                else
                {
                    System.Console.WriteLine("Invalid input. Please enter a valid positive integer.");
                }
            }
            return result;
        }
    }
}