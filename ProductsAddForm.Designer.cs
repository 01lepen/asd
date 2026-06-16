namespace DEM
{
    partial class ProductsAddForm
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
            this.dg_add = new System.Windows.Forms.DataGridView();
            this.bt_save = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dg_add)).BeginInit();
            this.SuspendLayout();
            // 
            // dg_add
            // 
            this.dg_add.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dg_add.Location = new System.Drawing.Point(12, 12);
            this.dg_add.Name = "dg_add";
            this.dg_add.Size = new System.Drawing.Size(776, 383);
            this.dg_add.TabIndex = 0;
            // 
            // bt_save
            // 
            this.bt_save.Location = new System.Drawing.Point(352, 401);
            this.bt_save.Name = "bt_save";
            this.bt_save.Size = new System.Drawing.Size(108, 37);
            this.bt_save.TabIndex = 1;
            this.bt_save.Text = "Сохранить";
            this.bt_save.UseVisualStyleBackColor = true;
            this.bt_save.Click += new System.EventHandler(this.bt_save_Click);
            // 
            // ProductsAddForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.bt_save);
            this.Controls.Add(this.dg_add);
            this.Name = "ProductsAddForm";
            this.Text = "ProductsAddForm";
            ((System.ComponentModel.ISupportInitialize)(this.dg_add)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dg_add;
        private System.Windows.Forms.Button bt_save;
    }
}