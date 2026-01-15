using System;
using System.Drawing;
using System.IO;
using System.Linq; // QUAN TRỌNG
using System.Windows.Forms;
namespace LaptopManagementLINQ
{
    public partial class Form1 : Form
    {
        // 1. Khởi tạo Context (Tên này dựa trên tên file .dbml bạn đặt)
        LaptopDataDataContext db = new LaptopDataDataContext();

        string imagePath = Application.StartupPath + @"\Images\";

        public Form1()
        {
            InitializeComponent();
            dgvLaptopList.AutoGenerateColumns = false; // Dùng cột thiết kế sẵn
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        // --- LOAD DỮ LIỆU ---
        private void btnLoadSQL_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        void LoadData()
        {
            // LINQ: Lấy hết dữ liệu
            var list = db.Laptops.ToList();
            dgvLaptopList.DataSource = list;
        }

        // --- HIỆN ẢNH ---
        private void dgvLaptopList_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvLaptopList.CurrentRow != null)
            {
                // Lấy đối tượng đang chọn
                var currentLap = dgvLaptopList.CurrentRow.DataBoundItem as Laptop;

                if (currentLap != null && !string.IsNullOrEmpty(currentLap.ImageName))
                {
                    string fullPath = Path.Combine(imagePath, currentLap.ImageName);
                    if (File.Exists(fullPath)) picLaptopImage.Image = Image.FromFile(fullPath);
                    else picLaptopImage.Image = null;
                }
            }
        }

        // --- THÊM (INSERT) ---
        private void btnAdd_Click(object sender, EventArgs e)
        {
            Laptop lap = new Laptop();
            // Tạo dữ liệu mẫu hoặc lấy từ TextBox (nếu bạn có)
            lap.LaptopID = "NEW_" + new Random().Next(100, 999);
            lap.LaptopName = "New Laptop SQL";
            lap.Price = 0;
            lap.ProductDate = DateTime.Now;

            // Cú pháp LINQ to SQL: InsertOnSubmit
            db.Laptops.InsertOnSubmit(lap);
            db.SubmitChanges(); // Lưu xuống DB

            LoadData();
        }

        // --- SỬA (UPDATE) ---
        // Lưu ý: Nút này lưu những gì bạn sửa TRỰC TIẾP TRÊN LƯỚI
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                // Vì LINQ to SQL theo dõi thay đổi tự động,
                // bạn chỉ cần EndEdit lưới và SubmitChanges là xong.
                dgvLaptopList.EndEdit();
                db.SubmitChanges();

                MessageBox.Show("Đã lưu thay đổi xuống SQL Server!");
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        // Dùng chung cho nút Update Source
        private void btnUpdateSource_Click(object sender, EventArgs e)
        {
            btnUpdate_Click(sender, e);
        }

        // --- XÓA (DELETE) ---
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvLaptopList.CurrentRow != null)
            {
                if (MessageBox.Show("Xóa không?", "Cảnh báo", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    var currentLap = dgvLaptopList.CurrentRow.DataBoundItem as Laptop;

                    // Cú pháp LINQ to SQL: DeleteOnSubmit
                    db.Laptops.DeleteOnSubmit(currentLap);
                    db.SubmitChanges();

                    LoadData();
                }
            }
        }

        // --- TÌM KIẾM (SEARCH) ---
        // Nhớ gắn sự kiện này vào nút Search nếu bạn đã tạo
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim();

            // Dùng toán tử || (HOẶC) để tìm trên nhiều cột cùng lúc
            var result = db.Laptops.Where(x =>
                               x.LaptopName.Contains(keyword) ||
                               x.LaptopID.Contains(keyword) ||
                               x.LaptopType.Contains(keyword)
                         ).ToList();

            dgvLaptopList.DataSource = result;
        }

        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            btnSearch_Click(sender, e);
        }
    }
}