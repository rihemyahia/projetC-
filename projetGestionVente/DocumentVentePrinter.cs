using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using Model;

namespace projetGestionVente
{
    internal static class DocumentVentePrinter
    {
        public static void Imprimer(DocumentVente document, IWin32Window owner)
        {
            using var printDocument = new PrintDocument();
            printDocument.DocumentName = $"{document.Titre} {document.Numero}";
            printDocument.DefaultPageSettings.Margins = new Margins(55, 55, 50, 50);

            int ligneCourante = 0;
            printDocument.PrintPage += (_, e) =>
            {
                Graphics g = e.Graphics!;
                Rectangle bounds = e.MarginBounds;
                float left = bounds.Left;
                float right = bounds.Right;
                float y = bounds.Top;
                using var titleFont = new Font("Segoe UI", 19, FontStyle.Bold);
                using var sectionFont = new Font("Segoe UI", 10, FontStyle.Bold);
                using var normalFont = new Font("Segoe UI", 9);
                using var boldFont = new Font("Segoe UI", 9, FontStyle.Bold);
                using var linePen = new Pen(Color.FromArgb(210, 216, 225));
                using var paleBrush = new SolidBrush(Color.FromArgb(242, 245, 249));
                using var rightAlign = new StringFormat { Alignment = StringAlignment.Far };

                g.DrawString("GESTION DE VENTE", sectionFont, Brushes.SlateGray, left, y);
                y += 28;
                g.DrawString(document.Titre.ToUpperInvariant(), titleFont, Brushes.Black, left, y);
                g.DrawString($"N° {document.Numero}", boldFont, Brushes.Black,
                    new RectangleF(left, y + 7, bounds.Width, 24), rightAlign);
                y += 38;
                g.DrawLine(linePen, left, y, right, y);
                y += 14;
                g.DrawString($"Date : {document.DateCreation:dd/MM/yyyy HH:mm}", normalFont, Brushes.Black, left, y);
                y += 20;
                g.DrawString($"Client : {document.Client}", boldFont, Brushes.Black, left, y);
                y += 18;
                if (!string.IsNullOrWhiteSpace(document.Telephone))
                {
                    g.DrawString($"Téléphone : {document.Telephone}", normalFont, Brushes.Black, left, y);
                    y += 17;
                }
                if (!string.IsNullOrWhiteSpace(document.Adresse))
                {
                    g.DrawString($"Adresse : {document.Adresse}", normalFont, Brushes.Black, left, y);
                    y += 17;
                }

                y += 14;
                float referenceWidth = bounds.Width * 0.16f;
                float designationWidth = bounds.Width * 0.40f;
                float quantityWidth = bounds.Width * 0.10f;
                float priceWidth = bounds.Width * 0.16f;
                float subtotalWidth = bounds.Width - referenceWidth - designationWidth - quantityWidth - priceWidth;
                g.FillRectangle(paleBrush, left, y, bounds.Width, 27);
                g.DrawString("RÉF.", boldFont, Brushes.Black, left + 5, y + 6);
                g.DrawString("DÉSIGNATION", boldFont, Brushes.Black, left + referenceWidth, y + 6);
                g.DrawString("QTÉ", boldFont, Brushes.Black,
                    new RectangleF(left + referenceWidth + designationWidth, y + 6, quantityWidth, 18), rightAlign);
                g.DrawString("PRIX", boldFont, Brushes.Black,
                    new RectangleF(left + referenceWidth + designationWidth + quantityWidth, y + 6, priceWidth, 18), rightAlign);
                g.DrawString("TOTAL", boldFont, Brushes.Black,
                    new RectangleF(right - subtotalWidth, y + 6, subtotalWidth - 4, 18), rightAlign);
                y += 30;

                while (ligneCourante < document.Lignes.Count && y + 24 < bounds.Bottom - 130)
                {
                    DocumentVenteLigne ligne = document.Lignes[ligneCourante++];
                    g.DrawString(ligne.Reference, normalFont, Brushes.Black,
                        new RectangleF(left + 5, y, referenceWidth - 8, 20));
                    g.DrawString(ligne.Designation, normalFont, Brushes.Black,
                        new RectangleF(left + referenceWidth, y, designationWidth - 6, 20));
                    g.DrawString(ligne.Quantite.ToString(), normalFont, Brushes.Black,
                        new RectangleF(left + referenceWidth + designationWidth, y, quantityWidth, 20), rightAlign);
                    g.DrawString(ligne.PrixVente.ToString("N2") + " DT", normalFont, Brushes.Black,
                        new RectangleF(left + referenceWidth + designationWidth + quantityWidth, y, priceWidth, 20), rightAlign);
                    g.DrawString(ligne.SousTotal.ToString("N2") + " DT", normalFont, Brushes.Black,
                        new RectangleF(right - subtotalWidth, y, subtotalWidth - 4, 20), rightAlign);
                    y += 24;
                }

                if (ligneCourante < document.Lignes.Count)
                {
                    e.HasMorePages = true;
                    return;
                }

                y += 12;
                g.DrawLine(linePen, left, y, right, y);
                y += 14;
                DrawTotal(g, "Total HT", document.TotalHT, left, right, y, normalFont, rightAlign);
                y += 20;
                DrawTotal(g, $"TVA ({document.TauxTVA:N2} %)", document.MontantTVA, left, right, y, normalFont, rightAlign);
                y += 23;
                DrawTotal(g, "TOTAL TTC", document.Total, left, right, y, titleFont, rightAlign);
                y += 38;
                g.DrawString($"Établi par : {document.Utilisateur}", normalFont, Brushes.DimGray, left, y);
                if (document.Titre.Equals("DEVIS", StringComparison.OrdinalIgnoreCase))
                    g.DrawString("Devis valable sous réserve de disponibilité des produits.", normalFont, Brushes.DimGray, left, y + 20);
                e.HasMorePages = false;
            };

            using var dialog = new PrintDialog
            {
                Document = printDocument,
                UseEXDialog = true,
                AllowSomePages = false
            };
            if (dialog.ShowDialog(owner) == DialogResult.OK)
                printDocument.Print();
        }

        private static void DrawTotal(Graphics g, string label, decimal value,
            float left, float right, float y, Font font, StringFormat rightAlign)
        {
            g.DrawString(label, font, Brushes.Black, left, y);
            g.DrawString(value.ToString("N2") + " DT", font, Brushes.Black,
                new RectangleF(left, y, right - left, font.Height + 4), rightAlign);
        }
    }
}
