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

namespace Demo1
{
    public partial class UserControl1 : UserControl
    {
        public int ProductId;
        public string NameProduct;
        public string Proiz;
        public string Sostav;
        public string Cat;
        public decimal Price;
        public string Photo;
        public int TotalQuantity;
        public decimal OldPrice;
        public string Podcat;
        public string Opis;

        public UserControl1()
        {
            InitializeComponent();
            labelOldPrice.Visible = false;
            buttonDelete.Visible = false;
            labelCurrentQuant.Visible = false;
            labelCurrentSize.Visible = false;
        }
        public double CurrentSize;
        public int CurrentQuant;
        public void SetMode(double size, int quant) //1
        {
            buttonShowTovar.Visible = false;
            buttonDelete.Visible = true;
            labelCurrentQuant.Visible = true;
            labelCurrentSize.Visible = true;
            CurrentSize = size;
            CurrentQuant = quant;
            labelCurrentQuant.Text = "Количество: " + quant.ToString();
            labelCurrentSize.Text = "Размер: " + size.ToString();
        }
        public void SetLabels()
        {
            label1.Text = $"{Proiz} | {NameProduct}";
            label4.Text = $"Категория: {Cat}";
            label2.Text = $"Состав: {Sostav}";
            if (OldPrice != 0)
            {
                labelOldPrice.Visible = true;
                labelPrice.Text = $"Цена: {Decimal.Round(Price, 2).ToString()} \n   25%скидка";
                labelPrice.ForeColor = Color.Red;
                labelOldPrice.Text = $"Цена: {Decimal.Round(OldPrice, 2).ToString()}";
            }
            else 
            {
                labelOldPrice.Visible = false;
                labelPrice.Text = $"Цена: {Decimal.Round(Price, 2).ToString()}";
            }
            label3.Text = TotalQuantity > 5 ? "Много" : "Мало";
            if (TotalQuantity <= 3)
            {
                this.BackColor = ColorTranslator.FromHtml("#FF8080");
            }
            pictureBox1.ImageLocation = Path.Combine(Application.StartupPath, @"../../Properties/Images", Photo);
        }

        private void buttonShowTovar_Click(object sender, EventArgs e)
        {
            ShowForm show = new ShowForm(this);
            show.ShowDialog();
        }

        private void buttonDelete_Click(object sender, EventArgs e) //5
        {
            MainForm form = (MainForm)Application.OpenForms["MainForm"];
            form.sales.RemoveAt(this.Parent.Controls.IndexOf(this));
            this.Parent.Controls.Remove(this);
            form.CheckQuant();
        }
    }
}