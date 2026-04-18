namespace practice
{
    partial class frm_cal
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_cal));
            this.txt_cal = new System.Windows.Forms.TextBox();
            this.txt_result = new System.Windows.Forms.TextBox();
            this.txt_line = new System.Windows.Forms.TextBox();
            this.but_exsit = new practice.RoundButton();
            this.but_del = new practice.RoundButton();
            this.but_clear = new practice.RoundButton();
            this.but_dash2 = new practice.RoundButton();
            this.but_mod = new practice.RoundButton();
            this.but_div = new practice.RoundButton();
            this.but_num7 = new practice.RoundButton();
            this.but_num8 = new practice.RoundButton();
            this.but_num9 = new practice.RoundButton();
            this.but_mul = new practice.RoundButton();
            this.but_num4 = new practice.RoundButton();
            this.but_num5 = new practice.RoundButton();
            this.but_num6 = new practice.RoundButton();
            this.but_sub = new practice.RoundButton();
            this.but_num1 = new practice.RoundButton();
            this.but_num2 = new practice.RoundButton();
            this.but_num3 = new practice.RoundButton();
            this.but_sum = new practice.RoundButton();
            this.but_dash1 = new practice.RoundButton();
            this.but_zero = new practice.RoundButton();
            this.but_eq = new practice.RoundButton();
            this.but_dot = new practice.RoundButton();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.SuspendLayout();
            // 
            // txt_cal
            // 
            this.txt_cal.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.txt_cal.BackColor = System.Drawing.Color.Black;
            this.txt_cal.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txt_cal.Font = new System.Drawing.Font("Microsoft Tai Le", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_cal.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.txt_cal.Location = new System.Drawing.Point(14, 12);
            this.txt_cal.Multiline = true;
            this.txt_cal.Name = "txt_cal";
            this.txt_cal.ReadOnly = true;
            this.txt_cal.Size = new System.Drawing.Size(348, 92);
            this.txt_cal.TabIndex = 1;
            this.txt_cal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txt_cal.TextChanged += new System.EventHandler(this.txt_cal_TextChanged);
            // 
            // txt_result
            // 
            this.txt_result.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.txt_result.BackColor = System.Drawing.Color.Black;
            this.txt_result.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txt_result.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_result.ForeColor = System.Drawing.Color.DarkGray;
            this.txt_result.Location = new System.Drawing.Point(14, 125);
            this.txt_result.Name = "txt_result";
            this.txt_result.ReadOnly = true;
            this.txt_result.Size = new System.Drawing.Size(348, 26);
            this.txt_result.TabIndex = 22;
            this.txt_result.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txt_result.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // txt_line
            // 
            this.txt_line.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.txt_line.BackColor = System.Drawing.Color.Black;
            this.txt_line.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txt_line.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_line.ForeColor = System.Drawing.Color.DimGray;
            this.txt_line.Location = new System.Drawing.Point(14, 220);
            this.txt_line.Name = "txt_line";
            this.txt_line.ReadOnly = true;
            this.txt_line.Size = new System.Drawing.Size(336, 26);
            this.txt_line.TabIndex = 23;
            this.txt_line.Text = "__________________________________________";
            this.txt_line.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txt_line.WordWrap = false;
            // 
            // but_exsit
            // 
            this.but_exsit.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.but_exsit.BackColor = System.Drawing.Color.Transparent;
            this.but_exsit.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.but_exsit.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.but_exsit.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Black;
            this.but_exsit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.but_exsit.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.but_exsit.ForeColor = System.Drawing.SystemColors.AppWorkspace;
            this.but_exsit.Location = new System.Drawing.Point(14, 170);
            this.but_exsit.Name = "but_exsit";
            this.but_exsit.Size = new System.Drawing.Size(81, 63);
            this.but_exsit.TabIndex = 26;
            this.but_exsit.Text = "exsit";
            this.but_exsit.UseCompatibleTextRendering = true;
            this.but_exsit.UseVisualStyleBackColor = true;
            this.but_exsit.Click += new System.EventHandler(this.but_exsit_Click);
            // 
            // but_del
            // 
            this.but_del.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.but_del.BackColor = System.Drawing.Color.Transparent;
            this.but_del.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.but_del.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.but_del.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Black;
            this.but_del.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.but_del.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.but_del.ForeColor = System.Drawing.Color.DarkGreen;
            this.but_del.Location = new System.Drawing.Point(281, 169);
            this.but_del.Name = "but_del";
            this.but_del.Size = new System.Drawing.Size(80, 64);
            this.but_del.TabIndex = 24;
            this.but_del.Text = "⌫";
            this.but_del.UseCompatibleTextRendering = true;
            this.but_del.UseVisualStyleBackColor = true;
            this.but_del.Click += new System.EventHandler(this.but_Click2);
            // 
            // but_clear
            // 
            this.but_clear.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.but_clear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.but_clear.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.but_clear.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gray;
            this.but_clear.FlatAppearance.MouseOverBackColor = System.Drawing.SystemColors.WindowFrame;
            this.but_clear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.but_clear.Font = new System.Drawing.Font("Tahoma", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.but_clear.ForeColor = System.Drawing.Color.Red;
            this.but_clear.Location = new System.Drawing.Point(14, 252);
            this.but_clear.Name = "but_clear";
            this.but_clear.Size = new System.Drawing.Size(70, 67);
            this.but_clear.TabIndex = 21;
            this.but_clear.Text = "C";
            this.but_clear.UseVisualStyleBackColor = false;
            this.but_clear.Click += new System.EventHandler(this.but_Click2);
            // 
            // but_dash2
            // 
            this.but_dash2.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.but_dash2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.but_dash2.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.but_dash2.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Silver;
            this.but_dash2.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Gray;
            this.but_dash2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.but_dash2.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.but_dash2.ForeColor = System.Drawing.Color.Lime;
            this.but_dash2.Location = new System.Drawing.Point(107, 252);
            this.but_dash2.Name = "but_dash2";
            this.but_dash2.Size = new System.Drawing.Size(70, 67);
            this.but_dash2.TabIndex = 20;
            this.but_dash2.Text = "( )";
            this.but_dash2.UseVisualStyleBackColor = false;
            this.but_dash2.Click += new System.EventHandler(this.but_Click2);
            // 
            // but_mod
            // 
            this.but_mod.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.but_mod.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.but_mod.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.but_mod.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Silver;
            this.but_mod.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Gray;
            this.but_mod.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.but_mod.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.but_mod.ForeColor = System.Drawing.Color.Lime;
            this.but_mod.Location = new System.Drawing.Point(194, 252);
            this.but_mod.Name = "but_mod";
            this.but_mod.Size = new System.Drawing.Size(70, 67);
            this.but_mod.TabIndex = 19;
            this.but_mod.Text = "%";
            this.but_mod.UseVisualStyleBackColor = false;
            this.but_mod.Click += new System.EventHandler(this.but_Click2);
            // 
            // but_div
            // 
            this.but_div.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.but_div.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.but_div.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.but_div.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Silver;
            this.but_div.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Gray;
            this.but_div.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.but_div.Font = new System.Drawing.Font("Tahoma", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.but_div.ForeColor = System.Drawing.Color.Lime;
            this.but_div.Location = new System.Drawing.Point(280, 250);
            this.but_div.Name = "but_div";
            this.but_div.Size = new System.Drawing.Size(70, 67);
            this.but_div.TabIndex = 18;
            this.but_div.Text = "÷";
            this.but_div.UseVisualStyleBackColor = false;
            this.but_div.Click += new System.EventHandler(this.but_Click2);
            // 
            // but_num7
            // 
            this.but_num7.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.but_num7.BackColor = System.Drawing.SystemColors.WindowFrame;
            this.but_num7.FlatAppearance.BorderColor = System.Drawing.SystemColors.WindowFrame;
            this.but_num7.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.but_num7.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.but_num7.Font = new System.Drawing.Font("Tahoma", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.but_num7.ForeColor = System.Drawing.Color.White;
            this.but_num7.Location = new System.Drawing.Point(14, 327);
            this.but_num7.Name = "but_num7";
            this.but_num7.Size = new System.Drawing.Size(70, 67);
            this.but_num7.TabIndex = 17;
            this.but_num7.Text = "7";
            this.but_num7.UseVisualStyleBackColor = false;
            this.but_num7.Click += new System.EventHandler(this.but_Click);
            // 
            // but_num8
            // 
            this.but_num8.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.but_num8.BackColor = System.Drawing.SystemColors.WindowFrame;
            this.but_num8.FlatAppearance.BorderColor = System.Drawing.SystemColors.WindowFrame;
            this.but_num8.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.but_num8.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.but_num8.Font = new System.Drawing.Font("Tahoma", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.but_num8.ForeColor = System.Drawing.Color.White;
            this.but_num8.Location = new System.Drawing.Point(107, 327);
            this.but_num8.Name = "but_num8";
            this.but_num8.Size = new System.Drawing.Size(70, 67);
            this.but_num8.TabIndex = 16;
            this.but_num8.Text = "8";
            this.but_num8.UseVisualStyleBackColor = false;
            this.but_num8.Click += new System.EventHandler(this.but_Click);
            // 
            // but_num9
            // 
            this.but_num9.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.but_num9.BackColor = System.Drawing.SystemColors.WindowFrame;
            this.but_num9.FlatAppearance.BorderColor = System.Drawing.SystemColors.WindowFrame;
            this.but_num9.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.but_num9.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.but_num9.Font = new System.Drawing.Font("Tahoma", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.but_num9.ForeColor = System.Drawing.Color.White;
            this.but_num9.Location = new System.Drawing.Point(194, 327);
            this.but_num9.Name = "but_num9";
            this.but_num9.Size = new System.Drawing.Size(70, 67);
            this.but_num9.TabIndex = 15;
            this.but_num9.Text = "9";
            this.but_num9.UseVisualStyleBackColor = false;
            this.but_num9.Click += new System.EventHandler(this.but_Click);
            // 
            // but_mul
            // 
            this.but_mul.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.but_mul.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.but_mul.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.but_mul.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Silver;
            this.but_mul.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Gray;
            this.but_mul.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.but_mul.Font = new System.Drawing.Font("Tahoma", 25.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.but_mul.ForeColor = System.Drawing.Color.Lime;
            this.but_mul.Location = new System.Drawing.Point(280, 329);
            this.but_mul.Name = "but_mul";
            this.but_mul.Size = new System.Drawing.Size(70, 67);
            this.but_mul.TabIndex = 14;
            this.but_mul.Text = "×";
            this.but_mul.UseVisualStyleBackColor = false;
            this.but_mul.Click += new System.EventHandler(this.but_Click2);
            // 
            // but_num4
            // 
            this.but_num4.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.but_num4.BackColor = System.Drawing.SystemColors.WindowFrame;
            this.but_num4.FlatAppearance.BorderColor = System.Drawing.SystemColors.WindowFrame;
            this.but_num4.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.but_num4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.but_num4.Font = new System.Drawing.Font("Tahoma", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.but_num4.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.but_num4.Location = new System.Drawing.Point(14, 400);
            this.but_num4.Name = "but_num4";
            this.but_num4.Size = new System.Drawing.Size(70, 67);
            this.but_num4.TabIndex = 13;
            this.but_num4.Text = "4";
            this.but_num4.UseVisualStyleBackColor = false;
            this.but_num4.Click += new System.EventHandler(this.but_Click);
            // 
            // but_num5
            // 
            this.but_num5.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.but_num5.BackColor = System.Drawing.SystemColors.WindowFrame;
            this.but_num5.FlatAppearance.BorderColor = System.Drawing.SystemColors.WindowFrame;
            this.but_num5.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.but_num5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.but_num5.Font = new System.Drawing.Font("Tahoma", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.but_num5.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.but_num5.Location = new System.Drawing.Point(107, 400);
            this.but_num5.Name = "but_num5";
            this.but_num5.Size = new System.Drawing.Size(70, 67);
            this.but_num5.TabIndex = 12;
            this.but_num5.Text = "5";
            this.but_num5.UseVisualStyleBackColor = false;
            this.but_num5.Click += new System.EventHandler(this.but_Click);
            // 
            // but_num6
            // 
            this.but_num6.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.but_num6.BackColor = System.Drawing.SystemColors.WindowFrame;
            this.but_num6.FlatAppearance.BorderColor = System.Drawing.SystemColors.WindowFrame;
            this.but_num6.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.but_num6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.but_num6.Font = new System.Drawing.Font("Tahoma", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.but_num6.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.but_num6.Location = new System.Drawing.Point(194, 400);
            this.but_num6.Name = "but_num6";
            this.but_num6.Size = new System.Drawing.Size(70, 67);
            this.but_num6.TabIndex = 11;
            this.but_num6.Text = "6";
            this.but_num6.UseVisualStyleBackColor = false;
            this.but_num6.Click += new System.EventHandler(this.but_Click);
            // 
            // but_sub
            // 
            this.but_sub.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.but_sub.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.but_sub.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.but_sub.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Silver;
            this.but_sub.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Gray;
            this.but_sub.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.but_sub.Font = new System.Drawing.Font("Tahoma", 28.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.but_sub.ForeColor = System.Drawing.Color.Lime;
            this.but_sub.Location = new System.Drawing.Point(280, 400);
            this.but_sub.Name = "but_sub";
            this.but_sub.Size = new System.Drawing.Size(70, 67);
            this.but_sub.TabIndex = 10;
            this.but_sub.Text = "-";
            this.but_sub.UseVisualStyleBackColor = false;
            this.but_sub.Click += new System.EventHandler(this.but_Click2);
            // 
            // but_num1
            // 
            this.but_num1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.but_num1.BackColor = System.Drawing.SystemColors.WindowFrame;
            this.but_num1.FlatAppearance.BorderColor = System.Drawing.SystemColors.WindowFrame;
            this.but_num1.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.but_num1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.but_num1.Font = new System.Drawing.Font("Tahoma", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.but_num1.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.but_num1.Location = new System.Drawing.Point(14, 471);
            this.but_num1.Name = "but_num1";
            this.but_num1.Size = new System.Drawing.Size(70, 67);
            this.but_num1.TabIndex = 9;
            this.but_num1.Text = "1";
            this.but_num1.UseVisualStyleBackColor = false;
            this.but_num1.Click += new System.EventHandler(this.but_Click);
            // 
            // but_num2
            // 
            this.but_num2.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.but_num2.BackColor = System.Drawing.SystemColors.WindowFrame;
            this.but_num2.FlatAppearance.BorderColor = System.Drawing.SystemColors.WindowFrame;
            this.but_num2.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.but_num2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.but_num2.Font = new System.Drawing.Font("Tahoma", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.but_num2.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.but_num2.Location = new System.Drawing.Point(107, 471);
            this.but_num2.Name = "but_num2";
            this.but_num2.Size = new System.Drawing.Size(70, 67);
            this.but_num2.TabIndex = 8;
            this.but_num2.Text = "2";
            this.but_num2.UseVisualStyleBackColor = false;
            this.but_num2.Click += new System.EventHandler(this.but_Click);
            // 
            // but_num3
            // 
            this.but_num3.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.but_num3.BackColor = System.Drawing.SystemColors.WindowFrame;
            this.but_num3.FlatAppearance.BorderColor = System.Drawing.SystemColors.WindowFrame;
            this.but_num3.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.but_num3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.but_num3.Font = new System.Drawing.Font("Tahoma", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.but_num3.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.but_num3.Location = new System.Drawing.Point(194, 471);
            this.but_num3.Name = "but_num3";
            this.but_num3.Size = new System.Drawing.Size(70, 67);
            this.but_num3.TabIndex = 7;
            this.but_num3.Text = "3";
            this.but_num3.UseVisualStyleBackColor = false;
            this.but_num3.Click += new System.EventHandler(this.but_Click);
            // 
            // but_sum
            // 
            this.but_sum.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.but_sum.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.but_sum.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.but_sum.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Silver;
            this.but_sum.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Gray;
            this.but_sum.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.but_sum.Font = new System.Drawing.Font("Tahoma", 25.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.but_sum.ForeColor = System.Drawing.Color.Lime;
            this.but_sum.Location = new System.Drawing.Point(280, 471);
            this.but_sum.Name = "but_sum";
            this.but_sum.Size = new System.Drawing.Size(70, 67);
            this.but_sum.TabIndex = 6;
            this.but_sum.Text = "+";
            this.but_sum.UseVisualStyleBackColor = false;
            this.but_sum.Click += new System.EventHandler(this.but_Click2);
            // 
            // but_dash1
            // 
            this.but_dash1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.but_dash1.BackColor = System.Drawing.SystemColors.WindowFrame;
            this.but_dash1.FlatAppearance.BorderColor = System.Drawing.SystemColors.WindowFrame;
            this.but_dash1.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.but_dash1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.but_dash1.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.but_dash1.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.but_dash1.Location = new System.Drawing.Point(14, 544);
            this.but_dash1.Name = "but_dash1";
            this.but_dash1.Size = new System.Drawing.Size(70, 67);
            this.but_dash1.TabIndex = 5;
            this.but_dash1.Text = "+/-";
            this.but_dash1.UseVisualStyleBackColor = false;
            this.but_dash1.Click += new System.EventHandler(this.but_Click2);
            // 
            // but_zero
            // 
            this.but_zero.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.but_zero.BackColor = System.Drawing.SystemColors.WindowFrame;
            this.but_zero.FlatAppearance.BorderColor = System.Drawing.SystemColors.WindowFrame;
            this.but_zero.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.but_zero.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.but_zero.Font = new System.Drawing.Font("Tahoma", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.but_zero.ForeColor = System.Drawing.Color.White;
            this.but_zero.Location = new System.Drawing.Point(107, 544);
            this.but_zero.Name = "but_zero";
            this.but_zero.Size = new System.Drawing.Size(70, 67);
            this.but_zero.TabIndex = 4;
            this.but_zero.Text = "0";
            this.but_zero.UseVisualStyleBackColor = false;
            this.but_zero.Click += new System.EventHandler(this.but_Click);
            // 
            // but_eq
            // 
            this.but_eq.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.but_eq.BackColor = System.Drawing.Color.Green;
            this.but_eq.FlatAppearance.BorderColor = System.Drawing.SystemColors.ControlDarkDark;
            this.but_eq.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Lime;
            this.but_eq.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DarkGreen;
            this.but_eq.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.but_eq.Font = new System.Drawing.Font("Tahoma", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.but_eq.ForeColor = System.Drawing.Color.White;
            this.but_eq.Location = new System.Drawing.Point(280, 544);
            this.but_eq.Margin = new System.Windows.Forms.Padding(0);
            this.but_eq.Name = "but_eq";
            this.but_eq.Size = new System.Drawing.Size(81, 67);
            this.but_eq.TabIndex = 2;
            this.but_eq.Text = "=";
            this.but_eq.UseCompatibleTextRendering = true;
            this.but_eq.UseVisualStyleBackColor = false;
            this.but_eq.Click += new System.EventHandler(this.but_Click2);
            // 
            // but_dot
            // 
            this.but_dot.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.but_dot.BackColor = System.Drawing.SystemColors.WindowFrame;
            this.but_dot.FlatAppearance.BorderColor = System.Drawing.SystemColors.WindowFrame;
            this.but_dot.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.but_dot.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.but_dot.Font = new System.Drawing.Font("Tahoma", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.but_dot.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.but_dot.Location = new System.Drawing.Point(194, 544);
            this.but_dot.Name = "but_dot";
            this.but_dot.Size = new System.Drawing.Size(70, 67);
            this.but_dot.TabIndex = 3;
            this.but_dot.Text = ".";
            this.but_dot.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.but_dot.UseVisualStyleBackColor = false;
            this.but_dot.Click += new System.EventHandler(this.but_Click2);
            // 
            // frm_cal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(393, 663);
            this.ControlBox = false;
            this.Controls.Add(this.but_exsit);
            this.Controls.Add(this.but_del);
            this.Controls.Add(this.txt_line);
            this.Controls.Add(this.txt_result);
            this.Controls.Add(this.but_clear);
            this.Controls.Add(this.but_dash2);
            this.Controls.Add(this.but_mod);
            this.Controls.Add(this.but_div);
            this.Controls.Add(this.but_num7);
            this.Controls.Add(this.but_num8);
            this.Controls.Add(this.but_num9);
            this.Controls.Add(this.but_mul);
            this.Controls.Add(this.but_num4);
            this.Controls.Add(this.but_num5);
            this.Controls.Add(this.but_num6);
            this.Controls.Add(this.but_sub);
            this.Controls.Add(this.but_num1);
            this.Controls.Add(this.but_num2);
            this.Controls.Add(this.but_num3);
            this.Controls.Add(this.but_sum);
            this.Controls.Add(this.but_dash1);
            this.Controls.Add(this.but_zero);
            this.Controls.Add(this.but_eq);
            this.Controls.Add(this.but_dot);
            this.Controls.Add(this.txt_cal);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frm_cal";
            this.Text = "calculater";
            this.TopMost = true;
            this.Load += new System.EventHandler(this.frm_cs_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox txt_cal;
        private RoundButton but_dot;
        private RoundButton but_eq;
        private RoundButton but_zero;
        private RoundButton but_dash1;
        private RoundButton but_sum;
        private RoundButton but_num3;
        private RoundButton but_num2;
        private RoundButton but_num1;
        private RoundButton but_sub;
        private RoundButton but_num6;
        private RoundButton but_num5;
        private RoundButton but_num4;
        private RoundButton but_mul;
        private RoundButton but_num9;
        private RoundButton but_num8;
        private RoundButton but_num7;
        private RoundButton but_div;
        private RoundButton but_mod;
        private RoundButton but_dash2;
        private RoundButton but_clear;
        private System.Windows.Forms.TextBox txt_result;
        private System.Windows.Forms.TextBox txt_line;
        private RoundButton but_del;
        private RoundButton but_exsit;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
    }
}

