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
    public partial class qlsv : Form
    {
        public qlsv()
        {
            InitializeComponent();
        }
        private void LoadSinhVien()
        {
            using (DataClassesDataContext db = new DataClassesDataContext())
            {
                var ds = db.SinhViens
           .Select(sv => new
           {
               sv.MaSV,
               sv.HoTen,
               sv.Lop,
               sv.Khoa,
               sv.NgaySinh,
               sv.GioiTinh,
               sv.Email
           })
           .ToList();

                dataGridView1.DataSource = ds;
            }
            if (dataGridView1.Columns["MaSV"] != null)
                dataGridView1.Columns["MaSV"].HeaderText = "Mã SV";

            if (dataGridView1.Columns["HoTen"] != null)
                dataGridView1.Columns["HoTen"].HeaderText = "Họ tên";

            if (dataGridView1.Columns["Lop"] != null)
                dataGridView1.Columns["Lop"].HeaderText = "Lớp";

            if (dataGridView1.Columns["Khoa"] != null)
                dataGridView1.Columns["Khoa"].HeaderText = "Khoa";

            if (dataGridView1.Columns["NgaySinh"] != null)
            {
                dataGridView1.Columns["NgaySinh"].HeaderText = "Ngày sinh";
                dataGridView1.Columns["NgaySinh"].DefaultCellStyle.Format = "dd/MM/yyyy";
            }

            if (dataGridView1.Columns["GioiTinh"] != null)
                dataGridView1.Columns["GioiTinh"].HeaderText = "Giới tính";

            if (dataGridView1.Columns["Email"] != null)
                dataGridView1.Columns["Email"].HeaderText = "Email";
        }

        private void XoaTrang()
        {
            txtMaSV.Clear();
            txtHoTen.Clear();
            txtLop.Clear();
            txtEmail.Clear();
            txtTimKiem.Clear();

            cboKhoa.SelectedIndex = -1;
            cboGioiTinh.SelectedIndex = -1;
            dtpNgaySinh.Value = DateTime.Now;

            txtMaSV.Focus();
        }

        private bool KiemTraDuLieu()
        {
            if (string.IsNullOrWhiteSpace(txtMaSV.Text))
            {
                MessageBox.Show("Chưa nhập mã sinh viên.");
                txtMaSV.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Chưa nhập họ tên.");
                txtHoTen.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtLop.Text))
            {
                MessageBox.Show("Chưa nhập lớp.");
                txtLop.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(cboKhoa.Text))
            {
                MessageBox.Show("Chưa chọn khoa.");
                cboKhoa.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(cboGioiTinh.Text))
            {
                MessageBox.Show("Chưa chọn giới tính.");
                cboGioiTinh.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Chưa nhập email.");
                txtEmail.Focus();
                return false;
            }

            if (!txtEmail.Text.Contains("@"))
            {
                MessageBox.Show("Email không hợp lệ.");
                txtEmail.Focus();
                return false;
            }

            return true;
        
        }
        private void button2_Click(object sender, EventArgs e)
        {
            if (!KiemTraDuLieu()) return;

            try
            {
                using (DataClassesDataContext db = new DataClassesDataContext())
                {
                    string ma = txtMaSV.Text.Trim();

                    var sv = db.SinhViens.FirstOrDefault(x => x.MaSV == ma);
                    if (sv == null)
                    {
                        MessageBox.Show("Không tìm thấy sinh viên để sửa.");
                        return;
                    }

                    sv.HoTen = txtHoTen.Text.Trim();
                    sv.Lop = txtLop.Text.Trim();
                    sv.Khoa = cboKhoa.Text;
                    sv.NgaySinh = dtpNgaySinh.Value.Date;
                    sv.GioiTinh = cboGioiTinh.Text;
                    sv.Email = txtEmail.Text.Trim();

                    db.SubmitChanges();
                }

                MessageBox.Show("Sửa sinh viên thành công.");
                LoadSinhVien();
                XoaTrang();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi sửa: " + ex.Message);
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtTimKiem.Text.Trim();

            using (DataClassesDataContext db = new DataClassesDataContext())
            {
                var ds = db.SinhViens
                    .Where(sv =>
                        sv.MaSV.Contains(tuKhoa) ||
                        sv.HoTen.Contains(tuKhoa) ||
                        sv.Lop.Contains(tuKhoa) ||
                        sv.Khoa.Contains(tuKhoa) ||
                        sv.Email.Contains(tuKhoa))
                    .Select(sv => new
                    {
                        sv.MaSV,
                        sv.HoTen,
                        sv.Lop,
                        sv.Khoa,
                        sv.NgaySinh,
                        sv.GioiTinh,
                        sv.Email
                    })
                    .ToList();

                dataGridView1.DataSource = ds;
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void qlsv_Load(object sender, EventArgs e)
        {
            cboGioiTinh.Items.Clear();
            cboGioiTinh.Items.Add("Nam");
            cboGioiTinh.Items.Add("Nữ");

            cboKhoa.Items.Clear();
            cboKhoa.Items.Add("CNTT");
            cboKhoa.Items.Add("QTKD");
            cboKhoa.Items.Add("Kế toán");
            cboKhoa.Items.Add("Du lịch");

            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            LoadSinhVien();
        }

        private void lblTraCuu_Click(object sender, EventArgs e)
        {

        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!KiemTraDuLieu()) return;

            try
            {
                using (DataClassesDataContext db = new DataClassesDataContext())
                {
                    string ma = txtMaSV.Text.Trim();

                    var tonTai = db.SinhViens.FirstOrDefault(x => x.MaSV == ma);
                    if (tonTai != null)
                    {
                        MessageBox.Show("Mã sinh viên đã tồn tại.");
                        return;
                    }

                    SinhVien sv = new SinhVien();
                    sv.MaSV = txtMaSV.Text.Trim();
                    sv.HoTen = txtHoTen.Text.Trim();
                    sv.Lop = txtLop.Text.Trim();
                    sv.Khoa = cboKhoa.Text;
                    sv.NgaySinh = dtpNgaySinh.Value.Date;
                    sv.GioiTinh = cboGioiTinh.Text;
                    sv.Email = txtEmail.Text.Trim();

                    db.SinhViens.InsertOnSubmit(sv);
                    db.SubmitChanges();
                }

                MessageBox.Show("Thêm sinh viên thành công.");
                LoadSinhVien();
                XoaTrang();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm: " + ex.Message);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            XoaTrang();
            LoadSinhVien();
        }

        private void btnthoat1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lblKhoa_Click(object sender, EventArgs e)
        {

        }
    }
}
