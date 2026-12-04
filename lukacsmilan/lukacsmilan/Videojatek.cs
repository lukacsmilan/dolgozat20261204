using System;
using System.Collections.Generic;
using System.Text;

namespace lukacsmilan
{
    internal class Videojatek
    {
        public string Cim { get; set; }

        public string Mufaj { get; set; }

        public DateTime KiadasDatum { get; set; }

        public int AktivJatekosok { get; set; }

        public double Ertekeles {  get; set; }

        public Videojatek(string sor)
        {
            string[] db = sor.Split(',');
            Cim = db[0];
            Mufaj = db[1];
            KiadasDatum = DateTime.Parse(db[2]);
            AktivJatekosok = Convert.ToInt32(db[3]);
            Ertekeles = Convert.ToDouble(db[4].Replace('.',','));
        }

        public override string ToString() =>
            $"Neve: {Cim}\n" +
            $"Műfaja: {Mufaj}\n" +
            $"Kiadásának Dátuma: {KiadasDatum}\n" +
            $"Aktív Játékosok: {AktivJatekosok}\n" +
            $"Értékelése: {Ertekeles}";
        
    }
}
