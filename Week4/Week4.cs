
﻿using System;
using System.ComponentModel.Design;

namespace Homework_4
{
    public class Class1
    {
        static void Main()
        {
            for (int i = 0; i < 2; i++)
            {
                Console.WriteLine("Hello put your number:");
                var input = int.Parse(Console.ReadLine());

                if (input % 5 == 0)
                {
                    Console.WriteLine("Yes");
                }
                else
                {
                    Console.WriteLine("NO");
                }
            }

            //მიმატება
            Console.WriteLine("Adding numbers");
            Console.WriteLine("First Number To add");
            var input2 = int.Parse(Console.ReadLine());
            Console.WriteLine("Second Number To add");
            var input3 = int.Parse(Console.ReadLine());
            Console.WriteLine((double)input2 + input3);

            //გამოკლება
            Console.WriteLine("Subtraction");
            Console.WriteLine("Enter the first number");
            var input4 = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter the second number");
            var input5 = int.Parse(Console.ReadLine());
            if (input5 > input4)
            {
                Console.WriteLine((double)input5 - input4);
            }
            else
            {
                Console.WriteLine((double)input4 - input5);
            }

            //გამრავლება
            Console.WriteLine("Multiplication");
            Console.WriteLine("Enter the first number");
            var input6 = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter the second number");
            var input7 = int.Parse(Console.ReadLine());
            Console.WriteLine((double)input6 * input7);

            //გაყოფა
            Console.WriteLine("Division");
            Console.WriteLine("Enter the first number");
            var input8 = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter the second number");
            var input9 = int.Parse(Console.ReadLine());

            if ((input9 < input8 && input9 == 0) ||
                (input8 < input9 && input8 == 0) ||
                   (input8 == 0 && input9 == 0))
            {
                Console.WriteLine("Not Allowed To Divide By Zero");
            }
            else if (input8 < input9)
            {
                Console.WriteLine((double)input9 / input8);
            }
            else
            {
                Console.WriteLine((double)input8 / input9);
            }

            //SWAP

            Console.WriteLine("CHANGE SWAP");
            Console.WriteLine("First number");
            var input10 = int.Parse(Console.ReadLine());
            var a = input10;
            Console.WriteLine("Second number");
            var input11 = int.Parse(Console.ReadLine());
            var b = input11;
            input11 = a;
            input10 = b;
            Console.WriteLine(b + " " + a);


            //GAMRAVLEBIS TABULA

            Console.WriteLine("GAMRAVLEBIS TABULA");
            Console.WriteLine("ENTER NUMBER");
            var input12 = int.Parse(Console.ReadLine());
            for (int i = 1; i < 10; i++)
            {
                Console.WriteLine(input12 + "*" + i + "=" + (input12 * i));
            }

            //BOLO DAVALEBA

            Console.WriteLine("kvadratuli dvijenia");
            Console.WriteLine("Enter number");
            var input13 = int.Parse(Console.ReadLine());


            for (int i = 1; i < input13; i++)
            {
                if (i % 2 == 0)
                {
                    Console.WriteLine(i * i);
                }


            }


        }





    }
}