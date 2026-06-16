namespace DEM
{
    partial class ProductsForm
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
            this.lb_user = new System.Windows.Forms.Label();
            this.dg_Products = new System.Windows.Forms.DataGridView();
            this.bt_redact = new System.Windows.Forms.Button();
            this.bt_zakaz = new System.Windows.Forms.Button();
            this.gp_filter = new System.Windows.Forms.GroupBox();
            this.cb_maker = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.cb_sorts = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.tb_categ_search = new System.Windows.Forms.TextBox();
            this.tb_name_search = new System.Windows.Forms.TextBox();
            this.tb_art_search = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dg_Products)).BeginInit();
            this.gp_filter.SuspendLayout();
            this.SuspendLayout();
            // 
            // lb_user
            // 
            this.lb_user.AutoSize = true;
            this.lb_user.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lb_user.Location = new System.Drawing.Point(735, 9);
            this.lb_user.Name = "lb_user";
            this.lb_user.Size = new System.Drawing.Size(53, 20);
            this.lb_user.TabIndex = 0;
            this.lb_user.Text = "Гость";
            // 
            // dg_Products
            // 
            this.dg_Products.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dg_Products.Location = new System.Drawing.Point(14, 32);
            this.dg_Products.Name = "dg_Products";
            this.dg_Products.Size = new System.Drawing.Size(776, 215);
            this.dg_Products.TabIndex = 1;
            // 
            // bt_redact
            // 
            this.bt_redact.Location = new System.Drawing.Point(12, 415);
            this.bt_redact.Name = "bt_redact";
            this.bt_redact.Size = new System.Drawing.Size(97, 23);
            this.bt_redact.TabIndex = 2;
            this.bt_redact.Text = "Редактировать";
            this.bt_redact.UseVisualStyleBackColor = true;
            this.bt_redact.Click += new System.EventHandler(this.bt_redact_Click);
            // 
            // bt_zakaz
            // 
            this.bt_zakaz.Location = new System.Drawing.Point(115, 415);
            this.bt_zakaz.Name = "bt_zakaz";
            this.bt_zakaz.Size = new System.Drawing.Size(97, 23);
            this.bt_zakaz.TabIndex = 3;
            this.bt_zakaz.Text = "Заказы";
            this.bt_zakaz.UseVisualStyleBackColor = true;
            this.bt_zakaz.Click += new System.EventHandler(this.bt_zakaz_Click);
            // 
            // gp_filter
            // 
            this.gp_filter.Controls.Add(this.cb_maker);
            this.gp_filter.Controls.Add(this.label6);
            this.gp_filter.Controls.Add(this.cb_sorts);
            this.gp_filter.Controls.Add(this.label5);
            this.gp_filter.Controls.Add(this.tb_categ_search);
            this.gp_filter.Controls.Add(this.tb_name_search);
            this.gp_filter.Controls.Add(this.tb_art_search);
            this.gp_filter.Controls.Add(this.label4);
            this.gp_filter.Controls.Add(this.label3);
            this.gp_filter.Controls.Add(this.label2);
            this.gp_filter.Controls.Add(this.label1);
            this.gp_filter.Location = new System.Drawing.Point(-63, 253);
            this.gp_filter.Name = "gp_filter";
            this.gp_filter.Size = new System.Drawing.Size(853, 156);
            this.gp_filter.TabIndex = 4;
            this.gp_filter.TabStop = false;
            this.gp_filter.Visible = false;
            // 
            // cb_maker
            // 
            this.cb_maker.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cb_maker.FormattingEnabled = true;
            this.cb_maker.Items.AddRange(new object[] {
            "Все производители"});
            this.cb_maker.Location = new System.Drawing.Point(442, 103);
            this.cb_maker.Name = "cb_maker";
            this.cb_maker.Size = new System.Drawing.Size(288, 21);
            this.cb_maker.TabIndex = 10;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(439, 75);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(173, 13);
            this.label6.TabIndex = 9;
            this.label6.Text = "Фильтровать по производителю";
            // 
            // cb_sorts
            // 
            this.cb_sorts.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cb_sorts.FormattingEnabled = true;
            this.cb_sorts.Items.AddRange(new object[] {
            "По цене(возрастание)",
            "По цене(убывание)"});
            this.cb_sorts.Location = new System.Drawing.Point(442, 41);
            this.cb_sorts.Name = "cb_sorts";
            this.cb_sorts.Size = new System.Drawing.Size(222, 21);
            this.cb_sorts.TabIndex = 8;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(439, 25);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(75, 13);
            this.label5.TabIndex = 7;
            this.label5.Text = "Сортировать:";
            // 
            // tb_categ_search
            // 
            this.tb_categ_search.Location = new System.Drawing.Point(135, 130);
            this.tb_categ_search.Name = "tb_categ_search";
            this.tb_categ_search.Size = new System.Drawing.Size(218, 20);
            this.tb_categ_search.TabIndex = 6;
            // 
            // tb_name_search
            // 
            this.tb_name_search.Location = new System.Drawing.Point(134, 89);
            this.tb_name_search.Name = "tb_name_search";
            this.tb_name_search.Size = new System.Drawing.Size(218, 20);
            this.tb_name_search.TabIndex = 5;
            // 
            // tb_art_search
            // 
            this.tb_art_search.Location = new System.Drawing.Point(134, 51);
            this.tb_art_search.Name = "tb_art_search";
            this.tb_art_search.Size = new System.Drawing.Size(218, 20);
            this.tb_art_search.TabIndex = 4;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(69, 133);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(60, 13);
            this.label4.TabIndex = 3;
            this.label4.Text = "Категории";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(69, 96);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(59, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "Названию";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(69, 58);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(48, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Артиклу";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(114, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(57, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Поиск по:";
            // 
            // ProductsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.gp_filter);
            this.Controls.Add(this.bt_zakaz);
            this.Controls.Add(this.bt_redact);
            this.Controls.Add(this.dg_Products);
            this.Controls.Add(this.lb_user);
            this.Name = "ProductsForm";
            this.Text = "ProductsForm";
            ((System.ComponentModel.ISupportInitialize)(this.dg_Products)).EndInit();
            this.gp_filter.ResumeLayout(false);
            this.gp_filter.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lb_user;
        private System.Windows.Forms.DataGridView dg_Products;
        private System.Windows.Forms.Button bt_redact;
        private System.Windows.Forms.Button bt_zakaz;
        private System.Windows.Forms.GroupBox gp_filter;
        private System.Windows.Forms.ComboBox cb_maker;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox cb_sorts;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox tb_categ_search;
        private System.Windows.Forms.TextBox tb_name_search;
        private System.Windows.Forms.TextBox tb_art_search;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
    }
}