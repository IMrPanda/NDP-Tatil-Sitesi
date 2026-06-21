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
    public class Odeme
    {
        public int OdemeID { get; set; }
        public int DaireID { get; set; }
        public float Tutar { get; set; }
        public DateTime Tarih { get; set; }
        public string Aciklama { get; set; }

        public Odeme() { }

        public Odeme(int odemeID, int daireID, float tutar, DateTime tarih, string aciklama)
        {
            OdemeID = odemeID;
            DaireID = daireID;
            Tutar = tutar;
            Tarih = tarih;
            Aciklama = aciklama;
        }

        public override string ToString()
        {
            return $"{OdemeID};{DaireID};{Tutar};{Tarih:yyyy-MM-dd};{Aciklama}";
        }
    }
}
