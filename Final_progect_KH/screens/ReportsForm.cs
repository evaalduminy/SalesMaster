using SalesMasterKH.Models;
using System;
using System.Linq;
using System.Windows.Forms;

namespace SalesMasterKH.screens
{
    public partial class ReportsForm : Form
    {
        private DataGridView dgReports;
        private Label lblTotal;

        public ReportsForm()
        {
            InitializeComponent();
            SetupUI();
            LoadReport();
        }

        private void SetupUI()
        {
            this.Text = "تقارير المبيعات";
            this.Size = new System.Drawing.Size(800, 600);
            this.RightToLeft = RightToLeft.Yes;
            this.StartPosition = FormStartPosition.CenterScreen;

            dgReports = new DataGridView { Dock = DockStyle.Top, Height = 400, AutoGenerateColumns = true };
            lblTotal = new Label { Dock = DockStyle.Bottom, Font = new System.Drawing.Font("Tahoma", 14, System.Drawing.FontStyle.Bold), Height = 50, TextAlign = System.Drawing.ContentAlignment.MiddleCenter };
            
            this.Controls.Add(dgReports);
            this.Controls.Add(lblTotal);
        }

        private void LoadReport()
        {
            var sales = DataStorage.SalesInvoices.Select(s => new {
                رقم_الفاتورة = s.InvoiceNumber,
                التاريخ = s.Date.ToShortDateString(),
                المبلغ = s.Total
            }).ToList();

            dgReports.DataSource = sales;
            lblTotal.Text = $"إجمالي مبيعات اليوم: {sales.Sum(s => s.المبلغ):N2}";
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new System.Drawing.Size(784, 561);
            this.Name = "ReportsForm";
            this.ResumeLayout(false);
        }
    }
}
