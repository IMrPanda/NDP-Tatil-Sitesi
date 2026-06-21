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
using System.IO;

namespace TatilSitesi
{
    public class TesisKullanimiIslemleri
    {
        // Genel kullanım metodu
        public void TesisKullanimiKaydet(Daire daire, string kullaniciAdi, string tesisTip)
        {
            string logDosyaAdi = tesisTip == "Havuz" ? "HavuzKul.txt" : "Fitness.txt";
            string durum;
            string logSatiri;

            // Borç kontrolü
            if (daire.BorcuVarMi())
            {
                durum = "kullandırılmadı";
            }
            else
            {
                durum = "kullandırıldı";
            }

            logSatiri = $"{DateTime.Now:yyyy-MM-dd HH:mm};{daire.ID};{kullaniciAdi};{durum}";

            File.AppendAllText(logDosyaAdi, logSatiri + Environment.NewLine);
        }
    }
}
