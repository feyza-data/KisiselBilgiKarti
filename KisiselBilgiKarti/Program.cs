using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KisiselBilgiKarti
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            Console.WriteLine("Adınızı giriniz ");
            string ad = Console.ReadLine();
            
            Console.WriteLine("Soyadınızı giriniz ");
            string soyad = Console.ReadLine();
            
            Console.WriteLine("Yaşınızı giriniz: ");
            int yas = int.Parse(Console.ReadLine());

            Console.WriteLine("Boyunuzu giriniz: ");
            double boy = double.Parse(Console.ReadLine());

            Console.WriteLine("Kilonuzu giriniz: ");
            double kilo = double.Parse(Console.ReadLine());

            Console.WriteLine("Öğrenci misiniz? ");
            string cevap= Console.ReadLine();
            bool ogrenciMi = (cevap == "evet");

            Console.WriteLine("İsminizin baş harfini giriniz: ");
            char basHarf = char.Parse(Console.ReadLine());


            Console.WriteLine("===== KİŞİSEL BİLGİ KARTI =====");
            Console.WriteLine();
             Console.WriteLine("AD: " + ad);
             Console.WriteLine("SOYAD : " + soyad);
             Console.WriteLine("YAŞ  : " + yas);
             Console.WriteLine("BOY  : " + boy);
             Console.WriteLine("KİLO : " + kilo);
             Console.WriteLine("ÖĞRENCİ MİSİNİZ? : " +ogrenciMi);
             Console.WriteLine("İSMİNİZİN BAŞ HARFİNİZİ GİRİNİZ: " + basHarf);
             Console.WriteLine();
             Console.WriteLine("================================");


            Console.ReadLine();
        }
    }
}
