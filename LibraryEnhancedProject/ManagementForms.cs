using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace LibraryEnhancedProject
{
    public class UserManagementForm : Form
    {
        TextBox txtUser, txtName, txtEmail, txtSearch;
        ComboBox cmbStatus, cmbRole;
        DataGridView grid;

        public UserManagementForm()
        {
            Text = "User Management";
            Size = new Size(1000, 600);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = LibraryTheme.Background;

            Panel header = new Panel { Dock = DockStyle.Top, Height = 50, BackColor = LibraryTheme.NavyBlue };
            header.Controls.Add(new Label { Text = "USER MANAGEMENT", Font = LibraryTheme.SubHeadingFont, ForeColor = LibraryTheme.White, AutoSize = true, Location = new Point(20, 15) });

            int y = 70;
            Label l1 = new Label { Text = "Username", Left = 20, Top = y, Font = LibraryTheme.BodyFont };
            txtUser = new TextBox { Left = 20, Top = y + 20, Width = 150, Font = LibraryTheme.BodyFont };

            Label l2 = new Label { Text = "Full Name", Left = 190, Top = y, Font = LibraryTheme.BodyFont };
            txtName = new TextBox { Left = 190, Top = y + 20, Width = 150, Font = LibraryTheme.BodyFont };

            Label l3 = new Label { Text = "Email", Left = 360, Top = y, Font = LibraryTheme.BodyFont };
            txtEmail = new TextBox { Left = 360, Top = y + 20, Width = 200, Font = LibraryTheme.BodyFont };

            Label l4 = new Label { Text = "Role", Left = 580, Top = y, Font = LibraryTheme.BodyFont };
            cmbRole = new ComboBox { Left = 580, Top = y + 20, Width = 100, DropDownStyle = ComboBoxStyle.DropDownList, Font = LibraryTheme.BodyFont };
            cmbRole.Items.AddRange(new string[] { "Admin", "User" });

            Label l5 = new Label { Text = "Status", Left = 700, Top = y, Font = LibraryTheme.BodyFont };
            cmbStatus = new ComboBox { Left = 700, Top = y + 20, Width = 100, DropDownStyle = ComboBoxStyle.DropDownList, Font = LibraryTheme.BodyFont };
            cmbStatus.Items.AddRange(new string[] { "Active", "Inactive" });

            y += 60;
            Button btnAdd = new Button { Text = "Add User", Left = 20, Top = y, Width = 120 }; LibraryTheme.StylePrimaryButton(btnAdd); btnAdd.Click += AddUser;
            Button btnUpdate = new Button { Text = "Update User", Left = 150, Top = y, Width = 120 }; LibraryTheme.StylePrimaryButton(btnUpdate); btnUpdate.Click += UpdateUser;

            txtSearch = new TextBox { Left = 600, Top = y + 10, Width = 170, Font = LibraryTheme.BodyFont };
            Button btnSearch = new Button { Text = "Search", Left = 780, Top = y, Width = 100 }; LibraryTheme.StylePrimaryButton(btnSearch); btnSearch.Click += SearchUser;

            y += 60;
            grid = new DataGridView { Left = 20, Top = y, Width = 940, Height = 350, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            LibraryTheme.StyleDataGrid(grid);
            grid.CellClick += GridCellClick;

            Controls.AddRange(new Control[] { header, l1, txtUser, l2, txtName, l3, txtEmail, l4, cmbRole, l5, cmbStatus, btnAdd, btnUpdate, txtSearch, btnSearch, grid });

            LoadUsers();
        }

        void LoadUsers()
        {
            using MySqlConnection conn = DBConnection.GetConnection();
            DataTable table = new DataTable();
            MySqlDataAdapter adapter = new MySqlDataAdapter("SELECT Username, FullName, Email, Role, Status FROM Users", conn);
            adapter.Fill(table);
            grid.DataSource = table;
        }

        void AddUser(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUser.Text) || string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(cmbRole.Text)) return;
            using MySqlConnection conn = DBConnection.GetConnection();
            try {
                conn.Open();
                string q = "INSERT INTO Users (Username, Password, FullName, Email, Role, Status) VALUES (@u, '123456', @f, @e, @r, @s)";
                using MySqlCommand cmd = new MySqlCommand(q, conn);
                cmd.Parameters.AddWithValue("@u", txtUser.Text); cmd.Parameters.AddWithValue("@f", txtName.Text);
                cmd.Parameters.AddWithValue("@e", txtEmail.Text); cmd.Parameters.AddWithValue("@r", cmbRole.Text);
                cmd.Parameters.AddWithValue("@s", cmbStatus.Text);
                cmd.ExecuteNonQuery();
                MessageBox.Show("User added successfully. Default password: 123456"); LoadUsers();
            } catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        void UpdateUser(object sender, EventArgs e)
        {
            using MySqlConnection conn = DBConnection.GetConnection();
            try {
                conn.Open();
                string q = "UPDATE Users SET FullName=@f, Email=@e, Role=@r, Status=@s WHERE Username=@u";
                using MySqlCommand cmd = new MySqlCommand(q, conn);
                cmd.Parameters.AddWithValue("@u", txtUser.Text); cmd.Parameters.AddWithValue("@f", txtName.Text);
                cmd.Parameters.AddWithValue("@e", txtEmail.Text); cmd.Parameters.AddWithValue("@r", cmbRole.Text);
                cmd.Parameters.AddWithValue("@s", cmbStatus.Text);
                cmd.ExecuteNonQuery();
                MessageBox.Show("User updated successfully."); LoadUsers();
            } catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        void SearchUser(object sender, EventArgs e)
        {
            using MySqlConnection conn = DBConnection.GetConnection();
            DataTable table = new DataTable();
            string q = "SELECT Username, FullName, Email, Role, Status FROM Users WHERE Username LIKE @s OR FullName LIKE @s";
            MySqlDataAdapter adapter = new MySqlDataAdapter(q, conn);
            adapter.SelectCommand.Parameters.AddWithValue("@s", "%" + txtSearch.Text + "%");
            adapter.Fill(table);
            grid.DataSource = table;
        }

        void GridCellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) {
                DataGridViewRow r = grid.Rows[e.RowIndex];
                txtUser.Text = r.Cells["Username"].Value.ToString();
                txtName.Text = r.Cells["FullName"].Value.ToString();
                txtEmail.Text = r.Cells["Email"].Value.ToString();
                cmbRole.Text = r.Cells["Role"].Value.ToString();
                cmbStatus.Text = r.Cells["Status"].Value.ToString();
            }
        }
    }
}