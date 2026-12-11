using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Npgsql;


namespace Demo1
{
    public partial class MainForm : Form
    {
        // строка подключения к бд
        string conDB = "host = localhost; username = postgres; password = 1234567890; database = demo2";
        // объявляем лист для карточки товара
        public List<UserControl1> products = new List<UserControl1>();
        // объявляем лист для товаров со скидками
        public List<int> IdProdSales = new List<int>();
        // объявляем лист для хранения количества и размера после добавления в корзиру ВЫБРАННОГО ТОВАРА
        public List<AbstractClass> sales = new List<AbstractClass>(); //2
        public void SetSizeAndQuant(AbstractClass showform) => sales.Add(showform); //1
        // ??? делегат возможно
       

        // метод ??????
        public void OutSales() //3
        {
            flowLayoutPanel1.Controls.Clear();
            for (int i = 0; i < sales.Count; i++)
            {
                foreach (UserControl1 sale in products)
                {
                    if (sale.ProductId == sales[i].IdProd)
                    {
                        UserControl1 salescopy = new UserControl1() 
                        {
                            ProductId = sale.ProductId,
                            NameProduct = sale.NameProduct,
                            Photo = sale.Photo,
                            Proiz = sale.Proiz,
                            Sostav = sale.Sostav,
                            Price = sale.Price,
                            TotalQuantity = sale.TotalQuantity,
                            Cat = sale.Cat
                        };
                        salescopy.SetLabels();
                        salescopy.SetMode(sales[i].CurrentSize, sales[i].CurrentQuantity);
                        flowLayoutPanel1.Controls.Add(salescopy);
                    }
                }

            }
        }
        public void CheckQuant() //4
        {
            if (sales.Count > 0)
            {
                labelInfo.Visible = true;
                labelInfo.Text = $"К оформлению: {sales.Count}";
            }
            else
            {
                labelInfo.Visible = false;
                buttonInsertOrder.Visible = false;
            }
        }
        // инициализация и передача параметров
        public int UserId;
        public MainForm(string FIO, string Role,int userid)
        {
            InitializeComponent();
            this.UserId = userid;
            label2.Text = FIO;
            label3.Text = Role;
            labelInfo.Visible = false;
            buttonInsertOrder.Visible = false;
            OutProd();
        }
        // 
        public List<UserControl1> Product()
        {
            products.Clear();
            Sales();
            var con = new NpgsqlConnection(conDB);
            con.Open();
            var sql = @"SELECT product.id, cat.cat, photo, name_product, proiz.proiz, sostav, price,
sum (sklad.colvo), opis, podcat.podcat
FROM public.product
JOIN public.cat ON cat.id = product.cat_fk
JOIN public.proiz ON proiz.id = product.proiz_fk
JOIN public.sklad ON sklad.name_product_fk = product.id
join public.podcat ON podcat.id = product.podcat_fk
GROUP BY product.id, cat.cat, photo, name_product, proiz.proiz, sostav, price,opis, podcat.podcat";
            NpgsqlCommand cmd = new NpgsqlCommand(sql, con);
            NpgsqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                var product = new UserControl1()
                {
                    ProductId = reader.GetInt32(0),
                    Cat = reader.GetString(1),
                    Photo = reader.IsDBNull(2) ? "picture.png" : reader.GetString(2),
                    NameProduct = reader.GetString(3),
                    Proiz = reader.GetString(4),
                    Sostav = reader.GetString(5),
                    Price = reader.GetDecimal(6),
                    TotalQuantity = reader.GetInt32(7),
                    Opis = reader.GetString(8),
                    Podcat = reader.GetString(9)
                };
                if (IdProdSales.Contains(product.ProductId))
                {
                    product.Price *= 0.75m;
                    product.OldPrice = reader.GetDecimal(6);
                }
                product.SetLabels();
                products.Add(product);
            }
            return products;
        }

        public List<int> Sales()
        {
            IdProdSales.Clear();
            var con = new NpgsqlConnection(conDB);
            con.Open();
            var sql = @"SELECT name_product
	                    FROM public.orders
	                    WHERE date_trunc ('month', data_z) = 
	                    (SELECT date_trunc ('month', MAX (data_z)) FROM orders)
	                    EXCEPT
	                    SELECT name_product
	                    FROM public.orders
	                    WHERE date_trunc ('month', data_z) = 
	                    (SELECT date_trunc ('month', MAX (data_z)) - interval '1 month' FROM orders)";
            NpgsqlCommand cmd = new NpgsqlCommand(sql, con);
            NpgsqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                IdProdSales.Add(reader.GetInt32(0));
            }
            return IdProdSales;
        }

        public void OutProd()
        {
            flowLayoutPanel1.SuspendLayout();
            flowLayoutPanel1.Controls.Clear();
            List<UserControl1> cards = Product();
            foreach (UserControl1 product in cards)
            {
                flowLayoutPanel1.Controls.Add(product);
            }
            flowLayoutPanel1.ResumeLayout();
            buttonInsertOrder.Visible = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            AutForm aut = new AutForm();
            aut.ShowDialog();
            this.Close();
        }
        public string MainCat;
        public void SearchSortCat()
        {
            flowLayoutPanel1.SuspendLayout();
            string searchtxt = textBoxSearch.Text.Trim().ToLower();
            foreach (Control control in flowLayoutPanel1.Controls)
            {
                if (control is UserControl1 cards)
                {
                    bool search = string.IsNullOrEmpty(searchtxt) || cards.NameProduct.ToLower().Contains(searchtxt) 
                        || cards.Sostav.ToLower().Contains(searchtxt);
                    bool cat = string.IsNullOrEmpty(MainCat) || cards.Cat.Equals(MainCat);
                    cards.Visible = search && cat;
                }
            }
            flowLayoutPanel1.ResumeLayout();
        }
        private void comboBoxCat_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxCat.SelectedIndex == 0)
            {
                MainCat = "";
                SearchSortCat();
            }
            else
            {
                MainCat = comboBoxCat.SelectedItem.ToString();
                SearchSortCat();
            }
        }
        private void buttonTovar_Click(object sender, EventArgs e)
        {
            OutProd();
        }

        private void textBoxSearch_TextChanged(object sender, EventArgs e)
        {
            SearchSortCat();
        }


        private void comboBoxPrice_SelectedIndexChanged(object sender, EventArgs e)
        {
            flowLayoutPanel1.SuspendLayout();
            if (comboBoxPrice.SelectedIndex >= 0)
            {
                var allCards = flowLayoutPanel1.Controls.Cast<UserControl1>().ToList();
                if (comboBoxPrice.SelectedIndex == 1)
                {
                    allCards = allCards.OrderBy(cards => cards.Price).ToList();
                }
                else if (comboBoxPrice.SelectedIndex == 2)
                {
                    allCards = allCards.OrderByDescending(cards => cards.Price).ToList();
                }
                else
                {
                    allCards = allCards.OrderByDescending(cards => cards.ProductId).ToList();
                }
                for (int i = 0; i < allCards.Count; i++)
                {
                    flowLayoutPanel1.Controls.SetChildIndex(allCards[i], i);
                }
            }
            flowLayoutPanel1.ResumeLayout();

        }

        private void buttonSales_Click(object sender, EventArgs e)
        {
            OutSales();
            buttonInsertOrder.Visible = true;
            CheckQuant();
        }

        private void buttonInsertOrder_Click(object sender, EventArgs e)
        {
            InsertZakaz();
            sales.Clear();
            CheckQuant();
            Sales();
            OutProd();
        }
        public void InsertZakaz()
        {
            int nomerZakaz = 0;
            NpgsqlConnection con = new NpgsqlConnection(conDB);
            con.Open();
            string sql = @"SELECT MAX(number_z)
            FROM public.orders";
            NpgsqlCommand cmd = new NpgsqlCommand(sql, con);
            nomerZakaz = (int)cmd.ExecuteScalar() + 1;
            con.Close();
            con.Open();
            NpgsqlTransaction tranc = con.BeginTransaction();
            string insertsql = @"INSERT INTO public.orders(
	number_z, data_z, user_fk, name_product, size_fk, colvo, price)
	VALUES (@num, @dataz, @userid, @prodid, 
	(SELECT id FROM public.size where size.size = @size), 
	@colvo, 
	@price);";
            NpgsqlCommand cmdinsert = new NpgsqlCommand(insertsql, con, tranc);
            foreach (UserControl1 sales in flowLayoutPanel1.Controls)
            {
                cmdinsert.Parameters.Clear();
                cmdinsert.Parameters.AddWithValue("num",nomerZakaz);
                cmdinsert.Parameters.AddWithValue("dataz",DateTime.UtcNow);
                cmdinsert.Parameters.AddWithValue("userid",UserId);
                cmdinsert.Parameters.AddWithValue("prodid",sales.ProductId);
                cmdinsert.Parameters.AddWithValue("size",sales.CurrentSize);
                cmdinsert.Parameters.AddWithValue("colvo",sales.CurrentQuant);
                cmdinsert.Parameters.AddWithValue("price",sales.Price * sales.CurrentQuant);
                cmdinsert.ExecuteNonQuery();
            }
            tranc.Commit();
            MessageBox.Show($"Заказ успешно оформлен. Ваш номер заказа {nomerZakaz}", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            con.Close();
        }
    }
}
