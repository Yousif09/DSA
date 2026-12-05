This is a course going over all the essential beginner data structures in C#:

(This will not go over: complexity analysis, big O notation, linked lists, trees, heaps, graphs, and 
advanced algorithms)... learn this later


Data structures have developed alongside computing itself. As early computers began processing larger and more
varied collections of information, programmers needed relaiable ways to organize values in memory and perform operations on them.

Some structures model information in a simple sequence. Others represent priorities, relationships, hierarchies, or
fast lookups. Many of the structures used in modern software were studied and refined during the early decades of computer sceincem
then incorportated into programming languages and their standard libraries.

From machine memory to Abstraction: 

	Early programmers worked close to hte machine and had to manage memory locations directly. Arrays provided a way to treat 
	adjacent memory locations as one indexed collection, making repeated data easier to manage. 

	As programming languages became more expensive, structures such as linked lists, stacks, queues, trees, graphs, 
	and hash tables gave programmers reusable models for common problems. These abstractions let developers focus on the
	behavior they need without handling every memory detail themselves.



WHy do these ideas still matter? 

	Modern languages such as C# provide ready-made collection types, but the underlying decisions have not disappeared.
	A List<T>, Queue<T>, Stack<T>, or Dictionary<TKey, TValue> behaves differently because each is built around a 
	different structure and purpose.






Arrays: 

	* The store management system needs a set of departments: Electronics, Groceries, Clothing, Home, and Sports. These departments will remain
	fixed in the first version of the application. We need one variable that can hold several related values in a defined order. We also know how many values there will
	be before the application starts. This is a natrual problem for our first data structure: an array. 

	* What is an array? An array is a collection that stores a fixed number of values of the same type. Each value occupies a numbered position called an
	index. We use that index to read or replace a particular value. Arrays are among the most fundamental data structures in programming. Many more flexible collections are 
	built on top of array-like storage internally. Which makes arrays a useful starting point for understanding how collections organize values. 

	* An array has one element type, such as string, int, or Product.
	* it's length is decided when the array is created.
	* it's elements are stored in a defined order.
	* Each element can be accessed using its numeric index.
	* The values can change, BUT the number of positions CANNOT change. 

	* You can also create an array by specifying its length before assigning its values. When C# creates an array like:
	string[] departments = new string[5] --> it immediately creates five positions. Until we assign strings to them, these positions contain 
	the default value for string, which is null. Numeric arrays begin with zeroes, and bool ararys begin with false
	C# arrays are (zero-indexed). First element is at index 0, the second is at index 1, and final element is at index (Length - 1).
	An array with three elements has valid indexes from 0 to 2. Trying to access index 3 causes an IndexOutOfRangeException at runtime. You can also use
	the index-from-end operator. departments[^1] means the last element, while departments[^2] means the second to last element.
	Unlike a normal index, ^1 refers to the final element, 0^ refers to the position after the end and cannot be used to read an element.

	* Length and Iteration: The Length property tells us how many elements an array contains:
	string[] departments = ["Electronics", "Groceries", "Clothing"];
	Console.WriteLine(departments.Length); // 3

	* use foreach loop when you want to process every element and do not need its index:
	foreach(string department in departments)  {
	   Console.WriteLine(department); 
	}

	* use a for loop when the index is part of the work. The condition uses <, not <= because
	Length propery is one greater than the final index. 
	for(int i=0; i < departments.Length; i++) {
	   
	   Console.WriteLine($"{i + 1}. {departments[i]}"); 

	   //1. Electronics
	   //2. Groceries... and so on

	}



	* Arrays are fixed-size, Not read-only: A fixed size does NOT mean that an array's elements are permanent. We can 
	replace a value at an existing index:

	string[] departments = ["Electronics", "Groceries", "Clothing"];
	departments[1] = "Food"; 
	Console.WriteLine(departments[1]); // Now says Food instead of groceries.

	* What we can NOT do is add a sixth position to something like a five-element array or remove one of its positions.
	To represent a different number of elements, we must create another array with a different length and copy the values we want to 
	keep. That limitation is useful when the number of values is genuinely fixed, for example something like departments in a store that are already defined. 
	It becomes inconvenient when values need to be added and removed regularly. Later, List<T> will solve that problem.

	* Arrays are Reference Types: an array is a reference type, even when it contains value types such as int. Assigning an array
	variable to another variable does NOT duplicate its elements. But variables refer to the same array. 
	int[] original = { 10, 20, 30 };
	int[] sameArray = original;

	sameArray[0] = 99;
	Console.WriteLine(original[0]); 

	* Changing the array through sameArray is visible through original because there is only one array. When you need an independent copy, create a
	new array and copy the elements. 

	int[] original = { 10, 20, 30 };
	int[] copy = new int[original.Length];

	Array.Copy(original, copy, original.Length);
	copy[0] = 99;

	Console.WriteLine(original[0]); // 10
	Console.WriteLine(copy[0]); // 99 


	* Useful Array Operations: The Array class provides static methods for common operations: 
		string[] departments = {"Electronics", "Sports", "Home"}; 
		int homeIndex = Array.IndexOf(departments, "Home");
		Console.WriteLine(homeIndex); //2

		Array.Sort(departments); // Electronics, Home, Sports
		Array.Reverse(departments); // Sports, Home, Electronics (reversed order of the sort function) 

		* Array.IndexOf returns the matching elements index or -1 when no match exists. Array.Sort and Array.Reverese modify 
		the original array rather than producing a seperate result. Always ask yourself if the original order is acceptable before sorting or
		reversing an array. If the order has meaning, make a copy first. 


		* Multidimensional Arrays and Jagged Arrays: Most arrays in everyday application code are one-dimensional, but C# also supports
			rectangular multidimensional arrays. A two-dimensional array uses two indexes, often visualized as rows and columns: 

			regular two dimensional array: 
			string[,] shelfLocations =
			{
				{"A1", "A2", "A3" }, // row 0
				{"B1", "B2", "B3" } // row 1

			};

			Console.WriteLine(shelfLocations[0, 1]); // A2
			Console.WriteLine(shelfLocations[1, 2]); // B3


			Jagged Array: a jagged array is an array whose elements are themselves arrays. Each inner array can have a 
			different length. 
			
			string[][] productByAisle = [

				["Cofee", "Tea"],
				["Bread", "Rice", "Pasta"],
				["Soap"]

			 ];

			Console.WriteLine(productByAisle[1][2]); //pasta

			* You should regonize both forms, but our department feature needs only a simple one dimensional array. Choose
				additional dimensions only when the data genuinely has a grid or nested shape.

			* So When should you use an array?:
				An array is a good choice when: 
				 
				 * You know the number of elements when the array is created.
				 * That number will NOT change while the array is being used. 
				 * The values all share one element type.
				 * Their order matters or you need to access them by position
				 * A simple, direct collection is preferable to a growable, dynamic one.

				 An array is usually not the best choice when the collection needs frequent additions or removals, when each
				 value needs a meaningful lookup key, or when duplicate values must be prevented automatically. 








List<T> Fundamentals: 

	Our store departments work well in an array because their number if fixed. But products are different. While the
	application runs, users need to add products, update them, and eventually remove them. We could create a larger array and manually
	copy elements whenever the collection changes, but that would add repetitive bookkeeping to a common task. .NET
	provides a collection designed for this situation: List<T>

	* What is List<T>: List<T> is an ordered, generic collection whose size can change. The T is a type parameter. When we create a
	   List<string>, every element is a string. A List<Product> stores Product objects. 

	   * A list keeps its elements in a defined order.
	   * it uses zero-based indexes just like an array. 
	   * Elements can be added, inserted, replaced, and removed.
	   * Its Count changes as elements are added or removed. 
	   * its generic element type gives compile-time type safety. 

	   Internally, List<T> uses an array-like storage area. When that storage becomes full , the list creates a 
	   larger area and moves its elements. The collection handles this process for us, which gives us convenient growth while preserving
	   indexed access.

	   * creating an empty list when the values will arrive later: 
	   
	   var products = new List<string>(); 

	   When values are already known, initalize the list with a collection expression:
	   List<string> products = {

	       "Wireless mouse",
		   "Coffee Beans",
		   "Running Shoes"
	   };

	   The explicit type on the left tells the compiler to create a list from the collection expression. Using 
	   var products { } does not provide enough information for the compiler to determine the collection type.
	   
	   * Count and Capacity: A list has two related measurements. Count is the number of elements currently in the list. Capacity is the
			number of elements its internal storage can currently hold before it needs to grow. 

			
        // LISTS: 
        var products = new List<string>();
        products.Add("Wireless mouse");
        products.Add("Coffee Beans");

        Console.WriteLine(products.Count); // 2
        Console.WriteLine(products.Capacity);  // at least 2
	
		Most application code should make decisions using Count. Capacity is an implementation detail that 
		can occasionally help you when you already know a collection will become large, but you should not treat it as 
		the number of meaningful elements. 

		Adding and Inserting Elements: Add places one element at the end. AddRange appends several elements. Insert places
		an element at a particular index and shifts later elements to make space. 

		products.AddRange([ "Socks", "Deodorant"]);
        products.Insert(1, "Desk Lamp"); // Wireless Mouse, Desk Lamp, Coffee Beans, Socks, Deodorant. 
        foreach(string product in products)
        {
            Console.WriteLine(product);
        }

		* Use Insert only when a specific position matters. If order is not important, adding at the end communicates the intention more clearly.
		An invalid insertion index throws ArgumentOutOfRangeException.

		* Reading and Updating Elements: Lists use the same index syntax as arryays. Valid indexes run from Zero to Count -1. 
		Console.WriteLine(products[0]);  // Wireless Mouse.
        Console.WriteLine(products[^1]);  // Deodorant
        products[0] = "Keyboard"; 
        Console.WriteLine(products[0]);

		* The index changes an existing position, it does not add a new one. Writing products[3] = "Lamp" when the Count is 
		three throws an Exception. Use Add to create a new element. 

		* Finding Elements: Lists provide methods for common searches. Contains checks for a value, IndexOf returns its position, 
		   Exists checks whether any element matches a condition, and Find returns the first match: 

			bool hasCoffee = products.Contains("Coffee"); // False
			int socksIndex = products.IndexOf("Socks"); // [3]

			/* inside of it is a lambda expression (mini, unnamed function), that defines the search condition. Where
			 name is a temporary variable representing each individual item as the loop checks the list, 
			=>: lambda operator, which is read as "such that". name.Length > 5: condition being tested*/
			bool hasLongName = products.Exists(name => name.Length > 5); // True
			string? firstWithS = products.Find(name => name.StartsWith('S')); // Socks

			Find returns the elements types dfefault value when there is no match, so reference type result 
			SHOULD be checked for null. 



		 * Removing Elements: Lists supports several form of removal:
        
			bool removed = products.Remove("Desk Lamp"); // True
			products.RemoveAt(0); // removes element at index 0 
			int removedCount = products.RemoveAll(name => name == "Deodorant"); // 1
			products.Clear(); // removes everything

			Remove returns false when it cannot find the value. RemoveAt throws when the index is invalid. RemoveAll
			returns the number of matching elements to be removed.

			Not yet in this project will a product removal be added to the store. This is because we will combine removal with Stack<T> so the user
			can undo the most recent removal. 

			

		* Iteration and Sorting: use foreach when you need each element and for loop when the index matters. Do not add or
		   remove elements inside a foreach loop; changing the collection while it is being enumerated causes an execption. 
		   
		   
			foreach(string product in products)
			{
				Console.WriteLine(product);
			}

			products.Sort();
			products.Reverse();

			* Sort and Reverse mutate the original list. Custom objects need a comparison rule. For example:
			   products.Sort((left, right) => left.Name.CompareTo(right.Name)) : this sorts product objects by name.




		* Array or List?
		   
		   * Choose an array when the number of elements is fixed and indexed storage is the clearest representation.
		   * Choose List<T> when elements need to be added or removed while the collection is in use.
		   * Both collections are ordered, zero-indexed, generic, iterable, and allow duplicate values.
		   * Neither structure automatically provides meaningful key-based lookup or uniqueness rule. Later structures will introduce collections for that.
		   










Dictionary<TKey, TValue>: 


	* This product list is excellent for displaying products in order, but finding one product by an SKU (the identifier code) requires searching through the
	   entire list. An SKU is not merely a position; it is a meaningful, unique identifier. that makes this feature a natural fit for Dictionary<TKey, TValue>

	   What is a Dictionary? A dictionary stores pairs. Each pair contains a key and a value. The key identifies the value, much like a word identifies its definition
	   in a printed dictionary. 
		   Dictionary<string, decimal> prices = new();
		   prices.Add("ELE-001", 29.99m);
		   prices.Add("GRO-004", 14.50m);

		   Console.WriteLine(prices["ELE-001"]); // 29.99

		   * Here, string is the key type and decimal is the value type. A store dictionary can instead map a string SKU to an entire
		     Product object: Dictionary<string, Product>

		   * Keys MUST be unique: A dictionary cannot contain the same key twice. Two products may share a price or department because
		     values do NOT need to be unique, but each SKU key must identify only one product. 

		        var productsBySku = new Dictionary<string, string>
				{
					["ELE-001"] = "Wireless mouse",
					["GRO-004"] = "Coffee Beans"
				};

				// Throws ArguementException because ELE-001 already exists.
				//productsBySku.Add("ELE-001", "Keyboard"); 

				The indexer uses square brackets. During initialization it adds the pairs. On an existing dictionary, 
				assigning through the indexer adds a missing key or replaces the value of an existing key. Use that behavior 
				deliberately; it can overwrite data. 

		  * ADDING PAIRS SAFELY:

			var stocksBySku = new Dictionary<string, int>();
			stocksBySku.Add("ELE-001", 12);

			bool added = stocksBySku.TryAdd("GRO-004", 20);
			bool duplicateAdded = stocksBySku.TryAdd("ELE-001", 99);

			Console.WriteLine(added); // True
			Console.WriteLine(duplicateAdded); // False

			Add throws when the Key already exists. TryAdd returns false instead. Both are useful: 
			choose whether a duplicate represents an exceptional programming mistake or an expected condition that the application 
			should handle. 


		
		* Reading Values Safely: 
		
        // READING VALUES SAFELY: 
        if(stocksBySku.TryGetValue("ELE-001", out int stock))
        {
            Console.WriteLine($"Stock: {stock}");
        } else
        {
            Console.WriteLine("Product not found.");
        }

		Reading stocksBySku["MISSING"] throws KeyNotFoundException. TryGetValue is usually the best choice when a 
		key comes from user input because a missing value is a normal possibility. It checks for the key and retrieves its value
		in one operation. ContainsKey answers only whether a key exists. Avoid checking with ContainsKey and then reading with the 
		indexer when TryGetValue can do both jobs clearly.



		* Updating and Removing Pairs: 

		// UPDATING AND REMOVING PAIRS: 
        var reassignedStock = stocksBySku["ELE-001"] = 15;
        bool removed = stocksBySku.Remove("GRO-004");
        Console.WriteLine(removed);
        Console.WriteLine(reassignedStock);

        stocksBySku.Clear();

		Assigning through the indexer changes the value associated with a key. Remove returns whether a pair was removed, and 
		Clear removes every pair. Removing a dictionary entry does not destory an object that may also be referenced elsewhere. 



		* Iterating through a Dictionary: 
		// ITERATING THROUGH A DICTIONARY: 
        foreach(KeyValuePair<string, int> pair in stocksBySku)
        {
            Console.WriteLine($"{pair.Key}: {pair.Value}"); 
        }

        foreach(string sku in stocksBySku.Keys)
        {
            Console.WriteLine(sku); 
        }

        foreach(int quantity in stocksBySku.Values)
        {
            Console.WriteLine(quantity); 
        }

		Enumerating the dictionary produces KeyValuePair<TKey, TValue> values. The Keys and Values properties provide views
		of only one side of the pairs. Do NOT depend on dictionary order to communicate business meaning; use a list when ordered presentation is the 
		requirement. 




		* String Keys and Comparers:
		
        // STRING KEYS AND COMPARERS: 
        var productsBySku = new Dictionary<string, Product>(
            StringComparer.OrdinalIgnoreCase); 

		By deafult, string keys are case-sensitive, so ELE-001 and ele-001 are different keys. SKU input
		should not fail because of letter casing, so the store uses StringComparer.OrdinalIgnoreCase. The comparer belongs
		to the dictionary applies consistently to additions and lookups. 

		A string comparer is the rule the dictionary uses to decide whether two string keys are equal. Ordinal compares their
		character values rather than  applying the language rules of a particular culture. IgnoreCase makes uppercase and lowercase versions compare as equal.
		This culture-independent behavior is appropriate for identifiers such as SKUs, file extensions, protocol values, and internal codes.

		 var productsBySku = new Dictionary<string, Product>(
         StringComparer.OrdinalIgnoreCase);

        productsBySku["ELE-001"] = null; 

        productsBySku.ContainsKey("ELE-001"); // True
        productsBySku.ContainsKey("ele-001"); // also True




		* List or Dictionary? 
		  
		  * Use List<T> when values form an ordered sequence and you work with positions or the whole collection.
		  * Use Dictionary<Tkey, TValue> when a unique key is the natural way to locate a value.
		  * A dictionary is NOT a replacement for every list. The store keeps its Product list for ordered display.
		  * The store adds a dictionary as an index for direct SKU lookup. 

		Using both collections means the application must keep them synchronized. Later applications might choose an authoritative collection or hide
		synchronization inside a dedicated service. Here, maintaing both explicitly makes their different purposes visible. 












HashSet<T>: 

	* Products can have descriptive tags such as wireless, computer, and accessory. A product should never contain the same tag
	  twice, even if a user types it with different capitalization. This requirement introduces HashSet<T>. Using HashSets we will build the
	  store's Manage Product Tags feature.

	* So what is a HashSet? A HashSet<T> is a collection of unique values. It answers a simple question clearly
	  which is: (is the value a member of the set?) Unlike a dictionary, it stores values by themselves rather than key-value pairs.

	    //HASHSETS:
        var tags = new HashSet<string>();

        tags.Add("wireless");
        tags.Add("computer");
        tags.Add("accessory");

        Console.WriteLine(tags.Count); //3


	A set has no indexer, so tags[0] does NOT compile. a tag's membership matters, its numbered position does NOT. 

	* Duplicates are rejected: 
		var tags = new HashSet<string>();

        bool firstAdd = tags.Add("wireless");
        bool secondAdd = tags.Add("wireless");
        Console.WriteLine(firstAdd); // true
        Console.WriteLine(secondAdd); //false
        Console.WriteLine(tags.Count); //1 

	Add returns true when the value was added and false when an equal value already existed. It does NOT throw for a duplicate. 
    That return value lets the store show a useful message without first performing a seperate membership check. 



	* Contains, Remove, and Clear: 

		var tags = new HashSet<string>();
        bool firstAdd = tags.Add("wireless");

        bool hasWireless = tags.Contains("wireless");
        bool removed = tags.Remove("wireless");

        Console.WriteLine(hasWireless);// True
        Console.WriteLine(removed); // True
        tags.Clear(); 

	Contains tests membership. Remove returns whether an item was present and removed. Clear empties the whole set. These operations
	express the language of a set directly.



    * Case-Insensitive Tags: 

	    var tags = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        tags.Add("wireless");
        bool addedAgain = tags.Add("WIRELESS");
        Console.WriteLine(addedAgain); // false


    Just like the SKU dictionary, a string HashSet accepts a comparer. 
	StringComparer.OrdinalIgnoreCase makes wireless, Wireless, and even WIRELESS equal for membership purposes. The set keeps the 
	spelling o fhte first value that was successfully added. 



    * Iterating and Ordering: 

	  foreach(string tag in tags)
        {
            Console.WriteLine(tag);
        }

		
	A HashSet can be enumerated, but its order should NOT represent business meaning. If the UI
	needs alphabetical tags, create an ordered view when displaying them, for example:
	tags.OrderBy(tag => tag). The set remains responsible for uniqueness; the query handles presentation order. 




	* Set Operation: HashSet also supports operations from mathematical sets. You do not need advanced mathematics to use them; each
	  method answers a practical collection question. 


	    var mouseTags = new HashSet<string>(["wireless", "computer", "accessory"]);
        var keyboardTags = new HashSet<string>(["wireless", "computer", "peripheral"]);

        var allTags = new HashSet<string>(mouseTags);
        allTags.UnionWith(keyboardTags); // wireless, computer, accessory, peripheral

        var sharedTags = new HashSet<string>(mouseTags);
        sharedTags.IntersectWith(keyboardTags); // wireless, computer


        var mouseOnlyTags = new HashSet<string>(mouseTags);
        mouseOnlyTags.ExceptWith(keyboardTags); // accessory


	* UnionWith: Keeps every value that appears in either set. (combines them)
	* IntersectWith: keeps only valeus SHARED by both sets
	* ExceptWith: removes values found in the other set.
	* SymmetricExceptWith: keeps values found in only one of the sets. 

	These methods modify the set on which they are called. The examples create copies first so the original product
	tags remain unchanged



	* Set Relationship Checks:

	
        var requiredTags = new HashSet<string>(["computer", "wireless"]);

        bool hasEveryRequiredTag = mouseTags.IsSupersetOf(requiredTags);
        bool requirementsFitMouse = requiredTags.IsSubsetOf(mouseTags);
        bool sharesAnyTag = mouseTags.Overlaps(keyboardTags);
        bool exactlyEqual = mouseTags.SetEquals(keyboardTags);


	A subset contains no values outside the other set. A superset contains every value from the other set. 
	Overlaps asks whether at least one value is shared, while SetEquals asks whether both sets contain exactly 
	the same values regardless of enumeration order. 


	* List, Dictionary, or HashSet?

	  * Use List<T> for an ordered, growable sequence that may contain duplicates.
	  * Use Dictionary<TKey, TValue> When a unique key identifies a corresponding value.
	  * Use HashSet<T> when each value must appear at most once and membership is the main concern.
	  * Choose based on the meaning and operations required by the feature, not merely because one type is familiar.

    * In summary: 

		* A HashSet<T> stores unique values and models membership 
		* Add returns false instead of inse
		* A comparer defines equality consistently for string values
		* Set operations combine, compare, and subtract groups of unique values.
		* Each Product now owns a case-insensitive HashSet of tags.











Stack<T>: 


	* The store can add and update products, but it cannot remove safely. A removal feature becomes much friendlier
	  when useers can undo a mistake. Undo naturally introduces Stack<T>, removed products will be placed on a stack. The most
	  recently removed product will be the first one restored. 

	* What is a Stack? A stack is a collection that follows Last in, First out, commonly shortened to LIFO. 
	  Values enter and leave from the same end, called the top. 

	    var removedSkus = new Stack<string>();

        removedSkus.Push("ELE-001");
        removedSkus.Push("GRO-004");

        Console.WriteLine(removedSkus.Pop()); // GRO-004
        Console.WriteLine(removedSkus.Pop()); // ELE-001

	* ELE-001 was entered first, but GRO-004 entered last and therefore left first. A stack does NOT 
	  let the user choose an arbitrary item to remove from the middle; its behavior is deliberately restricted. 

	 
	* Push: Place a value on top:

	
        var removedProducts = new Stack<Product>();

        removedProducts.Push(mouse);
        removedProducts.Push(coffee);
        Console.WriteLine(removedProducts.Count); // 2

	* Push adds a value to the top of the stack. After these calls, Coffee is going to be on top of mouse. 
	  And Count reports how many removed products are available to restore.
	  

	* Pop: Remove the Top value:
		
		Product productToRestore = removedProducts.Pop();
        Console.WriteLine(productToRestore.Name); // Coffee

	* Pop returns and removes the top value. Calling it on an empty stack throws an
	  InvalidOperationException, so applications must handle the empty case. 


	* Peek: Inspect without removing:

		Product nextProduct = removedProducts.Peek();
        Console.WriteLine(nextProduct.Name);
        Console.WriteLine(removedProducts.Count); // Count remains unchanged .

	* Peek returns the top value without removing it. It is useful when the store needs to validate or preview
	  the next product before deciding whether restoration can continue. Like Pop, Peek throws 
	  when the stack is empty. 



	* TryPop and TryPeek:

		The Try methods return false when the stack is empty instead of throwing. Use
		TryPeek when validation must happen before removal. Use TryPop when taking the value 
		immediately is safe.  



	* Enumerating a Stack:

	     
        foreach(Product product in removedProducts)
        {
            Console.WriteLine(product.Name);
        }

	* Enumeration visits the stack from top to bottom. So the most recently removed
	  Product appears first. A foreach loop does NOT pop values; count remains unchanged. 



	* So when should you use a Stack?

	  * Use a stack when the most recent item must be procesed first. 
	  * Stacks are natural for undo histories, nested operations, backtracking, and temporary work 
	     that must be reversed. 
	  * Do NOT use a stack when users need indexed access or arbitrary removal. 
	  * Do NOT use a stack when the oldest item must be processed first; that behavior belongs to a queue. 









Queue<T>:

	* The store now needs to accept customer orders and process them fairly. The first order created should be the
	  first order processed. This rule introduces Queue<T>, this is where the first-in, first-out behavior
	  is explained, and essentially complete the pending order menu around the Queue<Order> 


    * What is a Queue? A queue is a collection that follows First in, First Out, commonly shorted to FIFO. New values
	  join at the back, while processing happens at the front. 

        var pendingOrderIds = new Queue<string>();

        pendingOrderIds.Enqueue("ORD-101");
        pendingOrderIds.Enqueue("ORD-102");
        pendingOrderIds.Enqueue("ORD-103");

        Console.WriteLine(pendingOrderIds.Dequeue()); // ORD-101
        Console.WriteLine(pendingOrderIds.Dequeue()); // ORD-102 


	* ORD-101 entered first and therefore left first. Unlike a stack, the newest item does not jump
	  ahead of older work. 

	* Enqueue: Join the Back

        var pendingOrders = new Queue<Order>();

        pendingOrders.Enqueue(firstOrder);
        pendingOrders.Enqueue(secondOrder);

        Console.WriteLine(pendingOrders.Count); // 2

	* Enqueue places a value at the back. The first order remains at the front while later
	  orders line up behind it. 


	* Dequeue: Process the Front: 

        Order nextOrder = pendingOrders.Dequeue();
        Console.WriteLine(nextOrder.Id);

	* Dequeue returns and removes the value at the front of the queue. Calling it on an empty qeue throws
	  an InvalidOperationException, so the empty case must be handled. 
	


	* Peek: Insepct the Next Order. 


		Order nextOrder = pendingOrders.Peek();
        Console.WriteLine(nextOrder.Id);
        Console.WriteLine(pendingOrders.Count); // Count is unchanged. 

	* Peek returns the front value without removing it. The store can preview or validate the
	  Next order before processing it. Peek also throws when the queue is empty. 




	* TryDequeue and TryPeek:

        if(pendingOrders.TryPeek(out Order? nextOrder))
        {
            Console.WriteLine($"Next order: {nextOrder.Id}");
        }

        if(pendingOrders.TryDequeue(out Order? processedOrder))
        {
            Console.WriteLine($"Processing: {processedOrder.Id}"); 
        }


	* The Try methods return false when the queue is empty. Use TryPeek when the order must remain
	  pending during validation, and TryDequeue when it is safe to take the next Order immediately. 


	* Enumerating a Queue:

        int position = 1; 
        foreach(Order order in pendingOrders)
        {
            Console.WriteLine($"{position}: {order.Id}");
            position++;
        }


	* Enumeration visits the queue from front to the back, which is exactly the pending processing order. a 
	  foreach loop does NOT dequeue anything, so it is safe for a View Pending ORders screen. 


	* Queue or Stack?

		* A Queue<T> processes the oldest waiting value first: FIFO (first-in first-out)
		* A Stack<T> processes the newest value first: LIFO (Last-in first-out) 
		* Pending orders use a queue because customers should be served in arrival order. 
		* Removed Products use a stack because undo should reverse the most recent removal . 

		The two collections expose similarly restricted access, but they solve opposite ordering problems. Choosing
		Correctly depends on which end of the history the application must process next. 

	* So when should you use a queue? 

	   * Use a queue when work must be handled in arrival order
	   * Queues are natural for orders, print jobs, support requests, messages, and background tasks. 
	   * Do not use a queue when users need indexed or arbitrary access 
	   * Do not use a queue when the newest action must be reversed first; use a stack for that behavior. 