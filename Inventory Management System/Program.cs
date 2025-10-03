using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventory_Management_System
{
    internal class Program
    {

        class Product
        {
            public int Product_id { get; set; }
            public string Product_Name { get; set; }
            public int Product_Price { get;  set; }
            public int Product_Quantity { get; set; }

            public Product()
            {

            }

            public Product(int product_id, string product_name, int product_price, int product_quantity)
            {
                Product_id = product_id;
                Product_Name = product_name;
                Product_Price = product_price;
                Product_Quantity = product_quantity;
            }

            /* public int Product_ID
            {
                get
                {
                    return product_id;
                }

                set
                {
                    product_id = value;
                }
            }
            */

            public void Menu(int num, string label)
            {
                Console.WriteLine($"{num}. {label}");
            }

            public int NumberCheck(string label)
            {
                bool valueLoop = true;
                int value = 0;

                while (valueLoop)
                {
                    Console.Write($"Enter {label}: ");
                    string valueInput = Console.ReadLine();

                    if (!int.TryParse(valueInput, out value))
                    {
                        Console.WriteLine($"Invalid {label}. Please enter valid {label} do not use letters or number too big");
                        continue;
                    }
                    if (value < 0)
                    {
                        Console.WriteLine($"Invalid {label}. {label} can't be negative");
                        continue;
                    }

                    break;
                }
                return value;
            }

            public bool IDNotExist(int id)
            {
                bool idExist = false;
                foreach (Product pro in listProducts)
                {
                    if (pro.Product_id.Equals(id))
                    {
                        Console.WriteLine("Product found!");
                        idExist = true;
                        return true;
                    }
                }

                    Console.WriteLine("Product does not exist. Try Again");
                
                return false;
            }


            public bool IDExist(int id)
            {
                foreach (Product pro in listProducts)
                {
                    if (pro.Product_id.Equals(id))
                    {
                       Console.WriteLine($"Product already exist with {id} id.");
                        return false;
                    }
                }

                return true;
            }

            public void UpdateStock(int newQuantity)
            {

                Product_Quantity = newQuantity;
                Console.WriteLine("Stock Updated.");
            }

            public void SellProduct(int quantity)
            {
                if(quantity > Product_Quantity)
                {
                    Console.WriteLine($"The quantity {quantity} you entered is not available. There are only {Product_Quantity} left in stock of product {Product_Name}.");
                }
                else
                {
                   Product_Quantity = Product_Quantity  - quantity ;
                    int totalPrice = quantity * Product_Price;
                    Console.WriteLine($"{quantity} items sold now you have {Product_Quantity} stock left of product {Product_Name}");
                    Console.WriteLine($"Items you sold have {totalPrice} price");

                }
            }

            public void SearchProduct()
            {
                Console.WriteLine($"{Product_id} - {Product_Name} - {Product_Price} - {Product_Quantity}");
            }


            public override string ToString()
            {
                return $"{Product_id} - {Product_Name} - {Product_Price} - {Product_Quantity}";
            }


        }

        static List<Product> listProducts = new List<Product>()
        { };

        static void Main(string[] args)
        {
            Console.WriteLine("=====================Inventory Management System=====================");
            Console.WriteLine();
            Console.WriteLine("Welcome to inventory management system. Please choose an option");
            Console.WriteLine();

            Product product = new Product();

            bool loop = true;
            while (loop)
            {
                Console.WriteLine();
                string[] menu = new string[]
            {
                "Add Product",
                "View All Products",
                "Update Product Stock",
                "Sell Product",
                "Search Product",
                "Check Low Stock Items",
                "Exit"
            };

                for (int i = 0; i < menu.Length; i++)
                {
                    product.Menu(i + 1, menu[i]);
                    Console.WriteLine();
                }

                string option = Console.ReadLine();

                string[] proOption = new string[]
                    {
                        "Product Price",
                        "Product Quantity",
                        "stock quantity you want to update",
                        "Product ID",
                        "Product Quantity You Want To Sell",
                        "Product ID"
                    };
                    

                // Add Product

                if (option.Equals("1"))
                {
                    bool idLoop = true;
                    int productId = 0;
                    while(idLoop)
                    {
                        productId = product.NumberCheck(proOption[5]);
                        if (product.IDExist(productId))
                            break;
                    }
                    
                    bool nameLength = true;
                    string nameInput = "";
                    while (nameLength)
                    {
                        Console.Write("Enter Product Name: ");
                        nameInput = Console.ReadLine();


                        if (nameInput.Length < 3)
                        {
                            Console.WriteLine("Name must be of 3 characters. Try Again");
                            continue;
                        }
                        break;
                    }

                    int price = 0;
                    int quantity = 0;
                    for (int i = 0; i < proOption.Length;)
                    {
                       price = product.NumberCheck(proOption[0]);
                       quantity = product.NumberCheck(proOption[1]);
                       break;
                    }

                    Product products = new Product(productId, nameInput, price, quantity);

                    listProducts.Add(products);
                    Console.WriteLine("Product added");

                }
           
                else if (option.Equals("2"))
                {
                    Console.WriteLine();
                    Console.WriteLine($"{"ID", -5} {"Name", -30} {"Price", -10} {"Quantity", -10}");
                    Console.WriteLine(new string('-', 60));
                    foreach (Product pro in listProducts)
                    {
                        Console.WriteLine($"{pro.Product_id, -5} {pro.Product_Name, -30} {pro.Product_Price, -10} {pro.Product_Quantity, -10}");
                    }
                }
                else if (option.Equals("3"))
                {
                    int productID = 0;
                    bool idloop = true;
                    while (idloop)
                    {

                       productID = product.NumberCheck(proOption[5]);
                        if(product.IDNotExist(productID))
                        break;
                    }

                    int updatedQuan = 0;
                    for (int i = 0; i < proOption.Length;)
                    {
                        updatedQuan = product.NumberCheck(proOption[2]);
                        break;
                    }

                        foreach (Product pro in listProducts)
                        {
                        if(pro.Product_id.Equals(productID))
                        {
                            pro.UpdateStock(updatedQuan);
                            break;
                        }
                    }


                } 
                else if(option.Equals("4"))
                {
                    int productID = 0;
                    bool idloop = true;
                    while(idloop)
                    {
                            productID = product.NumberCheck(proOption[3]);    

                        if (product.IDNotExist(productID))
                            break;
                    }
                 
                  
                    int productQuan = product.NumberCheck(proOption[4]);
                        
                    foreach (Product pro in listProducts)
                    {
                        if (pro.Product_id.Equals(productID))
                        {
                            pro.SellProduct(productQuan);
                            
                        }
                    }


                } else if (option.Equals("5"))
                {
                    int productID = 0;
                    bool idloop = true;
                    while(idloop)
                    {
                            productID = product.NumberCheck(proOption[5]);   

                        if (product.IDNotExist(productID))
                            break;
                    }
                    
                    
                    foreach(Product pro in listProducts)
                    {
                        if(pro.Product_id.Equals(productID))
                        {
                            pro.SearchProduct();
                        }
                    }
                } else if (option.Equals("6"))
                {
                    bool lowStock = false;
                    foreach (Product pro in listProducts)
                    {
                        if (pro.Product_Quantity <= 10)
                        {
                            Console.WriteLine("Low Stock ALert");
                            Console.WriteLine($"{pro.Product_id} - {pro.Product_Name} - Quantity: {pro.Product_Quantity} ");
                            lowStock = true;
                        }
                    }
                    if (!lowStock)
                    {
                        Console.WriteLine("Nothing to show here");
                    }
                } else if (option.Equals("7"))
                {
                    return;
                }
            }
        }
    }
}
