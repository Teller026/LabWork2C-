using System;

class Text1
{
    private string text;

    public Text1()
    {
        text = "0";
    }

    public Text1(string t)
    {
        text = t;
    }

    ~Text1() { }

    public int Length()
    {
        return text.Length;
    }

    public string Reverse()
    {
        char[] arr = text.ToCharArray();
        Array.Reverse(arr);
        return new string(arr);
    }

    public string Row()
    {
        return text;
    }
}

class Visual
{
    static void Main()
    {
        Text1 obj1 = new Text1();

        Console.WriteLine("Object 1:");
        Console.WriteLine("Row: " + obj1.Row());
        Console.WriteLine("Length: " + obj1.Length());
        Console.WriteLine("Reverse: " + obj1.Reverse());
        Console.WriteLine();

        Console.Write("Enter numbers: ");
        string s = Console.ReadLine();

        Text1 obj2 = new Text1(s);

        Console.WriteLine("Object 2:");
        Console.WriteLine("Row: " + obj2.Row());
        Console.WriteLine("Length: " + obj2.Length());
        Console.WriteLine("Reverse: " + obj2.Reverse());
    }
}