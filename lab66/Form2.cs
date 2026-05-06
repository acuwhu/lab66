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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private string Pic_Name;
        private List<Table_Motorbike> vsMotorbike = Form1.DB.Table_Motorbike.ToList();

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(ModelData.Text) || String.IsNullOrEmpty(BrandData.Text))
            {
                MessageBox.Show("Заполните все поля Модель и Марка!");
                return;
            }
            try
            {
                Convert.ToInt32(MileageData.Text);
                Convert.ToInt32(HorsepowerData.Text);
            }
            catch (Exception)
            {
                MessageBox.Show("В полях Л/С и пробег могут быть только целочисленные данные");
            }
            try
            {
                Convert.ToSingle(PriceData.Text);
            }
            catch
            {
                MessageBox.Show("В поле цена могут быть только числа с плавающей точкой");
            }
            if (!File.Exists(Pic_Name))
            {
                MessageBox.Show("Невозможно найти файл");
                return;
            }

            Table_Motorbike NMotorbike = new Table_Motorbike();
            NMotorbike.ID = FLplus1();
            NMotorbike.Brand = BrandData.Text;
            NMotorbike.Mileage = Convert.ToSingle(MileageData.Text);
            NMotorbike.Price = Convert.ToSingle(PriceData.Text);
            NMotorbike.Horsepower = Convert.ToInt32(HorsepowerData.Text);
            NMotorbike.Image = $@"Pictures\{FLplus1()}{Path.GetExtension(Pic_Name)}";

            File.Copy(Pic_Name, $@"Pictures\{FLplus1()}{Path.GetExtension(Pic_Name)}");

            try
            {
                Form1.DB.Table_Motorbike.Add(NMotorbike);
                Form1.DB.SaveChanges();
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }

            MessageBox.Show("Данные добавлены");
            Form1 form = new Form1();
            form.Visible = true;
            this.Close();

            foreach (TextBox textbox in this.Controls.OfType<TextBox>())
                textbox.Text = null;
        }

        private void BackButton_Click(object sender, EventArgs e)
        {
            Form1 form = new Form1();
            form.Visible = true;
            this.Close();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Файлы изображений (*.bmp, *.jpg, *.png)|*.bmp;*.jpg;*.png";
            DialogResult result = openFileDialog.ShowDialog();
            if (DialogResult.OK == result)
            {
                Pic_Name = openFileDialog.FileName;
                pictureBox1.Image = Image.FromFile(openFileDialog.FileName);
            }
        }

        private double FLplus1()
        {
            double max = 0;
            foreach (Table_Motorbike TB in vsMotorbike)
                if (max < TB.ID) max = TB.ID;
            return ++max;
        }

        private void PriceData_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!Char.IsDigit(e.KeyChar) && e.KeyChar != 8 && e.KeyChar != ',')
                e.Handled = true;
        }

        private void HorsepowerData_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!Char.IsDigit(e.KeyChar) && e.KeyChar != 8 && e.KeyChar != 46)
                e.Handled = true;
        }

        private void MileageData_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        

    }
}
