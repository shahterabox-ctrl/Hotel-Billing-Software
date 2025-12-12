using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.IO;


namespace Hotel_Billing_Software
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            string[] items = { "Samosa", "Vada", "Idli", "Mendu" };
            int[] prices = { 15, 15, 20, 25 };

            int totlaamnt = 0;


            string selecteditem = comboBox1.Text;
            int qty = int.Parse(textBox1.Text);
            for (int i = 0; i < items.Length; i++)
            {
                if (items[i] == selecteditem)
                {
                    totlaamnt = prices[i] * qty;
                    dataGridView1.Rows.Add(selecteditem, qty, totlaamnt);
                }
            }
            label2.Text = "" + totlaamnt;

        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }


        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                // Try preferred folder first; fallback to MyDocuments if D:\ not writable
                string preferredFolder = @"D:\Bills\";
                string folderp = preferredFolder;
               
                    folderp = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Bills");
                    if (!Directory.Exists(folderp))
                        Directory.CreateDirectory(folderp);
                

                string filename = "Billno1_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".pdf";
                string folderpath = Path.Combine(folderp, filename);

                try
                {
                    QuestPDF.Settings.License = LicenseType.Community;
                }
                catch
                {
                }
                string rowdata = "";
                Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        page.Size(PageSizes.A4);
                        page.Margin(50);
                        page.PageColor(Colors.White);
                        page.DefaultTextStyle(x => x.FontSize(14));

                        page.Content()
                            .Column(column =>
                            {
                                column.Item().Text("*********** Hotel Billing System ***********").Bold().FontSize(18).AlignCenter();
                                column.Item().Text("");
                                column.Item().Text("Bill for Orders").SemiBold();
                                column.Item().Text($"Date: {DateTime.Now}");
                                foreach (DataGridViewRow row in dataGridView1.Rows)
                                {
                                    if (row.IsNewRow) continue;

                                    foreach (DataGridViewCell cell in row.Cells)
                                    {
                                        rowdata += "\t";
                                        rowdata += cell.Value;
                                    }
                                    column.Item().Text(rowdata);
                                }

                                column.Item().Text("-------------------------------------------");
                                column.Item().Text("Thank you for your visit!");
                                column.Item().Text("Visit Again :)");
                            });
                    });
                })
                .GeneratePdf(folderpath);

                MessageBox.Show($"✅ Bill Generated Successfully!\n\nSaved at:\n{folderpath}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                // Show full exception for easier debugging
                MessageBox.Show("❌ Error generating PDF:\n\n" + ex.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
