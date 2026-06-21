using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Proek_Fruit.Controler;
using Proek_Fruit.Models;

namespace Proek_Fruit
{
    public partial class Form1 : Form
    {
        private FruitController fruitController =
    new FruitController();

        private FruitTypeController typeController =
            new FruitTypeController();

        private int selectedId = 0;
        public Form1()
        {
            InitializeComponent();

            LoadTypes();
            LoadFruits();
        }
        private void LoadTypes()
        {
            cmbType.DataSource =
                typeController.GetAll();

            cmbType.DisplayMember =
                "NameType";

            cmbType.ValueMember =
                "Id";
        }

        private void LoadFruits()
        {
            dataGridView1.DataSource = null;

            dataGridView1.DataSource =
                fruitController.GetAll();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Fruit fruit = new Fruit();

            fruit.Name = txtName.Text;

            fruit.Description =
                txtDescription.Text;

            fruit.Price =
                (double)numPrice.Value;

            fruit.FruitTupeId =
                (int)cmbType.SelectedValue;

            fruitController.Add(fruit);

            LoadFruits();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row =
                dataGridView1.Rows[e.RowIndex];

            selectedId =
                Convert.ToInt32(row.Cells["Id"].Value);

            txtName.Text =
                row.Cells["Name"].Value.ToString();

            txtDescription.Text =
                row.Cells["Description"].Value.ToString();

            numPrice.Value =
                Convert.ToDecimal(row.Cells["Price"].Value);

            cmbType.SelectedValue =
                row.Cells["FruitTupeId"].Value;
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            Fruit fruit = new Fruit();

            fruit.Id = selectedId;

            fruit.Name = txtName.Text;

            fruit.Description =
                txtDescription.Text;

            fruit.Price =
                (double)numPrice.Value;

            fruit.FruitTupeId =
                (int)cmbType.SelectedValue;

            MessageBox.Show(
    $"ID={fruit.Id}\n" +
    $"Name={fruit.Name}\n" +
    $"TypeId={fruit.FruitTupeId}");
            fruitController.Update(fruit);

            LoadFruits();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            fruitController.Delete(selectedId);

            LoadFruits();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadFruits();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
