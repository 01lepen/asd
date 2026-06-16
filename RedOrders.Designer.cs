namespace DEM
{
    partial class RedOrders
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
            this.dg_RedaktOrder = new System.Windows.Forms.DataGridView();
            this.bt_save = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dg_RedaktOrder)).BeginInit();
            this.SuspendLayout();
            // 
            // dg_RedaktOrder
            // 
            this.dg_RedaktOrder.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dg_RedaktOrder.Location = new System.Drawing.Point(12, 12);
            this.dg_RedaktOrder.Name = "dg_RedaktOrder";
            this.dg_RedaktOrder.Size = new System.Drawing.Size(776, 374);
            this.dg_RedaktOrder.TabIndex = 0;
            // 
            // bt_save
            // 
            this.bt_save.Location = new System.Drawing.Point(332, 398);
            this.bt_save.Name = "bt_save";
            this.bt_save.Size = new System.Drawing.Size(124, 40);
            this.bt_save.TabIndex = 1;
            this.bt_save.Text = "Сохранить";
            this.bt_save.UseVisualStyleBackColor = true;
            this.bt_save.Click += new System.EventHandler(this.bt_save_Click);
            // 
            // RedOrders
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.bt_save);
            this.Controls.Add(this.dg_RedaktOrder);
            this.Name = "RedOrders";
            this.Text = "RedOrders";
            ((System.ComponentModel.ISupportInitialize)(this.dg_RedaktOrder)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dg_RedaktOrder;
        private System.Windows.Forms.Button bt_save;
    }
}