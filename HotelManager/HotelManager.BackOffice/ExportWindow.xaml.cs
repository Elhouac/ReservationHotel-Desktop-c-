using System;
using System.Data;
using System.IO;
using System.Text;
using System.Windows;
using Microsoft.Win32;
using ClosedXML.Excel;
using HotelManager.Core.Repositories;

namespace HotelManager.BackOffice
{
    public partial class ExportWindow : Window
    {
        ExportRepository repo = new ExportRepository();

        public ExportWindow()
        {
            InitializeComponent();
        }

        private void Afficher_Click(object sender,
                                    RoutedEventArgs e)
        {
            try
            {
                DataTable table =
                    repo.RecupererDonnees(CmbChoix.Text);

                DgDonnees.ItemsSource = table.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Export Excel
        private void Excel_Click(object sender,
                                 RoutedEventArgs e)
        {
            try
            {
                DataTable table =
                    repo.RecupererDonnees(CmbChoix.Text);

                if (table.Rows.Count == 0)
                {
                    MessageBox.Show("Aucune donnée !");
                    return;
                }

                SaveFileDialog dialog = new SaveFileDialog();

                dialog.Filter = "Fichier Excel|*.xlsx";
                dialog.FileName = CmbChoix.Text + ".xlsx";

                if (dialog.ShowDialog() == true)
                {
                    using var workbook = new XLWorkbook();

                    var feuille = workbook.AddWorksheet(
                        table, CmbChoix.Text);

                    feuille.Columns().AdjustToContents();

                    workbook.SaveAs(dialog.FileName);
                    Journal.Enregistrer("Export Excel", CmbChoix.Text);

                    MessageBox.Show("Export Excel réussi !");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Export CSV
        private void Csv_Click(object sender,
                               RoutedEventArgs e)
        {
            try
            {
                DataTable table =
                    repo.RecupererDonnees(CmbChoix.Text);

                SaveFileDialog dialog = new SaveFileDialog();

                dialog.Filter = "Fichier CSV|*.csv";
                dialog.FileName = CmbChoix.Text + ".csv";

                if (dialog.ShowDialog() == true)
                {
                    using (StreamWriter writer =
                        new StreamWriter(dialog.FileName,
                            false, new UTF8Encoding(true)))
                    {
                        // Les titres des colonnes
                        for (int i = 0; i < table.Columns.Count; i++)
                        {
                            if (i > 0)
                                writer.Write(";");

                            writer.Write(
                                table.Columns[i].ColumnName);
                        }

                        writer.WriteLine();

                        // Les données
                        foreach (DataRow ligne in table.Rows)
                        {
                            for (int i = 0; i < table.Columns.Count; i++)
                            {
                                if (i > 0)
                                    writer.Write(";");

                                string valeur =
                                    ligne[i].ToString() ?? "";

                                // Empêcher les formules CSV
                                string texte = valeur.TrimStart();

                                if (ligne[i] is string
                                    && texte.Length > 0
                                    && "=+-@".Contains(texte[0]))
                                {
                                    valeur = "'" + valeur;
                                }

                                valeur = valeur.Replace("\"", "\"\"");

                                writer.Write("\"" + valeur + "\"");
                            }

                            writer.WriteLine();
                        }
                    }
                    Journal.Enregistrer("Export CSV", CmbChoix.Text);

                    MessageBox.Show("Export CSV réussi !");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}