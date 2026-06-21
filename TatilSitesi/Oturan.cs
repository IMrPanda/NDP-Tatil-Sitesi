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
    public class Oturan
    {
        public string TCNo { get; set; }
        public string AdSoyad { get; set; }
        public string Telefon { get; set; }
        public int DaireID { get; set; }
        public DateTime GirisTarihi { get; set; }

        public Oturan() { }

        public Oturan(string tcNo, string adSoyad, string telefon, int daireID, DateTime girisTarihi)
        {
            TCNo = tcNo;
            AdSoyad = adSoyad;
            Telefon = telefon;
            DaireID = daireID;
            GirisTarihi = girisTarihi;
        }

        public override string ToString()
        {
            return $"{TCNo};{AdSoyad};{Telefon};{DaireID};{GirisTarihi:yyyy-MM-dd}";
        }
    }
}
