using System;
namespace Project
{
	public class Price
	{
        //Priceofcoffee
        public static int Priceofcoffee(int priceofSize)
        {
            int price = 15 + priceofSize;
            return price;
        }

        //Priceoftea
        public static int Priceoftea(int priceofSize)
        {
            int price = 25 + priceofSize;
            return price;
        }

        //Priceofsoda
        public static int Priceofsoda(int priceofSize)
        {
            int price = 35 + priceofSize;
            return price;
        }

        //VAT
        public static int VAT(int price)
        {
            int vat = (int)(price * 0.07);
            return vat;
        }

        //TotalPrice
        public int TotalPrice(int price, int vat)
        {
            int total = price + vat;
            Console.WriteLine($"\n ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ Total price is {total} THB ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ ♡♡ ♡ ");
            return total;
        }
    }
}

