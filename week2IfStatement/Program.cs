using System.Diagnostics;

Console.WriteLine("Enter your last name:");
string lastName = Console.ReadLine();

Console.WriteLine("Enter your gender (f/m/n):");
char UserGender = Char.Parse(Console.ReadLine());

string greeting;

if (UserGender == 'f')
{
	greeting = "Ms.";
}
else if (UserGender == 'm')
{
	greeting = "Mr.";
}
else 
{
	greeting = "";
}

Console.WriteLine($"Hello, {greeting} {lastName}!");

Console.WriteLine("Enter your year of birth:");

int usersYB = Int32.Parse(Console.ReadLine());

int CurrentYear = DateTime.Now.Year;

int userAge = CurrentYear - usersYB;

//Console.WriteLine($"Current year: {CurrentYear}");

//int userAge = Int32.Parse(Console.ReadLine());


if (userAge >= 13)
{
	Console.WriteLine($"You are {userAge} - old enought to have an account");
}
else
{
	Console.WriteLine($"You are {userAge} - too young to have an account");
}
