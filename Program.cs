using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SayıBulmaProjesi
{
    internal class Program
    {
        static void Main()
        {
            Random rastgele = new Random();
            int gizlisayı = rastgele.Next(1, 101);
            int tahmin = 0;
            int denemesayısı = 0;
            Console.WriteLine("1 ile 100 arasında bir sayı tuttum. Tahmin etmeye çalış!");
            while (tahmin != gizlisayı)
            {
                Console.WriteLine("tahmininiz: ");
                tahmin = Convert.ToInt32(Console.ReadLine());
                denemesayısı++;

                if (tahmin < gizlisayı)
                {
                    Console.WriteLine("daha büyük bir sayı girin.");
                }
                else if (tahmin > gizlisayı)
                {
                    Console.WriteLine("daha küçük sayı girin.");
                }
                else
                {
                    Console.WriteLine($"Tebrikler! {denemesayısı} denemede bildiniz! :) ");
                }
            }
        }  
           
            
    }
      
}
