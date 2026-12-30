//Inheritance Example
using System;
class TrainingRoom
{
    public int Chair;
    public int Table;
    public int AC;
}
class Program1
{
    static void Main()
    {
        TrainingRoom room = new TrainingRoom();

        room.Chair = 30;
        room.Table = 15;
        room.AC = 2;
        Console.WriteLine("Training Room Details");
        Console.WriteLine("Chairs: " + room.Chair);
        Console.WriteLine("Tables: " + room.Table);
        Console.WriteLine("AC: " + room.AC);
    }
}
//Practice Example
String name = "Lathika";
int marks = 82;
//marks = 90;
//string name = "ninety";
//const int PassMark = 50;
//PassMark = 60;
//var city = "Karur";
//string name = "Asha";
//int marks = 82;
Console.WriteLine($"{name}:{marks}");
Console.WriteLine($"{82.456:F2}");
//int mark = 87;
//double wide = mark;
//double average = 87.9;
//int whole
//int age = int.Parse("Lathika");
//bool ok = int.TryParse("7X", out int n);