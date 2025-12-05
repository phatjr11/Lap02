using System;
using System.Windows.Forms;

namespace Lab02_01
{
    public partial class frmCalculator : Form
    {
        public frmCalculator()
        {
            InitializeComponent();
        }

        // Hàm chung: lấy 2 số từ TextBox, trả về true nếu thành công
        private bool TryGetNumbers(out float a, out float b)
        {
            a = 0; b = 0;

            if (string.IsNullOrWhiteSpace(txtNumber1.Text))
            {
                MessageBox.Show("Vui lòng nhập số thứ nhất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNumber1.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtNumber2.Text))
            {
                MessageBox.Show("Vui lòng nhập số thứ hai!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNumber2.Focus();
                return false;
            }

            if (!float.TryParse(txtNumber1.Text, out a))
            {
                MessageBox.Show("Số thứ nhất không hợp lệ! Vui lòng nhập số (ví dụ: 3.5, -2, 10).", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtNumber1.SelectAll();
                txtNumber1.Focus();
                return false;
            }

            if (!float.TryParse(txtNumber2.Text, out b))
            {
                MessageBox.Show("Số thứ hai không hợp lệ! Vui lòng nhập số (ví dụ: 3.5, -2, 10).", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtNumber2.SelectAll();
                txtNumber2.Focus();
                return false;
            }

            return true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (!TryGetNumbers(out float a, out float b)) return;
                float result = a + b;
                txtResult.Text = result.ToString("0.##");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi không xác định: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSub_Click(object sender, EventArgs e)
        {
            try
            {
                if (!TryGetNumbers(out float a, out float b)) return;
                float result = a - b;
                txtResult.Text = result.ToString("0.##");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi không xác định: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnMul_Click(object sender, EventArgs e)
        {
            try
            {
                if (!TryGetNumbers(out float a, out float b)) return;
                float result = a * b;
                txtResult.Text = result.ToString("0.##");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi không xác định: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDiv_Click(object sender, EventArgs e)
        {
            try
            {
                if (!TryGetNumbers(out float a, out float b)) return;

                if (b == 0)
                {
                    MessageBox.Show("Không thể chia cho 0!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtNumber2.SelectAll();
                    txtNumber2.Focus();
                    return;
                }

                float result = a / b;
                txtResult.Text = result.ToString("0.##");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi không xác định: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}