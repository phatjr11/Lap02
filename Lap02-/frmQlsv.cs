using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Lab02_02
{
    public partial class frmQlsv : Form
    {
        private List<DataGridViewRow> originalRows = new List<DataGridViewRow>();

        public frmQlsv()
        {
            InitializeComponent();
        }

        private void frmQlsv_Load(object sender, EventArgs e)
        {
            cmbFaculty.SelectedIndex = 0;
            optFemale.Checked = true;

            AddSampleData();
            SaveOriginalRows();

            cmbFilterFaculty.SelectedIndex = 0;
            cmbFilterRank.SelectedIndex = 0;

            UpdateGenderCount();
        }

        private void AddSampleData()
        {
            var students = new[]
            {
                new { ID = "SV001", Name = "Nguyễn Văn Anh", Gender = "Nam", Score = 8.5f, Faculty = "CNTT" },
                new { ID = "SV002", Name = "Trần Thị Bé", Gender = "Nữ", Score = 9.2f, Faculty = "CNTT" },
                new { ID = "SV003", Name = "Lê Văn Chanh", Gender = "Nam", Score = 6.8f, Faculty = "QTKD" },
                new { ID = "SV004", Name = "Phạm Thị Danh", Gender = "Nữ", Score = 4.3f, Faculty = "NNA" },
                new { ID = "SV005", Name = "Hoàng Văn Em", Gender = "Nam", Score = 7.9f, Faculty = "CNTT" },
                new { ID = "SV006", Name = "Vũ Thị kha", Gender = "Nữ", Score = 5.0f, Faculty = "QTKD" },
                new { ID = "SV007", Name = "Đặng Văn Giang", Gender = "Nam", Score = 3.5f, Faculty = "NNA" },
                new { ID = "SV008", Name = "Ngô Thị Hoa", Gender = "Nữ", Score = 9.8f, Faculty = "CNTT" },
                new { ID = "SV009", Name = "Bùi Văn Bùi", Gender = "Nam", Score = 6.0f, Faculty = "QTKD" },
                new { ID = "SV010", Name = "Đỗ Thị Kha", Gender = "Nữ", Score = 8.0f, Faculty = "CNTT" }
            };

            foreach (var s in students)
            {
                int idx = dgvStudent.Rows.Add();
                dgvStudent.Rows[idx].Cells["StudentID"].Value = s.ID;
                dgvStudent.Rows[idx].Cells["FullName"].Value = s.Name;
                dgvStudent.Rows[idx].Cells["Gender"].Value = s.Gender;
                dgvStudent.Rows[idx].Cells["AverageScore"].Value = s.Score.ToString("F1");
                dgvStudent.Rows[idx].Cells["Faculty"].Value = s.Faculty;
            }
        }

        private void SaveOriginalRows()
        {
            originalRows.Clear();
            foreach (DataGridViewRow row in dgvStudent.Rows)
            {
                if (row.IsNewRow) continue;
                var newRow = (DataGridViewRow)row.Clone();
                for (int i = 0; i < row.Cells.Count; i++)
                {
                    newRow.Cells[i].Value = row.Cells[i].Value;
                }
                originalRows.Add(newRow);
            }
        }

        private string GetRank(float score)
        {
            if (score >= 9.0f) return "Xuất sắc";
            if (score >= 8.0f) return "Giỏi";
            if (score >= 7.0f) return "Khá";
            if (score >= 5.0f) return "Trung bình";
            if (score >= 4.0f) return "Yếu";
            return "Kém";
        }

        private bool IsInRankRange(float score, string filterText)
        {
            if (filterText.Contains("Xuất sắc")) return score >= 9.0f;
            if (filterText.Contains("Giỏi")) return score >= 8.0f && score < 9.0f;
            if (filterText.Contains("Khá")) return score >= 7.0f && score < 8.0f;
            if (filterText.Contains("Trung bình")) return score >= 5.0f && score < 7.0f;
            if (filterText.Contains("Yếu")) return score >= 4.0f && score < 5.0f;
            if (filterText.Contains("Kém")) return score < 4.0f;
            return true; // --- Tất cả ---
        }

        private void ApplyFilters()
        {
            string idFilter = txtSearchID.Text.Trim();
            string nameFilter = txtSearchName.Text.Trim();
            string facultyFilter = cmbFilterFaculty.SelectedItem?.ToString() ?? "";
            string rankFilter = cmbFilterRank.SelectedItem?.ToString() ?? "";

            dgvStudent.Rows.Clear();

            foreach (var row in originalRows)
{
    string id = row.Cells[0].Value?.ToString() ?? ""; // Cột 0: Mã SV
    string name = row.Cells[1].Value?.ToString() ?? ""; // Cột 1: Họ tên
    string gender = row.Cells[2].Value?.ToString() ?? ""; // Cột 2: Giới tính
    string faculty = row.Cells[4].Value?.ToString() ?? ""; // Cột 4: Khoa
    string scoreStr = row.Cells[3].Value?.ToString() ?? "0"; // Cột 3: Điểm TB
    float score = float.TryParse(scoreStr, out float s) ? s : 0;

    bool matchID = string.IsNullOrEmpty(idFilter) ||
                   id.IndexOf(idFilter, StringComparison.OrdinalIgnoreCase) >= 0;
    bool matchName = string.IsNullOrEmpty(nameFilter) ||
                     name.IndexOf(nameFilter, StringComparison.OrdinalIgnoreCase) >= 0;
    bool matchFaculty = (facultyFilter == "--- Tất cả ---") || faculty == facultyFilter;
    bool matchRank = (rankFilter == "--- Tất cả ---") || IsInRankRange(score, rankFilter);

    if (matchID && matchName && matchFaculty && matchRank)
    {
        int idx = dgvStudent.Rows.Add();
        dgvStudent.Rows[idx].Cells[0].Value = id; // Gán lại theo index
        dgvStudent.Rows[idx].Cells[1].Value = name;
        dgvStudent.Rows[idx].Cells[2].Value = gender;
        dgvStudent.Rows[idx].Cells[3].Value = scoreStr;
        dgvStudent.Rows[idx].Cells[4].Value = faculty;
    }
}

            UpdateGenderCount();
        }

        private void UpdateGenderCount()
        {
            int male = 0, female = 0;
            foreach (DataGridViewRow row in dgvStudent.Rows)
            {
                if (row.Cells["Gender"].Value is string g)
                {
                    if (g == "Nam") male++;
                    else if (g == "Nữ") female++;
                }
            }
            lblTotalMale.Text = male.ToString();
            lblTotalFemale.Text = female.ToString();
        }

        private int GetSelectedRow(string studentID)
        {
            for (int i = 0; i < dgvStudent.Rows.Count; i++)
            {
                if (dgvStudent.Rows[i].Cells["StudentID"].Value?.ToString() == studentID)
                    return i;
            }
            return -1;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtStudentID.Text) ||
                    string.IsNullOrWhiteSpace(txtFullName.Text) ||
                    string.IsNullOrWhiteSpace(txtAverageScore.Text))
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                    return;
                }

                if (!float.TryParse(txtAverageScore.Text, out float avg))
                {
                    MessageBox.Show("Điểm trung bình phải là số hợp lệ!");
                    return;
                }

                string gender = optMale.Checked ? "Nam" : "Nữ";
                int rowIndex = GetSelectedRow(txtStudentID.Text);

                if (rowIndex == -1)
                {
                    int idx = dgvStudent.Rows.Add();
                    dgvStudent.Rows[idx].Cells["StudentID"].Value = txtStudentID.Text;
                    dgvStudent.Rows[idx].Cells["FullName"].Value = txtFullName.Text;
                    dgvStudent.Rows[idx].Cells["Gender"].Value = gender;
                    dgvStudent.Rows[idx].Cells["AverageScore"].Value = avg.ToString("F1");
                    dgvStudent.Rows[idx].Cells["Faculty"].Value = cmbFaculty.Text;
                    MessageBox.Show("Thêm mới dữ liệu thành công!");
                }
                else
                {
                    dgvStudent.Rows[rowIndex].Cells["FullName"].Value = txtFullName.Text;
                    dgvStudent.Rows[rowIndex].Cells["Gender"].Value = gender;
                    dgvStudent.Rows[rowIndex].Cells["AverageScore"].Value = avg.ToString("F1");
                    dgvStudent.Rows[rowIndex].Cells["Faculty"].Value = cmbFaculty.Text;
                    MessageBox.Show("Cập nhật dữ liệu thành công!");
                }

                SaveOriginalRows(); // Cập nhật nguồn gốc
                ApplyFilters();     // Áp lại bộ lọc hiện tại

                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtStudentID.Text))
                {
                    MessageBox.Show("Vui lòng nhập Mã SV cần xóa!");
                    return;
                }

                int rowIndex = GetSelectedRow(txtStudentID.Text);
                if (rowIndex == -1)
                {
                    MessageBox.Show("Không tìm thấy MSSV cần xóa!");
                    return;
                }

                if (MessageBox.Show("Bạn có chắc chắn muốn xóa sinh viên này?", "Xác nhận xóa",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    dgvStudent.Rows.RemoveAt(rowIndex);
                    MessageBox.Show("Xóa sinh viên thành công!");

                    SaveOriginalRows();
                    ApplyFilters();

                    ClearForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void dgvStudent_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvStudent.Rows.Count)
            {
                var row = dgvStudent.Rows[e.RowIndex];
                txtStudentID.Text = row.Cells["StudentID"].Value?.ToString() ?? "";
                txtFullName.Text = row.Cells["FullName"].Value?.ToString() ?? "";
                txtAverageScore.Text = row.Cells["AverageScore"].Value?.ToString() ?? "";

                string gender = row.Cells["Gender"].Value?.ToString() ?? "";
                optMale.Checked = gender == "Nam";
                optFemale.Checked = gender == "Nữ";

                string faculty = row.Cells["Faculty"].Value?.ToString() ?? "";
                cmbFaculty.SelectedItem = faculty;
            }
        }

        private void ClearForm()
        {
            txtStudentID.Clear();
            txtFullName.Clear();
            txtAverageScore.Clear();
            optFemale.Checked = true;
            cmbFaculty.SelectedIndex = 0;
        }

        // === SỰ KIỆN TÌM KIẾM & LỌC ===
        private void txtSearchID_TextChanged(object sender, EventArgs e) => ApplyFilters();
        private void txtSearchName_TextChanged(object sender, EventArgs e) => ApplyFilters();
        private void cmbFilterFaculty_SelectedIndexChanged(object sender, EventArgs e) => ApplyFilters();
        private void cmbFilterRank_SelectedIndexChanged(object sender, EventArgs e) => ApplyFilters();

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}