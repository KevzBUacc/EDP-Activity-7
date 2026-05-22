using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using OfficeOpenXml;

namespace LibraryEnhancedProject
{
    public class BookCatalogForm : Form
    {
        public BookCatalogForm()
        {
            Text = "Book Catalog"; Size = new Size(900, 500); StartPosition = FormStartPosition.CenterParent; BackColor = LibraryTheme.Background;
            Panel header = new Panel { Dock = DockStyle.Top, Height = 50, BackColor = LibraryTheme.NavyBlue };
            header.Controls.Add(new Label { Text = "BOOK CATALOG", Font = LibraryTheme.SubHeadingFont, ForeColor = LibraryTheme.White, AutoSize = true, Location = new Point(20, 15) });
            DataGridView grid = new DataGridView { Dock = DockStyle.Bottom, Height = 400, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            LibraryTheme.StyleDataGrid(grid);
            Controls.AddRange(new Control[] { header, grid });

            using MySqlConnection conn = DBConnection.GetConnection();
            DataTable table = new DataTable();
            new MySqlDataAdapter("SELECT * FROM vw_BookCatalog", conn).Fill(table);
            grid.DataSource = table;
        }
    }

    public class LoanRecordsForm : Form
    {
        public LoanRecordsForm()
        {
            Text = "Loan Records"; Size = new Size(900, 500); StartPosition = FormStartPosition.CenterParent; BackColor = LibraryTheme.Background;
            Panel header = new Panel { Dock = DockStyle.Top, Height = 50, BackColor = LibraryTheme.NavyBlue };
            header.Controls.Add(new Label { Text = "ACTIVE LOANS", Font = LibraryTheme.SubHeadingFont, ForeColor = LibraryTheme.White, AutoSize = true, Location = new Point(20, 15) });
            DataGridView grid = new DataGridView { Dock = DockStyle.Bottom, Height = 400, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            LibraryTheme.StyleDataGrid(grid);
            Controls.AddRange(new Control[] { header, grid });

            using MySqlConnection conn = DBConnection.GetConnection();
            DataTable table = new DataTable();
            new MySqlDataAdapter("SELECT * FROM vw_ActiveLoans", conn).Fill(table);
            grid.DataSource = table;
        }
    }

    public class MyLoansForm : Form
    {
        public MyLoansForm(string username)
        {
            Text = "My Loans"; Size = new Size(800, 400); StartPosition = FormStartPosition.CenterParent; BackColor = LibraryTheme.Background;
            Panel header = new Panel { Dock = DockStyle.Top, Height = 50, BackColor = LibraryTheme.NavyBlue };
            header.Controls.Add(new Label { Text = "MY BORROWED BOOKS", Font = LibraryTheme.SubHeadingFont, ForeColor = LibraryTheme.White, AutoSize = true, Location = new Point(20, 15) });
            DataGridView grid = new DataGridView { Dock = DockStyle.Bottom, Height = 300, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            LibraryTheme.StyleDataGrid(grid);
            Controls.AddRange(new Control[] { header, grid });

            using MySqlConnection conn = DBConnection.GetConnection();
            DataTable table = new DataTable();
            MySqlDataAdapter adapter = new MySqlDataAdapter("SELECT b.Title, l.BorrowDate, l.ReturnDate, l.Status FROM Loans l JOIN Books b ON l.BookID = b.BookID WHERE l.Username = @u", conn);
            adapter.SelectCommand.Parameters.AddWithValue("@u", username);
            adapter.Fill(table);
            grid.DataSource = table;
        }
    }

    public class BorrowBookForm : Form
    {
        string Username; TextBox txtBookId;
        public BorrowBookForm(string username)
        {
            Username = username;
            Text = "Borrow Book"; Size = new Size(420, 260); StartPosition = FormStartPosition.CenterParent; BackColor = LibraryTheme.Background;
            Panel header = new Panel { Dock = DockStyle.Top, Height = 50, BackColor = LibraryTheme.NavyBlue };
            header.Controls.Add(new Label { Text = "BORROW A BOOK", Font = LibraryTheme.SubHeadingFont, ForeColor = LibraryTheme.White, AutoSize = true, Location = new Point(20, 15) });

            Label l2 = new Label { Text = "Book ID", Left = 20, Top = 80, Font = LibraryTheme.BodyFont };
            txtBookId = new TextBox { Left = 20, Top = 105, Width = 360, Font = LibraryTheme.BodyFont };

            Button btnAdd = new Button { Text = "Borrow Book", Left = 20, Top = 150, Width = 360 };
            LibraryTheme.StylePrimaryButton(btnAdd);
            btnAdd.Click += BorrowBook;

            Controls.AddRange(new Control[] { header, l2, txtBookId, btnAdd });
        }

        void BorrowBook(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBookId.Text)) return;
            using MySqlConnection conn = DBConnection.GetConnection();
            try {
                conn.Open();
                string q = "INSERT INTO Loans (Username, BookId, BorrowDate, Status) VALUES (@u, @b, CURDATE(), 'Borrowed')";
                using MySqlCommand cmd = new MySqlCommand(q, conn);
                cmd.Parameters.AddWithValue("@u", Username);
                cmd.Parameters.AddWithValue("@b", txtBookId.Text);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Book borrowed successfully."); Close();
            } catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
    }

    public class SalesForm : Form
    {
        TextBox txtItem, txtQty, txtPrice;
        public SalesForm()
        {
            Text = "Sales Transaction"; Size = new Size(420, 320); StartPosition = FormStartPosition.CenterParent; BackColor = LibraryTheme.Background;
            Panel header = new Panel { Dock = DockStyle.Top, Height = 50, BackColor = LibraryTheme.NavyBlue };
            header.Controls.Add(new Label { Text = "RECORD SALE", Font = LibraryTheme.SubHeadingFont, ForeColor = LibraryTheme.White, AutoSize = true, Location = new Point(20, 15) });

            Label l1 = new Label { Text = "Item Name", Left = 20, Top = 70, Font = LibraryTheme.BodyFont };
            txtItem = new TextBox { Left = 20, Top = 95, Width = 360, Font = LibraryTheme.BodyFont };

            Label l2 = new Label { Text = "Quantity", Left = 20, Top = 140, Font = LibraryTheme.BodyFont };
            txtQty = new TextBox { Left = 20, Top = 165, Width = 160, Font = LibraryTheme.BodyFont };

            Label l3 = new Label { Text = "Unit Price", Left = 200, Top = 140, Font = LibraryTheme.BodyFont };
            txtPrice = new TextBox { Left = 200, Top = 165, Width = 180, Font = LibraryTheme.BodyFont };

            Button btnSale = new Button { Text = "Record Sale", Left = 20, Top = 210, Width = 360 };
            LibraryTheme.StylePrimaryButton(btnSale);
            btnSale.Click += RecordSale;

            Controls.AddRange(new Control[] { header, l1, txtItem, l2, txtQty, l3, txtPrice, btnSale });
        }

        void RecordSale(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtItem.Text) || !int.TryParse(txtQty.Text, out int qty) || !decimal.TryParse(txtPrice.Text, out decimal price)) return;
            using MySqlConnection conn = DBConnection.GetConnection();
            try {
                conn.Open();
                string q = "INSERT INTO Sales (ItemName, Quantity, UnitPrice, Total, SaleDate) VALUES (@i,@q,@p,@t,@d)";
                using MySqlCommand cmd = new MySqlCommand(q, conn);
                cmd.Parameters.AddWithValue("@i", txtItem.Text); cmd.Parameters.AddWithValue("@q", qty);
                cmd.Parameters.AddWithValue("@p", price); cmd.Parameters.AddWithValue("@t", qty * price);
                cmd.Parameters.AddWithValue("@d", DateTime.Now);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Sale recorded."); Close();
            } catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
    }

    public class InventoryCountForm : Form
    {
        TextBox txtItem, txtCount;
        public InventoryCountForm()
        {
            Text = "Inventory Count"; Size = new Size(420, 260); StartPosition = FormStartPosition.CenterParent; BackColor = LibraryTheme.Background;
            Panel header = new Panel { Dock = DockStyle.Top, Height = 50, BackColor = LibraryTheme.NavyBlue };
            header.Controls.Add(new Label { Text = "INVENTORY COUNT", Font = LibraryTheme.SubHeadingFont, ForeColor = LibraryTheme.White, AutoSize = true, Location = new Point(20, 15) });

            Label l1 = new Label { Text = "Item Name", Left = 20, Top = 70, Font = LibraryTheme.BodyFont };
            txtItem = new TextBox { Left = 20, Top = 95, Width = 360, Font = LibraryTheme.BodyFont };

            Label l2 = new Label { Text = "Count", Left = 20, Top = 130, Font = LibraryTheme.BodyFont };
            txtCount = new TextBox { Left = 20, Top = 155, Width = 120, Font = LibraryTheme.BodyFont };

            Button btnSave = new Button { Text = "Save Count", Left = 160, Top = 155, Width = 220 };
            LibraryTheme.StylePrimaryButton(btnSave);
            btnSave.Click += SaveCount;

            Controls.AddRange(new Control[] { header, l1, txtItem, l2, txtCount, btnSave });
        }

        void SaveCount(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtItem.Text) || !int.TryParse(txtCount.Text, out int count)) return;
            using MySqlConnection conn = DBConnection.GetConnection();
            try {
                conn.Open();
                string q = "INSERT INTO InventoryCounts (ItemName, CountedOn, Count) VALUES (@i,@d,@c)";
                using MySqlCommand cmd = new MySqlCommand(q, conn);
                cmd.Parameters.AddWithValue("@i", txtItem.Text); cmd.Parameters.AddWithValue("@d", DateTime.Now);
                cmd.Parameters.AddWithValue("@c", count);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Inventory count saved."); Close();
            } catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
    }

    public class ReportForm : Form
    {
        ComboBox cmbReport; DataGridView grid;
        public ReportForm()
        {
            Text = "Reports"; Size = new Size(1000, 600); StartPosition = FormStartPosition.CenterParent; BackColor = LibraryTheme.Background;
            Panel header = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = LibraryTheme.NavyBlue };
            header.Controls.Add(new Label { Text = "SYSTEM REPORTS", Font = LibraryTheme.TitleFont, ForeColor = LibraryTheme.White, AutoSize = true, Location = new Point(20, 10) });

            Label l = new Label { Text = "Select Report", Left = 20, Top = 80, Font = LibraryTheme.BodyFont };
            cmbReport = new ComboBox { Left = 120, Top = 77, Width = 300, DropDownStyle = ComboBoxStyle.DropDownList, Font = LibraryTheme.BodyFont };
            cmbReport.Items.AddRange(new string[] { "Users", "Book Catalog", "Loan Records", "Loans", "Sales", "InventoryCounts" });
            cmbReport.SelectedIndex = 0;

            Button btnLoad = new Button { Text = "Load", Left = 440, Top = 75, Width = 100 };
            LibraryTheme.StylePrimaryButton(btnLoad); btnLoad.Height = 30; btnLoad.Click += LoadReport;

            Button btnExport = new Button { Text = "Export to Excel", Left = 560, Top = 75, Width = 140 };
            LibraryTheme.StylePrimaryButton(btnExport); btnExport.Height = 30; btnExport.Click += ExportToExcel;

            grid = new DataGridView { Left = 20, Top = 120, Width = 940, Height = 420, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            LibraryTheme.StyleDataGrid(grid);

            Controls.AddRange(new Control[] { header, l, cmbReport, btnLoad, btnExport, grid });
            LoadReport(null, null);
        }

        void LoadReport(object sender, EventArgs e)
        {
            string q = cmbReport.SelectedItem.ToString() switch {
                "Users" => "SELECT Username, FullName, Email, Role, Status FROM Users",
                "Book Catalog" => "SELECT * FROM vw_BookCatalog",
                "Loan Records" => "SELECT * FROM vw_ActiveLoans",
                "Loans" => "SELECT * FROM Loans",
                "Sales" => "SELECT * FROM Sales",
                "InventoryCounts" => "SELECT * FROM InventoryCounts",
                _ => "SELECT * FROM Users"
            };
            using MySqlConnection conn = DBConnection.GetConnection();
            DataTable t = new DataTable();
            try { new MySqlDataAdapter(q, conn).Fill(t); grid.DataSource = t; } catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        void ExportToExcel(object sender, EventArgs e)
        {
            if (grid.DataSource == null) return;
            using SaveFileDialog sfd = new SaveFileDialog { Filter = "Excel Workbook|*.xlsx", FileName = cmbReport.SelectedItem + "_Report.xlsx" };
            if (sfd.ShowDialog() != DialogResult.OK) return;
            try {
                ExcelPackage.License.SetNonCommercialPersonal("Noncommercial User");
                using var p = new ExcelPackage();
                var ws = p.Workbook.Worksheets.Add("Report");
                for (int c = 0; c < grid.Columns.Count; c++) ws.Cells[1, c + 1].Value = grid.Columns[c].HeaderText;
                for (int r = 0; r < grid.Rows.Count; r++) {
                    for (int c = 0; c < grid.Columns.Count; c++) {
                        object v = grid.Rows[r].Cells[c].Value;
                        if (v != null && decimal.TryParse(v.ToString(), out decimal d)) ws.Cells[r + 2, c + 1].Value = d;
                        else ws.Cells[r + 2, c + 1].Value = v?.ToString() ?? "";
                    }
                }
                p.SaveAs(new FileInfo(sfd.FileName));
                MessageBox.Show("Exported to " + sfd.FileName);
            } catch (Exception ex) { MessageBox.Show("Export failed: " + ex.Message); }
        }
    }
}