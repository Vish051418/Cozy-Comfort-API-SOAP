using CozyComfort.WindowsFormsClient.Models;
using System;
using System.Windows.Forms;

namespace CozyComfort.WindowsFormsClient.Forms
{
    public partial class ProductForm : Form
    {
        public Product Product { get; private set; }

        // Declare input controls as fields to access them in LoadFormData
        private TextBox txtName, txtSKU, txtMaterial, txtSize, txtColor, txtPrice;

        public ProductForm(Product? product = null)
        {
            Product = product ?? new Product();
            InitializeComponent();
            LoadFormData();
        }

        private void InitializeComponent()
        {
            this.Text = "Product Form";
            this.Size = new System.Drawing.Size(400, 350);
            this.StartPosition = FormStartPosition.CenterParent;

            var lblName = new Label { Text = "Name:", Location = new System.Drawing.Point(20, 20), AutoSize = true };
            txtName = new TextBox { Location = new System.Drawing.Point(150, 20), Width = 200 };

            var lblSKU = new Label { Text = "SKU:", Location = new System.Drawing.Point(20, 50), AutoSize = true };
            txtSKU = new TextBox { Location = new System.Drawing.Point(150, 50), Width = 200 };

            var lblMaterial = new Label { Text = "Material:", Location = new System.Drawing.Point(20, 80), AutoSize = true };
            txtMaterial = new TextBox { Location = new System.Drawing.Point(150, 80), Width = 200 };

            var lblSize = new Label { Text = "Size:", Location = new System.Drawing.Point(20, 110), AutoSize = true };
            txtSize = new TextBox { Location = new System.Drawing.Point(150, 110), Width = 200 };

            var lblColor = new Label { Text = "Color:", Location = new System.Drawing.Point(20, 140), AutoSize = true };
            txtColor = new TextBox { Location = new System.Drawing.Point(150, 140), Width = 200 };

            var lblPrice = new Label { Text = "Price:", Location = new System.Drawing.Point(20, 170), AutoSize = true };
            txtPrice = new TextBox { Location = new System.Drawing.Point(150, 170), Width = 200 };

            var btnSave = new Button { Text = "Save", Location = new System.Drawing.Point(150, 210), Width = 100 };

            btnSave.Click += (s, e) =>
            {
                Product.ProductName = txtName.Text;
                Product.SKU = txtSKU.Text;
                Product.Material = txtMaterial.Text;
                Product.Size = txtSize.Text;
                Product.Color = txtColor.Text;

                if (decimal.TryParse(txtPrice.Text, out decimal price))
                    Product.Price = price;
                else
                    MessageBox.Show("Invalid price format.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                DialogResult = DialogResult.OK;
                Close();
            };

            this.Controls.AddRange(new Control[]
            {
                lblName, txtName,
                lblSKU, txtSKU,
                lblMaterial, txtMaterial,
                lblSize, txtSize,
                lblColor, txtColor,
                lblPrice, txtPrice,
                btnSave
            });
        }

        private void LoadFormData()
        {
            // Pre-fill the form if editing an existing product
            if (Product != null && Product.ProductId > 0)
            {
                txtName.Text = Product.ProductName;
                txtSKU.Text = Product.SKU;
                txtMaterial.Text = Product.Material;
                txtSize.Text = Product.Size;
                txtColor.Text = Product.Color;
                txtPrice.Text = Product.Price.ToString("F2");
            }
        }
    }
}
