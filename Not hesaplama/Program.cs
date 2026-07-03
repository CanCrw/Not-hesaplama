using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Not_hesaplama
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Adınızı girin : ");
            string ad = Console.ReadLine();
            Console.WriteLine(" ");
            Console.Write("Birinci yazılı notu : ");
            int birinci = Convert.ToInt32(Console.ReadLine());
            Console.Write("İkinci  yazılı notu :  ");
            int ikinci = Convert.ToInt32(Console.ReadLine());
            double ortalama = (birinci + ikinci) / 2.0;
            string durumu;
            if (ortalama >= 85)
            {
                 durumu = "Pekiyi" ;

            }
            else if (ortalama >=70)
            {
                 durumu = "İyi";
            }
            else if (ortalama >= 50)
            {
                 durumu = "Orta";
            }
            else
            {
                 durumu = "Başarısız ";
            }
            Console.WriteLine(" ");
            Console.WriteLine("Öğrenci Adı : " + ad);
            Console.WriteLine("Ortalaması : "+ ortalama);
            Console.WriteLine("Başarı Durumu : "+durumu);


        }
    }
}
