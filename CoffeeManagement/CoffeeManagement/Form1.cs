using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace CoffeeManagement
{
    public partial class Form1 : Form
    {
        // 1. Khởi tạo Context (Cầu nối với SQL)
        CoffeeDataDataContext db = new CoffeeDataDataContext();

        // 2. Tạo BindingSource (Cầu nối với Giao diện)
        BindingSource bs = new BindingSource();

        public Form1()
        {
            InitializeComponent();
            dgvCoffee.AutoGenerateColumns = false; 
            LoadData();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        // --- HÀM LOAD DỮ LIỆU & BINDING ---
        void LoadData()
        {
            try
            {
                // Lấy dữ liệu từ SQL
                var list = db.Coffees.ToList();

                // Đổ vào BindingSource
                bs.DataSource = list;

                // Gán BindingSource vào Grid
                dgvCoffee.DataSource = bs;

                // --- BINDING VÀO TEXTBOX (QUAN TRỌNG) ---
                // Xóa binding cũ
                txtID.DataBindings.Clear();
                txtName.DataBindings.Clear();
                txtPrice.DataBindings.Clear();
                txtMaterial.DataBindings.Clear();

                // Gắn binding mới: (Thuộc tính, Nguồn, Tên Cột DB, Format, UpdateMode)
                txtID.DataBindings.Add("Text", bs, "CoffeeID", true, DataSourceUpdateMode.OnPropertyChanged);
                txtName.DataBindings.Add("Text", bs, "CoffeeName", true, DataSourceUpdateMode.OnPropertyChanged);

                // Format "N0" để hiện giá có dấu phẩy (20,000)
                txtPrice.DataBindings.Add("Text", bs, "Price", true, DataSourceUpdateMode.OnPropertyChanged, "0", "N0");

                txtMaterial.DataBindings.Add("Text", bs, "Material", true, DataSourceUpdateMode.OnPropertyChanged);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load dữ liệu: " + ex.Message);
            }
        }

        // --- NÚT THÊM ---
        private void btnAdd_Click(object sender, EventArgs e)
        {
            // Thêm dòng mới vào bộ nhớ tạm
            bs.AddNew();
            // Đưa con trỏ vào ô ID
            txtID.Focus();
        }

        // --- NÚT LƯU (Quan trọng) ---
        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Chốt dữ liệu đang nhập
                bs.EndEdit();

                // 2. Lấy đối tượng đang chọn
                Coffee curr = (Coffee)bs.Current;

                // 3. Kiểm tra xem ID này có trong DB chưa
                var exist = db.Coffees.SingleOrDefault(x => x.CoffeeID == curr.CoffeeID);

                if (exist == null)
                {
                    // Nếu chưa có -> Là Thêm Mới -> Insert
                    db.Coffees.InsertOnSubmit(curr);
                }
                // Nếu có rồi -> LINQ tự hiểu là Update

                // 4. Lưu xuống SQL
                db.SubmitChanges();
                MessageBox.Show("Lưu thành công!");
                LoadData(); // Load lại để chuẩn hóa danh sách
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lưu (Có thể trùng ID hoặc sai dữ liệu): " + ex.Message);
            }
        }

        // --- NÚT XÓA ---
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (bs.Current != null)
            {
                if (MessageBox.Show("Bạn muốn xóa?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    string id = ((Coffee)bs.Current).CoffeeID;
                    var delItem = db.Coffees.SingleOrDefault(x => x.CoffeeID == id);

                    if (delItem != null)
                    {
                        db.Coffees.DeleteOnSubmit(delItem);
                        db.SubmitChanges();
                        bs.RemoveCurrent(); // Xóa trên giao diện
                        MessageBox.Show("Đã xóa!");
                    }
                }
            }
        }

        // --- NÚT HỦY ---
        private void btnCancel_Click(object sender, EventArgs e)
        {
            bs.CancelEdit();
            LoadData();
        }

        // --- NÚT SẮP XẾP ---
        private void btnSort_Click(object sender, EventArgs e)
        {
            // Kiểm tra radio button nào đang được chọn
            if (rdoAsc.Checked)
            {
                // Sắp xếp Tăng dần
                bs.DataSource = db.Coffees.OrderBy(x => x.Price).ToList();
            }
            else
            {
                // Sắp xếp Giảm dần
                bs.DataSource = db.Coffees.OrderByDescending(x => x.Price).ToList();
            }

            // Cập nhật lại Grid
            dgvCoffee.Refresh();
        }
    }
}