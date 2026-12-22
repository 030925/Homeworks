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


ჩაწეროს კონტაქტის სახელი და მერე ნომერი და შემდეგ გამოიტანოს რომ დამახსოვრებულია ეს ყველა და მათი ნომრები.

ქვემოთ მკითხოს მინდა თუ არა დავამატო, წავშალო ან დავარედაქტირო არსებული ნომერი.

თუ ავირჩევ დამატებას , მაშინ შემოვიტანო ახალი კონტაქტი და ნომერი და გამოვიტანო ყველა კონტაქტი და მათი ნომრები.
თუ ავირჩევ წაშლას, მაშინ შემოვიტანო კონტაქტის სახელი და წავშალოს ეს კონტაქტი და შემდეგ გამოიტანოს დარჩენილი კონტაქტები და მათი ნომრები.
თუ ავირჩევ რედაქტირებას, მაშინ მკითხოს რომელი კონტაქტის რედაქტირება მინდა და მერე შევცვალო სახელი და ნომერი და გამოიტანოს ყველა ნომერი.









Console.WriteLine("Enter Contact Name: ");
var contactName = Console.ReadLine();

Console.WriteLine("Enter Contact Number: ");
var contactNumber = int.Parse(Console.ReadLine());

var Contacts = new Dictionary<string, int>
{
    { contactName, contactNumber },
};

Console.WriteLine(Contacts[contactName]);