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
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace TatilSitesi
{
    public class DaireIslemleri
    {
        private const string dosyaYolu = "mekan.txt"; // Daire/Fitness/Havuz hepsi buraya

        public List<Daire> DaireListesi { get; private set; } = new List<Daire>();

        // 📥 Dosyadan Daireleri Yükle
        public void DaireleriYukle()
        {
            DaireListesi.Clear();

            if (!File.Exists(dosyaYolu))
                return;

            var satirlar = File.ReadAllLines(dosyaYolu);
            foreach (var satir in satirlar)
            {
                var parcalar = satir.Split(';');

                if (parcalar.Length >= 7 && parcalar[2] == "Daire")
                {
                    int id = int.Parse(parcalar[0]);
                    string ad = parcalar[1];
                    string konum = parcalar[3];
                    float aidat = float.Parse(parcalar[5]);
                    float odenen = float.Parse(parcalar[6]);

                    Daire daire = new Daire(id, ad, konum, aidat, odenen);
                    DaireListesi.Add(daire);
                }
            }
        }

        // ➕ Daire Ekle
        public void DaireEkle(Daire yeniDaire)
        {
            DaireListesi.Add(yeniDaire);
            File.AppendAllText(dosyaYolu, yeniDaire.ToString() + Environment.NewLine);
        }

        // ❌ Daire Sil
        public void DaireSil(int daireID)
        {
            DaireListesi = DaireListesi.Where(d => d.ID != daireID).ToList();
            DosyayaYaz();
        }

        // ✏️ Daire Güncelle
        public void DaireGuncelle(Daire guncelDaire)
        {
            var index = DaireListesi.FindIndex(d => d.ID == guncelDaire.ID);

            if (index != -1)
            {
                DaireListesi[index] = guncelDaire;
                DosyayaYaz();
            }
        }

        // 📃 Daire Listele (Tüm Listeyi Getir)
        public List<Daire> Listele()
        {
            return DaireListesi;
        }

        // 💾 Tüm listeyi dosyaya tekrar yazar
        private void DosyayaYaz()
        {
            List<string> satirlar = DaireListesi.Select(d => d.ToString()).ToList();
            File.WriteAllLines(dosyaYolu, satirlar);
        }

        // 🔍 ID ile daire bul
        public Daire DaireGetir(int daireID)
        {
            return DaireListesi.FirstOrDefault(d => d.ID == daireID);
        }

        public void GuncelListeyiKaydet()
        {
            List<string> satirlar = DaireListesi.Select(d => d.ToString()).ToList();
            File.WriteAllLines("mekan.txt", satirlar);
        }

    }
}
