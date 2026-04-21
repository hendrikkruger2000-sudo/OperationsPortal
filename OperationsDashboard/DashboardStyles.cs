using System.Drawing;
using System.Windows.Forms;

namespace OperationsDashboard
{
    public static class DashboardStyles
    {
        // Palette
        public static readonly Color PrimaryColor = ColorTranslator.FromHtml("#4a90e2");
        public static readonly Color SecondaryColor = ColorTranslator.FromHtml("#6c757d");
        public static readonly Color BackgroundColor = ColorTranslator.FromHtml("#f5f5f5");
        public static readonly Color TextColor = ColorTranslator.FromHtml("#333333");
        public static readonly Color ButtonHoverColor = ColorTranslator.FromHtml("#357ABD");

        // Fonts
        public static readonly Font HeaderFont = new Font("Segoe UI", 16, FontStyle.Bold);
        public static readonly Font LabelFont = new Font("Segoe UI", 11, FontStyle.Bold);
        public static readonly Font CellFont = new Font("Segoe UI", 10);

        // Header labels
        public static void StyleHeaderLabel(Label lbl)
        {
            lbl.Font = HeaderFont;
            lbl.ForeColor = PrimaryColor;
            lbl.BackColor = BackgroundColor;
            lbl.TextAlign = ContentAlignment.MiddleCenter;
            lbl.Padding = new Padding(10);
        }

        // Section labels
        public static void StyleSectionLabel(Label lbl)
        {
            lbl.Font = LabelFont;
            lbl.ForeColor = SecondaryColor;
            lbl.Padding = new Padding(5);
        }

        // Buttons
        public static void StyleButton(Button btn, bool primary = true)
        {
            btn.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.AutoSize = true;
            btn.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btn.Padding = new Padding(12, 6, 12, 6);

            btn.BackColor = primary ? PrimaryColor : SecondaryColor;

            btn.MouseEnter += (s, e) =>
            {
                btn.BackColor = primary ? ButtonHoverColor : Color.DarkGray;
                btn.Cursor = Cursors.Hand;
            };
            btn.MouseLeave += (s, e) =>
            {
                btn.BackColor = primary ? PrimaryColor : SecondaryColor;
                btn.Cursor = Cursors.Default;
            };
        }

        // ComboBox
        public static void StyleComboBox(ComboBox cmb)
        {
            cmb.Font = new Font("Segoe UI", 10);
            cmb.DropDownStyle = ComboBoxStyle.DropDownList;
            cmb.FlatStyle = FlatStyle.Flat;
            cmb.BackColor = Color.White;
            cmb.ForeColor = Color.Black;
        }

        // DataGridView
        public static void StyleGrid(DataGridView grid)
        {
            grid.BackgroundColor = BackgroundColor;
            grid.BorderStyle = BorderStyle.None;
            grid.EnableHeadersVisualStyles = false;

            grid.ColumnHeadersDefaultCellStyle.BackColor = PrimaryColor;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            grid.DefaultCellStyle.Font = CellFont;
            grid.DefaultCellStyle.ForeColor = TextColor;
            grid.DefaultCellStyle.SelectionBackColor = PrimaryColor;
            grid.DefaultCellStyle.SelectionForeColor = Color.White;

            grid.AlternatingRowsDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#f9f9f9");
            grid.RowTemplate.Height = 32;
            grid.GridColor = Color.LightGray;
        }

        // Panels
        public static void StyleCardPanel(Panel panel)
        {
            panel.BackColor = Color.White;
            panel.Padding = new Padding(12);
            panel.Margin = new Padding(8);
            panel.BorderStyle = BorderStyle.FixedSingle;
        }

        // TextBoxes
        public static void StyleTextBox(TextBox txt)
        {
            txt.Font = new Font("Segoe UI", 10);
            txt.BackColor = Color.White;
            txt.ForeColor = TextColor;
            txt.BorderStyle = BorderStyle.FixedSingle;
            txt.Margin = new Padding(8);
            txt.Height = 28;

            txt.Enter += (s, e) =>
            {
                txt.BackColor = ColorTranslator.FromHtml("#e8f0fe");
            };
            txt.Leave += (s, e) =>
            {
                txt.BackColor = Color.White;
            };
        }
    }
}
