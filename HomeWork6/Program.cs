
using System.Collections.Generic;
using System.Linq;

#region Task 1

Console.WriteLine("Input array length:");
var input = Console.ReadLine();

if (!int.TryParse(input, out int number))
{
    Console.WriteLine("Incorrect input data");
    return;
}

var array = new int[number];

for (int i = 0; i < array.Length; i++)
{
    array[i] = i + 1;
}


var arrayEven = new int[array.Length];
var arrayOdd = new int[array.Length];


for (int i = 0; i < array.Length; i++)
{
    if (array[i] % 2 == 0)
    {
        arrayEven[i] = array[i];
    }
    else
    {
        arrayOdd[i] = array[i];
    }
}

Console.WriteLine("Even numbers: " + string.Join(", ", arrayEven));
Console.WriteLine("Odd numbers: " + string.Join(", ", arrayOdd));

#endregion


#region Task 2

var contacts = new Dictionary<string, string> { };

while (true)
{
    Console.WriteLine("Input command (add, list, exit, delete):");
    var command = Console.ReadLine();
    if (command == "add")
    {
        Console.WriteLine("Input name:");
        var name = Console.ReadLine();
        Console.WriteLine("Input phone number:");
        var phoneNumber = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(name) && !string.IsNullOrWhiteSpace(phoneNumber))
        {
            contacts[name] = phoneNumber;
            Console.WriteLine("Contact added.");
        }
        else
        {
            Console.WriteLine("Name and phone number cannot be empty.");
        }
    }
    else if (command == "list")
    {
        Console.WriteLine("Contacts:");
        foreach (var contact in contacts)
        {
            Console.WriteLine($"{contact.Key}: {contact.Value}");
        }
    }
    else if (command == "delete")
    {
        Console.WriteLine("Input name to delete:");
        var name = Console.ReadLine();

        if (!string.IsNullOrWhiteSpace(name) && contacts.Remove(name))
        {
            Console.WriteLine("Contact deleted.");
        }
        else
        {
            Console.WriteLine("Contact not found.");
        }
    }
    else if (command == "exit")
    {
        break;
    }
    else
    {
        Console.WriteLine("Unknown command.");
    }
}

#endregion

#region Task 3

Console.WriteLine("Input array length:");
var input1 = Console.ReadLine();
if (!int.TryParse(input1, out int number1) || number <= 0)
{
    Console.WriteLine("Incorrect input data");
    return;
}

Console.WriteLine("input list of numbers");
var listOfNumber = Console.ReadLine();

if (string.IsNullOrWhiteSpace(listOfNumber))
{

    return;
}

var list = listOfNumber.Split(' ', StringSplitOptions.RemoveEmptyEntries);

if (list.Length != number1)
{
    Console.WriteLine("The number of elements does not match the specified length.");
    return;
}


var result = list.GroupBy(x => x);


foreach (var group in result)
{
    var sum = Int32.Parse(group.Key) * group.Count();

    Console.WriteLine($"{group.Key} appears {group.Count()} times sum {sum}");
}

#endregion

#region Task 4

Console.WriteLine("Input number of items to show: ");
var input2 = Console.ReadLine();
if (!int.TryParse(input, out int number2) || number <= 0)
{
    Console.WriteLine("Incorrect input data");
    return;
}

Console.WriteLine("input list of numbers");
var listOfNumber1 = Console.ReadLine();

if (string.IsNullOrWhiteSpace(listOfNumber1))
{

    return;
}

var list1 = listOfNumber1.Split(' ', StringSplitOptions.RemoveEmptyEntries);

if(list1.Length < number2)
{
   foreach(var item in list1.OrderByDescending(x => int.Parse(x)).ToList())
   {
        Console.WriteLine(item);
    }
} else
{
   var newList =  list1.OrderByDescending(x => int.Parse(x)).ToList();

    for (int i = 0; i < number; i++)
    {
        Console.WriteLine(newList[i]);
    }
}


#endregion