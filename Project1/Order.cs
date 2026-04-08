using System;
namespace Project
{
    public class Order
    {

        static string[] category = { "Coffee", "Tea", "Soda" };
        static string[] coffee = { "Latte", "Espresso", "Americano" };
        static string[] tea = { "Lemon tea", "Green tea", "Milk tea" };
        static string[] soda = { "Iced lychee soda", "Iced lemonade soda", "Iced melon soda" };
        static string[] swlevel = { "Not Sweet", "Less Sweet", "Regular Sweetness", "Very Sweet" };
        static string[] temp = { "Iced", "Hot" };
        static int priceofSize;

        //Main
        public static void Main(string[] args)
        {

            Console.WriteLine(" ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ Welcome to Taphabbin Coffee ʕ•ᴥ•ʔﾉ♡ ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ ");
            Text.MENU();
            Console.WriteLine(" ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ Select  Category ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ ");
            for (int i = 1; i <= category.Length; i++)
            {
                Console.WriteLine($"{i}. {category[i - 1]}");
            }
            Console.Write("Please select number >>> ");
            int catenum = int.Parse(Console.ReadLine());

            switch (catenum)
            {
                case 1: Coffee(); break;
                case 2: Tea(); break;
                case 3: Soda(); break;
                default:
                    do
                    {
                        Text.Texterror();
                        catenum = int.Parse(Console.ReadLine());
                        switch (catenum)
                        {
                            case 1: Coffee(); break;
                            case 2: Tea(); break;
                            case 3: Soda(); break;
                        }
                    } while (catenum < 1 || catenum > category.Length);
                break;
            }

        }

        //catenum==1
        public static void Coffee()
        {
            Text.Textmenu();
            for (int i = 1; i <= 3; i++)
            {
                Console.WriteLine($"{i}. {coffee[i - 1]}");
            }
            Console.Write("Please select number >>> ");

            int cofnum = int.Parse(Console.ReadLine());

            if (cofnum != 1 && cofnum != 2 && cofnum != 3)
            {
                do
                {
                    Text.Texterror();
                    cofnum = int.Parse(Console.ReadLine());
                } while (cofnum != 1 && cofnum != 2 && cofnum != 3);
            }

            Order func1 = new Order();
            func1.SweetLevel();
            HotIce();
            Size();
            int price = Price.Priceofcoffee(priceofSize);
            int vat = Price.VAT(price);
            Price func3 = new Price();
            int total = func3.TotalPrice(price, vat);
            Pay.Payment(total);
            //Pay.CofPayment(5, 20, cofnum);
            Pay.CofPayment(1, 2, cofnum);
        }

        //catenum == 2
        public static void Tea()
        {
            Text.Textmenu();
            for (int i = 1; i <= 3; i++)
            {
                Console.WriteLine($"{i}. {tea[i - 1]}");
            }
            Console.Write("Please select number >>> ");
            int teanum = int.Parse(Console.ReadLine());

            if (teanum != 1 && teanum != 2 && teanum != 3)
            {
                do
                {
                    Text.Texterror();
                    teanum = int.Parse(Console.ReadLine());
                } while (teanum != 1 && teanum != 2 && teanum != 3);
            }

            Order func1 = new Order();
            func1.SweetLevel();
            HotIce();
            Size();
            int price = Price.Priceoftea(priceofSize);
            int vat = Price.VAT(price);
            Price func3 = new Price();
            int total = func3.TotalPrice(price, vat);
            Pay.Payment(total);
            //Pay.TeaPayment(5, 20, teanum);
            Pay.TeaPayment(1, 2, teanum);
        }

        //catenum == 3
        public static void Soda()
        {
            Text.Textmenu();
            for (int i = 1; i <= 3; i++)
            {
                Console.WriteLine($"{i}. {soda[i - 1]}");
            }
            Console.Write("Please select number >>> ");
            int sodanum = int.Parse(Console.ReadLine());

            if (sodanum != 1 && sodanum != 2 && sodanum != 3)
            {
                do
                {
                    Text.Texterror();
                    sodanum = int.Parse(Console.ReadLine());
                } while (sodanum != 1 && sodanum != 2 && sodanum != 3);
            }

            Order func1 = new Order();
            func1.SweetLevel();
            Size();
            int price = Price.Priceofsoda(priceofSize);
            int vat = Price.VAT(price);
            Price func3 = new Price();
            int total = func3.TotalPrice(price, vat);
            Pay.Payment(total);
            //Pay.SodaPayment(5, 20, sodanum);
            Pay.SodaPayment(1, 2, sodanum);
        }

        //SweetLevel
        public void SweetLevel()
        {
            Console.WriteLine("\n ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ Select sweet level? ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ ");
            for (int i = 1; i <= 4; i++)
            {
                Console.WriteLine($"{i}. {swlevel[i - 1]}");
            }
            Console.Write("Please select number >>> ");
            int sweetnum = int.Parse(Console.ReadLine());
            if (sweetnum != 1 && sweetnum != 2 && sweetnum != 3 && sweetnum != 4)
            {
                do
                {
                    Text.Texterror();
                    sweetnum = int.Parse(Console.ReadLine());
                } while (sweetnum != 1 && sweetnum != 2 && sweetnum != 3 && sweetnum != 4);
            }
        }

        //Size
        public static void Size()
        {
            Console.WriteLine("\n ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ What size would you like? ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ ");
            Console.WriteLine(" ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ S    M    L ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ ");
            Console.Write("Please to select >>> ");
            char size1 = char.ToLower(Console.ReadKey().KeyChar);

            if (size1 != 's' && size1 != 'm' && size1 != 'l')
            {
                do
                {
                    Text.Texterror();
                    size1 = char.ToLower(Console.ReadKey().KeyChar);
                } while (size1 != 's' && size1 != 'm' && size1 != 'l');
            }

            switch (size1)
            {
                case 's': priceofSize = 10; break;
                case 'm': priceofSize = 15; break;
                case 'l': priceofSize = 20; break;
                default:
                    do
                    {
                        Text.Texterror();
                        size1 = char.ToLower(Console.ReadKey().KeyChar);
                        switch (size1)
                        {
                            case 's': priceofSize = 10; break;
                            case 'm': priceofSize = 15; break;
                            case 'l': priceofSize = 20; break;
                        }
                    } while (size1 != 's' && size1 != 'l' && size1 != 'm');
                break;
            }
        }

        //HotIce
        public static void HotIce()
        {
            Console.WriteLine("\n ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ Do you want iced or hot? ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ ");
            for (int i = 1; i <= 2; i++)
            {
                Console.WriteLine($"{i}. {temp[i - 1]}");
            }
            Console.Write("Please select number >>> ");
            int hotice = int.Parse(Console.ReadLine());
            if (hotice != 1 && hotice != 2)
            {
                do
                {
                    Text.Texterror();
                    hotice = int.Parse(Console.ReadLine());
                } while (hotice != 1 && hotice != 2);
            }
        }

        //Servecof
        public void Servecof(int cofnum)
        {
            Console.WriteLine($"\n\n ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡  Your  {coffee[cofnum - 1]} is ready to serve  ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ ");
        }

        //Servetea
        public void Servetea(int teanum)
        {
            Console.WriteLine($"\n\n ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡  Your  {tea[teanum - 1]} is ready to serve  ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ ");
        }

        //Servesoda
        public void Servesoda(int sodanum)
        {
            Console.WriteLine($"\n\n ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡  Your  {soda[sodanum - 1]} is ready to serve  ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ ");
        }

    }
}
