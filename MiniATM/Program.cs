using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniATM
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double bakiye = 1000;
            double cekilenmiktar;
            double verilenmiktar;
            double sonuc;


            Console.WriteLine("ATM ye hoşgeldiniz :)");
            Console.WriteLine("Lütfen Öncelikle BAKİYENİZİ görüntüleyiniz");
            Console.WriteLine("1-Bakiye Görüntüleme");
            Console.WriteLine("2-Para Çekme");
            Console.WriteLine("3-Para Yatırma");
            Console.WriteLine("Çıkış için 'q' tuşuna basınız");
            Console.WriteLine("Yapmak istediğiniz işlemi seçin");

            string secim = Console.ReadLine();

            if (secim == "1")
            {
                Console.WriteLine("Hesabınızdaki Para Mİktarı >>>" + bakiye);
            }
            else if (secim == "2")
            {
                Console.WriteLine("Hesabınızdan çekmek istediğiniz miktarı giriniz:");
                cekilenmiktar = Convert.ToDouble(Console.ReadLine());
                sonuc = bakiye - cekilenmiktar;
                if(cekilenmiktar>bakiye)
                {
                    Console.WriteLine("Bakiyenizden büyük bir miktar çekemessiniz LÜTFEN BAKİYENİZDEN KÜÇÜK VEYA EŞİT BİR MİKTAR GİRİNİZ!!!");
                }
                else
                {
                    Console.WriteLine("Bakiyenizde kalan miktar:" + sonuc);
                }
            }
            else if (secim == "3")
            {
                Console.WriteLine("Hesabınıza yatırmak istediğiniz miktarı giriniz:");
                verilenmiktar = Convert.ToDouble(Console.ReadLine());
                sonuc = bakiye + verilenmiktar;
                Console.WriteLine("Bakiyenizdeki miktar" + sonuc);
            }
            else if (secim=="q")
            {
                Console.WriteLine("Çıkış yapılıyor iyi günler");
                Environment.Exit(0);
            }
            else
            {
                Console.WriteLine("Lütfen Geçerli bir değer giriniz!!!");
            }

















            Console.Read();
        }
    }
}
