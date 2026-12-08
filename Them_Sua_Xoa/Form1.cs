namespace Them_Sua_Xoa
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void listView1_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count > 0)
            {
                ListViewItem item = listView1.SelectedItems[0];
                textBox1.Text = item.SubItems[0].Text;
                textBox2.Text = item.SubItems.Count > 1 ? item.SubItems[1].Text : "";
                textBox3.Text = item.SubItems.Count > 2 ? item.SubItems[2].Text : "";
                label1.Text = $"Đang chọn: {textBox1.Text} {textBox2.Text} - {textBox3.Text}";
            }
        }

        // Nút Thêm
        private void button1_Click(object? sender, EventArgs e)
        {
            string firstName = textBox1.Text.Trim();
            string lastName = textBox2.Text.Trim();
            string phone = textBox3.Text.Trim();

            if (string.IsNullOrEmpty(firstName) || string.IsNullOrEmpty(lastName) || string.IsNullOrEmpty(phone))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ FirstName, LastName và Phone!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ListViewItem item = new ListViewItem(firstName);
            item.SubItems.Add(lastName);
            item.SubItems.Add(phone);
            listView1.Items.Add(item);

            label1.Text = $"Đã thêm: {firstName} {lastName} - {phone}";
            ClearInputs();
        }

        // Nút Xóa
        private void button2_Click(object? sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn dòng cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa dòng đã chọn?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                listView1.Items.Remove(listView1.SelectedItems[0]);
                label1.Text = "Đã xóa dòng được chọn.";
                ClearInputs();
            }
        }

        // Nút Sửa
        private void button3_Click(object? sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn dòng cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string firstName = textBox1.Text.Trim();
            string lastName = textBox2.Text.Trim();
            string phone = textBox3.Text.Trim();

            if (string.IsNullOrEmpty(firstName) || string.IsNullOrEmpty(lastName) || string.IsNullOrEmpty(phone))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ FirstName, LastName và Phone!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ListViewItem item = listView1.SelectedItems[0];
            item.SubItems[0].Text = firstName;
            if (item.SubItems.Count > 1) item.SubItems[1].Text = lastName; else item.SubItems.Add(lastName);
            if (item.SubItems.Count > 2) item.SubItems[2].Text = phone; else item.SubItems.Add(phone);

            label1.Text = $"Đã cập nhật: {firstName} {lastName} - {phone}";
            ClearInputs();
        }

        private void ClearInputs()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox1.Focus();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
