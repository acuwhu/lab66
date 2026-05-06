using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using System.IO;
using lab66.ModelEF;

namespace lab66
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public static ModelDB DB = new ModelDB();

        private void Form1_Load(object sender, EventArgs e)
        {
            tableMotorbikeBindingSource.DataSource = DB.Table_Motorbike.ToList();

            if (DB.Table_Motorbike.ToList().Count == 0) return;
            double ID = (double)dataGridView1.CurrentRow.Cells[0].Value;
            pictureBox1.Image = Image.FromFile($@"Pictures\{DB.Table_Motorbike.Find(ID).Image}");
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (DB.Table_Motorbike.ToList().Count == 0) return;
            double ID = (double)dataGridView1.CurrentRow.Cells[0].Value;
            pictureBox1.Image = Image.FromFile($@"Pictures\{DB.Table_Motorbike.Find(ID).Image}");

        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            Form2 form = new Form2();
            this.Visible = true;
            form.Show();
        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {
            if (DB.Table_Motorbike.ToList().Count == 0)
            {
                MessageBox.Show("Данные отсуствуют");
                return;
            }

            Table_Motorbike CurrentMoto = DB.Table_Motorbike.Find((double)dataGridView1.CurrentRow.Cells[0].Value);

            DialogResult result = MessageBox.Show($@"Вы дейстивтельно хотите удалить объект с ID - {CurrentMoto.ID}",
                "Сообщение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                try
                {
                    DB.Table_Motorbike.Remove(CurrentMoto);
                    DB.SaveChanges();
                    File.Delete($@"Pictures\{CurrentMoto.Image}");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                finally
                {
                    tableMotorbikeBindingSource.DataSource = DB.Table_Motorbike.ToList();
                    pictureBox1.Image = null;
                }
            }
        }


    }
}
