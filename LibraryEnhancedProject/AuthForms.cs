using System;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace LibraryEnhancedProject
{
    public class LoginForm : Form
    {
        TextBox txtUser, txtPass;

        public LoginForm()
        {
            Text = "Library Information System - Login";
            Size = new Size(400, 450);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = LibraryTheme.Background;

            Panel header = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = LibraryTheme.NavyBlue };
            header.Controls.Add(new Label { Text = "LOGIN", Font = LibraryTheme.TitleFont, ForeColor = LibraryTheme.White, AutoSize = true, Location = new Point(140, 10) });

            Label l1 = new Label { Text = "Username", Font = LibraryTheme.SubHeadingFont, Location = new Point(40, 90) };
            txtUser = new TextBox { Location = new Point(40, 120), Width = 300, Font = LibraryTheme.BodyFont };

            Label l2 = new Label { Text = "Password", Font = LibraryTheme.SubHeadingFont, Location = new Point(40, 170) };
            txtPass = new TextBox { Location = new Point(40, 200), Width = 300, Font = LibraryTheme.BodyFont, PasswordChar = '*' };

            Button btnLogin = new Button { Text = "LOGIN", Location = new Point(40, 260), Width = 300 };
            LibraryTheme.StylePrimaryButton(btnLogin);
            btnLogin.Click += LoginUser;

            LinkLabel create = new LinkLabel { Text = "Create Account", Location = new Point(40, 320), Font = LibraryTheme.BodyFont, AutoSize = true };
            create.Click += (s, e) => new CreateAccountForm().ShowDialog();

            LinkLabel forgot = new LinkLabel { Text = "Forgot Password?", Location = new Point(220, 320), Font = LibraryTheme.BodyFont, AutoSize = true };
            forgot.Click += (s, e) => new PasswordRecoveryForm().ShowDialog();

            Controls.AddRange(new Control[] { header, l1, txtUser, l2, txtPass, btnLogin, create, forgot });
        }

        void LoginUser(object sender, EventArgs e)
        {
            using MySqlConnection conn = DBConnection.GetConnection();
            try
            {
                conn.Open();
                string q = "SELECT Role, FullName FROM Users WHERE Username=@u AND Password=@p AND Status='Active'";
                using MySqlCommand cmd = new MySqlCommand(q, conn);
                cmd.Parameters.AddWithValue("@u", txtUser.Text);
                cmd.Parameters.AddWithValue("@p", txtPass.Text);

                using MySqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    string role = reader["Role"].ToString();
                    string fullName = reader["FullName"].ToString();
                    string username = txtUser.Text;
                    Hide();
                    if (role == "Admin")
                    {
                        new AdminDashboardForm(fullName).ShowDialog();
                    }
                    else
                    {
                        new UserDashboardForm(username, fullName).ShowDialog();
                    }
                    Close();
                }
                else
                {
                    MessageBox.Show("Invalid Username or Password, or Account is Inactive.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    public class CreateAccountForm : Form
    {
        TextBox txtUser, txtPass, txtName, txtEmail;
        public CreateAccountForm()
        {
            Text = "Create Account";
            Size = new Size(400, 480);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = LibraryTheme.Background;

            Panel header = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = LibraryTheme.NavyBlue };
            header.Controls.Add(new Label { Text = "REGISTER", Font = LibraryTheme.TitleFont, ForeColor = LibraryTheme.White, AutoSize = true, Location = new Point(130, 10) });

            int y = 80;
            Label l1 = new Label { Text = "Username", Location = new Point(40, y), Font = LibraryTheme.SubHeadingFont };
            txtUser = new TextBox { Location = new Point(40, y + 25), Width = 300, Font = LibraryTheme.BodyFont };
            y += 70;

            Label l2 = new Label { Text = "Password", Location = new Point(40, y), Font = LibraryTheme.SubHeadingFont };
            txtPass = new TextBox { Location = new Point(40, y + 25), Width = 300, Font = LibraryTheme.BodyFont, PasswordChar = '*' };
            y += 70;

            Label l3 = new Label { Text = "Full Name", Location = new Point(40, y), Font = LibraryTheme.SubHeadingFont };
            txtName = new TextBox { Location = new Point(40, y + 25), Width = 300, Font = LibraryTheme.BodyFont };
            y += 70;

            Label l4 = new Label { Text = "Email", Location = new Point(40, y), Font = LibraryTheme.SubHeadingFont };
            txtEmail = new TextBox { Location = new Point(40, y + 25), Width = 300, Font = LibraryTheme.BodyFont };
            y += 70;

            Button btnCreate = new Button { Text = "Register", Location = new Point(40, y), Width = 300 };
            LibraryTheme.StylePrimaryButton(btnCreate);
            btnCreate.Click += Register;

            Controls.AddRange(new Control[] { header, l1, txtUser, l2, txtPass, l3, txtName, l4, txtEmail, btnCreate });
        }

        void Register(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUser.Text) || string.IsNullOrWhiteSpace(txtPass.Text))
            {
                MessageBox.Show("Username and Password are required.");
                return;
            }

            using MySqlConnection conn = DBConnection.GetConnection();
            try
            {
                conn.Open();
                string q = "INSERT INTO Users (Username, Password, FullName, Email, Role, Status) VALUES (@u, @p, @f, @e, 'User', 'Active')";
                using MySqlCommand cmd = new MySqlCommand(q, conn);
                cmd.Parameters.AddWithValue("@u", txtUser.Text);
                cmd.Parameters.AddWithValue("@p", txtPass.Text);
                cmd.Parameters.AddWithValue("@f", txtName.Text);
                cmd.Parameters.AddWithValue("@e", txtEmail.Text);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Account created successfully!");
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message);
            }
        }
    }

    public class PasswordRecoveryForm : Form
    {
        TextBox txtUser, txtEmail, txtNewPass;
        public PasswordRecoveryForm()
        {
            Text = "Recover Password";
            Size = new Size(400, 400);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = LibraryTheme.Background;

            Panel header = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = LibraryTheme.NavyBlue };
            header.Controls.Add(new Label { Text = "RECOVERY", Font = LibraryTheme.TitleFont, ForeColor = LibraryTheme.White, AutoSize = true, Location = new Point(120, 10) });

            int y = 80;
            Label l1 = new Label { Text = "Username", Location = new Point(40, y), Font = LibraryTheme.SubHeadingFont };
            txtUser = new TextBox { Location = new Point(40, y + 25), Width = 300, Font = LibraryTheme.BodyFont };
            y += 70;

            Label l2 = new Label { Text = "Email", Location = new Point(40, y), Font = LibraryTheme.SubHeadingFont };
            txtEmail = new TextBox { Location = new Point(40, y + 25), Width = 300, Font = LibraryTheme.BodyFont };
            y += 70;

            Label l3 = new Label { Text = "New Password", Location = new Point(40, y), Font = LibraryTheme.SubHeadingFont };
            txtNewPass = new TextBox { Location = new Point(40, y + 25), Width = 300, Font = LibraryTheme.BodyFont, PasswordChar = '*' };
            y += 70;

            Button btnChange = new Button { Text = "Change Password", Location = new Point(40, y), Width = 300 };
            LibraryTheme.StylePrimaryButton(btnChange);
            btnChange.Click += ChangePassword;

            Controls.AddRange(new Control[] { header, l1, txtUser, l2, txtEmail, l3, txtNewPass, btnChange });
        }

        void ChangePassword(object sender, EventArgs e)
        {
            using MySqlConnection conn = DBConnection.GetConnection();
            try
            {
                conn.Open();
                string q = "UPDATE Users SET Password=@p WHERE Username=@u AND Email=@e";
                using MySqlCommand cmd = new MySqlCommand(q, conn);
                cmd.Parameters.AddWithValue("@p", txtNewPass.Text);
                cmd.Parameters.AddWithValue("@u", txtUser.Text);
                cmd.Parameters.AddWithValue("@e", txtEmail.Text);

                int rows = cmd.ExecuteNonQuery();
                if (rows > 0)
                {
                    MessageBox.Show("Password updated successfully!");
                    Close();
                }
                else
                {
                    MessageBox.Show("Username and Email do not match.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message);
            }
        }
    }
}