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
    public partial class frmQLLop : Form
    {
        public frmQLLop()
        {
            InitializeComponent();
        }


        private void LoadLopHoc()
        {
            try
            {
                using (DataClassesDataContext db = new DataClassesDataContext())
                {
                    var ds = db.qllops
                        .Select(lp => new
                        {
                            MaLop = lp.MaLop,
                            TenLop = lp.TenLop,
                            ChuyenNganh = lp.ChuyenNganh,
                            Khoa = lp.Khoa,
                            KhoaHoc = lp.KhoaHoc,
                            SoSV = lp.SoSV
                        })
                        .ToList();

                    dgvLopHoc.DataSource = ds;
                }

                // Đổi tên tiêu đề cột
                if (dgvLopHoc.Columns["MaLop"] != null)
                    dgvLopHoc.Columns["MaLop"].HeaderText = "Mã lớp";

                if (dgvLopHoc.Columns["TenLop"] != null)
                    dgvLopHoc.Columns["TenLop"].HeaderText = "Tên lớp";

                if (dgvLopHoc.Columns["ChuyenNganh"] != null)
                    dgvLopHoc.Columns["ChuyenNganh"].HeaderText = "Chuyên ngành";

                if (dgvLopHoc.Columns["Khoa"] != null)
                    dgvLopHoc.Columns["Khoa"].HeaderText = "Khoa";

                if (dgvLopHoc.Columns["KhoaHoc"] != null)
                    dgvLopHoc.Columns["KhoaHoc"].HeaderText = "Khóa học";

                if (dgvLopHoc.Columns["SoSV"] != null)
                    dgvLopHoc.Columns["SoSV"].HeaderText = "Số SV";
            }
            catch (Exception ex)
            {
                // NẾU CÓ LỖI NÓ SẼ BÁO LÊN Ở ĐÂY CHO BẠN BIẾT
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmQLLop_Load(object sender, EventArgs e)
        {
            // Bật tính năng tự động tạo cột dựa vào DataSource
            dgvLopHoc.AutoGenerateColumns = true;

            dgvLopHoc.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLopHoc.MultiSelect = false;
            dgvLopHoc.ReadOnly = true;
            dgvLopHoc.AllowUserToAddRows = false;
            dgvLopHoc.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            LoadLopHoc();
        }
        private void XoaTrang()
        {
            txtMaLop.Clear();
            txtTenLop.Clear();
            txtChuyenNganh.Clear();
            txtKhoa.Clear();
            txtKhoaHoc.Clear();
            txtSoSV.Clear();
            txtTimKiem.Clear();

            
            txtMaLop.Focus();
        }
        private bool KiemTraDuLieu()
        {
            if (string.IsNullOrWhiteSpace(txtMaLop.Text))
            {
                MessageBox.Show("Chưa nhập mã lớp.");
                txtMaLop.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtTenLop.Text))
            {
                MessageBox.Show("Chưa nhập tên lớp.");
                txtTenLop.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtChuyenNganh.Text))
            {
                MessageBox.Show("Chưa nhập chuyên ngành.");
                txtChuyenNganh.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtKhoa.Text))
            {
                MessageBox.Show("Chưa nhập khoa.");
                txtKhoa.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtKhoaHoc.Text))
            {
                MessageBox.Show("Chưa nhập khóa học.");
                txtKhoaHoc.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtSoSV.Text))
            {
                MessageBox.Show("Chưa nhập số sinh viên.");
                txtSoSV.Focus();
                return false;
            }

            int soSV;
            if (!int.TryParse(txtSoSV.Text.Trim(), out soSV))
            {
                MessageBox.Show("Số SV phải là số.");
                txtSoSV.Focus();
                return false;
            }

            if (soSV < 0)
            {
                MessageBox.Show("Số SV không hợp lệ.");
                txtSoSV.Focus();
                return false;
            }

            return true;
        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblKhoa_Click(object sender, EventArgs e)
        {

        }
        private void dgvLopHoc_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvLopHoc.Rows[e.RowIndex];

            txtMaLop.Text = row.Cells["MaLop"].Value?.ToString() ?? "";
            txtTenLop.Text = row.Cells["TenLop"].Value?.ToString() ?? "";
            txtChuyenNganh.Text = row.Cells["ChuyenNganh"].Value?.ToString() ?? "";
            txtKhoa.Text = row.Cells["Khoa"].Value?.ToString() ?? "";
            txtKhoaHoc.Text = row.Cells["KhoaHoc"].Value?.ToString() ?? "";
            txtSoSV.Text = row.Cells["SoSV"].Value?.ToString() ?? "";
        }
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!KiemTraDuLieu()) return;

            try
            {
                using (DataClassesDataContext db = new DataClassesDataContext())
                {
                    string maLop = txtMaLop.Text.Trim();

                    var lp = db.qllops.FirstOrDefault(x => x.MaLop == maLop);
                    if (lp == null)
                    {
                        MessageBox.Show("Không tìm thấy lớp để sửa.");
                        return;
                    }

                    lp.TenLop = txtTenLop.Text.Trim();
                    lp.ChuyenNganh = txtChuyenNganh.Text.Trim();
                    lp.Khoa = txtKhoa.Text.Trim();
                 
                    lp.SoSV = int.Parse(txtSoSV.Text.Trim());

                    db.SubmitChanges();
                }

                MessageBox.Show("Sửa lớp thành công.");
                LoadLopHoc();
                XoaTrang();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi sửa: " + ex.Message);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaLop.Text))
            {
                MessageBox.Show("Hãy chọn lớp cần xóa.");
                return;
            }

            DialogResult kq = MessageBox.Show(
                "Bạn có chắc muốn xóa lớp này không?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (kq == DialogResult.No) return;

            try
            {
                using (DataClassesDataContext db = new DataClassesDataContext())
                {
                    string maLop = txtMaLop.Text.Trim();

                    var lp = db.qllops.FirstOrDefault(x => x.MaLop == maLop);
                    if (lp == null)
                    {
                        MessageBox.Show("Không tìm thấy lớp để xóa.");
                        return;
                    }

                    db.qllops.DeleteOnSubmit(lp);
                    db.SubmitChanges();
                }

                MessageBox.Show("Xóa lớp thành công.");
                LoadLopHoc();
                XoaTrang();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa: " + ex.Message);
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!KiemTraDuLieu()) return;

            try
            {
                using (DataClassesDataContext db = new DataClassesDataContext())
                {
                    string maLop = txtMaLop.Text.Trim();

                    var tonTai = db.qllops.FirstOrDefault(x => x.MaLop == maLop);
                    if (tonTai != null)
                    {
                        MessageBox.Show("Mã lớp đã tồn tại.");
                        return;
                    }

                    qllop lp = new qllop();
                    lp.MaLop = txtMaLop.Text.Trim();
                    lp.TenLop = txtTenLop.Text.Trim();
                    lp.ChuyenNganh = txtChuyenNganh.Text.Trim();
                    lp.Khoa = txtKhoa.Text.Trim();
                    
                    lp.SoSV = int.Parse(txtSoSV.Text.Trim());

                    db.qllops.InsertOnSubmit(lp);
                    db.SubmitChanges();
                }

                MessageBox.Show("Thêm lớp thành công.");
                LoadLopHoc();
                XoaTrang();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm: " + ex.Message);
            }
        }

        private void lblKhoaHoc_Click(object sender, EventArgs e)
        {

        }

        

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtTimKiem.Text.Trim();

            try
            {
                using (DataClassesDataContext db = new DataClassesDataContext())
                {
                    // Tìm kiếm dữ liệu: Khớp với Mã Lớp HOẶC Tên Lớp
                    var ds = db.qllops
                        .Where(x => x.MaLop.Contains(tuKhoa) || x.TenLop.Contains(tuKhoa))
                        .Select(lp => new
                        {
                            lp.MaLop,
                            lp.TenLop,
                            lp.ChuyenNganh,
                            lp.Khoa,
                            lp.KhoaHoc,
                            lp.SoSV
                        })
                        .ToList();

                    // Đổ dữ liệu lên DataGridView
                    dgvLopHoc.DataSource = ds;
                }
            }
            catch (Exception ex)
            {
                // Hiển thị thông báo nếu có lỗi xảy ra (ví dụ mất kết nối database)
                MessageBox.Show("Có lỗi xảy ra trong quá trình tìm kiếm: " + ex.Message,
                                "Thông báo lỗi",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void btncook_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
