namespace Lab3
{
    partial class Form4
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
            this.label1 = new System.Windows.Forms.Label();
            this.tb_MemberID = new System.Windows.Forms.TextBox();
            this.tb_LastName = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.tb_FirstName = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.tb_Age = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.cb_Rank = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.cb_RankValue = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.cb_Sensei = new System.Windows.Forms.ComboBox();
            this.tb_Dojo = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.btn_Back = new System.Windows.Forms.Button();
            this.btn_AddUser = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial Narrow", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(235, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(109, 27);
            this.label1.TabIndex = 0;
            this.label1.Text = "Member ID";
            // 
            // tb_MemberID
            // 
            this.tb_MemberID.Font = new System.Drawing.Font("Arial Narrow", 13.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.tb_MemberID.Location = new System.Drawing.Point(367, 27);
            this.tb_MemberID.Name = "tb_MemberID";
            this.tb_MemberID.Size = new System.Drawing.Size(204, 34);
            this.tb_MemberID.TabIndex = 1;
            // 
            // tb_LastName
            // 
            this.tb_LastName.Font = new System.Drawing.Font("Arial Narrow", 13.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.tb_LastName.Location = new System.Drawing.Point(367, 67);
            this.tb_LastName.Name = "tb_LastName";
            this.tb_LastName.Size = new System.Drawing.Size(204, 34);
            this.tb_LastName.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial Narrow", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.Location = new System.Drawing.Point(235, 70);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(107, 27);
            this.label2.TabIndex = 2;
            this.label2.Text = "Last Name";
            // 
            // tb_FirstName
            // 
            this.tb_FirstName.Font = new System.Drawing.Font("Arial Narrow", 13.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.tb_FirstName.Location = new System.Drawing.Point(367, 107);
            this.tb_FirstName.Name = "tb_FirstName";
            this.tb_FirstName.Size = new System.Drawing.Size(204, 34);
            this.tb_FirstName.TabIndex = 5;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Arial Narrow", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label3.Location = new System.Drawing.Point(233, 110);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(109, 27);
            this.label3.TabIndex = 4;
            this.label3.Text = "First Name";
            // 
            // tb_Age
            // 
            this.tb_Age.Font = new System.Drawing.Font("Arial Narrow", 13.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.tb_Age.Location = new System.Drawing.Point(367, 147);
            this.tb_Age.Name = "tb_Age";
            this.tb_Age.Size = new System.Drawing.Size(204, 34);
            this.tb_Age.TabIndex = 7;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Arial Narrow", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label4.Location = new System.Drawing.Point(235, 150);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(48, 27);
            this.label4.TabIndex = 6;
            this.label4.Text = "Age";
            // 
            // cb_Rank
            // 
            this.cb_Rank.Font = new System.Drawing.Font("Arial Narrow", 13.8F, System.Drawing.FontStyle.Italic);
            this.cb_Rank.FormattingEnabled = true;
            this.cb_Rank.Items.AddRange(new object[] {
            "White Belt",
            "Yellow Belt",
            "Orange Belt",
            "Green Belt",
            "Blue Belt",
            "Purple Belt",
            "Brown Belt",
            "Black Belt"});
            this.cb_Rank.Location = new System.Drawing.Point(367, 187);
            this.cb_Rank.Name = "cb_Rank";
            this.cb_Rank.Size = new System.Drawing.Size(204, 35);
            this.cb_Rank.TabIndex = 8;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Arial Narrow", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label5.Location = new System.Drawing.Point(233, 190);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(58, 27);
            this.label5.TabIndex = 9;
            this.label5.Text = "Rank";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Arial Narrow", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label6.Location = new System.Drawing.Point(233, 231);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(113, 27);
            this.label6.TabIndex = 11;
            this.label6.Text = "Rank Value";
            // 
            // cb_RankValue
            // 
            this.cb_RankValue.Font = new System.Drawing.Font("Arial Narrow", 13.8F, System.Drawing.FontStyle.Italic);
            this.cb_RankValue.FormattingEnabled = true;
            this.cb_RankValue.Items.AddRange(new object[] {
            "100",
            "200",
            "300",
            "400",
            "500",
            "600",
            "700",
            "800"});
            this.cb_RankValue.Location = new System.Drawing.Point(367, 228);
            this.cb_RankValue.Name = "cb_RankValue";
            this.cb_RankValue.Size = new System.Drawing.Size(204, 35);
            this.cb_RankValue.TabIndex = 10;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Arial Narrow", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label7.Location = new System.Drawing.Point(233, 272);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(72, 27);
            this.label7.TabIndex = 13;
            this.label7.Text = "Sensei";
            // 
            // cb_Sensei
            // 
            this.cb_Sensei.Font = new System.Drawing.Font("Arial Narrow", 13.8F, System.Drawing.FontStyle.Italic);
            this.cb_Sensei.FormattingEnabled = true;
            this.cb_Sensei.Items.AddRange(new object[] {
            "Yamamoto Hiroshi",
            "Tanaka Kenji",
            "Sato Akira",
            "Kobayashi Makoto",
            "Watanabe Takeshi",
            "Nakamura Yuki",
            "Ishikawa Ren",
            "Matsumoto Daichi",
            "Abe Haruto",
            "Kato Sakura"});
            this.cb_Sensei.Location = new System.Drawing.Point(367, 269);
            this.cb_Sensei.Name = "cb_Sensei";
            this.cb_Sensei.Size = new System.Drawing.Size(204, 35);
            this.cb_Sensei.TabIndex = 12;
            // 
            // tb_Dojo
            // 
            this.tb_Dojo.Font = new System.Drawing.Font("Arial Narrow", 13.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.tb_Dojo.Location = new System.Drawing.Point(367, 310);
            this.tb_Dojo.Name = "tb_Dojo";
            this.tb_Dojo.Size = new System.Drawing.Size(204, 34);
            this.tb_Dojo.TabIndex = 15;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Arial Narrow", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label8.Location = new System.Drawing.Point(233, 313);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(55, 27);
            this.label8.TabIndex = 14;
            this.label8.Text = "Dojo";
            // 
            // btn_Back
            // 
            this.btn_Back.Font = new System.Drawing.Font("Arial Narrow", 10.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.btn_Back.Location = new System.Drawing.Point(677, 383);
            this.btn_Back.Name = "btn_Back";
            this.btn_Back.Size = new System.Drawing.Size(113, 58);
            this.btn_Back.TabIndex = 16;
            this.btn_Back.Text = "Back";
            this.btn_Back.UseVisualStyleBackColor = true;
            this.btn_Back.Click += new System.EventHandler(this.btn_Back_Click);
            // 
            // btn_AddUser
            // 
            this.btn_AddUser.AutoEllipsis = true;
            this.btn_AddUser.Cursor = System.Windows.Forms.Cursors.Default;
            this.btn_AddUser.Font = new System.Drawing.Font("Arial Narrow", 10.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btn_AddUser.Location = new System.Drawing.Point(238, 356);
            this.btn_AddUser.Name = "btn_AddUser";
            this.btn_AddUser.Size = new System.Drawing.Size(333, 65);
            this.btn_AddUser.TabIndex = 17;
            this.btn_AddUser.Text = "Add User";
            this.btn_AddUser.UseVisualStyleBackColor = true;
            this.btn_AddUser.Click += new System.EventHandler(this.btn_AddUser_Click);
            // 
            // Form4
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(802, 453);
            this.Controls.Add(this.btn_AddUser);
            this.Controls.Add(this.btn_Back);
            this.Controls.Add(this.tb_Dojo);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.cb_Sensei);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.cb_RankValue);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.cb_Rank);
            this.Controls.Add(this.tb_Age);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.tb_FirstName);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.tb_LastName);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.tb_MemberID);
            this.Controls.Add(this.label1);
            this.Name = "Form4";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Add User";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tb_MemberID;
        private System.Windows.Forms.TextBox tb_LastName;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tb_FirstName;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox tb_Age;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cb_Rank;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox cb_RankValue;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox cb_Sensei;
        private System.Windows.Forms.TextBox tb_Dojo;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button btn_Back;
        private System.Windows.Forms.Button btn_AddUser;
    }
}