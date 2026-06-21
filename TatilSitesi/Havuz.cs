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
    public class Havuz : Mekan
    {
        public Havuz() { }

        public Havuz(int id, string ad, string konum, float ucret)
            : base(id, ad, "Havuz", konum, ucret)
        {
        }

        public string KullanimDurumu(Daire daire)
        {
            if (daire.BorcuVarMi())
            {
                return $"Daire {daire.Ad} - Havuz: KULLANAMAZ (Borç: {daire.Aidat - daire.OdenenToplam} TL)";
            }
            else
            {
                return $"Daire {daire.Ad} - Havuz: KULLANABİLİR";
            }
        }
    }
}
