lesson2.HMath _clsmatch = new lesson2.HMath();

Console.WriteLine("Значение массива");
var array = new int[int.Parse(Console.ReadLine())];

for (var i = 0; i < array.Length; i++)
{
    Console.WriteLine($"Введи число {i + 1}");
    var elm = int.Parse(Console.ReadLine()!);
    array[i] = elm;
}
Console.WriteLine();
Console.WriteLine("Массив i");
foreach (var elm in array)
{
    Console.Write(elm + " ");
}

Console.WriteLine();
Console.WriteLine();
Console.WriteLine(_clsmatch.factorial(5));

Console.WriteLine(_clsmatch.Max(array));

Console.WriteLine(_clsmatch.Min(array));

Console.WriteLine(_clsmatch.Sum(array));