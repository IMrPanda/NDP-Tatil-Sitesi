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
    public class OdemeIslemleri
    {
        private const string dosyaYolu = "odeme.txt";
        public List<Odeme> OdemeListesi { get; private set; } = new List<Odeme>();

        // 📥 Dosyadan yükle
        public void OdemeleriYukle()
        {
            OdemeListesi.Clear();

            if (!File.Exists(dosyaYolu))
                return;

            var satirlar = File.ReadAllLines(dosyaYolu);
            foreach (var satir in satirlar)
            {
                var parcalar = satir.Split(';');
                if (parcalar.Length >= 5)
                {
                    int odemeID = int.Parse(parcalar[0]);
                    int daireID = int.Parse(parcalar[1]);
                    float tutar = float.Parse(parcalar[2]);
                    DateTime tarih = DateTime.Parse(parcalar[3]);
                    string aciklama = parcalar[4];

                    Odeme odeme = new Odeme(odemeID, daireID, tutar, tarih, aciklama);
                    OdemeListesi.Add(odeme);
                }
            }
        }

        // ➕ Ekle
        public void OdemeEkle(Odeme yeniOdeme)
        {
            OdemeListesi.Add(yeniOdeme);
            File.AppendAllText(dosyaYolu, yeniOdeme.ToString() + Environment.NewLine);
        }

        // ❌ Sil
        public void OdemeSil(int odemeID)
        {
            OdemeListesi = OdemeListesi.Where(o => o.OdemeID != odemeID).ToList();
            DosyayaYaz();
        }

        // ✏️ Güncelle
        public void OdemeGuncelle(Odeme guncelOdeme)
        {
            var index = OdemeListesi.FindIndex(o => o.OdemeID == guncelOdeme.OdemeID);
            if (index != -1)
            {
                OdemeListesi[index] = guncelOdeme;
                DosyayaYaz();
            }
        }

        // 📃 Listele
        public List<Odeme> Listele()
        {
            return OdemeListesi;
        }

        // 💾 Yeniden yaz
        private void DosyayaYaz()
        {
            var satirlar = OdemeListesi.Select(o => o.ToString()).ToList();
            File.WriteAllLines(dosyaYolu, satirlar);
        }

        // 🔍 Belirli daireye ait toplam ödeme
        public float ToplamOdemeGetir(int daireID)
        {
            return OdemeListesi
                .Where(o => o.DaireID == daireID)
                .Sum(o => o.Tutar);
        }

        // 🔍 Daire bazlı tüm ödemeler
        public List<Odeme> DaireOdemeleri(int daireID)
        {
            return OdemeListesi.Where(o => o.DaireID == daireID).ToList();
        }
    }
}
