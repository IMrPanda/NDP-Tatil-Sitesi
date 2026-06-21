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

namespace TatilSitesi._ndp_proje_yariyil2.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Windows.Forms;
    // Form geçişlerini yönetmek için yardımcı sınıf

    public static class FormHelpers
    {
        private static Stack<Form> formStack = new Stack<Form>();
        private static Form anaMenuForm;
        private static HashSet<Form> closingForms = new HashSet<Form>();

        public static void SetAnaMenuForm(Form form)
        {
            anaMenuForm = form;
        }

        public static void YeniFormAc(Form yeniForm, Form mevcutForm)
        {
            formStack.Push(mevcutForm);
            mevcutForm.Hide();

            yeniForm.FormClosing += (sender, e) =>
            {
                if (!closingForms.Contains(yeniForm))
                {
                    OncekiFormaDon(yeniForm);
                }
            };

            yeniForm.Show();
        }

        public static void OncekiFormaDon(Form mevcutForm)
        {
            if (!closingForms.Contains(mevcutForm))
            {
                closingForms.Add(mevcutForm);
                mevcutForm.Close();
                closingForms.Remove(mevcutForm);
            }

            if (formStack.Count > 0)
            {
                var oncekiForm = formStack.Pop();
                oncekiForm.Show();
            }
            else if (mevcutForm != anaMenuForm)
            {
                Application.Exit();
            }
        }
    }

}