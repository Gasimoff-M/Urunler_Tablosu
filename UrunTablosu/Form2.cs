using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UrunTablosu
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }
            
            DbUrunEntities2 db = new DbUrunEntities2(); 

        private void Form2_Load(object sender, EventArgs e)
        {
            var values = db.TblCategory.ToList();
            comboBox1.DisplayMember = "CategoryName";
            comboBox1.ValueMember = "CategoryId";
            comboBox1.DataSource = values;
        }

        void ProductList()
        {
            dataGridView1.DataSource = db.TblProduct.ToList();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ProductList(); 
        }

        private void button2_Click(object sender, EventArgs e)
        {
            TblProduct tblproduct =  new TblProduct();
            tblproduct.ProductName = textBox2.Text;
            tblproduct.ProductPrice = decimal.Parse(textBox4.Text);
            tblproduct.ProductStock = int.Parse(textBox3.Text);
            tblproduct.CategoryId = int.Parse(comboBox1.SelectedValue.ToString());
            db.TblProduct.Add(tblproduct);
            db.SaveChanges();
            ProductList();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int Id = Convert.ToInt32(textBox1.Text);
            var values = db.TblProduct.Find(Id);
            db.TblProduct.Remove(values);
            db.SaveChanges();
            ProductList();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            int Id = Convert.ToInt32(textBox1.Text);
            var values = db.TblProduct.Find(Id);
            values.ProductName = textBox2.Text;
            values.ProductPrice = Decimal.Parse(textBox4.Text);
            values.ProductStock = int.Parse(textBox3.Text);
            db.SaveChanges();
            ProductList(); 
        }

        private void button5_Click(object sender, EventArgs e)
        {
            var values = db.TblProduct.Where(x => x.ProductName == textBox2.Text).ToList();
            dataGridView1.DataSource = values;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            var values = db.TblProduct.Join(db.TblCategory,product => product.CategoryId,category => category.CategoryId,(product,category) => new {ProductId = product.ProductId , ProductName = product.ProductName , ProductPrice = product.ProductPrice , ProductStock = product.ProductStock , CategoryId = category.CategoryId , CategoryName = category.CategoryName}) .ToList();
            dataGridView1.DataSource = values;
                                                        
        }
    }
}
