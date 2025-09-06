using System;


namespace Program {

    class Program1{
        static void Main(string[] args) {
            //задание 1
            string lovanime = "naruto";
            int lovenum = 7;
            double pi = 3.14;
            string lobechar = "a";
            Console.WriteLine($"Вашу любимое аниме - {lovanime}, Ваша любимая цифра -  {lovenum},Значение числа пи - {pi},Ваша любимая буква алфавита - {lobechar}");
            //задание 2
            Console.WriteLine("I");
            Console.WriteLine("need");
            Console.WriteLine("more");
            Console.WriteLine("power!");
            //заание 3
            string phrasa = "Hello There";
            char c = '"';
            Console.WriteLine($"{c}{phrasa}{c}");
            //задание 4
            Console.Write("стоимость монитора: ");
            int monik = int.Parse(Console.ReadLine());
            Console.Write("стоимость системного блока: ");
            int block = int.Parse(Console.ReadLine());
            Console.Write("стоимость клавиатуры: ");
            int klava = int.Parse(Console.ReadLine());
            Console.Write("стоимость мыши: ");
            int mish = int.Parse(Console.ReadLine());
            Console.WriteLine(monik + block + klava + mish);
        }
    }
}