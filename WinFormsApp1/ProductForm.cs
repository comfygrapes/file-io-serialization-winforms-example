using System.ComponentModel;
using System.Text.Json;
using WinFormsApp1.Models;

namespace WinFormsApp1
{
    public partial class ProductForm : Form
    {
        public ProductForm()
        {
            InitializeComponent();
        }

        private BindingList<string> _sizes;
        private BindingList<Product> _products;

        private async void ProductForm_Load(object sender, EventArgs e)
        {
            if (File.Exists("C:\\Users\\DMC-LAB3\\Desktop\\WinFormsApp1\\WinFormsApp1\\test.json"))
            {
                var jsonString = File.ReadAllText("C:\\Users\\DMC-LAB3\\Desktop\\WinFormsApp1\\WinFormsApp1\\test.json");

                var deserializedProducts = JsonSerializer.Deserialize<List<Product>>(
                    jsonString
                ) ?? new();

                _products = new BindingList<Product>(deserializedProducts);
            }
            else
            {
                _products = new BindingList<Product>();
            }
            productsDataGridView.DataSource = _products;
            productsDataGridView.Columns["SizesDisplay"].HeaderText = "Sizes";

            _sizes = new BindingList<string>
            {
                "S",
                "M",
                "L",
            };
            sizesBox.DataSource = _sizes;
        }

        private void addSizeBtn_Click(object sender, EventArgs e)
        {
            _sizes.Add(sizeTextBox.Text);
            sizeTextBox.Clear();
        }

        private void addProductBtn_Click(object sender, EventArgs e)
        {
            var product = new Product
            {
                Name = nameTextBox.Text,
                Price = priceField.Value,
                Sizes = _sizes.ToArray()
            };

            nameTextBox.Clear();
            nameTextBox.Focus();
            priceField.Value = priceField.Minimum;
            sizeTextBox.Clear();

            _products.Add(product);
        }

        private void ProductForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            var jsonString = JsonSerializer.Serialize(_products, new JsonSerializerOptions { WriteIndented = true });
            var filePath = "C:\\Users\\DMC-LAB3\\Desktop\\WinFormsApp1\\WinFormsApp1\\test.json";

            File.WriteAllText(filePath, jsonString);
        }
    }
}
