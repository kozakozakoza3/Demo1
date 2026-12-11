namespace Demo1
{
    partial class ShowForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ShowForm));
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.labelProiz = new System.Windows.Forms.Label();
            this.labelOpis = new System.Windows.Forms.Label();
            this.labelNameProd = new System.Windows.Forms.Label();
            this.labelCat = new System.Windows.Forms.Label();
            this.labelPodcat = new System.Windows.Forms.Label();
            this.labelSostav = new System.Windows.Forms.Label();
            this.comboBoxSize = new System.Windows.Forms.ComboBox();
            this.numericUpDownQuant = new System.Windows.Forms.NumericUpDown();
            this.buttonShowTovar = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.labelPrice = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.labelOstatokSklad = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownQuant)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Location = new System.Drawing.Point(12, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(176, 143);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            // 
            // labelProiz
            // 
            this.labelProiz.AutoSize = true;
            this.labelProiz.Location = new System.Drawing.Point(194, 57);
            this.labelProiz.Name = "labelProiz";
            this.labelProiz.Size = new System.Drawing.Size(27, 15);
            this.labelProiz.TabIndex = 7;
            this.labelProiz.Text = "Сос";
            // 
            // labelOpis
            // 
            this.labelOpis.Location = new System.Drawing.Point(194, 72);
            this.labelOpis.Name = "labelOpis";
            this.labelOpis.Size = new System.Drawing.Size(301, 83);
            this.labelOpis.TabIndex = 5;
            this.labelOpis.Text = "Кат";
            // 
            // labelNameProd
            // 
            this.labelNameProd.AutoSize = true;
            this.labelNameProd.Location = new System.Drawing.Point(194, 12);
            this.labelNameProd.Name = "labelNameProd";
            this.labelNameProd.Size = new System.Drawing.Size(27, 15);
            this.labelNameProd.TabIndex = 8;
            this.labelNameProd.Text = "Сос";
            // 
            // labelCat
            // 
            this.labelCat.AutoSize = true;
            this.labelCat.Location = new System.Drawing.Point(194, 27);
            this.labelCat.Name = "labelCat";
            this.labelCat.Size = new System.Drawing.Size(27, 15);
            this.labelCat.TabIndex = 9;
            this.labelCat.Text = "Сос";
            // 
            // labelPodcat
            // 
            this.labelPodcat.AutoSize = true;
            this.labelPodcat.Location = new System.Drawing.Point(194, 42);
            this.labelPodcat.Name = "labelPodcat";
            this.labelPodcat.Size = new System.Drawing.Size(27, 15);
            this.labelPodcat.TabIndex = 10;
            this.labelPodcat.Text = "Сос";
            // 
            // labelSostav
            // 
            this.labelSostav.Location = new System.Drawing.Point(194, 155);
            this.labelSostav.Name = "labelSostav";
            this.labelSostav.Size = new System.Drawing.Size(301, 68);
            this.labelSostav.TabIndex = 11;
            this.labelSostav.Text = "Кат";
            // 
            // comboBoxSize
            // 
            this.comboBoxSize.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxSize.FormattingEnabled = true;
            this.comboBoxSize.Location = new System.Drawing.Point(12, 238);
            this.comboBoxSize.Name = "comboBoxSize";
            this.comboBoxSize.Size = new System.Drawing.Size(128, 23);
            this.comboBoxSize.TabIndex = 12;
            this.comboBoxSize.SelectedIndexChanged += new System.EventHandler(this.comboBoxSize_SelectedIndexChanged);
            // 
            // numericUpDownQuant
            // 
            this.numericUpDownQuant.Location = new System.Drawing.Point(146, 238);
            this.numericUpDownQuant.Name = "numericUpDownQuant";
            this.numericUpDownQuant.Size = new System.Drawing.Size(56, 23);
            this.numericUpDownQuant.TabIndex = 13;
            // 
            // buttonShowTovar
            // 
            this.buttonShowTovar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(178)))), ((int)(((byte)(175)))));
            this.buttonShowTovar.Font = new System.Drawing.Font("Calibri", 10.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonShowTovar.ForeColor = System.Drawing.Color.White;
            this.buttonShowTovar.Location = new System.Drawing.Point(12, 267);
            this.buttonShowTovar.Name = "buttonShowTovar";
            this.buttonShowTovar.Size = new System.Drawing.Size(190, 30);
            this.buttonShowTovar.TabIndex = 15;
            this.buttonShowTovar.Text = "Добавить в корзину";
            this.buttonShowTovar.UseVisualStyleBackColor = false;
            this.buttonShowTovar.Click += new System.EventHandler(this.buttonShowTovar_Click);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(178)))), ((int)(((byte)(175)))));
            this.button1.Font = new System.Drawing.Font("Calibri", 10.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(388, 267);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(121, 30);
            this.button1.TabIndex = 16;
            this.button1.Text = "Назад";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // labelPrice
            // 
            this.labelPrice.AutoSize = true;
            this.labelPrice.Location = new System.Drawing.Point(12, 158);
            this.labelPrice.Name = "labelPrice";
            this.labelPrice.Size = new System.Drawing.Size(27, 15);
            this.labelPrice.TabIndex = 17;
            this.labelPrice.Text = "Сос";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(12, 220);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(106, 15);
            this.label8.TabIndex = 18;
            this.label8.Text = "Выберите размер";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(143, 220);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(127, 15);
            this.label9.TabIndex = 19;
            this.label9.Text = "Выберите количество";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(208, 241);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(23, 15);
            this.label1.TabIndex = 20;
            this.label1.Text = "шт.";
            // 
            // labelOstatokSklad
            // 
            this.labelOstatokSklad.AutoSize = true;
            this.labelOstatokSklad.ForeColor = System.Drawing.Color.Red;
            this.labelOstatokSklad.Location = new System.Drawing.Point(237, 241);
            this.labelOstatokSklad.Name = "labelOstatokSklad";
            this.labelOstatokSklad.Size = new System.Drawing.Size(52, 15);
            this.labelOstatokSklad.TabIndex = 21;
            this.labelOstatokSklad.Text = "Остаток";
            // 
            // ShowForm
            // 
            this.AcceptButton = this.buttonShowTovar;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(521, 308);
            this.Controls.Add(this.labelOstatokSklad);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.labelPrice);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.buttonShowTovar);
            this.Controls.Add(this.numericUpDownQuant);
            this.Controls.Add(this.comboBoxSize);
            this.Controls.Add(this.labelSostav);
            this.Controls.Add(this.labelPodcat);
            this.Controls.Add(this.labelCat);
            this.Controls.Add(this.labelNameProd);
            this.Controls.Add(this.labelProiz);
            this.Controls.Add(this.labelOpis);
            this.Controls.Add(this.pictureBox1);
            this.Font = new System.Drawing.Font("Calibri", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "ShowForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = " ";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownQuant)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label labelProiz;
        private System.Windows.Forms.Label labelOpis;
        private System.Windows.Forms.Label labelNameProd;
        private System.Windows.Forms.Label labelCat;
        private System.Windows.Forms.Label labelPodcat;
        private System.Windows.Forms.Label labelSostav;
        private System.Windows.Forms.ComboBox comboBoxSize;
        private System.Windows.Forms.NumericUpDown numericUpDownQuant;
        private System.Windows.Forms.Button buttonShowTovar;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label labelPrice;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label labelOstatokSklad;
    }
}