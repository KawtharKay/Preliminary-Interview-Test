// Task 1
string name = "John Doe";
int age = 25;
bool isAdmin = true;

Console.WriteLine(name);
Console.WriteLine(age);
Console.WriteLine(isAdmin);

// Task 2
Console.WriteLine("Enter a number");
int number = int.Parse(Console.ReadLine());

if (number % 2 == 0)
{
    Console.WriteLine("Even");
}
else
{
    Console.WriteLine("Odd");
}

// Task 3
for (int i = 1; i <= 10; i++)
{
    Console.WriteLine(i);
}

// Task 4
int [] array = [2, 4, 6, 8, 10];
int sum = 0;
for (int i = 0; i < array.Length; i++)
{
    sum += array[i];
}
Console.WriteLine(sum);
foreach (int numberr in array)
{
    Console.WriteLine(numberr);
}

// Task 5
static void Greet(string name)
{
    Console.WriteLine($"Hello, {name}!");
}
Greet("Alice");