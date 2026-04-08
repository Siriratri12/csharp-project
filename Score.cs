using System;
namespace Project
{
	public class Score
	{
        //Surveyscore
        public void Surveyscore()
        {
            Console.Write("\nPlese rate our service 1 to 5 >>> ");
            int score = int.Parse(Console.ReadLine());
            if (score == 1 || score == 2 || score == 3 || score == 4 || score == 5)
            {
                Score func4 = new Score();
                func4.Surveyservice(score);
            }
            else
            {
                do
                {
                    Text.Texterror();
                    score = int.Parse(Console.ReadLine());

                    if (score == 1 || score == 2 || score == 3 || score == 4 || score == 5)
                    {
                        Score func4 = new Score();
                        func4.Surveyservice(score);
                    }
                } while (score != 1 && score != 2 && score != 3 && score != 4 && score != 5);
            }

            RandomVoucher.Voucher();

            Console.WriteLine("\n\nEnjoy with your drink\nThank you ʕ•ᴥ•ʔﾉ♡ ");
        }

        //Surveyservice
        public void Surveyservice(int surveyscore)
        {
            Console.WriteLine($" ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ Service rating is {surveyscore} points,Thank you for your assessment ʕ•ᴥ•ʔﾉ♡  ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡");
        }
    }
}

