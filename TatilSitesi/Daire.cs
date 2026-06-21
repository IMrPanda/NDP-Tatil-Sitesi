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
    public class Daire : Mekan
    {
        public float Aidat { get; set; }
        public float OdenenToplam { get; set; }

        public Daire() { }

        public Daire(int id, string ad, string konum, float aidat, float odenenToplam)
            : base(id, ad, "Daire", konum, aidat)
        {
            Aidat = aidat;
            OdenenToplam = odenenToplam;
        }

        public bool BorcuVarMi()
        {
            return OdenenToplam < Aidat;
        }

        public override string ToString()
        {
            return $"{base.ToString()};{Aidat};{OdenenToplam}";
        }
    }
}
