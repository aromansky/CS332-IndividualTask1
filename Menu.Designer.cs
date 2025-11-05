namespace CS332_IndividualTask1
{
    partial class Menu
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.button_CreatePolygon = new System.Windows.Forms.Button();
            this.button_ClearPoligon = new System.Windows.Forms.Button();
            this.TriangulateButton = new System.Windows.Forms.Button();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.panel1.Location = new System.Drawing.Point(16, 49);
            this.panel1.Margin = new System.Windows.Forms.Padding(4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1038, 490);
            this.panel1.TabIndex = 0;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            this.panel1.MouseClick += new System.Windows.Forms.MouseEventHandler(this.panel1_Click);
            // 
            // button_CreatePolygon
            // 
            this.button_CreatePolygon.Location = new System.Drawing.Point(16, 13);
            this.button_CreatePolygon.Margin = new System.Windows.Forms.Padding(4);
            this.button_CreatePolygon.Name = "button_CreatePolygon";
            this.button_CreatePolygon.Size = new System.Drawing.Size(296, 28);
            this.button_CreatePolygon.TabIndex = 1;
            this.button_CreatePolygon.Text = "Создать полигон";
            this.button_CreatePolygon.UseVisualStyleBackColor = true;
            this.button_CreatePolygon.Click += new System.EventHandler(this.buttonCreatePolygon_Click);
            // 
            // button_ClearPoligon
            // 
            this.button_ClearPoligon.Location = new System.Drawing.Point(320, 13);
            this.button_ClearPoligon.Margin = new System.Windows.Forms.Padding(4);
            this.button_ClearPoligon.Name = "button_ClearPoligon";
            this.button_ClearPoligon.Size = new System.Drawing.Size(296, 28);
            this.button_ClearPoligon.TabIndex = 2;
            this.button_ClearPoligon.Text = "Очистить";
            this.button_ClearPoligon.UseVisualStyleBackColor = true;
            this.button_ClearPoligon.Click += new System.EventHandler(this.button_ClearPoligons_Click);
            // 
            // TriangulateButton
            // 
            this.TriangulateButton.Location = new System.Drawing.Point(624, 13);
            this.TriangulateButton.Margin = new System.Windows.Forms.Padding(4);
            this.TriangulateButton.Name = "TriangulateButton";
            this.TriangulateButton.Size = new System.Drawing.Size(165, 28);
            this.TriangulateButton.TabIndex = 3;
            this.TriangulateButton.Text = "Триангулировать";
            this.TriangulateButton.UseVisualStyleBackColor = true;
            this.TriangulateButton.Click += new System.EventHandler(this.TriangulateButton_Click);
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Enabled = false;
            this.checkBox1.Location = new System.Drawing.Point(796, 13);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(186, 20);
            this.checkBox1.TabIndex = 4;
            this.checkBox1.Text = "Показать треугольники";
            this.checkBox1.UseVisualStyleBackColor = true;
            this.checkBox1.Visible = false;
            this.checkBox1.CheckedChanged += new System.EventHandler(this.buttonToggleTriangulation_Click);
            // 
            // Menu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1067, 554);
            this.Controls.Add(this.checkBox1);
            this.Controls.Add(this.TriangulateButton);
            this.Controls.Add(this.button_ClearPoligon);
            this.Controls.Add(this.button_CreatePolygon);
            this.Controls.Add(this.panel1);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Menu";
            this.Text = "Menu";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button button_CreatePolygon;
        private System.Windows.Forms.Button button_ClearPoligon;
        private System.Windows.Forms.Button TriangulateButton;
        private System.Windows.Forms.CheckBox checkBox1;
    }
}

