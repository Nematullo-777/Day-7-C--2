
using Task_1;

Ractangle rectangle1 = new();

Console.Write("Please enter Width : ");
rectangle1.Width = Convert.ToInt32(Console.ReadLine());

Console.Write("Please enter Height : ");
rectangle1.Height = Convert.ToInt32(Console.ReadLine());

Console.Write("Please enter Color : ");
rectangle1.color = Console.ReadLine();

Console.WriteLine($"Area : {rectangle1.GetArea()}, Perimeter : {rectangle1.GetPerimeter()}, Color : {rectangle1.color}");