namespace TestSolve
{
    partial class ShiftMaster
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
            this.components = new System.ComponentModel.Container();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.shiftname = new System.Windows.Forms.TextBox();
            this.noofseat = new System.Windows.Forms.TextBox();
            this.selectshift = new System.Windows.Forms.ComboBox();
            this.startampm = new System.Windows.Forms.ComboBox();
            this.starttime = new System.Windows.Forms.TextBox();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.label8 = new System.Windows.Forms.Label();
            this.endtime = new System.Windows.Forms.TextBox();
            this.endampm = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(345, 29);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(76, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Shift Master";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(57, 82);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(75, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "Shift Name:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(57, 115);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(73, 16);
            this.label3.TabIndex = 2;
            this.label3.Text = "Select Shift";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(57, 146);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(79, 16);
            this.label4.TabIndex = 3;
            this.label4.Text = "No Of Seats";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(66, 178);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(41, 16);
            this.label5.TabIndex = 4;
            this.label5.Text = "Time:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(0, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(44, 16);
            this.label7.TabIndex = 6;
            this.label7.Text = "label7";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(189, 249);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(128, 47);
            this.button1.TabIndex = 7;
            this.button1.Text = "Save";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(405, 249);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(128, 47);
            this.button2.TabIndex = 8;
            this.button2.Text = "Delete";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(60, 316);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(676, 201);
            this.dataGridView1.TabIndex = 9;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // shiftname
            // 
            this.shiftname.Location = new System.Drawing.Point(230, 82);
            this.shiftname.Name = "shiftname";
            this.shiftname.Size = new System.Drawing.Size(444, 22);
            this.shiftname.TabIndex = 10;
            // 
            // noofseat
            // 
            this.noofseat.Location = new System.Drawing.Point(230, 146);
            this.noofseat.Name = "noofseat";
            this.noofseat.Size = new System.Drawing.Size(444, 22);
            this.noofseat.TabIndex = 12;
            this.noofseat.TextChanged += new System.EventHandler(this.noofseat_TextChanged);
            this.noofseat.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.noofseat_KeyPress);
            // 
            // selectshift
            // 
            this.selectshift.FormattingEnabled = true;
            this.selectshift.Items.AddRange(new object[] {
            "Morning",
            "Afternoon",
            "Evening",
            "Night",
            "Mid Night"});
            this.selectshift.Location = new System.Drawing.Point(230, 116);
            this.selectshift.Name = "selectshift";
            this.selectshift.Size = new System.Drawing.Size(121, 24);
            this.selectshift.TabIndex = 15;
            this.selectshift.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // startampm
            // 
            this.startampm.FormattingEnabled = true;
            this.startampm.Items.AddRange(new object[] {
            "Am",
            "Pm"});
            this.startampm.Location = new System.Drawing.Point(335, 175);
            this.startampm.Name = "startampm";
            this.startampm.Size = new System.Drawing.Size(47, 24);
            this.startampm.TabIndex = 16;
            this.startampm.SelectedIndexChanged += new System.EventHandler(this.comboBox2_SelectedIndexChanged);
            // 
            // starttime
            // 
            this.starttime.Location = new System.Drawing.Point(230, 178);
            this.starttime.Name = "starttime";
            this.starttime.Size = new System.Drawing.Size(99, 22);
            this.starttime.TabIndex = 17;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(421, 178);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(24, 16);
            this.label8.TabIndex = 18;
            this.label8.Text = "To";
            // 
            // endtime
            // 
            this.endtime.Location = new System.Drawing.Point(467, 175);
            this.endtime.Name = "endtime";
            this.endtime.Size = new System.Drawing.Size(99, 22);
            this.endtime.TabIndex = 19;
            // 
            // endampm
            // 
            this.endampm.FormattingEnabled = true;
            this.endampm.Items.AddRange(new object[] {
            "Am",
            "Pm"});
            this.endampm.Location = new System.Drawing.Point(585, 174);
            this.endampm.Name = "endampm";
            this.endampm.Size = new System.Drawing.Size(47, 24);
            this.endampm.TabIndex = 20;
            // 
            // ShiftMaster
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 529);
            this.Controls.Add(this.endampm);
            this.Controls.Add(this.endtime);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.starttime);
            this.Controls.Add(this.startampm);
            this.Controls.Add(this.selectshift);
            this.Controls.Add(this.noofseat);
            this.Controls.Add(this.shiftname);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "ShiftMaster";
            this.Text = "ShiftMaster";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.TextBox shiftname;
        private System.Windows.Forms.TextBox noofseat;
        private System.Windows.Forms.ComboBox selectshift;
        private System.Windows.Forms.ComboBox startampm;
        private System.Windows.Forms.TextBox starttime;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox endtime;
        private System.Windows.Forms.ComboBox endampm;
    }
}