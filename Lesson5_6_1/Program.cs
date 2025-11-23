using System;

namespace Lesson_5_6_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ShowInformation(FillInformation());
            Console.ReadKey();
        }
        static (string name, string surname, int age, bool checkPet, string[] pets, string[] colors) FillInformation()
        {
            string str; //строковая переменная
            int x; //числовая переменная
            (string name, string surname, int age, bool checkPet, string[] pets, string[] colors) anketa;
            Console.WriteLine("Введите ваше имя:");
            anketa.name = Console.ReadLine();
            Console.WriteLine("Введите вашу фамилию:");
            anketa.surname = Console.ReadLine();
            Console.WriteLine("Сколько вам лет:");
            do
            {
                str = Console.ReadLine();
                x = CheckInput(str);
            }
            while (x < 1);
            anketa.age = x;
            Console.WriteLine("У вас есть питомец? (да/нет)");
            str = Console.ReadLine();
            if (str == "да")
            {
                anketa.checkPet = true;
                Console.WriteLine("Сколько у вас питомцев:");
                do
                {
                    str = Console.ReadLine();
                    x = CheckInput(str);
                }
                while (x < 1);
                anketa.pets = FillPets(x);
            }
            else
            {
                anketa.checkPet = false;
                anketa.pets = FillPets(0);
            }
            Console.WriteLine("Сколько у вас любимых цветов?");
            do
            {
                str = Console.ReadLine();
                x = CheckInput(str);
            }
            while (x < 1);
            anketa.colors = FillColors(x);
            return anketa;
        }
        static void ShowInformation((string name, string surname, int age, bool checkPet, string[] pets, string[] colors) anketa)
        {
            Console.WriteLine("\nВы ввели такие данные:");
            Console.WriteLine("Ваше имя: {0}", anketa.name);
            Console.WriteLine("Ваша фамилия: {0}", anketa.surname);
            Console.WriteLine("Ваш возраст: {0}", anketa.age);
            if (anketa.checkPet == true)
            {
                Console.WriteLine("У вас есть следующие питомцы:");
                foreach (string str in anketa.pets)
                {
                    Console.WriteLine(str);
                }
            }
            else
            {
                Console.WriteLine("У вас нет питомцев:");
            }
            Console.WriteLine("Ваши любимые цвета:");
            foreach (string str in anketa.colors)
            {
                Console.WriteLine(str);
            }
        }
        static string[] FillPets(int vPet)
        {
            string[] pets = new string[vPet];
            for (int i = 0; i < vPet; i++)
            {
                Console.WriteLine("Как зовут питомца {0}:", i + 1);
                pets[i] = Console.ReadLine();
            }
            return pets;
        }
        static string[] FillColors(int vColor)
        {
            string[] color = new string[vColor];
            for (int i = 0; i < vColor; i++)
            {
                Console.WriteLine("Ваш любимый цвет номер {0}?", i + 1);
                color[i] = Console.ReadLine();
            }
            return color;
        }
        static int CheckInput(string str)
        {
            int x; //-1 неверны цифры, -2 значение менее 0
            bool b;
            x = 0;
            b = int.TryParse(str, out x);
            if (b == true)
            {
                if (x < 1)
                {
                    x = -2;
                    Console.WriteLine("Число должно быть больше нуля");
                }
            }
            else
            {
                Console.WriteLine("Необходимо ввести число");
                x = -1;
            }
            return x;
        }
    }
}
