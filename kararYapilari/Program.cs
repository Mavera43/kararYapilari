using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kararYapilari
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //mantıksal operatörler
            //<küçüktür
            //> büyüktür
            //>= büyük eşittir
            //<= küçük eşittir
            //== eşittir
            //!= eşit değildir
            //mantıksal değişken türü: bool
            //bool değişken sadece true yada false değerini alır

            bool isSuccess = true;
            bool isCompleted = false;
            bool sonuc = 5 > 4;  //true
            sonuc = 5>=4 && 10+2==12;  //true && true => true

            sonuc = 5 >= 14 || 10 + 2 != 12;  //false || false => false
            sonuc = !(5 >= 14) && !(10 + 2 != 12);  //true && true => true

            //tek koşullu if deyimi
            //senaryo 1 : öğrencinin gno 3'ten büyükse başarılı saysın
            //
            double gno = 3.5;
            //if( gno >= 3)
            //    Console.WriteLine("Öğrenci başarılı");

            //tek koşullu if deyimi
            //senaryo 2 : öğrencinin gno 3'ten büyükse başarılı yazsın
            //ve alabileceği krediyi 4 artırsın
             double alabilecegiKredi = 24;
            //if (gno >= 3)
            //{
            //    Console.WriteLine("Öğrenci Başarılı");
            //    alabilecegiKredi += 4;
            //    //yada
            //    // alabilecegiKredi = alabilecegiKredi + 4;
            //    Console.WriteLine("Alabileceği kredi: " + alabilecegiKredi);
            //}

            //tek koşullu if deyimi
            //senaryo 3 : öğrencinin gno 3'ten krediyi 4 artırsın ve harç tutarını
            //  %50 azaltsın. Değilse harç tutarını %25 azaltsın ve krediyi 2 artırsın
            double harcTutari = 15000;
            //if(gno>=3)
            //{
            //    alabilecegiKredi += 4;
            //    harcTutari *= 0.5; //harcTutari = harcTutari * 0.5;
            //   // harcTutari /= 2; //harcTutari = harcTutari / 2;
            //}
            //else
            //{
            //    alabilecegiKredi += 2;
            //    harcTutari *= 0.75; //harcTutari = harcTutari * 0.75;
            //}
            //Console.OutputEncoding = Encoding.UTF8;
            //Console.WriteLine($"Öğrenci ;\nAlabileceği kredi : {alabilecegiKredi}\nÖdeyeceği Harc Tutarı : {harcTutari:C2}");


            /*
         Örnek :Brüt Maaş tutarına göre aşağıda verilen tablodaki 
            vergi kesintisini ve net maaşı hesaplayan programı yapın.
        Açıklama: Brüt maaşı;
         25000’den küçük veya eşitse %10 vergi oranı, 
        değilse %15 vergi oranı kabul ederek;
            işlem bittikten sonra tekrar hesaplama yapmak 
            isteyip istemediğini soran programı yapınız.
             */
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("Brüt Maaşınız Nedir");
            double brutMaas = Convert.ToDouble(Console.ReadLine());
            double kesinti = 0, netMaas = 0;
            if ( brutMaas <= 25000)
            {
                //kesinti = brutMaas * 0.1;
                //netMaas= brutMaas - kesinti;
                //yada
                netMaas = brutMaas - (brutMaas * .1);
                kesinti = brutMaas * 0.1;
            }
            else
            {
                netMaas = brutMaas - (brutMaas * .15);
                kesinti = brutMaas * 0.15;
            }
            Console.WriteLine($"Brüt Maaş : {brutMaas:C}");
            Console.WriteLine($"Net Maaş : {netMaas:C}");
            Console.WriteLine($"Kesinti  : {kesinti:C}");
        }
    }
}
