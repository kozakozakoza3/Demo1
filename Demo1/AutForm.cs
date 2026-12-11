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
    public partial class AutForm : Form
    {
        // подключение к бд
        string conDB = "host = localhost; username = postgres; password = 1234567890; database = demo2";
        public AutForm()
        {
            InitializeComponent();
        }
        // метод авторизации 
        public void Aut() // объявление метода
        {
            NpgsqlConnection con = new NpgsqlConnection(conDB);  // передача строки подключения
            con.Open(); // открываем подключение
            // запрос в бд
            string sql = $@"SELECT CONCAT(name,' ', f_name,' ', m_name), login, roles.role,users.id 
	                        FROM public.users
	                        join public.roles ON roles.id = users.role_fk
	                        where login = @log";
            NpgsqlCommand cmd = new NpgsqlCommand(sql, con); // передача запроса и строки подключения в бд
            cmd.Parameters.AddWithValue("log", textBox1.Text);  // ????
            NpgsqlDataReader reader = cmd.ExecuteReader(); // считываем хуйню
            if(reader.Read()) // Условие - если все прочиталось переходим на главную форму
            {
                MessageBox.Show("Ты не бойся ночи");
                this.Hide();
                MainForm main = new MainForm (reader.GetString(2), reader.GetString(0),reader.GetInt32(3));
                main.ShowDialog();
                this.Close();
            }
            else // Условие - если что то не так хуйня переделывай
            {
                MessageBox.Show("Ведь я рядом");
                return;
            }
        }
        private void button1_Click(object sender, EventArgs e) // обработчик кнопки (Метод Авторизации)
        {
            Aut();
        }
    }
}
