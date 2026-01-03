Console.WriteLine("Enter the day of the week number: ");
var input = Console.ReadLine();
string msg;
if (input == "1")
{
    msg = "Monday";
}
else if (input == "2")
{
    msg = "Tuesday";
}
else if (input == "3")
{
    msg = "Wednesday";
}
else if (input == "4")
{
    msg = "Thursday";
}
else if (input == "5")
{
    msg = "Friday";
}
else if (input == "6")
{
    msg = "Saturday";
}
else if (input == "7")
{
    msg = "Sunday";
}
else
{
    msg = "Error: \nPlease enter the correct day of the week!";
}
Console.Clear();
Console.WriteLine($"Your day is: {msg}");