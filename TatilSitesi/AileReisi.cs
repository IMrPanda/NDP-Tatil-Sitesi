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

namespace TatilSitesi
{
    public class AileReisi : Oturan
    {
        public AileReisi() { }

        public AileReisi(string tcNo, string adSoyad, string telefon, int daireID, DateTime girisTarihi)
            : base(tcNo, adSoyad, telefon, daireID, girisTarihi)
        {
        }

        public override string ToString()
        {
            return $"[AileReisi];{base.ToString()}";
        }
    }
}
