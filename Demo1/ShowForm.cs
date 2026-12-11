using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Npgsql;

namespace Demo1
{
    public partial class ShowForm : Form
    {
        public int IdProd;
        string conDB = "host = localhost; username = postgres; password = 1234567890; database = demo2";
        public ShowForm(UserControl1 prod)
        {
            InitializeComponent();
            IdProd = prod.ProductId;
            labelCat.Text = "Категория: " + prod.Cat;
            labelNameProd.Text = "Наименование: " + prod.NameProduct;
            labelOpis.Text = "Описание: " + prod.Opis;
            labelPodcat.Text = "Подкатегория: " + prod.Podcat;
            labelProiz.Text = "Производител: " + prod.Proiz;
            labelSostav.Text = "Состав: " + prod.Sostav;
            labelPrice.Text = "Цена: " + Decimal.Round(prod.Price,2).ToString() + " руб.";
            pictureBox1.ImageLocation = pictureBox1.ImageLocation = Path.Combine(Application.StartupPath, @"../../Properties/Images", prod.Photo);
            SetComboBoxSize();
            labelOstatokSklad.Visible = false;
        }
        List<int> ostatok = new List<int>();
        void SetComboBoxSize()
        { 
            NpgsqlConnection con =  new NpgsqlConnection(conDB);
            con.Open();
            string sql = $@"SELECT size.size, colvo
	FROM public.sklad
	join public.size ON size.id = sklad.size_fk
	where name_product_fk = @id";
            NpgsqlCommand cmd = new NpgsqlCommand(sql, con);
            cmd.Parameters.AddWithValue("id", IdProd);
            NpgsqlDataReader reader = cmd.ExecuteReader();
            while(reader.Read())
            {
                comboBoxSize.Items.Add(reader.GetDouble(0));
                ostatok.Add(reader.GetInt32(1));
            }
        }

        private void comboBoxSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxSize.SelectedIndex >= 0)
            {
                numericUpDownQuant.Maximum = ostatok[comboBoxSize.SelectedIndex];
                labelOstatokSklad.Visible = true;
                labelOstatokSklad.Text = $"Остатки на складе {numericUpDownQuant.Maximum}";
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void buttonShowTovar_Click(object sender, EventArgs e)
        {
            if (comboBoxSize.SelectedIndex == -1 || numericUpDownQuant.Value == 0) 
            {
                MessageBox.Show("Выберите размер или количество доступного товара","Ошибка",MessageBoxButtons.OK,MessageBoxIcon.Error);
                return;
            }
            else 
            {
                AbstractClass sales = new AbstractClass(IdProd, Convert.ToDouble(comboBoxSize.SelectedItem), (int)numericUpDownQuant.Value); //0
                MainForm form = (MainForm)Application.OpenForms["MainForm"];
                form.SetSizeAndQuant(sales);
                form.CheckQuant();
                MessageBox.Show("Товар успешно добавлен в корзину");
                this.Close();
            }
        }
    }
}
