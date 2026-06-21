/****************************************************************************
**					SAKARYA ÜNİVERSİTESİ
**				BİLGİSAYAR VE BİLİŞİM BİLİMLERİ FAKÜLTESİ
**				    BİLGİSAYAR MÜHENDİSLİĞİ BÖLÜMÜ
**				   NESNEYE DAYALI PROGRAMLAMA DERSİ
**					2024-2025 GÜZ DÖNEMİ
*               ÖDEV NUMARASI..........: Proje 2 - Tatil Sitesi Yönetim Sistemi
**				ÖĞRENCİ ADI............: Sinan Ulusinan
**				ÖĞRENCİ NUMARASI.......: B241210076
**              DERSİN ALINDIĞI GRUP...: C
**
****************************************************************************/

using System;

namespace TatilSitesi
{
    public class Mekan
    {
        public int ID { get; set; }
        public string Ad { get; set; }
        public string Tip { get; set; } // "Daire", "Fitness", "Havuz"
        public string Konum { get; set; }
        public float Ucret { get; set; }

        public Mekan() { }

        public Mekan(int id, string ad, string tip, string konum, float ucret)
        {
            ID = id;
            Ad = ad;
            Tip = tip;
            Konum = konum;
            Ucret = ucret;
        }

        public override string ToString()
        {
            return $"{ID};{Ad};{Tip};{Konum};{Ucret}";
        }
    }
}
