using ConsoleApp17;

Inventory<Product> productInv = new Inventory<Product>();

Product p1 = new Product { Name = "Laptop", Price = 1500 };
Product p2 = new Product { Name = "Telefon", Price = 800 };
Product p3 = new Product { Name = "Qulaqlıq", Price = 50 };

productInv.AddItem(p1);
productInv.AddItem(p2);
productInv.AddItem(p3);

productInv.RemoveItem(p2);

Console.WriteLine("Məhsul siyahısı:");
productInv.GetAllItems();

Console.WriteLine("\nIndex 0-dakı məhsul:");
Console.WriteLine(productInv.FindByIndex(0));


Console.WriteLine("---------------------------------");


Inventory<User> userInv = new Inventory<User>();

userInv.AddItem(new User { Username = "Leman", Age = 20 });
userInv.AddItem(new User { Username = "Nubar", Age = 25 });
userInv.AddItem(new User { Username = "Aysel", Age = 30 });

Console.WriteLine("İstifadəçi siyahısı:");
userInv.GetAllItems();

Console.WriteLine("\nIndex 1-dəki istifadəçi:");
Console.WriteLine(userInv.FindByIndex(1));
