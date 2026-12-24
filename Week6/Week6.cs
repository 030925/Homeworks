using System.Linq;
using System.Collections.Generic;
Console.WriteLine("############################################################################");
Console.WriteLine("HOMEWORK N1");

Console.WriteLine("Enter radius:");
var radius = Double.Parse(Console.ReadLine());

var bigSquareArea = 4 * radius * radius;
var smallSquareArea = 2 * radius * radius;

var difference = bigSquareArea - smallSquareArea;

Console.WriteLine(difference);

Console.WriteLine("############################################################################");
Console.WriteLine("HOMEWORK N2");

Console.WriteLine("Enter a numbers:");
List<string> numbers = new List<string>();

while (true)
{// 1. ჯერ ველოდებით მომხმარებლის შეყვანას
    var input = Console.ReadLine();
    // 2. ვამოწმებთ, ცარიელია თუ არა
    if (string.IsNullOrEmpty(input))
    {
        break;
    }
    // 3. თუ ცარიელი არ არის, ვამატებთ სიაში
    numbers.Add(input);
}

bool allNumbersSame = numbers.Distinct().Count() <= 1; // true

if (allNumbersSame)
{
    Console.WriteLine("Yes");
}
else
{
    Console.WriteLine("No");
}


Console.WriteLine("############################################################################");
Console.WriteLine("HOMEWORK N3");

var mogeba = 3;
var fre = 1;
var wageba = 0;


Console.WriteLine("Mogeba? :");
var mogebax = Console.ReadLine();
var mogebanew = int.Parse(mogeba.ToString()) * int.Parse(mogebax);
Console.WriteLine("Fre? :");
var frex = Console.ReadLine();
var frenew = int.Parse(fre.ToString()) * int.Parse(frex);
Console.WriteLine("Wageba? :");   
var wagebax = Console.ReadLine();
var wagebanew = int.Parse(wageba.ToString()) * int.Parse(wagebax);

Console.WriteLine("Total: " + (mogebanew + frenew + wagebanew));
