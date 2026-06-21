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
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TatilSitesi;

public static class ThemeManager
{
    public static bool DarkModeEnabled { get; set; }

    public static void ApplyTheme(Form form)
    {
        if (DarkModeEnabled)
        {
            form.BackColor = Color.Black;
            ApplyToControls(form.Controls, Color.Black, Color.White);
        }
        else
        {
            form.BackColor = SystemColors.Control;
            ApplyToControls(form.Controls, SystemColors.Control, Color.Black);
        }
    }

    private static void ApplyToControls(Control.ControlCollection controls, Color back, Color fore)
    {
        foreach (Control ctrl in controls)
        {
            if (ctrl is DataGridView dgv)
            {
                // DataGridView için özel ayarlar
                dgv.BackgroundColor = back;
                dgv.GridColor = fore;
                dgv.DefaultCellStyle.BackColor = back;
                dgv.DefaultCellStyle.ForeColor = fore;
                dgv.ColumnHeadersDefaultCellStyle.BackColor = DarkModeEnabled ? Color.DarkSlateGray : SystemColors.Control;
                dgv.ColumnHeadersDefaultCellStyle.ForeColor = fore;
                dgv.RowHeadersDefaultCellStyle.BackColor = DarkModeEnabled ? Color.DarkSlateGray : SystemColors.Control;
                dgv.RowHeadersDefaultCellStyle.ForeColor = fore;
                dgv.EnableHeadersVisualStyles = false; // Bu önemli!
            }
            else if (ctrl is Panel || ctrl is GroupBox)
            {
                ApplyToControls(ctrl.Controls, back, fore);
            }
            else
            {
                ctrl.BackColor = back;
                ctrl.ForeColor = fore;
            }
        }
    }
}