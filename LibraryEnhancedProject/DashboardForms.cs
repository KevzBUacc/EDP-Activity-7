using System;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryEnhancedProject
{
    public class AdminDashboardForm : Form
    {
        public AdminDashboardForm(string fullName)
        {
            Text = "Admin Dashboard";
            Size = new Size(1000, 640);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = LibraryTheme.Background;

            Panel header = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = LibraryTheme.NavyBlue };
            header.Controls.Add(new Label { Text = $"Welcome, Admin {fullName}!", Font = LibraryTheme.TitleFont, ForeColor = LibraryTheme.White, AutoSize = true, Location = new Point(20, 10) });

            Button btnUsers = new Button { Text = "User Management", Location = new Point(100, 120), Size = new Size(220, 90) };
            LibraryTheme.StylePrimaryButton(btnUsers);
            btnUsers.Click += (s, e) => new UserManagementForm().ShowDialog();

            Button btnBooks = new Button { Text = "Book Catalog", Location = new Point(380, 120), Size = new Size(220, 90) };
            LibraryTheme.StylePrimaryButton(btnBooks);
            btnBooks.Click += (s, e) => new BookCatalogForm().ShowDialog();

            Button btnLoans = new Button { Text = "Loan Records", Location = new Point(660, 120), Size = new Size(220, 90) };
            LibraryTheme.StylePrimaryButton(btnLoans);
            btnLoans.Click += (s, e) => new LoanRecordsForm().ShowDialog();

            Button btnSales = new Button { Text = "Sales Transaction", Location = new Point(100, 260), Size = new Size(220, 90) };
            LibraryTheme.StylePrimaryButton(btnSales);
            btnSales.Click += (s, e) => new SalesForm().ShowDialog();

            Button btnInventory = new Button { Text = "Inventory Count", Location = new Point(380, 260), Size = new Size(220, 90) };
            LibraryTheme.StylePrimaryButton(btnInventory);
            btnInventory.Click += (s, e) => new InventoryCountForm().ShowDialog();

            Button btnReports = new Button { Text = "Reports", Location = new Point(660, 260), Size = new Size(220, 90) };
            LibraryTheme.StylePrimaryButton(btnReports);
            btnReports.Click += (s, e) => new ReportForm().ShowDialog();

            Button btnLogout = new Button { Text = "Logout", Location = new Point(380, 420), Size = new Size(220, 50) };
            LibraryTheme.StylePrimaryButton(btnLogout);
            btnLogout.BackColor = Color.IndianRed;
            btnLogout.Click += (s, e) => { Hide(); new LoginForm().ShowDialog(); Close(); };

            Controls.AddRange(new Control[] { header, btnUsers, btnBooks, btnLoans, btnSales, btnInventory, btnReports, btnLogout });
        }
    }

    public class UserDashboardForm : Form
    {
        string Username;
        public UserDashboardForm(string username, string fullName)
        {
            Username = username;
            Text = "User Dashboard";
            Size = new Size(800, 500);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = LibraryTheme.Background;

            Panel header = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = LibraryTheme.NavyBlue };
            header.Controls.Add(new Label { Text = $"Welcome, {fullName}!", Font = LibraryTheme.TitleFont, ForeColor = LibraryTheme.White, AutoSize = true, Location = new Point(20, 10) });

            Button btnBooks = new Button { Text = "Browse Catalog", Location = new Point(120, 150), Size = new Size(220, 90) };
            LibraryTheme.StylePrimaryButton(btnBooks);
            btnBooks.Click += (s, e) => new BookCatalogForm().ShowDialog();

            Button btnBorrow = new Button { Text = "Borrow a Book", Location = new Point(440, 150), Size = new Size(220, 90) };
            LibraryTheme.StylePrimaryButton(btnBorrow);
            btnBorrow.Click += (s, e) => new BorrowBookForm(Username).ShowDialog();

            Button btnMyLoans = new Button { Text = "My Loans", Location = new Point(120, 280), Size = new Size(220, 90) };
            LibraryTheme.StylePrimaryButton(btnMyLoans);
            btnMyLoans.Click += (s, e) => new MyLoansForm(Username).ShowDialog();

            Button btnLogout = new Button { Text = "Logout", Location = new Point(440, 280), Size = new Size(220, 90) };
            LibraryTheme.StylePrimaryButton(btnLogout);
            btnLogout.BackColor = Color.IndianRed;
            btnLogout.Click += (s, e) => { Hide(); new LoginForm().ShowDialog(); Close(); };

            Controls.AddRange(new Control[] { header, btnBooks, btnBorrow, btnMyLoans, btnLogout });
        }
    }
}