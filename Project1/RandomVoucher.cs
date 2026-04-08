namespace Project
{
    public class RandomVoucher
    {
        //Voucher
        public static void Voucher()
        {
            Console.WriteLine("\n\n ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ The Voucher you received ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡");
            Random random = new Random();
            string[] voucher = { "10%", "20%", "30%" };
            int didi = random.Next(voucher.Length);
            string selectedVoucher = voucher[didi];
            Timerandom(5);
            Console.WriteLine($"Congratulations! You've received a {selectedVoucher} discount voucher.");
            Console.WriteLine("(The voucher received can be used as a discount on your next drink order.)");
        }

        //Timerandom
        public static void Timerandom(int time3)
        {
            int t3 = time3;
            while (t3 >= 1)
            {
                Console.WriteLine($"{t3} second remaining");
                t3--;
                System.Threading.Thread.Sleep(1000);
            }
        }

    }
}

