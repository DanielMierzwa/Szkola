using System;
using System.Collections.Generic;
using System.Text;

namespace konsolowa
{
    public class ObslugaStringow
    {
        public static int PoliczSamogloski(string tekst)
        {
            if(string.IsNullOrEmpty(tekst))
                return 0;
            int licznik = 0;
            string samogloski = "aąeęiouóyAĄEĘIOUÓY";
            foreach(char znak in tekst)
            {
                if(samogloski.Contains(znak))
                    licznik++;
            }
            return licznik;
        }

        public static string UsunPowtorzenia(string tekst)
        {
            if (string.IsNullOrEmpty(tekst))
                return string.Empty;
            string nowyTekst="";
            nowyTekst += tekst[0];
            for(int i=1; i<tekst.Length;i++)
            {
                if (tekst[i] != tekst[i-1])
                {
                    nowyTekst += tekst[i];
                }
            }

            return nowyTekst;
        }
    }
}
