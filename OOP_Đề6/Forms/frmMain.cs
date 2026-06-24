using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using OOP_Đề6.Models;
using OOP_Đề6.Services;

namespace OOP_Đề6.Forms
{
    public partial class frmMain : Form
    {
        private GiangVienService giangVienService = new GiangVienService();
        private MonHocService monHocService = new MonHocService();
        private GiangDayService giangDayService = new GiangDayService();

        public frmMain()
        {
            InitializeComponent();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            GanSuKien();
            CauHinhNumeric();
            CauHinhDataGridView();
            TaiLaiDuLieu();
        }

        private void GanSuKien()
        {
            btnThemGV.Click -= btnThemGV_Click;
            btnThemGV.Click += btnThemGV_Click;

            btnSuaGV.Click -= btnSuaGV_Click;
            btnSuaGV.Click += btnSuaGV_Click;

            btnXoaGV.Click -= btnXoaGV_Click;
            btnXoaGV.Click += btnXoaGV_Click;

            btnThemMon.Click -= btnThemMon_Click;
            btnThemMon.Click += btnThemMon_Click;

            btnSuaMon.Click -= btnSuaMon_Click;
            btnSuaMon.Click += btnSuaMon_Click;

            btnXoaMon.Click -= btnXoaMon_Click;
            btnXoaMon.Click += btnXoaMon_Click;

            btnThemGD.Click -= btnThemGD_Click;
            btnThemGD.Click += btnThemGD_Click;

            btnSuaGD.Click -= btnSuaGD_Click;
            btnSuaGD.Click += btnSuaGD_Click;

            btnXoaGD.Click -= btnXoaGD_Click;
            btnXoaGD.Click += btnXoaGD_Click;

            btnTimKiem.Click -= btnTimKiem_Click;
            btnTimKiem.Click += btnTimKiem_Click;

            btnLocKhoa.Click -= btnLocKhoa_Click;
            btnLocKhoa.Click += btnLocKhoa_Click;

            btnHienThiGioGiang.Click -= btnHienThiGioGiang_Click;
            btnHienThiGioGiang.Click += btnHienThiGioGiang_Click;

            btnSapXepTen.Click -= btnSapXepTen_Click;
            btnSapXepTen.Click += btnSapXepTen_Click;

            btnKiemTraGVKhongDay.Click -= btnKiemTraGVKhongDay_Click;
            btnKiemTraGVKhongDay.Click += btnKiemTraGVKhongDay_Click;

            btnXoaGVKhongDay.Click -= btnXoaGVKhongDay_Click;
            btnXoaGVKhongDay.Click += btnXoaGVKhongDay_Click;

            btnLamMoi.Click -= btnLamMoi_Click;
            btnLamMoi.Click += btnLamMoi_Click;

            btnThoat.Click -= btnThoat_Click;
            btnThoat.Click += btnThoat_Click;

            dgvGiangVien.CellClick -= dgvGiangVien_CellClick;
            dgvGiangVien.CellClick += dgvGiangVien_CellClick;

            dgvMonHoc.CellClick -= dgvMonHoc_CellClick;
            dgvMonHoc.CellClick += dgvMonHoc_CellClick;

            dgvGiangDay.CellClick -= dgvGiangDay_CellClick;
            dgvGiangDay.CellClick += dgvGiangDay_CellClick;
        }

        private void CauHinhNumeric()
        {
            numSoTinChi.Minimum = 0;
            numSoTinChi.Maximum = 20;

            numSoGio.Minimum = 0;
            numSoGio.Maximum = 500;

            numGioDay.Minimum = 0;
            numGioDay.Maximum = 500;

            numNamHoc.Minimum = 0;
            numNamHoc.Maximum = 2100;
            numNamHoc.Value = 2026;
            numNamHoc.Minimum = 2000;

            numNamThongKe.Minimum = 0;
            numNamThongKe.Maximum = 2100;
            numNamThongKe.Value = 2026;
            numNamThongKe.Minimum = 2000;
        }

        private void CauHinhDataGridView()
        {
            CauHinhMotDgv(dgvGiangVien);
            CauHinhMotDgv(dgvMonHoc);
            CauHinhMotDgv(dgvGiangDay);
            CauHinhMotDgv(dgvKetQua);
        }

        private void CauHinhMotDgv(DataGridView dgv)
        {
            dgv.AutoGenerateColumns = true;
            dgv.AllowUserToAddRows = false;
            dgv.ReadOnly = true;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
        }

        private void TaiLaiDuLieu()
        {
            dgvGiangVien.DataSource = null;
            dgvMonHoc.DataSource = null;
            dgvGiangDay.DataSource = null;
            dgvKetQua.DataSource = null;

            dgvGiangVien.DataSource = giangVienService.LayDanhSach();
            dgvMonHoc.DataSource = monHocService.LayDanhSach();
            dgvGiangDay.DataSource = giangDayService.LayDanhSach();

            DoDuLieuComboBox();
        }

        private void DoDuLieuComboBox()
        {
            List<GiangVien> dsGV = giangVienService.LayDanhSach();
            cboGiangVien.DataSource = null;
            cboGiangVien.DataSource = dsGV;
            cboGiangVien.DisplayMember = "HoTen";
            cboGiangVien.ValueMember = "MaGV";
            cboGiangVien.SelectedIndex = -1;

            List<MonHoc> dsMon = monHocService.LayDanhSach();
            cboMonHoc.DataSource = null;
            cboMonHoc.DataSource = dsMon;
            cboMonHoc.DisplayMember = "TenMon";
            cboMonHoc.ValueMember = "MaMon";
            cboMonHoc.SelectedIndex = -1;

            List<string> dsKhoa = giangVienService.LayDanhSachKhoa();
            dsKhoa.Insert(0, "Tất cả");

            cboLocKhoa.DataSource = null;
            cboLocKhoa.DataSource = dsKhoa;
            cboLocKhoa.SelectedIndex = 0;
        }

        private GiangVien LayGiangVienTuForm()
        {
            GiangVien gv = new GiangVien();
            gv.MaGV = txtMaGV.Text.Trim();
            gv.HoTen = txtHoTen.Text.Trim();
            gv.SDT = txtSDT.Text.Trim();
            gv.Email = txtEmail.Text.Trim();
            gv.Khoa = txtKhoa.Text.Trim();

            return gv;
        }

        private MonHoc LayMonHocTuForm()
        {
            MonHoc mh = new MonHoc();
            mh.MaMon = txtMaMon.Text.Trim();
            mh.TenMon = txtTenMon.Text.Trim();
            mh.SoTinChi = (int)numSoTinChi.Value;
            mh.SoGio = (int)numSoGio.Value;

            return mh;
        }

        private GiangDay LayGiangDayTuForm()
        {
            GiangDay gd = new GiangDay();
            gd.MaGD = txtMaGD.Text.Trim();

            if (cboGiangVien.SelectedValue != null)
                gd.MaGV = cboGiangVien.SelectedValue.ToString();

            if (cboMonHoc.SelectedValue != null)
                gd.MaMon = cboMonHoc.SelectedValue.ToString();

            gd.GioDay = (int)numGioDay.Value;
            gd.NamHoc = (int)numNamHoc.Value;

            return gd;
        }

        private void LamMoiNhapLieu()
        {
            txtMaGV.Clear();
            txtHoTen.Clear();
            txtSDT.Clear();
            txtEmail.Clear();
            txtKhoa.Clear();

            txtMaMon.Clear();
            txtTenMon.Clear();
            numSoTinChi.Value = 0;
            numSoGio.Value = 0;

            txtMaGD.Clear();
            cboGiangVien.SelectedIndex = -1;
            cboMonHoc.SelectedIndex = -1;
            numGioDay.Value = 0;
            numNamHoc.Value = 2026;

            txtTuKhoa.Clear();

            if (cboLocKhoa.Items.Count > 0)
                cboLocKhoa.SelectedIndex = 0;

            numNamThongKe.Value = 2026;
        }

        private void btnThemGV_Click(object sender, EventArgs e)
        {
            GiangVien gv = LayGiangVienTuForm();

            if (giangVienService.Them(gv))
            {
                MessageBox.Show("Thêm giảng viên thành công");
                TaiLaiDuLieu();
                LamMoiNhapLieu();
                tabMain.SelectedTab = tabGiangVien;
            }
            else
            {
                MessageBox.Show("Không thêm được giảng viên. Kiểm tra lại dữ liệu.");
            }
        }

        private void btnSuaGV_Click(object sender, EventArgs e)
        {
            GiangVien gv = LayGiangVienTuForm();

            if (giangVienService.Sua(gv))
            {
                MessageBox.Show("Sửa giảng viên thành công");
                TaiLaiDuLieu();
                LamMoiNhapLieu();
                tabMain.SelectedTab = tabGiangVien;
            }
            else
            {
                MessageBox.Show("Không sửa được giảng viên.");
            }
        }

        private void btnXoaGV_Click(object sender, EventArgs e)
        {
            string maGV = txtMaGV.Text.Trim();

            if (string.IsNullOrWhiteSpace(maGV))
            {
                MessageBox.Show("Vui lòng chọn giảng viên cần xóa.");
                return;
            }

            DialogResult hoi = MessageBox.Show("Bạn có chắc muốn xóa giảng viên này không?",
                                              "Xác nhận",
                                              MessageBoxButtons.YesNo);

            if (hoi == DialogResult.Yes)
            {
                if (giangVienService.Xoa(maGV))
                {
                    MessageBox.Show("Xóa giảng viên thành công");
                    TaiLaiDuLieu();
                    LamMoiNhapLieu();
                    tabMain.SelectedTab = tabGiangVien;
                }
                else
                {
                    MessageBox.Show("Không xóa được giảng viên.");
                }
            }
        }

        private void btnThemMon_Click(object sender, EventArgs e)
        {
            MonHoc mh = LayMonHocTuForm();

            if (monHocService.Them(mh))
            {
                MessageBox.Show("Thêm môn học thành công");
                TaiLaiDuLieu();
                LamMoiNhapLieu();
                tabMain.SelectedTab = tabMonHoc;
            }
            else
            {
                MessageBox.Show("Không thêm được môn học. Kiểm tra lại dữ liệu.");
            }
        }

        private void btnSuaMon_Click(object sender, EventArgs e)
        {
            MonHoc mh = LayMonHocTuForm();

            if (monHocService.Sua(mh))
            {
                MessageBox.Show("Sửa môn học thành công");
                TaiLaiDuLieu();
                LamMoiNhapLieu();
                tabMain.SelectedTab = tabMonHoc;
            }
            else
            {
                MessageBox.Show("Không sửa được môn học.");
            }
        }

        private void btnXoaMon_Click(object sender, EventArgs e)
        {
            string maMon = txtMaMon.Text.Trim();

            if (string.IsNullOrWhiteSpace(maMon))
            {
                MessageBox.Show("Vui lòng chọn môn học cần xóa.");
                return;
            }

            DialogResult hoi = MessageBox.Show("Bạn có chắc muốn xóa môn học này không?",
                                              "Xác nhận",
                                              MessageBoxButtons.YesNo);

            if (hoi == DialogResult.Yes)
            {
                if (monHocService.Xoa(maMon))
                {
                    MessageBox.Show("Xóa môn học thành công");
                    TaiLaiDuLieu();
                    LamMoiNhapLieu();
                    tabMain.SelectedTab = tabMonHoc;
                }
                else
                {
                    MessageBox.Show("Không xóa được môn học.");
                }
            }
        }

        private void btnThemGD_Click(object sender, EventArgs e)
        {
            GiangDay gd = LayGiangDayTuForm();

            if (giangDayService.Them(gd))
            {
                MessageBox.Show("Thêm thông tin giảng dạy thành công");
                TaiLaiDuLieu();
                LamMoiNhapLieu();
                tabMain.SelectedTab = tabGiangDay;
            }
            else
            {
                MessageBox.Show("Không thêm được thông tin giảng dạy.");
            }
        }

        private void btnSuaGD_Click(object sender, EventArgs e)
        {
            GiangDay gd = LayGiangDayTuForm();

            if (giangDayService.Sua(gd))
            {
                MessageBox.Show("Sửa thông tin giảng dạy thành công");
                TaiLaiDuLieu();
                LamMoiNhapLieu();
                tabMain.SelectedTab = tabGiangDay;
            }
            else
            {
                MessageBox.Show("Không sửa được thông tin giảng dạy.");
            }
        }

        private void btnXoaGD_Click(object sender, EventArgs e)
        {
            string maGD = txtMaGD.Text.Trim();

            if (string.IsNullOrWhiteSpace(maGD))
            {
                MessageBox.Show("Vui lòng chọn thông tin giảng dạy cần xóa.");
                return;
            }

            DialogResult hoi = MessageBox.Show("Bạn có chắc muốn xóa thông tin giảng dạy này không?",
                                              "Xác nhận",
                                              MessageBoxButtons.YesNo);

            if (hoi == DialogResult.Yes)
            {
                if (giangDayService.Xoa(maGD))
                {
                    MessageBox.Show("Xóa thông tin giảng dạy thành công");
                    TaiLaiDuLieu();
                    LamMoiNhapLieu();
                    tabMain.SelectedTab = tabGiangDay;
                }
                else
                {
                    MessageBox.Show("Không xóa được thông tin giảng dạy.");
                }
            }
        }
        private void HienThiKetQua(object duLieu)
        {
            dgvKetQua.DataSource = null;
            dgvKetQua.AutoGenerateColumns = true;
            dgvKetQua.DataSource = duLieu;

            // Tự động chuyển sang tab Tìm kiếm - thống kê
            tabMain.SelectedIndex = 3;
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtTuKhoa.Text.Trim();

            HienThiKetQua(giangVienService.TimKiem(tuKhoa));
        }

        private void btnLocKhoa_Click(object sender, EventArgs e)
        {
            string khoa = "";

            if (cboLocKhoa.SelectedItem != null)
            {
                khoa = cboLocKhoa.SelectedItem.ToString();
            }

            HienThiKetQua(giangVienService.LocTheoKhoa(khoa));
        }

        private void btnHienThiGioGiang_Click(object sender, EventArgs e)
        {
            int namHoc = (int)numNamThongKe.Value;

            HienThiKetQua(giangDayService.ThongKeGioGiang(namHoc));
        }

        private void btnSapXepTen_Click(object sender, EventArgs e)
        {
            HienThiKetQua(giangVienService.SapXepTangDanTheoTen());
        }

        private void btnKiemTraGVKhongDay_Click(object sender, EventArgs e)
        {
            int namHoc = (int)numNamThongKe.Value;

            DataTable dt = giangDayService.KiemTraGiangVienKhongDay(namHoc);

            HienThiKetQua(dt);
        }

        private void btnXoaGVKhongDay_Click(object sender, EventArgs e)
        {
            string maGV = LayMaGVTuDgvKetQua();

            if (string.IsNullOrWhiteSpace(maGV))
            {
                MessageBox.Show("Vui lòng chọn giảng viên trong bảng kết quả.");
                return;
            }

            int namHoc = (int)numNamThongKe.Value;
            int tongGio = giangDayService.LayTongGioCuaGiangVienTrongNam(maGV, namHoc);

            if (tongGio > 0)
            {
                MessageBox.Show("Giảng viên này có giờ dạy trong năm, không được xóa.");
                return;
            }

            DialogResult hoi = MessageBox.Show(
                "Giảng viên này không dạy giờ nào trong năm. Bạn có chắc muốn xóa không?",
                "Xác nhận",
                MessageBoxButtons.YesNo
            );

            if (hoi == DialogResult.Yes)
            {
                if (giangDayService.XoaGiangVienKhongDay(maGV, namHoc))
                {
                    MessageBox.Show("Xóa giảng viên không dạy giờ nào thành công");

                    TaiLaiDuLieu();

                    // Sau khi xóa thì kiểm tra lại danh sách GV không dạy
                    btnKiemTraGVKhongDay_Click(sender, e);
                }
                else
                {
                    MessageBox.Show("Không xóa được giảng viên.");
                }
            }
        }

        private string LayMaGVTuDgvKetQua()
        {
            if (dgvKetQua.CurrentRow == null)
            {
                return "";
            }

            if (dgvKetQua.Columns.Contains("MaGV"))
            {
                object giaTri = dgvKetQua.CurrentRow.Cells["MaGV"].Value;

                if (giaTri != null)
                {
                    return giaTri.ToString();
                }
            }

            return "";
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoiNhapLieu();
            TaiLaiDuLieu();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvGiangVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvGiangVien.Rows[e.RowIndex];

            txtMaGV.Text = row.Cells["MaGV"].Value.ToString();
            txtHoTen.Text = row.Cells["HoTen"].Value.ToString();
            txtSDT.Text = row.Cells["SDT"].Value.ToString();
            txtEmail.Text = row.Cells["Email"].Value.ToString();
            txtKhoa.Text = row.Cells["Khoa"].Value.ToString();
        }

        private void dgvMonHoc_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvMonHoc.Rows[e.RowIndex];

            txtMaMon.Text = row.Cells["MaMon"].Value.ToString();
            txtTenMon.Text = row.Cells["TenMon"].Value.ToString();
            numSoTinChi.Value = int.Parse(row.Cells["SoTinChi"].Value.ToString());
            numSoGio.Value = int.Parse(row.Cells["SoGio"].Value.ToString());
        }

        private void dgvGiangDay_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvGiangDay.Rows[e.RowIndex];

            txtMaGD.Text = row.Cells["MaGD"].Value.ToString();
            numGioDay.Value = int.Parse(row.Cells["GioDay"].Value.ToString());
            numNamHoc.Value = int.Parse(row.Cells["NamHoc"].Value.ToString());

            string maGV = row.Cells["MaGV"].Value.ToString();
            string maMon = row.Cells["MaMon"].Value.ToString();

            cboGiangVien.SelectedValue = maGV;
            cboMonHoc.SelectedValue = maMon;
        }

        private void label24_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}