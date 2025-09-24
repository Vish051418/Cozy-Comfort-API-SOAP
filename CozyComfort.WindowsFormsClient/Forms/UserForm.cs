using CozyComfort.WindowsFormsClient.Models;
using System;
using System.Windows.Forms;

namespace CozyComfort.WindowsFormsClient.Forms
{
    public partial class UserForm : Form
    {
        public User User { get; private set; }

        private TextBox txtUsername;
        private ComboBox cmbUserType;
        private TextBox txtCompanyName;

        public UserForm(User? user = null)
        {
            User = user ?? new User();
            InitializeComponent();
            LoadFormData();
        }

        private void InitializeComponent()
        {
            this.Text = "User Form";
            this.Size = new System.Drawing.Size(320, 220);
            this.StartPosition = FormStartPosition.CenterParent;

            var lblUsername = new Label { Text = "Username:", Location = new System.Drawing.Point(20, 20), AutoSize = true };
            txtUsername = new TextBox { Location = new System.Drawing.Point(140, 20), Width = 140 };

            var lblUserType = new Label { Text = "User Type:", Location = new System.Drawing.Point(20, 60), AutoSize = true };
            cmbUserType = new ComboBox { Location = new System.Drawing.Point(140, 60), Width = 140, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbUserType.Items.AddRange(Enum.GetNames(typeof(UserType)));

            var lblCompanyName = new Label { Text = "Company Name:", Location = new System.Drawing.Point(20, 100), AutoSize = true };
            txtCompanyName = new TextBox { Location = new System.Drawing.Point(140, 100), Width = 140 };

            var btnSave = new Button { Text = "Save", Location = new System.Drawing.Point(140, 140), Width = 100 };

            btnSave.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtUsername.Text))
                {
                    MessageBox.Show("Username cannot be empty.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (cmbUserType.SelectedIndex == -1)
                {
                    MessageBox.Show("Please select a valid user type.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                User.Username = txtUsername.Text;
                User.UserType = (UserType)Enum.Parse(typeof(UserType), cmbUserType.SelectedItem.ToString());
                User.CompanyName = txtCompanyName.Text;

                DialogResult = DialogResult.OK;
                Close();
            };

            this.Controls.AddRange(new Control[]
            {
                lblUsername, txtUsername,
                lblUserType, cmbUserType,
                lblCompanyName, txtCompanyName,
                btnSave
            });
        }

        private void LoadFormData()
        {
            if (User.UserId > 0)
            {
                txtUsername.Text = User.Username;
                cmbUserType.SelectedItem = User.UserType.ToString();
                txtCompanyName.Text = User.CompanyName;
            }
            else
            {
                cmbUserType.SelectedIndex = 0; // Default to first user type
            }
        }
    }
}
