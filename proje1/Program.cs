using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace proje1
{
    internal class ATM  // kart şifresi 1905 // Card PIN 1905
    {
        static void Main(string[] args)
        {
          double bakiye = 10000;
          int doğru_şifre = 1905;
          int islem ;
          int girilen_şifre = 0;
          int sayac = 0;
          double tutar = 0;
          bool girisBasarili =  false ;
        


           

            while (true)
            {
                Console.WriteLine("LÜTFEN ŞİFRENİZİ GİRİNİZ.");
                girilen_şifre = Convert.ToInt32(Console.ReadLine());
                
                if (girilen_şifre == doğru_şifre)
                {
                    Console.WriteLine(" Giriş başarılı.");
                     girisBasarili = true;
                    break;
                }
                else
                {
                    sayac++;
                    int kalan_hak = 3 - sayac;
                
                    if( sayac < 3 )
                  {
                    Console.WriteLine("YANLIŞ ŞİFRE.TEKRAR DENEYİNİZ. KALAN HAKKINIZ :" + kalan_hak);
                  }
                    else
                  {
                    Console.WriteLine(" KARTINIZ BLOKE OLMUŞTUR.");
                     girisBasarili = false;
                        break;
                   }
                }
            }



            if ( girisBasarili == true)
                { 
            Console.WriteLine("LÜTFEN YAPMAK İSTEDİĞİNİZ İŞLEMİ SEÇİNİZ");
                Console.WriteLine(" 1. PARA ÇEKME");
                Console.WriteLine(" 2. PARA YATIRMA");
                Console.WriteLine(" 3. BAKİYE SORGULAMA");
                Console.WriteLine(" 4. İPTAL");

                Console.Write("Seçiminiz: ");
                islem = Convert.ToInt32(Console.ReadLine());
            

            if ( islem == 1)
            {
                Console.WriteLine("TUTAR GİRİNİZ.");
                tutar = Convert.ToInt32(Console.ReadLine());

                    if (bakiye >= tutar)
                {
                    bakiye = bakiye - tutar;
                    Console.WriteLine("LÜTFEN BEKLEYİNİZ. TUTAR HAZIRLANIYOR.");
                    Console.WriteLine(" LÜTFEN PARANIZI ALINIZ.");
                    Console.WriteLine(" LÜTFEN KARTINIZI ALINIZ.");
                    
                }
                    else
                    {
                        Console.WriteLine(" BAKİYE YETERSİZ");
                        Console.WriteLine(" LÜTFEN KARTINIZI ALIN.");
                    
                    }
            }
            if( islem == 2)
                {
                    Console.WriteLine(" LÜTFEN TUTARI GİRİNİZ.");
                    tutar = Convert.ToInt32(Console.ReadLine());
                    bakiye = bakiye + tutar;
          
                    Console.WriteLine(" PARANIZ HESABINIZA AKTARILMIŞTIR.");
                    Console.WriteLine(" GÜNCEL HESAP BAKİYENİZ : " + bakiye);
                    
                    Console.WriteLine(" LÜTFEN KARTINIZI ALIN.");
                
                }
            if(islem == 3)
                {
                    Console.WriteLine(" HESAP BAKİYENİZ : " +  bakiye);
                    Console.WriteLine(" LÜTFEN KARTINIZI ALINIZ.");
                
                }
            
            if (islem == 4)
                {
                    Console.WriteLine(" LÜTFEN KARTINIZI ALINIZ.");
                   
                }
            }

           
            
            Console.ReadLine();





        }
    }
}
