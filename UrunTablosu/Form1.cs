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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        DbUrunEntities2 db = new DbUrunEntities2();   

        void Listele()
        {
            dataGridView1.DataSource = db.TblCategory.ToList();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            Listele();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            TblCategory TblCategory = new TblCategory(); 
            TblCategory.CategoryName = textBox2.Text;
            db.TblCategory.Add(TblCategory);
            db.SaveChanges();
            Listele();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int Id = Convert.ToInt32(textBox1.Text);
            var value = db.TblCategory.Find(Id);
            db.TblCategory.Remove(value);
            db.SaveChanges();
            Listele();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            int Id = Convert.ToInt32(textBox1.Text);
            var value = db.TblCategory.Find(Id);
            value.CategoryName = textBox2.Text;
            db.SaveChanges();
            Listele();
        }
    }
}
