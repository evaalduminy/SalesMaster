namespace Final_progect_KH
{
    partial class mainform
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(mainform));
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.المستخدمToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.إضافةمستخدمجديدToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.منتجاتToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.إضافهمنتججديدToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.قائمةالمنتجاتToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.العملاءToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.الموردينToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.الفاتورهToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.button5 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.فاتورةالمشترياتToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.فاتورةالمبيعاتللعملاءToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.المستخدمToolStripMenuItem,
            this.منتجاتToolStripMenuItem,
            this.العملاءToolStripMenuItem,
            this.الموردينToolStripMenuItem,
            this.الفاتورهToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.menuStrip1.Size = new System.Drawing.Size(1389, 53);
            this.menuStrip1.TabIndex = 1;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // المستخدمToolStripMenuItem
            // 
            this.المستخدمToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.إضافةمستخدمجديدToolStripMenuItem});
            this.المستخدمToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("المستخدمToolStripMenuItem.Image")));
            this.المستخدمToolStripMenuItem.Name = "المستخدمToolStripMenuItem";
            this.المستخدمToolStripMenuItem.Size = new System.Drawing.Size(182, 49);
            this.المستخدمToolStripMenuItem.Text = "المستخدم";
            // 
            // إضافةمستخدمجديدToolStripMenuItem
            // 
            this.إضافةمستخدمجديدToolStripMenuItem.Image = global::Final_progect_KH.Properties.Resources.add;
            this.إضافةمستخدمجديدToolStripMenuItem.Name = "إضافةمستخدمجديدToolStripMenuItem";
            this.إضافةمستخدمجديدToolStripMenuItem.Size = new System.Drawing.Size(395, 50);
            this.إضافةمستخدمجديدToolStripMenuItem.Text = "إضافة مستخدم جديد";
            this.إضافةمستخدمجديدToolStripMenuItem.Click += new System.EventHandler(this.إضافةمستخدمجديدToolStripMenuItem_Click);
            // 
            // منتجاتToolStripMenuItem
            // 
            this.منتجاتToolStripMenuItem.BackgroundImage = global::Final_progect_KH.Properties.Resources.add2;
            this.منتجاتToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.إضافهمنتججديدToolStripMenuItem,
            this.قائمةالمنتجاتToolStripMenuItem});
            this.منتجاتToolStripMenuItem.Image = global::Final_progect_KH.Properties.Resources.prodacts;
            this.منتجاتToolStripMenuItem.Name = "منتجاتToolStripMenuItem";
            this.منتجاتToolStripMenuItem.Size = new System.Drawing.Size(149, 49);
            this.منتجاتToolStripMenuItem.Text = "منتجات";
            // 
            // إضافهمنتججديدToolStripMenuItem
            // 
            this.إضافهمنتججديدToolStripMenuItem.Image = global::Final_progect_KH.Properties.Resources.add2;
            this.إضافهمنتججديدToolStripMenuItem.Name = "إضافهمنتججديدToolStripMenuItem";
            this.إضافهمنتججديدToolStripMenuItem.Size = new System.Drawing.Size(348, 50);
            this.إضافهمنتججديدToolStripMenuItem.Text = "إضافه منتج جديد";
            this.إضافهمنتججديدToolStripMenuItem.Click += new System.EventHandler(this.إضافهمنتججديدToolStripMenuItem_Click);
            // 
            // قائمةالمنتجاتToolStripMenuItem
            // 
            this.قائمةالمنتجاتToolStripMenuItem.Image = global::Final_progect_KH.Properties.Resources.list;
            this.قائمةالمنتجاتToolStripMenuItem.Name = "قائمةالمنتجاتToolStripMenuItem";
            this.قائمةالمنتجاتToolStripMenuItem.Size = new System.Drawing.Size(472, 50);
            this.قائمةالمنتجاتToolStripMenuItem.Text = "قائمة المنتجات والتحكم بها";
            this.قائمةالمنتجاتToolStripMenuItem.Click += new System.EventHandler(this.قائمةالمنتجاتToolStripMenuItem_Click);
            // 
            // العملاءToolStripMenuItem
            // 
            this.العملاءToolStripMenuItem.Image = global::Final_progect_KH.Properties.Resources.العملاء;
            this.العملاءToolStripMenuItem.Name = "العملاءToolStripMenuItem";
            this.العملاءToolStripMenuItem.Size = new System.Drawing.Size(141, 49);
            this.العملاءToolStripMenuItem.Text = "العملاء";
            this.العملاءToolStripMenuItem.Click += new System.EventHandler(this.العملاءToolStripMenuItem_Click);
            // 
            // الموردينToolStripMenuItem
            // 
            this.الموردينToolStripMenuItem.Image = global::Final_progect_KH.Properties.Resources.الموردين;
            this.الموردينToolStripMenuItem.Name = "الموردينToolStripMenuItem";
            this.الموردينToolStripMenuItem.Size = new System.Drawing.Size(164, 49);
            this.الموردينToolStripMenuItem.Text = "الموردين";
            this.الموردينToolStripMenuItem.Click += new System.EventHandler(this.الموردينToolStripMenuItem_Click);
            // 
            // الفاتورهToolStripMenuItem
            // 
            this.الفاتورهToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.فاتورةالمشترياتToolStripMenuItem,
            this.فاتورةالمبيعاتللعملاءToolStripMenuItem});
            this.الفاتورهToolStripMenuItem.Image = global::Final_progect_KH.Properties.Resources.الفاتورة;
            this.الفاتورهToolStripMenuItem.Name = "الفاتورهToolStripMenuItem";
            this.الفاتورهToolStripMenuItem.Size = new System.Drawing.Size(148, 49);
            this.الفاتورهToolStripMenuItem.Text = "الفاتوره";
            // 
            // button5
            // 
            this.button5.BackColor = System.Drawing.Color.LightSteelBlue;
            this.button5.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button5.Location = new System.Drawing.Point(422, 447);
            this.button5.Margin = new System.Windows.Forms.Padding(6);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(568, 73);
            this.button5.TabIndex = 15;
            this.button5.Text = "الموردين";
            this.button5.UseVisualStyleBackColor = false;
            this.button5.Click += new System.EventHandler(this.Button5_Click);
            // 
            // button4
            // 
            this.button4.BackColor = System.Drawing.Color.LightSteelBlue;
            this.button4.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button4.Location = new System.Drawing.Point(742, 277);
            this.button4.Margin = new System.Windows.Forms.Padding(6);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(568, 73);
            this.button4.TabIndex = 14;
            this.button4.Text = "المنتجات";
            this.button4.UseVisualStyleBackColor = false;
            this.button4.Click += new System.EventHandler(this.Button4_Click);
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.LightSteelBlue;
            this.button3.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button3.Location = new System.Drawing.Point(106, 277);
            this.button3.Margin = new System.Windows.Forms.Padding(6);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(568, 73);
            this.button3.TabIndex = 13;
            this.button3.Text = "العملاء";
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Click += new System.EventHandler(this.Button3_Click);
            // 
            // فاتورةالمشترياتToolStripMenuItem
            // 
            this.فاتورةالمشترياتToolStripMenuItem.Name = "فاتورةالمشترياتToolStripMenuItem";
            this.فاتورةالمشترياتToolStripMenuItem.Size = new System.Drawing.Size(498, 50);
            this.فاتورةالمشترياتToolStripMenuItem.Text = "فاتورة المشتريات (للموردين)";
            this.فاتورةالمشترياتToolStripMenuItem.Click += new System.EventHandler(this.فاتورةالمشترياتToolStripMenuItem_Click);
            // 
            // فاتورةالمبيعاتللعملاءToolStripMenuItem
            // 
            this.فاتورةالمبيعاتللعملاءToolStripMenuItem.Name = "فاتورةالمبيعاتللعملاءToolStripMenuItem";
            this.فاتورةالمبيعاتللعملاءToolStripMenuItem.Size = new System.Drawing.Size(498, 50);
            this.فاتورةالمبيعاتللعملاءToolStripMenuItem.Text = "فاتورة المبيعات (للعملاء)";
            this.فاتورةالمبيعاتللعملاءToolStripMenuItem.Click += new System.EventHandler(this.فاتورةالمبيعاتللعملاءToolStripMenuItem_Click);
            // 
            // mainform
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Final_progect_KH.Properties.Resources.IMG_3761;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1389, 745);
            this.Controls.Add(this.button5);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.menuStrip1);
            this.Name = "mainform";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "mainform";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem المستخدمToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem إضافةمستخدمجديدToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem منتجاتToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem إضافهمنتججديدToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem قائمةالمنتجاتToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem العملاءToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem الموردينToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem الفاتورهToolStripMenuItem;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.ToolStripMenuItem فاتورةالمشترياتToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem فاتورةالمبيعاتللعملاءToolStripMenuItem;
    }
}