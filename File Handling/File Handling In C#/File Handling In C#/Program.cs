//// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");

//string filePath = "example.txt";
//try 
//{ 
//    using (StreamWriter writer = new StreamWriter(filePath))
//    {
//        writer.WriteLine("Hello World");
//        writer.WriteLine("This is sample file");
//    }
//    using (StreamReader reader = new StreamReader(filePath))
//    {
//        string content = reader.ReadToEnd();
//        Console.WriteLine("File Content:");
//        Console.WriteLine(content);
//    }
//}
//catch (IOException ex)
//{
//    Console.WriteLine($"An I/O error occurred: {ex.Message}");
//}
//catch (Exception ex)
//{ 
//    Console.WriteLine($"An unexcepted error occurred: {ex.Message}");
//}


//File handling in C#
//string filePath = "example.txt";
//try
//{
//    using (StreamWriter writer = new StreamWriter(filePath))
//    {
//        writer.WriteLine("Hello World");
//        writer.WriteLine("This is sample file");
//        writer.WriteLine("Hello This is \nlamba chora");
//    }
//    using (StreamReader reader = new StreamReader(filePath))
//    {
//        string content = reader.ReadToEnd();
//        Console.WriteLine("File Content");
//        Console.WriteLine(content);
//    }
//}
//catch (IOException ex)
//{
//    Console.WriteLine($"An I/O error occurred: {ex.Message}"); 
//}

//LINQ In C#

//List<int> numbers = new() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
//var evenNumbers = from num in numbers
//                  where num % 2 == 0
//                  select num;
//Console.WriteLine(evenNumbers);
//foreach (var num in evenNumbers)
//{
//    Console.WriteLine(num);
//}

//Async and Await in C#

//async Task<int> FetchDataAsync()
//{
//    await Task.Delay(2000);
//    return 42;
//}

//Console.WriteLine("Your data is fetching...");
//int result = await FetchDataAsync();
//Console.WriteLine($"Data is Ready");