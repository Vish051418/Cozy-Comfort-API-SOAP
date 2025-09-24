using System.Drawing;
using System.Windows.Forms;
using System.Net.Http;

namespace CozyComfort.WindowsFormsClient.Forms
{
    public class Home : Form
    {
        private static readonly HttpClient client = new HttpClient();
        private Label titleLabel;
        private Panel filterPanel;
        private Label filterLabel;
        private Label priceLabel;
        private TrackBar priceTrackBar;
        private Label ratingLabel;
        private Label colorLabel;
        private Label sizeLabel;
        private Panel product1Panel, product2Panel, product3Panel;
        private Label product1Name, product2Name, product3Name;
        private Label product1Description, product2Description, product3Description;
        private Button whatsappButton;
        private Button loginButton;
        private Button registerButton;
        private Button applyButton, resetFiltersButton, ratingButton, resetFilterButton;

        public Home()
        {
            this.Text = "Cozy Comfort - Home";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.White;

            InitializeUI();
        }

        private void InitializeUI()
        {
            titleLabel = new Label()
            {
                Text = "Cozy Comfort",
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = Color.DarkSlateBlue,
                AutoSize = true,
                Location = new Point(20, 20)
            };

            // Filter Panel
            filterPanel = new Panel
            {
                Size = new Size(200, 400),
                Location = new Point(20, 70),
                BackColor = Color.FromArgb(255, 255, 240), // Ivory background
                BorderStyle = BorderStyle.FixedSingle
            };

            filterLabel = new Label
            {
                Text = "Filter",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Location = new Point(10, 10)
            };

            priceLabel = new Label
            {
                Text = "Price",
                Location = new Point(10, 40)
            };
            priceTrackBar = new TrackBar
            {
                Minimum = 0,
                Maximum = 13000,
                TickFrequency = 1000,
                Location = new Point(10, 70),
                Size = new Size(180, 45)
            };

            ratingLabel = new Label
            {
                Text = "Rating Product",
                Location = new Point(10, 120)
            };

            colorLabel = new Label
            {
                Text = "Shop By Colour",
                Location = new Point(10, 160)
            };

            sizeLabel = new Label
            {
                Text = "Duvet Cover Size ?",
                Location = new Point(10, 200)
            };

            // Dummy Buttons
            applyButton = new Button
            {
                Text = "Apply",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Size = new Size(90, 40),
                BackColor = Color.RoyalBlue,
                ForeColor = Color.White,
                Location = new Point(10, 250),
                FlatStyle = FlatStyle.Flat
            };
            applyButton.FlatAppearance.BorderSize = 0;

            resetFiltersButton = new Button
            {
                Text = "Reset Filters",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Size = new Size(90, 40),
                BackColor = Color.RoyalBlue,
                ForeColor = Color.White,
                Location = new Point(105, 250),
                FlatStyle = FlatStyle.Flat
            };
            resetFiltersButton.FlatAppearance.BorderSize = 0;

            ratingButton = new Button
            {
                Text = "Rating",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Size = new Size(90, 40),
                BackColor = Color.RoyalBlue,
                ForeColor = Color.White,
                Location = new Point(10, 300),
                FlatStyle = FlatStyle.Flat
            };
            ratingButton.FlatAppearance.BorderSize = 0;

            resetFilterButton = new Button
            {
                Text = "Reset Filter",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Size = new Size(90, 40),
                BackColor = Color.RoyalBlue,
                ForeColor = Color.White,
                Location = new Point(105, 300),
                FlatStyle = FlatStyle.Flat
            };
            resetFilterButton.FlatAppearance.BorderSize = 0;

            filterPanel.Controls.Add(filterLabel);
            filterPanel.Controls.Add(priceLabel);
            filterPanel.Controls.Add(priceTrackBar);
            filterPanel.Controls.Add(ratingLabel);
            filterPanel.Controls.Add(colorLabel);
            filterPanel.Controls.Add(sizeLabel);
            filterPanel.Controls.Add(applyButton);
            filterPanel.Controls.Add(resetFiltersButton);
            filterPanel.Controls.Add(ratingButton);
            filterPanel.Controls.Add(resetFilterButton);

            // Product 1: Luxury Wool Blanket
            product1Panel = new Panel
            {
                Size = new Size(250, 150),
                Location = new Point(250, 70),
                BackColor = Color.FromArgb(245, 245, 220), // Beige background
                BorderStyle = BorderStyle.FixedSingle
            };
            product1Name = new Label
            {
                Text = "Luxury Wool Blanket",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.Black,
                AutoSize = true,
                Location = new Point(10, 10)
            };
            product1Description = new Label
            {
                Text = "Indulge in the ultimate warmth and sophistication with our Luxury Wool Blanket. Crafted from premium, ethically sourced wool, this blanket offers unparalleled softness and insulation, perfect for cozy nights. Its timeless design complements any decor, making it a luxurious addition to your home.",
                Font = new Font("Segoe UI", 9),
                Size = new Size(230, 100),
                Location = new Point(10, 40)
            };
            product1Panel.Controls.Add(product1Name);
            product1Panel.Controls.Add(product1Description);

            // Product 2: Cotton Comfort Blanket
            product2Panel = new Panel
            {
                Size = new Size(250, 150),
                Location = new Point(520, 70),
                BackColor = Color.FromArgb(173, 216, 230), // Light blue background
                BorderStyle = BorderStyle.FixedSingle
            };
            product2Name = new Label
            {
                Text = "Cotton Comfort Blanket",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.Black,
                AutoSize = true,
                Location = new Point(10, 10)
            };
            product2Description = new Label
            {
                Text = "Experience everyday comfort with our Cotton Comfort Blanket. Made from 100% breathable cotton, this lightweight yet cozy blanket is ideal for all seasons. Its soft texture and vibrant colors bring a touch of elegance to your bedroom or living space, ensuring lasting comfort.",
                Font = new Font("Segoe UI", 9),
                Size = new Size(230, 100),
                Location = new Point(10, 40)
            };
            product2Panel.Controls.Add(product2Name);
            product2Panel.Controls.Add(product2Description);

            // Product 3: Fleece Throw Blanket
            product3Panel = new Panel
            {
                Size = new Size(250, 150),
                Location = new Point(250, 250),
                BackColor = Color.FromArgb(211, 211, 211), // Light gray background
                BorderStyle = BorderStyle.FixedSingle
            };
            product3Name = new Label
            {
                Text = "Fleece Throw Blanket",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.Black,
                AutoSize = true,
                Location = new Point(10, 10)
            };
            product3Description = new Label
            {
                Text = "Snuggle up with our Fleece Throw Blanket, designed for ultimate coziness. This plush, ultra-soft fleece blanket is perfect for movie nights or adding a cozy layer to your couch. Its durable yet lightweight fabric ensures warmth and comfort without compromising style.",
                Font = new Font("Segoe UI", 9),
                Size = new Size(230, 100),
                Location = new Point(10, 40)
            };
            product3Panel.Controls.Add(product3Name);
            product3Panel.Controls.Add(product3Description);

            // WhatsApp Button
            whatsappButton = new Button
            {
                Text = "Chat with us on WhatsApp\n90\" (230cmX230cm)",
                Font = new Font("Segoe UI", 9),
                Size = new Size(150, 60),
                BackColor = Color.FromArgb(34, 139, 34), // Forest green
                ForeColor = Color.White,
                Location = new Point(620, 500),
                FlatStyle = FlatStyle.Flat
            };
            whatsappButton.FlatAppearance.BorderSize = 0;

            // Login Button
            loginButton = new Button()
            {
                Text = "Login",
                Font = new Font("Segoe UI", 14),
                Size = new Size(180, 50),
                BackColor = Color.FromArgb(72, 61, 139), // Darker slate blue
                ForeColor = Color.White,
                Location = new Point(300, 500),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            loginButton.FlatAppearance.BorderSize = 0;
            loginButton.Click += LoginButton_Click;

            // Register Button (Dummy)
            registerButton = new Button()
            {
                Text = "Register",
                Font = new Font("Segoe UI", 14),
                Size = new Size(180, 50),
                BackColor = Color.FromArgb(255, 99, 71), // Coral
                ForeColor = Color.White,
                Location = new Point(100, 500),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            registerButton.FlatAppearance.BorderSize = 0;

            this.Controls.Add(titleLabel);
            this.Controls.Add(filterPanel);
            this.Controls.Add(product1Panel);
            this.Controls.Add(product2Panel);
            this.Controls.Add(product3Panel);
            this.Controls.Add(whatsappButton);
            this.Controls.Add(loginButton);
            this.Controls.Add(registerButton);
        }

        private void LoginButton_Click(object sender, EventArgs e)
        {
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
            this.Hide();
        }
    }
}