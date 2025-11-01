namespace RetailSync
{
    partial class Inventory_Managementcs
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.grpMovementLogs = new System.Windows.Forms.GroupBox();
            this.dgvStockLog = new System.Windows.Forms.DataGridView();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.grpCurrentInventory = new System.Windows.Forms.GroupBox();
            this.dgvInventory = new System.Windows.Forms.DataGridView();
            this.grpStockIn = new System.Windows.Forms.GroupBox();
            this.txtproduct = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.cmbProduct = new System.Windows.Forms.ComboBox();
            this.nudQuantity = new System.Windows.Forms.NumericUpDown();
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.btnStock = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.grpAdjustStock = new System.Windows.Forms.GroupBox();
            this.cmbProductName = new System.Windows.Forms.ComboBox();
            this.nuDAdjustment = new System.Windows.Forms.NumericUpDown();
            this.txtReason = new System.Windows.Forms.TextBox();
            this.btnAdjustment = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.grpMovementLogs.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStockLog)).BeginInit();
            this.grpCurrentInventory.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInventory)).BeginInit();
            this.grpStockIn.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudQuantity)).BeginInit();
            this.grpAdjustStock.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nuDAdjustment)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1319, 100);
            this.panel1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(291, 46);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(273, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "Inventory Management";
            // 
            // grpMovementLogs
            // 
            this.grpMovementLogs.Controls.Add(this.dgvStockLog);
            this.grpMovementLogs.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpMovementLogs.Location = new System.Drawing.Point(12, 377);
            this.grpMovementLogs.Name = "grpMovementLogs";
            this.grpMovementLogs.Size = new System.Drawing.Size(782, 269);
            this.grpMovementLogs.TabIndex = 2;
            this.grpMovementLogs.TabStop = false;
            this.grpMovementLogs.Text = "Movement Logs";
            // 
            // dgvStockLog
            // 
            this.dgvStockLog.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvStockLog.Location = new System.Drawing.Point(20, 27);
            this.dgvStockLog.Name = "dgvStockLog";
            this.dgvStockLog.RowHeadersWidth = 51;
            this.dgvStockLog.RowTemplate.Height = 24;
            this.dgvStockLog.Size = new System.Drawing.Size(743, 221);
            this.dgvStockLog.TabIndex = 0;
            // 
            // grpCurrentInventory
            // 
            this.grpCurrentInventory.Controls.Add(this.dgvInventory);
            this.grpCurrentInventory.Font = new System.Drawing.Font("Verdana", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpCurrentInventory.Location = new System.Drawing.Point(530, 118);
            this.grpCurrentInventory.Name = "grpCurrentInventory";
            this.grpCurrentInventory.Size = new System.Drawing.Size(714, 238);
            this.grpCurrentInventory.TabIndex = 3;
            this.grpCurrentInventory.TabStop = false;
            this.grpCurrentInventory.Text = "Current Inventory";
            // 
            // dgvInventory
            // 
            this.dgvInventory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvInventory.Location = new System.Drawing.Point(21, 28);
            this.dgvInventory.Name = "dgvInventory";
            this.dgvInventory.RowHeadersWidth = 51;
            this.dgvInventory.RowTemplate.Height = 24;
            this.dgvInventory.Size = new System.Drawing.Size(671, 192);
            this.dgvInventory.TabIndex = 0;
            // 
            // grpStockIn
            // 
            this.grpStockIn.Controls.Add(this.txtproduct);
            this.grpStockIn.Controls.Add(this.label8);
            this.grpStockIn.Controls.Add(this.cmbProduct);
            this.grpStockIn.Controls.Add(this.nudQuantity);
            this.grpStockIn.Controls.Add(this.txtNotes);
            this.grpStockIn.Controls.Add(this.btnStock);
            this.grpStockIn.Controls.Add(this.label4);
            this.grpStockIn.Controls.Add(this.label3);
            this.grpStockIn.Controls.Add(this.label2);
            this.grpStockIn.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpStockIn.Location = new System.Drawing.Point(12, 106);
            this.grpStockIn.Name = "grpStockIn";
            this.grpStockIn.Size = new System.Drawing.Size(490, 250);
            this.grpStockIn.TabIndex = 4;
            this.grpStockIn.TabStop = false;
            this.grpStockIn.Text = "Stock In";
            // 
            // txtproduct
            // 
            this.txtproduct.Location = new System.Drawing.Point(169, 65);
            this.txtproduct.Name = "txtproduct";
            this.txtproduct.Size = new System.Drawing.Size(281, 28);
            this.txtproduct.TabIndex = 8;
            this.txtproduct.TextChanged += new System.EventHandler(this.txtproduct_TextChanged);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(10, 73);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(153, 20);
            this.label8.TabIndex = 7;
            this.label8.Text = "Search product";
            // 
            // cmbProduct
            // 
            this.cmbProduct.FormattingEnabled = true;
            this.cmbProduct.Location = new System.Drawing.Point(159, 27);
            this.cmbProduct.Name = "cmbProduct";
            this.cmbProduct.Size = new System.Drawing.Size(306, 28);
            this.cmbProduct.TabIndex = 6;
            this.cmbProduct.DropDown += new System.EventHandler(this.cmbProduct_DropDown);
            // 
            // nudQuantity
            // 
            this.nudQuantity.Location = new System.Drawing.Point(195, 104);
            this.nudQuantity.Name = "nudQuantity";
            this.nudQuantity.Size = new System.Drawing.Size(270, 28);
            this.nudQuantity.TabIndex = 5;
            // 
            // txtNotes
            // 
            this.txtNotes.Location = new System.Drawing.Point(184, 152);
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.Size = new System.Drawing.Size(281, 28);
            this.txtNotes.TabIndex = 4;
            // 
            // btnStock
            // 
            this.btnStock.BackColor = System.Drawing.Color.Aqua;
            this.btnStock.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStock.ForeColor = System.Drawing.Color.Black;
            this.btnStock.Location = new System.Drawing.Point(224, 198);
            this.btnStock.Name = "btnStock";
            this.btnStock.Size = new System.Drawing.Size(122, 46);
            this.btnStock.TabIndex = 3;
            this.btnStock.Text = "Stock In";
            this.btnStock.UseVisualStyleBackColor = false;
            this.btnStock.Click += new System.EventHandler(this.btnStock_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(16, 155);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(118, 20);
            this.label4.TabIndex = 2;
            this.label4.Text = "Description";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(6, 104);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(164, 20);
            this.label3.TabIndex = 1;
            this.label3.Text = "Quantity To Add";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(10, 30);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(143, 20);
            this.label2.TabIndex = 0;
            this.label2.Text = "Product Name";
            // 
            // grpAdjustStock
            // 
            this.grpAdjustStock.Controls.Add(this.cmbProductName);
            this.grpAdjustStock.Controls.Add(this.nuDAdjustment);
            this.grpAdjustStock.Controls.Add(this.txtReason);
            this.grpAdjustStock.Controls.Add(this.btnAdjustment);
            this.grpAdjustStock.Controls.Add(this.label5);
            this.grpAdjustStock.Controls.Add(this.label6);
            this.grpAdjustStock.Controls.Add(this.label7);
            this.grpAdjustStock.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpAdjustStock.Location = new System.Drawing.Point(820, 377);
            this.grpAdjustStock.Name = "grpAdjustStock";
            this.grpAdjustStock.Size = new System.Drawing.Size(424, 229);
            this.grpAdjustStock.TabIndex = 5;
            this.grpAdjustStock.TabStop = false;
            this.grpAdjustStock.Text = "Adjust Stock";
            // 
            // cmbProductName
            // 
            this.cmbProductName.FormattingEnabled = true;
            this.cmbProductName.Location = new System.Drawing.Point(159, 27);
            this.cmbProductName.Name = "cmbProductName";
            this.cmbProductName.Size = new System.Drawing.Size(230, 28);
            this.cmbProductName.TabIndex = 6;
            // 
            // nuDAdjustment
            // 
            this.nuDAdjustment.Location = new System.Drawing.Point(213, 73);
            this.nuDAdjustment.Name = "nuDAdjustment";
            this.nuDAdjustment.Size = new System.Drawing.Size(176, 28);
            this.nuDAdjustment.TabIndex = 5;
            // 
            // txtReason
            // 
            this.txtReason.Location = new System.Drawing.Point(189, 120);
            this.txtReason.Name = "txtReason";
            this.txtReason.Size = new System.Drawing.Size(200, 28);
            this.txtReason.TabIndex = 4;
            // 
            // btnAdjustment
            // 
            this.btnAdjustment.BackColor = System.Drawing.Color.Aqua;
            this.btnAdjustment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdjustment.ForeColor = System.Drawing.Color.Black;
            this.btnAdjustment.Location = new System.Drawing.Point(170, 172);
            this.btnAdjustment.Name = "btnAdjustment";
            this.btnAdjustment.Size = new System.Drawing.Size(204, 32);
            this.btnAdjustment.TabIndex = 3;
            this.btnAdjustment.Text = "Apply Adjustment";
            this.btnAdjustment.UseVisualStyleBackColor = false;
            this.btnAdjustment.Click += new System.EventHandler(this.btnAdjustment_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(20, 128);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(78, 20);
            this.label5.TabIndex = 2;
            this.label5.Text = "Reason";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(6, 75);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(201, 20);
            this.label6.TabIndex = 1;
            this.label6.Text = "Adjustment Amount";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(10, 30);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(143, 20);
            this.label7.TabIndex = 0;
            this.label7.Text = "Product Name";
            // 
            // Inventory_Managementcs
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ClientSize = new System.Drawing.Size(1319, 686);
            this.Controls.Add(this.grpAdjustStock);
            this.Controls.Add(this.grpStockIn);
            this.Controls.Add(this.grpCurrentInventory);
            this.Controls.Add(this.grpMovementLogs);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Inventory_Managementcs";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Inventory_Managementcs";
            this.Load += new System.EventHandler(this.Inventory_Managementcs_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.grpMovementLogs.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvStockLog)).EndInit();
            this.grpCurrentInventory.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvInventory)).EndInit();
            this.grpStockIn.ResumeLayout(false);
            this.grpStockIn.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudQuantity)).EndInit();
            this.grpAdjustStock.ResumeLayout(false);
            this.grpAdjustStock.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nuDAdjustment)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox grpMovementLogs;
        private System.Windows.Forms.DataGridView dgvStockLog;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.GroupBox grpCurrentInventory;
        private System.Windows.Forms.DataGridView dgvInventory;
        private System.Windows.Forms.GroupBox grpStockIn;
        private System.Windows.Forms.ComboBox cmbProduct;
        private System.Windows.Forms.NumericUpDown nudQuantity;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.Button btnStock;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox grpAdjustStock;
        private System.Windows.Forms.ComboBox cmbProductName;
        private System.Windows.Forms.NumericUpDown nuDAdjustment;
        private System.Windows.Forms.TextBox txtReason;
        private System.Windows.Forms.Button btnAdjustment;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtproduct;
    }
}