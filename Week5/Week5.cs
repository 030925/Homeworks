using System.Linq;
Console.WriteLine("############################################################################");
Console.WriteLine("HOMEWORK N1");

Console.WriteLine("Enter array size ");
var size = int.Parse(Console.ReadLine());

int[] array = new int[size];
int[] array1 = new int[size];
int[] array2 = new int[size];

Console.WriteLine("Enter array element");

for (int i = 0; i < size; i++)
{
    array[i] = int.Parse(Console.ReadLine());
    Console.WriteLine("Enter array elements - more: " + (size - i - 1));
}


Console.WriteLine("Array 1: ");
for (int i = 0; i < size; i++)
{
    if (array[i] % 2 == 0)
    {
        array1[i] = array[i];
        Console.WriteLine(array1[i] + " ");
    }
  
}

Console.WriteLine("Array 2: ");
for (int i = 0; i < size; i++)
{
    if (array[i] % 2 != 0)
    {
        array2[i] = array[i];
        Console.WriteLine(array2[i]);
    }

}


Console.WriteLine("############################################################################");
Console.WriteLine("HOMEWORK N2");

var Contacts = new Dictionary<string, int>
{
    { "Dimitri", 595124004 },
};

Console.WriteLine(Contacts);

foreach (var entry in Contacts)
{
    Console.WriteLine($"{entry.Key} {entry.Value}");
}

while (true)
    {
    Console.WriteLine("Do you want to add, delete, or edit contact? or exit?");
    var answer = Console.ReadLine();

    if (answer == "add")
    {
        Console.WriteLine("Enter contact name: ");
        var contactName = Console.ReadLine();
        Console.WriteLine("Enter contact number: ");
        var contactNumber = int.Parse(Console.ReadLine());
        Contacts.Add(contactName, contactNumber);
    }
    else if (answer == "delete")
    {
        Console.WriteLine("Enter contact name to delete: ");
        var contactName = Console.ReadLine();
        Contacts.Remove(contactName);
    }
    else if (answer == "edit")
    {
        Console.WriteLine("Enter contact name to edit: ");
        var contactName = Console.ReadLine();
        Console.WriteLine("Enter new contact number: ");
        var contactNumber = int.Parse(Console.ReadLine());
        Contacts[contactName] = contactNumber;
    }
    else if (answer == "exit")
    {
        break;
    }
    

    foreach (var entry in Contacts)
    {
        Console.WriteLine($"{entry.Key} {entry.Value}");
    }
}


Console.WriteLine("############################################################################");
Console.WriteLine("HOMEWORK N3");

Console.WriteLine("Enter array size ");
var size1 = int.Parse(Console.ReadLine());

int[] arrayx = new int[size1];

Console.WriteLine("Enter array elements: ");
for (int i = 0; i < size1; i++)
{
    arrayx[i] = int.Parse(Console.ReadLine());
}

var groups = arrayx.GroupBy(x => x);

foreach (var group in groups)
{
    Console.WriteLine($"{group.Key} appears {group.Count()} times sum {group.Sum()}");
}

Console.WriteLine("############################################################################");
Console.WriteLine("HOMEWORK N4");

int[] arrayz = new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

Console.WriteLine("Enter top number(s):");
var topnumber = Console.ReadLine();

var groups1 = arrayz
    .OrderByDescending(x => x)
    .Take(int.Parse(topnumber))
    .OrderBy(x => x);

Console.WriteLine(string.Join(" ", groups1));