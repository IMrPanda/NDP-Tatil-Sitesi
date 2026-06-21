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

using TatilSitesi;

public class Fitness : Mekan
{
    public Fitness() { }

    public Fitness(int id, string ad, string konum, float ucret)
        : base(id, ad, "Fitness", konum, ucret)
    {
    }

    // Bu metot Windows Form'da bir TextBox veya ListBox'a yazdırmak için kullanılabilir
    public string KullanimDurumu(Daire daire)
    {
        if (daire.BorcuVarMi())
        {
            return $"Daire {daire.Ad} - Fitness: KULLANAMAZ (Borç: {daire.Aidat - daire.OdenenToplam} TL)";
        }
        else
        {
            return $"Daire {daire.Ad} - Fitness: KULLANABİLİR";
        }
    }
}
