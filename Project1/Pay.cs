using System;
namespace Project
{
	public class Pay
	{

        //Payment
        public static void Payment(int total)
        {
            Console.Write("\n ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ Please insert your money >>> ");
            int money = int.Parse(Console.ReadLine());
            if (money == total)
            {
                Console.WriteLine(" ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ Your change is 0 THB ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ ");
            }
            else if (money > total)
            {
                int change = money - total;
                Console.WriteLine($" ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ Your change is {change} THB ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ \n");
            }
            else
            {
                Console.WriteLine("\n ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ Not enough money! ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ \n");
                do
                {
                    Console.WriteLine($"\n ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ Now you inserted {money} THB ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ ");
                    Console.Write($"\n ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ Please insert more {total - money} THB >>> ");



                    int more = int.Parse(Console.ReadLine());
                    money = money + more;

                    if (money == total)
                    {
                        Console.WriteLine(" ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ Your change is 0 THB ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ \n");
                    }
                    else
                    {
                        int change = money - total;
                        Console.WriteLine($" ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ Your change is {change} THB ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ \n");
                    }
                } while (money < total);

            }
        }

        //CofPayment
        public static void CofPayment(int time1, int time2, int cofnum)
        {
            Console.Write("\nPress y to confirm payment >>>> ");
            char payment = char.ToLower(Console.ReadKey().KeyChar);
            if (payment == 'y')
            {
                YesPayment(time1);
                Timeremain(time2);
                Order func1 = new Order();
                func1.Servecof(cofnum);
                Score func4 = new Score();
                func4.Surveyscore();
            }
            else if (payment == 'n')
            {
                NoPayment();
            }
            else
            {
                Text.Texterror1();
                CofPayment(time1, time2, cofnum);
            }
        }

        //TeaPayment
        public static void TeaPayment(int time1, int time2, int teanum)
        {
            Console.Write("\nPress y to confirm payment >>>> ");
            char payment = char.ToLower(Console.ReadKey().KeyChar);
            if (payment == 'y')
            {
                YesPayment(time1);
                Timeremain(time2);
                Order func1 = new Order();
                func1.Servetea(teanum);
                Score func4 = new Score();
                func4.Surveyscore();
            }
            else if (payment == 'n')
            {
                NoPayment();
            }
            else
            {
                Text.Texterror1();
                TeaPayment(time1, time2, teanum);
            }
        }

        //SodaPayment
        public static void SodaPayment(int time1, int time2, int sodanum)
        {
            Console.Write("\nPress y to confirm payment >>>> ");
            char payment = char.ToLower(Console.ReadKey().KeyChar);
            if (payment == 'y')
            {
                YesPayment(time1);
                Timeremain(time2);
                Order func1 = new Order();
                //func1.Servesoda(sodanum);
                Score func4 = new Score();
                func4.Surveyscore();
            }
            else if (payment == 'n')
            {
                NoPayment();
            }
            else
            {
                Text.Texterror1();
                SodaPayment(time1, time2, sodanum);
            }
        }

        //Timeremain
        public static void Timeremain(int time2)
        {
            Console.WriteLine($"\n ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ Please wait for {time2} seconds ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ ");
            int t2 = time2;
            while (t2 >= 1)
            {
                Console.WriteLine($"{t2} second remaining");
                t2--;
                System.Threading.Thread.Sleep(1000);
            }
        }

        //YesPayment
        public static string YesPayment(int time1)
        {
            string message1 = $"\n ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ Please wait for {time1} seconds ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ ";
            Console.WriteLine(message1);
            TimePayment(time1);
            Console.WriteLine("\n ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ Successful payment ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ ");
            return message1;
        }

        //NoPayment
        public static string NoPayment()
        {
            string message = "\n ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ Thank , See you soon ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ \n";
            Console.WriteLine(message);
            return message;
        }

        //TimePayment
        public static int TimePayment(int time1)
        {
            int t1 = time1;
            while (t1 >= 1)
            {
                Console.WriteLine($"{t1} second remaining");
                t1--;
                System.Threading.Thread.Sleep(1000);
            }
            return time1;
        }
    }
}

