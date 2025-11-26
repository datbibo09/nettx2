using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfApp2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void txtMa_TextChanged(object sender, TextChangedEventArgs e)
        {

        }
        List<NhanVien> dsNhanVien = new List<NhanVien>();
        private void btnThem_Click(object sender, RoutedEventArgs e)
        {
            NhanVien nvMoi = new NhanVien();
            nvMoi.MaNV = int.Parse(txtMa.Text);
            nvMoi.HoTen = txtHoTen.Text;
            nvMoi.NgaySinh = Convert.ToDateTime(dpNgaySinh.SelectedDate);
            if (radNam.IsChecked == true)
            {
                nvMoi.GioiTinh = "Nam";
            }
            else
            {
                nvMoi.GioiTinh = "Nữ";
            }
            nvMoi.PhongBan = cbPhongBan.Text;
            nvMoi.HeSoLuong=double.Parse(txtHeSoLuong.Text);
            dsNhanVien.Add(nvMoi);
            dtgNhanVien.ItemsSource = null;
            dtgNhanVien.ItemsSource = dsNhanVien;
        }
    }
}