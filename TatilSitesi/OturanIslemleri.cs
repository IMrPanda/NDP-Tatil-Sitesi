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
    public class OturanIslemleri
    {
        private const string dosyaYolu = "data.txt";

        public List<Oturan> OturanListesi { get; private set; } = new List<Oturan>();

        // 📥 Dosyadan yükleme
        public void OturanlariYukle()
        {
            OturanListesi.Clear();

            if (!File.Exists(dosyaYolu))
                return;

            var satirlar = File.ReadAllLines(dosyaYolu);
            foreach (var satir in satirlar)
            {
                var parcalar = satir.Split(';');

                if (parcalar.Length >= 6)
                {
                    string tip = parcalar[0];
                    string tc = parcalar[1];
                    string adSoyad = parcalar[2];
                    string tel = parcalar[3];
                    int daireID = int.Parse(parcalar[4]);
                    DateTime giris = DateTime.Parse(parcalar[5]);

                    Oturan kisi = null;

                    if (tip == "[AileReisi]")
                        kisi = new AileReisi(tc, adSoyad, tel, daireID, giris);
                    else if (tip == "[Misafir]")
                        kisi = new Misafir(tc, adSoyad, tel, daireID, giris);

                    if (kisi != null)
                        OturanListesi.Add(kisi);
                }
            }
        }

        // ➕ Ekleme
        public void OturanEkle(Oturan yeniKisi)
        {
            OturanListesi.Add(yeniKisi);
            File.AppendAllText(dosyaYolu, yeniKisi.ToString() + Environment.NewLine);
        }

        // ❌ Silme
        public void OturanSil(string tcNo)
        {
            OturanListesi = OturanListesi.Where(k => k.TCNo != tcNo).ToList();
            DosyayaYaz();
        }

        // ✏️ Güncelleme
        public void OturanGuncelle(Oturan guncelKisi)
        {
            var index = OturanListesi.FindIndex(k => k.TCNo == guncelKisi.TCNo);
            if (index != -1)
            {
                OturanListesi[index] = guncelKisi;
                DosyayaYaz();
            }
        }

        // 📃 Listeleme
        public List<Oturan> Listele()
        {
            return OturanListesi;
        }

        // 💾 Dosyaya yeniden yaz
        private void DosyayaYaz()
        {
            var satirlar = OturanListesi.Select(k => k.ToString()).ToList();
            File.WriteAllLines(dosyaYolu, satirlar);
        }

        // 🔍 TC ile arama
        public Oturan KisiGetir(string tcNo)
        {
            return OturanListesi.FirstOrDefault(k => k.TCNo == tcNo);
        }

        // 🔎 Daireye göre filtreleme
        public List<Oturan> DaireyeGoreListele(int daireID)
        {
            return OturanListesi.Where(k => k.DaireID == daireID).ToList();
        }
    }
}
