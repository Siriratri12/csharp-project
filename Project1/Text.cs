using System;
namespace Project
{
	public class Text
	{
        //Texterror
        public static string Texterror()
        {
            string text = "\n ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ Error! ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ \nPlease select again >>> ";
            Console.Write(text);
            return text;
        }

        //Textmenu
        public static string Textmenu()
        {
            string text1 = "\n ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ Menu ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ ";
            Console.WriteLine(text1);
            return text1;
        }

        //Texterror1
        public static string Texterror1()
        {
            string text1 = "\n ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ Error! ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ ";
            Console.Write(text1);
            return text1;
        }

        //MENU
        public static void MENU()
        {
            Console.WriteLine("╔═══════════════════════════════════════════════════════╗");
            Console.WriteLine("║                    Menu of the Day                    ║");
            Console.WriteLine("╠═══════════════════════════════════════════════════════╣");
            Console.WriteLine("║                                                       ║");
            Console.WriteLine("║     Coffee          Tea              Soda             ║");
            Console.WriteLine("║                                                       ║");
            Console.WriteLine("║    Latte         Lemon tea     Iced lychee soda       ║");
            Console.WriteLine("║                                                       ║");
            Console.WriteLine("║    Espresso      Green tea     Iced lemonade soda     ║");
            Console.WriteLine("║                                                       ║");
            Console.WriteLine("║    Americano     Milk tea      Iced melon soda        ║");
            Console.WriteLine("║                                                       ║");
            Console.WriteLine("╚═══════════════════════════════════════════════════════╝");

            Text func2 = new Text();
            func2.JiJi();
        }

        //JiJi
        public void JiJi()
        {
            Console.WriteLine("\n ʕ•ᴥ•ʔﾉ♡ \n");
        }
    }
}

