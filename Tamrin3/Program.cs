using mathema;
mathema.Mathe.Multiplier result = new mathema.Mathe.Multiplier();
Console.WriteLine("Choise your type of multiply");
Console.WriteLine("1: Tow integer numbers\n2: Tow boolean numbers\n3: Three integer numbers\n4: Four boolean numbers");
string input = Console.ReadLine();
while (input != "1" && input != "2" && input != "3" && input != "4")
{
    Console.WriteLine("please enter a number from 1 to 4");
    input = Console.ReadLine();
}
if (input == "1")
{
    int numOne = int.Parse(Console.ReadLine());
    int numTwo = int.Parse(Console.ReadLine());
    Console.WriteLine(result.Multiply(numTwo,numOne));
}
if (input == "2")
{
    double numOne = double.Parse(Console.ReadLine());
    double numTwo = double.Parse(Console.ReadLine());
    Console.WriteLine(result.Multiply(numTwo, numOne));
}
if (input == "3")
{
    int numOne = int.Parse(Console.ReadLine());
    int numTwo = int.Parse(Console.ReadLine());
    int numThree = int.Parse(Console.ReadLine());
    Console.WriteLine(result.Multiply(numTwo, numOne ,numThree));
}
if (input == "4")
{
    double numOne = double.Parse(Console.ReadLine());
    double numTwo = double.Parse(Console.ReadLine());
    double numThree = double.Parse(Console.ReadLine());
    double numFour = double.Parse(Console.ReadLine());
    Console.WriteLine(result.Multiply(numTwo, numOne, numThree, numFour));
}