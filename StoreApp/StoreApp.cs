using System.Net.Http.Headers;
using System.Reflection;
using Spectre.Console;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;


namespace DSA.StoreApp;





public sealed class StoreApp
{


    // one dimensional array representing all the departments in our store: 
    /* NOTE: The field is static because the same departments belong to the application rather than to an 
     * individual object. It is readonly so teh field cannot later be assigned to a different array. Remember that readonly
     protects the field reference, it does NOT make the array's individual elements immutable.*/ 
    private static readonly string[] Departments =
    {
        "Electronics",
        "Groceries",
        "Clothing",
        "Home",
        "Sports"
    };


    /* List that represents the products in the store.
     * NOTE: it is readonly which prevents assigning a different list to Products. The list itself
     remaing mutable, so the application can still call Add and update its Product objects. */
    private static readonly List<Product> Products =
    [
        new Product
        {
            Name = "Wireless Mouse",
            Sku = "ELE-001",
            Price = 24.99m,
            Department = "Electronics",
            StockQuantity = 12
        },

        new Product
        {
            Name = "Coffee Beans",
            Sku = "GRO-004",
            Price = 14.50m,
            Department = "Groceries",
            StockQuantity = 20
        }
    ];



    /* ToDictionary creates one pair for each Product. The lambda chooses the SKU as the key, while the Product itself becomes the value.
     * Duplicate starting SKUs would cause initalization to fail, which exposes invalid seed data immediately.
     */
    private static readonly Dictionary<string, Product> ProductsBySku =
        Products.ToDictionary(
            product => product.Sku, // this will be the key.
            StringComparer.OrdinalIgnoreCase); 




    // when function is called this goes in a loop until the user exits. 
    public void Run()
    {
        bool isRunning = true;
        while(isRunning)
        {
            AnsiConsole.Clear();
            DisplayTitle();

            String choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                .Title("What would you like to do?")
                .PageSize(5)
                .AddChoices("View Departments", "Manage Products","Find Product by SKU", "Manage Product Tags", "Exit"));


            switch(choice)
            {
                case "View Departments":
                    ShowDepartments();
                    break;
                case "Manage Products":
                    ShowProductMenu();
                    break;
                case "Find Product by SKU":
                    FindProductBySku();
                    break;
                case "Manage Product Tags":
                    ManageProductTags();
                    break; 
                case "Exit":
                    isRunning = false;
                    break;
            }
        }

    }

    
    // function to display a nice title to the user at the beginning of our program
    private static void DisplayTitle()
    {
        AnsiConsole.Write(
            new FigletText("Store Management")
            .Centered()
            .Color(Color.Green)); 
    }

    // when a user chooses the case of View Departments, this function is called and they see this:
    /* The loop in this function connects the theory to the feature. Departments.Length controls how many rows
     * we create, Departments[i] reterieves each department, and i+1 gives the user a friendly number beginning at one.
     * Markup.Escape belong to Spectre.Console. It prevents special markup characters inside a deparmtent name from being treated
     as formatting.*/ 
    private static void ShowDepartments()
    {
        AnsiConsole.Clear();

        var table = new Table()
            .Title("[green]Store Departments[/]")
            .AddColumn("Number")
            .AddColumn("Department"); 

            for(int i=0; i < Departments.Length; i++)
        {
            table.AddRow(
                (i + 1).ToString(),
                Markup.Escape(Departments[i]));
        }

        AnsiConsole.Write(table);
        AnsiConsole.MarkupLine("[grey]Press any key to return to the menu...[/]");
        Console.ReadKey(intercept: true); 
    }


    // shows all the options you can do to manipulate the products, simply viewing all of them, adding, or updating, or returning to the main menu. 
    private static void ShowProductMenu()
    {
        bool returnToMainMenu = false; 

        while(!returnToMainMenu)
        {
            AnsiConsole.Clear();

            string choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                .Title("[green]Product Management[/]")
                .AddChoices(
                    "View All Products", "Add Product", "Update Product", "Return to Main Menu"));

            switch(choice)
            {
                case "View All Products":
                    ShowProducts();
                    break;

                case "Add Product":
                    AddProduct();
                    break;
                case "Update Product": 
                    UpdateProduct();
                    break;
                case "Return to Main Menu":
                    returnToMainMenu = true;
                    break; 
            }
        }

    }


    // shows all of our products in store:
    private static void ShowProducts()
    {
        AnsiConsole.Clear();

        var table = new Table()
            .Title("[green]Products[/]")
            .AddColumn("SKU")
            .AddColumn("Name")
            .AddColumn("Department")
            .AddColumn("Price")
            .AddColumn("Stock");

        foreach(Product product in Products)
        {
            table.AddRow(
                Markup.Escape(product.Sku),
                Markup.Escape(product.Name),
                Markup.Escape(product.Department),
                product.Price.ToString(),
                product.StockQuantity.ToString());
        }

        AnsiConsole.Write(table);
        Pause(); 
    }




    // adds a product to the list:
    private static void AddProduct()
    {
        AnsiConsole.Clear();

        string sku = AnsiConsole.Prompt(
            new TextPrompt<string>("SKU:")
            .Validate(value => !string.IsNullOrWhiteSpace(value)
            ? ValidationResult.Success()
            : ValidationResult.Error("[red]SKU is required.[/]")))
            .Trim()
            .ToUpperInvariant(); 

        
        if(ProductsBySku.ContainsKey(sku))
        {
            AnsiConsole.MarkupLine(
                $"[red]A product with SKU {Markup.Escape(sku)} already exists.[/]");
            Pause();
            return; 
        }

        string name = AnsiConsole.Prompt(
           new TextPrompt<string>("Name:")
           .Validate(value => !string.IsNullOrWhiteSpace(value)
           ? ValidationResult.Success()
           : ValidationResult.Error("[red]Name is required.[/]")))
           .Trim();

        string department = AnsiConsole.Prompt(
           new SelectionPrompt<string>()
           .Title("Department:")
           .AddChoices(Departments));


        decimal price = AnsiConsole.Prompt(
          new TextPrompt<decimal>("Price:")
          .Validate(value => value >= 0
          ? ValidationResult.Success()
          : ValidationResult.Error("[red]Price cannot be negative.[/]")));

        int stockQuantity = AnsiConsole.Prompt(
          new TextPrompt<int>("Stock Quantity:")
          .Validate(value => value >= 0
          ? ValidationResult.Success()
          : ValidationResult.Error("[red]Stock quantity cannot be negative.[/]")));


        var product = new Product
        {
            Name = name,
            Sku = sku,
            Price = price,
            Department = department,
            StockQuantity = stockQuantity
        };

        Products.Add(product);
        ProductsBySku.Add(product.Sku, product); 
        AnsiConsole.MarkupLine("[green]Product added successfully.[/]");
        Pause();


    }



    


    // updates a current product:
    private static void UpdateProduct()
    {
        AnsiConsole.Clear(); 

        if(Products.Count == 0)
        {
            AnsiConsole.MarkupLine("[yellow]There are no products to update.[/]");
            Pause();
            return;
        }

        string selectedSku = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
            .Title("Choose a product:")
            .AddChoices(Products.Select(product => product.Sku)));

        Product product = Products.Find(product => product.Sku == selectedSku);

        product.Name = AnsiConsole.Prompt(
        new TextPrompt<string>("Name:")
        .DefaultValue(product.Name)
        .Validate(value => !string.IsNullOrWhiteSpace(value)
        ? ValidationResult.Success()
        : ValidationResult.Error("[red]Name is required.[/]")))
        .Trim();

        product.Department = AnsiConsole.Prompt(
        new SelectionPrompt<string>()
        .Title("Department:")
        .AddChoices(Departments));

        product.Price = AnsiConsole.Prompt(
         new TextPrompt<decimal>("Price:")
         .DefaultValue(product.Price)
          .Validate(value => value >= 0
          ? ValidationResult.Success()
          : ValidationResult.Error("[red]Price cannot be negative.[/]")));


        product.StockQuantity = AnsiConsole.Prompt(
           new TextPrompt<int>("Stock Quantity:")
           .DefaultValue(product.StockQuantity)
           .Validate(value => value >= 0
           ? ValidationResult.Success()
           : ValidationResult.Error("[red]Stock quantity cannot be negative.[/]")));

        AnsiConsole.MarkupLine("[green]Product updated successfully.[/]");
        Pause(); 

    }



    // method that finds a product by the corresponding UUID. 
    private static void FindProductBySku()
    {
        AnsiConsole.Clear();

        string sku = AnsiConsole.Ask<string>("Enter product SKU:"); 

        if(!ProductsBySku.TryGetValue(sku, out Product? product))
        {
            AnsiConsole.MarkupLine($"[yellow]No Product was found with SKU {Markup.Escape(sku)}.[/]");
            Pause();
            return;
        }

        var table = new Table()
            .Title("[green]Product Details[/]")
            .AddColumn("Field")
            .AddColumn("Value")
            .AddRow("Name", Markup.Escape(product.Name))
            .AddRow("SKU", Markup.Escape(product.Sku))
            .AddRow("Department", Markup.Escape(product.Department))
            .AddRow("Price", product.Price.ToString())
            .AddRow("Stock", product.StockQuantity.ToString());

        AnsiConsole.Write(table);
        Pause(); 


    }



    // manages products by tags: 
    private static void ManageProductTags()
    {
        AnsiConsole.Clear();

        if(Products.Count == 0)
        {
            AnsiConsole.MarkupLine("[yellow]There are no products.[/]");
            Pause();
            return;
        }

        string sku = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
            .Title("choose a product:")
            .AddChoices(Products.Select(product => product.Sku)));

        Product product = ProductsBySku[sku];
        bool returnToMainMenu = false; 

        while(!returnToMainMenu)
        {
            AnsiConsole.Clear();
            ShowProductTags(product);

            string choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                .Title($"Manage tags for [green]{Markup.Escape(product.Name)}[/]")
                .AddChoices("Add Tag", "Remove Tag", "Return"));


            switch(choice)
            {
                case "Add Tag":
                    AddProductTag(product);
                    break;
                case "Remove Tag":
                    RemoveProductTag(product);
                    break;
                case "Return":
                    returnToMainMenu = true;
                    break;
            }
        }
    }




    // shows a product by the corresponding tag:
    private static void ShowProductTags(Product product)
    {
        AnsiConsole.MarkupLine($"[green]Product Tags - {Markup.Escape(product.Name)}[/]"); 

        if(product.Tags.Count == 0)
        {
            AnsiConsole.MarkupLine("[grey]NO tags assigned.[/]");
            return;
        }

        foreach(string tag in product.Tags.OrderBy(tag => tag))
        {
            AnsiConsole.MarkupLine($"- {Markup.Escape(tag)}"); 
        }
    }




    // adds a product tag:
    private static void AddProductTag(Product product)
    {
        string tag = AnsiConsole.Ask<string>("Tag to add:").Trim(); 

        if(string.IsNullOrWhiteSpace(tag))
        {
            AnsiConsole.MarkupLine("[red]A tag cannot be empty.[/]");
        }else if(product.Tags.Add(tag))
        {
            AnsiConsole.MarkupLine("[green]Tag Added.[/]");
        } else
        {
            AnsiConsole.MarkupLine($"[yellow]The tag {Markup.Escape(tag)} is already assigned.[/]");
        }
        Pause();
    }


    //removes a product by tag:
    private static void RemoveProductTag(Product product)
    {
        if(product.Tags.Count == 0)
        {
            AnsiConsole.MarkupLine("[yellow]This product has no tags[/]");
            Pause();
            return;
        }

        string tag = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
            .Title("Choose a tag to remove:")
            .AddChoices(product.Tags.OrderBy(tag => tag)));

        product.Tags.Remove(tag);
        AnsiConsole.MarkupLine("[green]Tag removed.[/]");
        Pause();  
    }


    // the product methods all pause before returning:
    private static void Pause()
    {
        AnsiConsole.MarkupLine("[grey]Press any key to return...[/]");
        Console.ReadKey(intercept: true);
    }















    // just for practice purposes: 
    public static void PracticeExercises()
    {

       // // ARRAYS:
       // Console.WriteLine(Departments[0]); // Electronics.
       // Console.WriteLine(Departments[^1]); // Sports.

       // Departments[0] = "Candy";
       // int length = Departments.Length;
       // Console.WriteLine(length); // 5

       // int homeIndex = Departments.IndexOf("Home");
       // Console.WriteLine(homeIndex); // 3

       // string[] departmentCopy = new string[Departments.Length];
       // Array.Copy(Departments, departmentCopy, Departments.Length);
       // Array.Sort(departmentCopy);
       // Console.WriteLine("--------------");


       // // LISTS: 
       // var products = new List<string>();
       // products.Add("Wireless mouse");
       // products.Add("Coffee Beans");

       // Console.WriteLine(products.Count); // 2
       // Console.WriteLine(products.Capacity);  // at least 2

       // products.AddRange(["Socks", "Deodorant"]);
       // products.Insert(1, "Desk Lamp"); // Wireless Mouse, Desk Lamp, Coffee Beans, Socks, Deodorant. 
       // foreach (string product in products)
       // {
       //     Console.WriteLine(product);
       // }


       // Console.WriteLine(products[0]);  // Wireless Mouse.
       // Console.WriteLine(products[^1]);  // Deodorant
       // products[0] = "Keyboard";
       // Console.WriteLine(products[0]);


       // bool hasCoffee = products.Contains("Coffee"); // False
       // int socksIndex = products.IndexOf("Socks"); // [3]

       // /* inside of it is a lambda expression (mini, unnamed function), that defines the search condition. Where
       //  name is a temporary variable representing each individual item as the loop checks the list, 
       // =>: lambda operator, which is read as "such that". name.Length > 5: condition being tested*/
       // bool hasLongName = products.Exists(name => name.Length > 5); // True
       // string? firstWithS = products.Find(name => name.StartsWith('S')); // Socks


       // // removing elements:
       //// bool removed = products.Remove("Desk Lamp"); // True
       // products.RemoveAt(0); // removes element at index 0 
       // int removedCount = products.RemoveAll(name => name == "Deodorant"); // 1
       //                                                                     // products.Clear(); // removes everything
       // Console.WriteLine("------------");


       // foreach (string product in products)
       // {
       //     Console.WriteLine(product);
       // }

       // products.Sort();
       // products.Reverse();
       // Console.WriteLine("------------");


       // // Dictionary TKey   TValue
       // Dictionary<string, decimal> prices = new();
       // prices.Add("ELE-001", 29.99m);
       // prices.Add("GRO-004", 14.50m);

       // Console.WriteLine(prices["ELE-001"]); // 29.99

       // //var productsBySku = new Dictionary<string, string>
       // //{
       // //    ["ELE-001"] = "Wireless mouse",
       // //    ["GRO-004"] = "Coffee Beans"
       // //};

       // // Throws ArguementException because ELE-001 already exists.
       // //productsBySku.Add("ELE-001", "Keyboard"); 

       // // ADDING PAIRS SAFELY:

       // var stocksBySku = new Dictionary<string, int>();
       // stocksBySku.Add("ELE-001", 12);

       // bool added = stocksBySku.TryAdd("GRO-004", 20);
       // bool duplicateAdded = stocksBySku.TryAdd("ELE-001", 99);

       // Console.WriteLine(added); // True
       // Console.WriteLine(duplicateAdded); // False



       // // READING VALUES SAFELY: 
       // if(stocksBySku.TryGetValue("ELE-001", out int stock))
       // {
       //     Console.WriteLine($"Stock: {stock}");
       // } else
       // {
       //     Console.WriteLine("Product not found.");
       // }


       // // UPDATING AND REMOVING PAIRS: 

       // var reassignedStock = stocksBySku["ELE-001"] = 15;
       //// bool removed = stocksBySku.Remove("GRO-004");
       // //Console.WriteLine(removed);
       // Console.WriteLine(reassignedStock);

       //// stocksBySku.Clear();



       // // ITERATING THROUGH A DICTIONARY: 
       // foreach(KeyValuePair<string, int> pair in stocksBySku)
       // {
       //     Console.WriteLine($"{pair.Key}: {pair.Value}"); 
       // }

       // foreach(string sku in stocksBySku.Keys)
       // {
       //     Console.WriteLine(sku); 
       // }

       // foreach(int quantity in stocksBySku.Values)
       // {
       //     Console.WriteLine(quantity); 
       // }

       // Console.WriteLine("---------");


       // // STRING KEYS AND COMPARERS: 
       // var productsBySku = new Dictionary<string, Product>(
       //     StringComparer.OrdinalIgnoreCase);

       // productsBySku["ELE-001"] = null; 

       // productsBySku.ContainsKey("ELE-001"); // True
       // productsBySku.ContainsKey("ele-001"); // also True

        //HASHSETS:
        //var tags = new HashSet<string>();

        //bool firstAdd = tags.Add("wireless");

        //bool hasWireless = tags.Contains("wireless");
        //bool removed = tags.Remove("wireless");

        //Console.WriteLine(hasWireless);// True
        //Console.WriteLine(removed); // True
        //tags.Clear(); 


        //var tags = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        //tags.Add("wireless");
        //tags.Add("accessory"); 
        //bool addedAgain = tags.Add("WIRELESS");
        //Console.WriteLine(addedAgain); // false

        //foreach(string tag in tags)
        //{
        //    Console.WriteLine(tasg);
        //}


        //var mouseTags = new HashSet<string>(["wireless", "computer", "accessory"]);
        //var keyboardTags = new HashSet<string>(["wireless", "computer", "peripheral"]);

        //var allTags = new HashSet<string>(mouseTags);
        //allTags.UnionWith(keyboardTags); // wireless, computer, accessory, peripheral

        //var sharedTags = new HashSet<string>(mouseTags);
        //sharedTags.IntersectWith(keyboardTags); // wireless, computer


        //var mouseOnlyTags = new HashSet<string>(mouseTags);
        //mouseOnlyTags.ExceptWith(keyboardTags); // accessory


        //var requiredTags = new HashSet<string>(["computer", "wireless"]);

        //bool hasEveryRequiredTag = mouseTags.IsSupersetOf(requiredTags);
        //bool requirementsFitMouse = requiredTags.IsSubsetOf(mouseTags);
        //bool sharesAnyTag = mouseTags.Overlaps(keyboardTags);
        //bool exactlyEqual = mouseTags.SetEquals(keyboardTags);




        //// STACKS:

        //var removedSkus = new Stack<string>();

        //removedSkus.Push("ELE-001");
        //removedSkus.Push("GRO-004");

        //Console.WriteLine(removedSkus.Pop()); // GRO-004
        //Console.WriteLine(removedSkus.Pop()); // ELE-001

        //// Push: 
        //var removedProducts = new Stack<Product>();

        //removedProducts.Push(mouse);
        //removedProducts.Push(coffee);
        //Console.WriteLine(removedProducts.Count); // 2

        //// Pop: removing the top value. 
        //Product productToRestore = removedProducts.Pop();
        //Console.WriteLine(productToRestore.Name); // Coffee


        //// Peeking: 
        //Product nextProduct = removedProducts.Peek();
        //Console.WriteLine(nextProduct.Name);
        //Console.WriteLine(removedProducts.Count); // Count remains unchanged .


        //if(removedProducts.TryPeek(out Product? nextProduct))
        //{
        //    Console.WriteLine($"Next to restore: {nextProduct.Name}");
        //}

        //if(removedProducts.TryPop(out Product? restoredProduct))
        //{
        //    Console.WriteLine($"Restoring: {restoredProduct.Name}"); 
        //}


        //foreach(Product product in removedProducts)
        //{
        //    Console.WriteLine(product.Name);
        //}




        // QUEUES: 

        var pendingOrderIds = new Queue<string>();

        pendingOrderIds.Enqueue("ORD-101");
        pendingOrderIds.Enqueue("ORD-102");
        pendingOrderIds.Enqueue("ORD-103");

        Console.WriteLine(pendingOrderIds.Dequeue()); // ORD-101
        Console.WriteLine(pendingOrderIds.Dequeue()); // ORD-102 




        var pendingOrders = new Queue<Order>();

        pendingOrders.Enqueue(firstOrder);
        pendingOrders.Enqueue(secondOrder);

        Console.WriteLine(pendingOrders.Count); // 2


        Order nextOrder = pendingOrders.Dequeue();
        Console.WriteLine(nextOrder.Id);


        Order nextOrder = pendingOrders.Peek();
        Console.WriteLine(nextOrder.Id);
        Console.WriteLine(pendingOrders.Count); // Count is unchanged. 


        if(pendingOrders.TryPeek(out Order? nextOrder))
        {
            Console.WriteLine($"Next order: {nextOrder.Id}");
        }

        if(pendingOrders.TryDequeue(out Order? processedOrder))
        {
            Console.WriteLine($"Processing: {processedOrder.Id}"); 
        }


        int position = 1; 
        foreach(Order order in pendingOrders)
        {
            Console.WriteLine($"{position}: {order.Id}");
            position++;
        }


        
    }

}


