using RestaurantSystem.Admin;
using RestaurantSystem.Food;
using RestaurantSystem.Drink;
using RestaurantSystem.Order;

namespace DesktopApp
{
    public partial class Form1 : Form
    {
        private readonly FoodService foodService;
        private readonly DrinkService drinkService;
        private readonly OrderService orderService;
        private readonly AdminService adminService;

        public Form1()
        {
            InitializeComponent();

            foodService = new FoodService(new FoodRepo());
            drinkService = new DrinkService(new DrinkRepo());
            orderService = new OrderService(new OrderRepo());
            adminService = new AdminService(new AdminRepo());

            Text = "Restaurant Management System";
            StartPosition = FormStartPosition.CenterScreen;
        }

        private void Form1_Load(object sender, EventArgs e) { }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                using (Form2 customerForm = new Form2(foodService, drinkService, orderService))
                {
                    Hide();
                    customerForm.ShowDialog();
                    Show();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not open customer screen.\n" + ex.Message,
                    "Application Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Show();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            using (AdminLoginForm loginForm = new AdminLoginForm(adminService))
            {
                if (loginForm.ShowDialog() == DialogResult.OK)
                {
                    using (AdminDashboardForm dashboard = new AdminDashboardForm(
                        foodService, drinkService, orderService))
                    {
                        Hide();
                        dashboard.ShowDialog();
                        Show();
                    }
                }
            }
        }
    }
}
