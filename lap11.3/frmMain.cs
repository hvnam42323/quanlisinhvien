using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lap11._3
{
    public partial class frmMain : Form
    {
        
        private Form currentFormChild;

        public frmMain()
        {
            InitializeComponent();
        } 

        
        private void OpenChildForm(Form childForm)
        {
          
            if (currentFormChild != null)
            {
                currentFormChild.Close();
            }
            currentFormChild = childForm;

           
            childForm.TopLevel = false; 
            childForm.FormBorderStyle = FormBorderStyle.None; 
            childForm.Dock = DockStyle.Fill; // Cho form con lấp đầy toàn bộ Panel

            // 3. Thêm form con vào Panel và cho hiển thị lên
            pnlMain.Controls.Add(childForm);
            pnlMain.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }


        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmQLLop());
        }

        private void btnSinhVien_Click(object sender, EventArgs e)
        {
            OpenChildForm(new qlsv());
        }

        private void btnQuayLai_Click(object sender, EventArgs e)
        {
            if (currentFormChild != null)
            {
                currentFormChild.Close(); // Đóng form con đó lại
                currentFormChild = null;  // Reset lại biến về trạng thái trống
            }
        }
    }
}
