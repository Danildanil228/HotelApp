using System.Data;
using System.Windows.Forms;

namespace HotelApp
{
    public class ResultForm : Form
    {
        private DataGridView dgv;
        public ResultForm(DataTable dt, string title = "Результат")
        {
            Text = title;
            Width = 900;
            Height = 600;
            dgv = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true, DataSource = dt, AllowUserToAddRows = false };
            Controls.Add(dgv);
        }
    }
}
