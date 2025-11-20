using System.Text;
class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        Console.WriteLine("Упражнение 10.1");
        ICipher stringA = new ACipher("Привет");
        Console.WriteLine("ACipher class:");
        Console.WriteLine(stringA.Encode()); 
        Console.WriteLine(stringA.Decode());
        ICipher stringB = new BCipher("Привет");
        Console.WriteLine("BCipher class:");
        Console.WriteLine(stringB.Encode()); 
        Console.WriteLine(stringB.Decode());
        Console.WriteLine(string.Empty);

        Console.WriteLine("Домашнее задание 10.1");
        Figure point = new Point("Красный", true, 1, 2);
        point.Print();
        Circle circle = new Circle("Синий", true, 3, 4, 5);
        circle.Print();
        Rectangle rectangle = new Rectangle("Зелёный", false, 0, 0, 10, 20);
        rectangle.Print();
        circle.MoveHorizontal(10);
        circle.ChangeColor("Жёлтый");
        circle.Print();
        Console.WriteLine(string.Empty);

    }
}