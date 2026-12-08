using RestaurantSystem.Food;
using RestaurantSystem.Drink;
using RestaurantSystem.Order;

namespace DesktopApp
{
    public partial class Form2 : Form
    {
        private readonly FoodService foodService;
        private readonly DrinkService drinkService;
        private readonly OrderService orderService;

        private readonly List<CartItem> cart = new List<CartItem>();

        private class CartItem
        {
            public int? FoodID;
            public int? DrinkID;
            public string ItemName = "";
            public int UnitPrice;
            public int Quantity;
        }

        public Form2() : this(
            new FoodService(new FoodRepo()),
            new DrinkService(new DrinkRepo()),
            new OrderService(new OrderRepo()))
        {
        }

        public Form2(FoodService foodService, DrinkService drinkService, OrderService orderService)
        {
            InitializeComponent();

            this.foodService = foodService;
            this.drinkService = drinkService;
            this.orderService = orderService;

            Text = "Customer Ordering";
            StartPosition = FormStartPosition.CenterScreen;

            textBox1.Text = "";
            textBox1.PlaceholderText = "Enter customer name";

            ConfigureGrids();
            LoadMenus();

            button1.Click += button1_Click;
            button2.Click += button2_Click;
            button3.Click += button3_Click;
            button4.Click += button4_Click;
            button5.Click += button5_Click;
        }

        private void ConfigureGrids()
        {
            ConfigureGrid(dataGridView1);
            dataGridView1.Columns.Add("FoodID", "Food ID");
            dataGridView1.Columns.Add("FoodName", "Food");
            dataGridView1.Columns.Add("FoodPrice", "Price");
            dataGridView1.Columns["FoodID"].Visible = false;

            ConfigureGrid(dataGridView2);
            dataGridView2.Columns.Add("DrinkID", "Drink ID");
            dataGridView2.Columns.Add("DrinkName", "Drink");
            dataGridView2.Columns.Add("DrinkPrice", "Price");
            dataGridView2.Columns["DrinkID"].Visible = false;

            ConfigureGrid(dataGridView3);
            dataGridView3.Columns.Add("ItemName", "Item");
            dataGridView3.Columns.Add("Type", "Type");
            dataGridView3.Columns.Add("UnitPrice", "Unit Price");
            dataGridView3.Columns.Add("Quantity", "Quantity");
            dataGridView3.Columns.Add("Subtotal", "Subtotal");
        }

        private void ConfigureGrid(DataGridView grid)
        {
            grid.Columns.Clear();
            grid.AutoGenerateColumns = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.ReadOnly = true;
            grid.MultiSelect = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.RowHeadersVisible = false;
        }

        private void LoadMenus()
        {
            try
            {
                dataGridView1.Rows.Clear();
                foreach (FoodModel food in foodService.GetAllFoods())
                    dataGridView1.Rows.Add(food.FoodID, food.Name, food.Price);

                dataGridView2.Rows.Clear();
                foreach (DrinkModel drink in drinkService.GetAllDrinks())
                    dataGridView2.Rows.Add(drink.DrinkID, drink.drinkName, drink.drinkPrice);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load menu from the database.\n" + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Please select a food item first.");
                return;
            }

            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["FoodID"].Value);
            string name = Convert.ToString(dataGridView1.CurrentRow.Cells["FoodName"].Value) ?? "";
            int price = Convert.ToInt32(dataGridView1.CurrentRow.Cells["FoodPrice"].Value);
            int quantity = AskQuantity();
            if (quantity > 0)
            {
                cart.Add(new CartItem { FoodID = id, ItemName = name, UnitPrice = price, Quantity = quantity });
                RefreshCart();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView2.CurrentRow == null)
            {
                MessageBox.Show("Please select a drink item first.");
                return;
            }

            int id = Convert.ToInt32(dataGridView2.CurrentRow.Cells["DrinkID"].Value);
            string name = Convert.ToString(dataGridView2.CurrentRow.Cells["DrinkName"].Value) ?? "";
            int price = Convert.ToInt32(dataGridView2.CurrentRow.Cells["DrinkPrice"].Value);
            int quantity = AskQuantity();
            if (quantity > 0)
            {
                cart.Add(new CartItem { DrinkID = id, ItemName = name, UnitPrice = price, Quantity = quantity });
                RefreshCart();
            }
        }

        private int AskQuantity()
        {
            using (Form prompt = new Form())
            using (NumericUpDown quantity = new NumericUpDown())
            using (Button ok = new Button())
            using (Button cancel = new Button())
            {
                prompt.Text = "Select Quantity";
                prompt.StartPosition = FormStartPosition.CenterParent;
                prompt.FormBorderStyle = FormBorderStyle.FixedDialog;
                prompt.ClientSize = new Size(260, 105);
                prompt.MinimizeBox = false;
                prompt.MaximizeBox = false;

                Label label = new Label { Text = "Quantity:", Location = new Point(15, 18), AutoSize = true };
                quantity.Location = new Point(90, 15);
                quantity.Minimum = 1;
                quantity.Maximum = 100;
                quantity.Value = 1;

                ok.Text = "OK";
                ok.DialogResult = DialogResult.OK;
                ok.Location = new Point(70, 60);

                cancel.Text = "Cancel";
                cancel.DialogResult = DialogResult.Cancel;
                cancel.Location = new Point(150, 60);

                prompt.Controls.AddRange(new Control[] { label, quantity, ok, cancel });
                prompt.AcceptButton = ok;
                prompt.CancelButton = cancel;

                return prompt.ShowDialog(this) == DialogResult.OK ? (int)quantity.Value : 0;
            }
        }

        private void RefreshCart()
        {
            dataGridView3.Rows.Clear();
            decimal total = 0;

            foreach (CartItem item in cart)
            {
                decimal subtotal = item.UnitPrice * item.Quantity;
                total += subtotal;
                dataGridView3.Rows.Add(item.ItemName,
                    item.FoodID.HasValue ? "Food" : "Drink",
                    item.UnitPrice, item.Quantity, subtotal);
            }

            Text = "Customer Ordering - Cart Total: " + total.ToString("0.00");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView3.CurrentRow == null)
            {
                MessageBox.Show("Select an item in the cart to remove.");
                return;
            }

            int index = dataGridView3.CurrentRow.Index;
            if (index >= 0 && index < cart.Count)
            {
                cart.RemoveAt(index);
                RefreshCart();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string customerName = textBox1.Text.Trim();

            if (customerName.Length == 0)
            {
                MessageBox.Show("Please enter the customer name.");
                textBox1.Focus();
                return;
            }

            if (cart.Count == 0)
            {
                MessageBox.Show("Your cart is empty. Add at least one item.");
                return;
            }

            List<OrderDetailsModel> details = new List<OrderDetailsModel>();

            foreach (CartItem item in cart)
            {
                details.Add(new OrderDetailsModel(
                    0, item.FoodID, item.DrinkID, item.Quantity, item.UnitPrice));
            }

            decimal total = cart.Sum(item => item.UnitPrice * item.Quantity);

            try
            {
                orderService.AddOrder(customerName, details);
                MessageBox.Show("Order saved successfully!\nCustomer: " + customerName +
                    "\nTotal Bill: " + total.ToString("0.00"),
                    "Order Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);

                cart.Clear();
                RefreshCart();
                textBox1.Clear();
                LoadMenus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("The order could not be saved.\n" + ex.Message,
                    "Checkout Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void Form2_Load(object sender, EventArgs e) { }
    }
}
