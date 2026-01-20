//Task 1
// List<int> numbers = new List<int>{ 1, 2, 3, 4, 5 };
// int sum = 0;
// foreach (var item in numbers)
// {
//     sum += item;
// }
// Console.WriteLine("The sum of all the elements in the list is: " + sum);

//Task 2
// List<string> words = new List<string>{ "hello", "world", "!" };
// string concat = string.Join(" ", words);
// Console.WriteLine("The concatenated string is: " + concat);

//Task 3
// List<DateTime> dates = new List<DateTime>
// {
// new DateTime(2020, 10, 1),
// new DateTime(2022, 8, 15),
// new DateTime(2021, 4, 28)
// };
// dates.Sort();
// Console.WriteLine("The sorted dates are:");
// foreach (DateTime date in dates)
// {
//     Console.WriteLine(date.ToShortDateString());
// }

//Task 4
// List<double> numbers = new List<double>{ 3.5, 2.7, 6.9, 1.2 };
// double average =0;
// double sum = 0;
// foreach (var item in numbers)
// {
//     sum += item;
// }
// average = sum / numbers.Count;
// Console.WriteLine("The average value of all the elements in the list is: " + average);

//Task 5
// List<double> numbers = new List<double> { 1, 2, 3, 4, 5 };
// List<double> evenNumbers = numbers.FindAll(numbers => numbers % 2 == 0);
// Console.WriteLine("The filtered numbers are:");
// foreach (double number in evenNumbers)
// {
//     Console.WriteLine(number);
// }

//Task 6
// List<bool> values = new List<bool>{ true, true, true };
// bool allTrue = values.All(values=> values == true);
// Console.WriteLine("Are all the values in the list true " + allTrue);

//Task 7
// List<string> frut = new List<string>{ "apple", "banana", "cherry" };
// frut.Remove("apple");
// foreach (var item in frut)
// {
//     Console.WriteLine(item);
// }

//Task 8
// List<string> frut = new List<string>{ "apple", "banana", "cherry" };
// bool found = frut.Contains("cherry") ;
// Console.WriteLine("Is the element found? " + found);

//Task 9
// List<int> numbers = new List<int>();
// numbers.Add(1);
// numbers.Add(2);
// numbers.Add(3);
// numbers.Add(4);
// numbers.Add(5);
// numbers.Add(6);
// foreach (var number in numbers)
// {
//     Console.WriteLine(number);
// }

//Task 10
List<int> numbers = new List<int>();
numbers.Add(11653815);
numbers.Add(2964561);
numbers.Add(349649546);
numbers.Add(47845565);
numbers.Add(5869945);
numbers.Add(69846);
foreach (var number in numbers)
{
    Console.WriteLine(number);
}