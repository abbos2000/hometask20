//classtask

//Task1
// List<int> numbers = new List<int>{ 5, 2, 9, 1, 7 };
// int max;
// max = numbers.Max();
// Console.WriteLine("Max number: " + max);

//Task2
// List<int> numbers = new List<int>{ 5, 2, 9, 1, 7 };
// int min;
// min = numbers.Min();
// Console.WriteLine("Min number: " + min);

//Task3
// List<int> numbers = new List<int>{ 1, 6, 8, 3, 10 };
// int count;
// count = numbers.Count(n => n >5);
// Console.WriteLine("Count: " + count);

//Task4
// List<double> numbers = new List<double> { 3.5, 2.7, 6.9, 1.2 };
// double average = numbers.Average();
// Console.WriteLine("The average value of all the elements in the list is: " + average);

//task5
// List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };
// List<int> evenNumbers = numbers.Where(n => n % 2 == 0).ToList();
// Console.Write("The numbers are: ");
// foreach (int number in evenNumbers)
// {
//     Console.Write("[" + " " + number + " " + "]" + " ");
// }
//task6

// List<bool> values = new List<bool> { true, true, true };
// bool allTrue = values.All(t => t == true);
// Console.WriteLine("Are all the values in the list true? " + allTrue);

//task7
// List<string> names = new List<string> { "alii", "Abbosjon", "muhammad", "sambaka" };
// var udalit = names.Remove("mahmud");
// Console.WriteLine("allthem: " + string.Join(", ", names));
// Console.WriteLine("Delete ?" + udalit);

//task8
// List<string> names = new List<string> { "Abbos", "Ali", "Abdumubin", "Rahmon" };
// var exists = names.Exists(l => l.Length == 5);
// Console.WriteLine("Found name with 5 letters:");
// Console.WriteLine(exists);

//task9
// Option(Add)
// List<string> names = new List<string> { "Ahmad" };
// names.Add("Akbar");
// Console.WriteLine("Dobavlen " + string.Join(", ", names));

// Option(AddRange)
// List<string> names = new List<string> { "Ahamd" };
// names.AddRange(new string[] { "Akbar", "Abdulloh" });
// Console.WriteLine("Dobavlen " + string.Join(", ", names));

// Option(Insert)
// List<string> names = new List<string> { "Ahmad" };
// names.Insert(0, "Abdurahmon");
// Console.WriteLine("Dobavlen " + string.Join(", ", names));

// Option(InsertRange)
// List<string> names = new List<string> { "Ahmad" };
// names.InsertRange(0, new string[] { "Akbar", "Abdulloh", "Abdurahmon" });
// Console.WriteLine("Dobavlen " + string.Join(", ", names));

//task10
// List<int> numbers = new List<int>();
// Random random = new Random();
// for (int i = 0; i < 5; i++)
// {
//     int randonNumber = random.Next(1, 5);
//     numbers.Add(randonNumber);
// }

// Console.WriteLine("RandomNumber: ");
// foreach (var number in numbers)
// {
//     Console.WriteLine(number);
// }


//hometask
//task1 

// List<string> fruits = new List<string>();

//task2

// fruits.AddRange(new string[] {"apple", "banana", "orange"});

//task3

// Console.WriteLine(string.Join(", ", fruits));

//task4

// var count = fruits.Count();
// Console.WriteLine(count);
// foreach (var item in fruits)
// {
//     Console.WriteLine(item);
// }

//task5

// var remove = fruits.RemoveAll(x => x == "banana");
// Console.WriteLine(string.Join(", " , fruits));

//task6

// bool check = fruits.Contains("apple");
// Console.WriteLine(check);

//task7

// List<string> copy = fruits.ToList();

//task8

// fruits.Clear();
// Console.WriteLine(fruits.Count());
// Console.WriteLine(string.Join(",", fruits));

//task9

// fruits.Insert(0, "grape");
// fruits.Add("apple");
// fruits.Add("banana");
// Console.WriteLine(string.Join(", ", fruits));

//task10

// string removed = fruits[1];
// fruits.RemoveAt(1);
// Console.WriteLine("Removed " + string.Join("," , removed));
// foreach (var item in fruits)
// {
//     Console.WriteLine(item);
// }

//task11 

// if (fruits.Count == 0)
// {
//     Console.WriteLine("List is reqiuered");
// }

// else
// {
//     Console.WriteLine("ok");
// }

//rask12

// fruits.Sort();
// foreach (var item in fruits)
// {
//     Console.WriteLine("Sort: " + item + " ");
// }

//task13

// fruits.Reverse();
// foreach (var item in fruits)
// {
//     Console.WriteLine("Reverse: " + item);
// }

//task14

// List<string> newList = new List<string> { "kadu", "ananas" };
// fruits.AddRange(newList);
// fruits.Add("apple");
// Console.WriteLine("NewList: " + string.Join(", ", fruits));

//task15

// int index = fruits.IndexOf("apple");
// Console.WriteLine("Index: " + index);

//task16

// var removee = fruits.RemoveAll(r => r.Length > 5);
// Console.WriteLine("Removes: " + removee);
// Console.WriteLine("Ostatok: " + string.Join(", " , fruits));

//task17

// int countf = fruits.Count(x => x.StartsWith("a"));
// Console.WriteLine("Count: " + countf);

//task18

// fruits.Sort();
// fruits.Reverse();
// Console.WriteLine("Reverse sort: " + string.Join(", ", fruits));

//task19

// string join = string.Join(",   ", fruits);
// Console.WriteLine("Joined: " + join);