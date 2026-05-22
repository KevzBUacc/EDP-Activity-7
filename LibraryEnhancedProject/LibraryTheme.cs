using System.Drawing;
using System.Windows.Forms;

namespace LibraryEnhancedProject
{
    public static class LibraryTheme
    {
        public static readonly Color NavyBlue = Color.FromArgb(26, 47, 90);
        public static readonly Color NavyDark = Color.FromArgb(16, 30, 60);
        public static readonly Color Gold = Color.FromArgb(201, 168, 76);
        public static readonly Color GoldHover = Color.FromArgb(225, 195, 100);
        public static readonly Color White = Color.White;
        public static readonly Color Background = Color.FromArgb(245, 242, 235);

        public static readonly Font TitleFont = new Font("Segoe UI", 20f, FontStyle.Bold);
        public static readonly Font SubHeadingFont = new Font("Segoe UI", 11f, FontStyle.Bold);
        public static readonly Font BodyFont = new Font("Segoe UI", 10f);

        public static void StylePrimaryButton(Button b)
        {
            b.BackColor = Gold;
            b.ForeColor = NavyBlue;
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = GoldHover;
            b.Font = SubHeadingFont;
            b.Height = 40;
            b.Cursor = Cursors.Hand;
        }

        public static void StyleDataGrid(DataGridView g)
        {
            g.BackgroundColor = White;
            g.BorderStyle = BorderStyle.None;
            g.EnableHeadersVisualStyles = false;
            g.ColumnHeadersDefaultCellStyle.BackColor = NavyBlue;
            g.ColumnHeadersDefaultCellStyle.ForeColor = White;
            g.ColumnHeadersDefaultCellStyle.Font = SubHeadingFont;
            g.DefaultCellStyle.Font = BodyFont;
            g.DefaultCellStyle.SelectionBackColor = Gold;
            g.DefaultCellStyle.SelectionForeColor = NavyBlue;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            g.ReadOnly = true;
            g.AllowUserToAddRows = false;
        }
    }
}