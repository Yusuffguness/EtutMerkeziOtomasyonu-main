using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using EtutMerkeziOtomasyonu.BLL;

namespace EtutMerkeziOtomasyonu
{
    // Ekrandaki tabloyu (görünen sütunları) dosyaya kaydeder
    public static class DisaAktar
    {
        private const string PdfYazici = "Microsoft Print to PDF";

        // Excel'in Türkçe karakterleri tanıması için UTF-8 BOM ile yazılır
        public static void CsvKaydet(DataGridView tablo, string dosyaYolu)
        {
            List<DataGridViewColumn> sutunlar = GorunenSutunlar(tablo);

            using (StreamWriter yazici = new StreamWriter(dosyaYolu, false, new UTF8Encoding(true)))
            {
                yazici.WriteLine(string.Join(";", sutunlar.Select(s => BLLOgrenci.CsvAlani(s.HeaderText))));
                foreach (DataGridViewRow satir in tablo.Rows)
                    yazici.WriteLine(string.Join(";", sutunlar.Select(s => BLLOgrenci.CsvAlani(CsvDegeri(satir.Cells[s.Index].Value)))));
            }
        }

        private static string CsvDegeri(object deger)
        {
            if (deger is DateTime)
            {
                DateTime t = (DateTime)deger;
                return t.ToString(t.TimeOfDay == TimeSpan.Zero ? "dd.MM.yyyy" : "dd.MM.yyyy HH:mm");
            }
            return Convert.ToString(deger); // null ve DBNull boş metin olur
        }

        // Windows ile gelen "Microsoft Print to PDF" yazıcısı kullanılır, ek paket gerekmez
        public static void PdfKaydet(DataGridView tablo, string baslik, string dosyaYolu)
        {
            using (PrintDocument belge = new PrintDocument())
            using (Font baslikFont = new Font("Segoe UI", 14F, FontStyle.Bold))
            using (Font sutunFont = new Font("Segoe UI", 9F, FontStyle.Bold))
            using (Font font = new Font("Segoe UI", 9F))
            using (StringFormat bicim = new StringFormat())
            {
                belge.PrinterSettings.PrinterName = PdfYazici;
                if (!belge.PrinterSettings.IsValid)
                    throw new InvalidOperationException("'" + PdfYazici + "' yazıcısı bulunamadı. Windows özelliklerinden etkinleştiriniz.");

                belge.PrinterSettings.PrintToFile = true;
                belge.PrinterSettings.PrintFileName = dosyaYolu;
                belge.PrintController = new StandardPrintController(); // "Yazdırılıyor" penceresi çıkmasın
                belge.DocumentName = baslik;
                belge.DefaultPageSettings.Landscape = true;
                belge.DefaultPageSettings.Margins = new Margins(40, 40, 40, 40);

                bicim.Trimming = StringTrimming.EllipsisCharacter;
                bicim.FormatFlags = StringFormatFlags.NoWrap;
                bicim.LineAlignment = StringAlignment.Center;

                List<DataGridViewColumn> sutunlar = GorunenSutunlar(tablo);
                int siradaki = 0;

                belge.PrintPage += (s, e) =>
                {
                    Rectangle alan = e.MarginBounds;
                    float genislik = (float)alan.Width / sutunlar.Count;
                    const int satirYuksekligi = 24;
                    int y = alan.Top;

                    e.Graphics.DrawString(baslik, baslikFont, Brushes.Black, alan.Left, y);
                    y += 32;
                    e.Graphics.DrawString("Tarih: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm") + "   Kayıt sayısı: " + tablo.Rows.Count,
                        font, Brushes.Black, alan.Left, y);
                    y += 28;

                    Action<Font, Brush, Func<DataGridViewColumn, string>> satirCiz = (f, zemin, metin) =>
                    {
                        for (int i = 0; i < sutunlar.Count; i++)
                        {
                            RectangleF hucre = new RectangleF(alan.Left + i * genislik, y, genislik, satirYuksekligi);
                            e.Graphics.FillRectangle(zemin, hucre);
                            e.Graphics.DrawRectangle(Pens.Gray, hucre.X, hucre.Y, hucre.Width, hucre.Height);
                            hucre.Inflate(-3, 0);
                            e.Graphics.DrawString(metin(sutunlar[i]), f, Brushes.Black, hucre, bicim);
                        }
                        y += satirYuksekligi;
                    };

                    satirCiz(sutunFont, Brushes.LightGray, sutun => sutun.HeaderText);
                    while (siradaki < tablo.Rows.Count && y + satirYuksekligi <= alan.Bottom)
                    {
                        DataGridViewRow satir = tablo.Rows[siradaki];
                        satirCiz(font, Brushes.White, sutun => Convert.ToString(satir.Cells[sutun.Index].FormattedValue));
                        siradaki++;
                    }
                    e.HasMorePages = siradaki < tablo.Rows.Count;
                };

                belge.Print();
            }
        }

        private static List<DataGridViewColumn> GorunenSutunlar(DataGridView tablo)
        {
            return tablo.Columns.Cast<DataGridViewColumn>().Where(s => s.Visible).OrderBy(s => s.DisplayIndex).ToList();
        }
    }
}
