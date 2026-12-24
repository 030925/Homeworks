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

Console.WriteLine("############################################################################");
Console.WriteLine("HOMEWORK N4");

//int[] dgeebi = new int[7];

//for (int i = 0; i < 7; i++)
//{
//    dgeebi[i] = int.Parse(Console.ReadLine());
//}

var regularsalary = 10;
var weekendsalary = 20;
var regularovertime = 15;
var weekendovertime = 30;

Console.WriteLine("Enter worked hours for Monday: ");
var mondayhours = int.Parse(Console.ReadLine());
Console.WriteLine("Enter worked hours for Tuesday: ");
var tuesdayhours = int.Parse(Console.ReadLine());
Console.WriteLine("Enter worked hours for Wednesday: ");
var wednesdayhours = int.Parse(Console.ReadLine());
Console.WriteLine("Enter worked hours for Thursday: ");
var thursdayhours = int.Parse(Console.ReadLine());
Console.WriteLine("Enter worked hours for Friday: ");
var fridayhours = int.Parse(Console.ReadLine());
Console.WriteLine("Enter worked hours for Saturday: ");
var saturdayhours = int.Parse(Console.ReadLine());
Console.WriteLine("Enter worked hours for Sunday: ");
var sundayhours = int.Parse(Console.ReadLine());



int MondaySalary;
int TuesdaySalary;
int WednesdaySalary;
int ThursdaySalary;
int FridaySalary;
int SaturdaySalary;
int SundaySalary;

if (mondayhours < 8)
{
    MondaySalary = mondayhours * regularsalary;
}
else
{
   MondaySalary = (8 * regularsalary) + ((mondayhours - 8) * regularovertime);
}

if (tuesdayhours < 8)
{
    TuesdaySalary = tuesdayhours * regularsalary;
}
else
{
    TuesdaySalary = (8 * regularsalary) + ((tuesdayhours - 8) * regularovertime);
}
if (wednesdayhours < 8)
{
    WednesdaySalary = wednesdayhours * regularsalary;
}
else
{
    WednesdaySalary = (8 * regularsalary) + ((wednesdayhours - 8) * regularovertime);
}
if (thursdayhours < 8)
{
    ThursdaySalary = thursdayhours * regularsalary;
}
else
{
    ThursdaySalary = (8 * regularsalary) + ((thursdayhours - 8) * regularovertime);
}
if (fridayhours < 8)
{
    FridaySalary = fridayhours * regularsalary;
}
else
{
    FridaySalary = (8 * regularsalary) + ((fridayhours - 8) * regularovertime);
}
if (saturdayhours < 8)
{
    SaturdaySalary = saturdayhours * weekendsalary;
}
else
{
    SaturdaySalary = (8 * weekendsalary) + ((saturdayhours - 8) * weekendovertime);
}
if (sundayhours < 8)
{
    SundaySalary = sundayhours * weekendsalary;
}
else
{
    SundaySalary = (8 * weekendsalary) + ((sundayhours - 8) * weekendovertime);
}



Console.WriteLine("Total $$$: " + (MondaySalary + TuesdaySalary + WednesdaySalary + ThursdaySalary + FridaySalary + SaturdaySalary + SundaySalary));    