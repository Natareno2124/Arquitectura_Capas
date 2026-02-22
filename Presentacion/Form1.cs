using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Business;

namespace Presentacion
{
    public partial class Form1 : Form
    {
        private readonly OrderService orderService = new OrderService();
        public Form1()
        {
            InitializeComponent();
            ConfigureGrid();
            LoadOrders();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                orderService.CreateOrder(
                    txtCustomer.Text,
                    (int)numQuantity.Value,
                    numPrice.Value
                );

                LoadOrders(); 
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }


        }


        private void LoadOrders()
        {
            dataGridView1.AutoGenerateColumns = true;
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = orderService.GetOrders();
        }

        private void ClearForm()
        {
            txtCustomer.Clear();
            numQuantity.Value = 1;
            numPrice.Value = 1;
        }


        private void ConfigureGrid()
        {
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

    }
}
