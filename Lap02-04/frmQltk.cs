using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Lab02_04
{
    public partial class frmQltk : Form
    {
        private List<ListViewItem> originalItems = new List<ListViewItem>();

        public frmQltk()
        {
            InitializeComponent();
        }
        // Cập nhật lại STT cho toàn bộ ListView (theo thứ tự hiển thị)
        private void UpdateSTT()
        {
            for (int i = 0; i < lvAccounts.Items.Count; i++)
            {
                lvAccounts.Items[i].Text = (i + 1).ToString(); // Text = STT (cột đầu tiên)
            }
        }
        private void frmQltk_Load(object sender, EventArgs e)
        {
            // Thêm 10 tài khoản mẫu
            AddSampleData();
            SaveOriginalItems();
            UpdateTotalBalance();
        }

        private void AddSampleData()
        {
            var accounts = new[]
            {
                new { Acc = "001", Name = "Nguyễn Văn A", Addr = "Quận 1, TP.HCM", Balance = 15000000m },
                new { Acc = "002", Name = "Trần Thị B", Addr = "Quận 2, TP.HCM", Balance = 8500000m },
                new { Acc = "003", Name = "Lê Văn C", Addr = "Quận 7, TP.HCM", Balance = 22000000m },
                new { Acc = "004", Name = "Phạm Thị D", Addr = "TP Thủ Đức", Balance = 3400000m },
                new { Acc = "005", Name = "Hoàng Văn E", Addr = "Quận Bình Thạnh", Balance = 12000000m },
                new { Acc = "006", Name = "Vũ Thị F", Addr = "Quận 10", Balance = 5600000m },
                new { Acc = "007", Name = "Đặng Văn G", Addr = "TP Biên Hòa", Balance = 9800000m },
                new { Acc = "008", Name = "Ngô Thị H", Addr = "Quận 5", Balance = 30000000m },
                new { Acc = "009", Name = "Bùi Văn I", Addr = "Quận Tân Phú", Balance = 1800000m },
                new { Acc = "010", Name = "Đỗ Thị K", Addr = "Quận Gò Vấp", Balance = 7200000m }
            };

            foreach (var a in accounts)
            {
                ListViewItem item = new ListViewItem(a.Acc);
                item.SubItems.Add(a.Name);
                item.SubItems.Add(a.Addr);
                item.SubItems.Add(a.Balance.ToString("N0"));
                lvAccounts.Items.Add(item);
            }
        }

        private void SaveOriginalItems()
        {
            originalItems.Clear();
            foreach (ListViewItem item in lvAccounts.Items)
            {
                originalItems.Add((ListViewItem)item.Clone());
            }
        }

        private bool ValidateInput(out string acc, out string name, out string addr, out decimal balance)
        {
            acc = txtAccountNumber.Text.Trim();
            name = txtCustomerName.Text.Trim();
            addr = txtAddress.Text.Trim();
            string balStr = txtBalance.Text.Trim();

            if (string.IsNullOrWhiteSpace(acc) || string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(addr) || string.IsNullOrWhiteSpace(balStr))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                balance = 0;
                return false;
            }

            if (!decimal.TryParse(balStr, out balance))
            {
                MessageBox.Show("Số tiền phải là số hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtBalance.Focus();
                return false;
            }

            return true;
        }

        private int FindItemIndex(string accountNumber)
        {
            for (int i = 0; i < lvAccounts.Items.Count; i++)
            {
                if (lvAccounts.Items[i].SubItems[0].Text == accountNumber)
                    return i;
            }
            return -1;
        }

        private void UpdateTotalBalance()
        {
            decimal total = 0;
            foreach (ListViewItem item in lvAccounts.Items)
            {
                if (decimal.TryParse(item.SubItems[3].Text.Replace(",", ""), out decimal bal))
                    total += bal;
            }
            lblTotalBalance.Text = total.ToString("N0") + " đ";
        }

        // === SỰ KIỆN CHÍNH ===
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!ValidateInput(out string acc, out string name, out string addr, out decimal bal)) return;

            int idx = FindItemIndex(acc);
            if (idx == -1)
            {
                ListViewItem item = new ListViewItem(acc);
                item.SubItems.Add(name);
                item.SubItems.Add(addr);
                item.SubItems.Add(bal.ToString("N0"));
                lvAccounts.Items.Add(item);
                MessageBox.Show("Thêm mới dữ liệu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                lvAccounts.Items[idx].SubItems[1].Text = name;
                lvAccounts.Items[idx].SubItems[2].Text = addr;
                lvAccounts.Items[idx].SubItems[3].Text = bal.ToString("N0");
                MessageBox.Show("Cập nhật dữ liệu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            SaveOriginalItems();
            ApplyFilters(); // giữ nguyên bộ lọc sau khi thêm/cập nhật
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            string acc = txtAccountNumber.Text.Trim();
            if (string.IsNullOrWhiteSpace(acc))
            {
                MessageBox.Show("Vui lòng nhập số tài khoản cần xóa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idx = FindItemIndex(acc);
            if (idx == -1)
            {
                MessageBox.Show("Không tìm thấy số tài khoản cần xóa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Bạn có chắc chắn muốn xóa tài khoản {acc}?", "Xác nhận xóa",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                lvAccounts.Items.RemoveAt(idx);
                MessageBox.Show("Xóa tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                SaveOriginalItems();
                ApplyFilters();
                ClearForm();
            }
        }

        private void lvAccounts_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lvAccounts.SelectedItems.Count > 0)
            {
                ListViewItem item = lvAccounts.SelectedItems[0];
                txtAccountNumber.Text = item.SubItems[0].Text;
                txtCustomerName.Text = item.SubItems[1].Text;
                txtAddress.Text = item.SubItems[2].Text;
                txtBalance.Text = item.SubItems[3].Text.Replace(",", "");
            }
        }

        // === TÌM KIẾM & LỌC ===
        private void ApplyFilters()
        {
            string accFilter = txtSearchAcc.Text.Trim();
            string nameFilter = txtSearchName.Text.Trim();
            string addrFilter = txtFilterAddress.Text.Trim();

            lvAccounts.Items.Clear();

            foreach (var item in originalItems)
            {
                string acc = item.SubItems[0].Text ?? "";
                string name = item.SubItems[1].Text ?? "";
                string addr = item.SubItems[2].Text ?? "";

                // Dùng IndexOf để tìm kiếm không phân biệt hoa thường
                bool matchAcc = string.IsNullOrEmpty(accFilter) ||
                                acc.IndexOf(accFilter, StringComparison.OrdinalIgnoreCase) >= 0;

                bool matchName = string.IsNullOrEmpty(nameFilter) ||
                                 name.IndexOf(nameFilter, StringComparison.OrdinalIgnoreCase) >= 0;

                bool matchAddr = string.IsNullOrEmpty(addrFilter) ||
                                 addr.IndexOf(addrFilter, StringComparison.OrdinalIgnoreCase) >= 0;

                if (matchAcc && matchName && matchAddr)
                {
                    lvAccounts.Items.Add((ListViewItem)item.Clone());
                }
            }

            UpdateTotalBalance();
        }

        private void txtSearchAcc_TextChanged(object sender, EventArgs e) => ApplyFilters();
        private void txtSearchName_TextChanged(object sender, EventArgs e) => ApplyFilters();
        private void txtFilterAddress_TextChanged(object sender, EventArgs e) => ApplyFilters();

        private void ClearForm()
        {
            txtAccountNumber.Clear();
            txtCustomerName.Clear();
            txtAddress.Clear();
            txtBalance.Clear();
            txtAccountNumber.Focus();
        }
    }
}