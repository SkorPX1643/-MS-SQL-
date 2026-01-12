namespace Lab3
{
    partial class Form7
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
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.memberIdDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lastNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.firstNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ageDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.rankDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.rankValueDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.senseiDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dojoDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.memebersBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.igokfgmembersDataSetBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.igokfg_membersDataSet = new Lab3.igokfg_membersDataSet();
            this.tb_Dojo = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.cb_Sensei = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.cb_RankValue = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.cb_Rank = new System.Windows.Forms.ComboBox();
            this.tb_Age = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.tb_FirstName = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.tb_LastName = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.tb_MemberID = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.igokfgmembersDataSetBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.memebersTableAdapter = new Lab3.igokfg_membersDataSetTableAdapters.MemebersTableAdapter();
            this.btn_Back = new System.Windows.Forms.Button();
            this.btn_Insert = new System.Windows.Forms.Button();
            this.btn_Update = new System.Windows.Forms.Button();
            this.btn_Delete = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.memebersBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.igokfgmembersDataSetBindingSource1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.igokfg_membersDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.igokfgmembersDataSetBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.memberIdDataGridViewTextBoxColumn,
            this.lastNameDataGridViewTextBoxColumn,
            this.firstNameDataGridViewTextBoxColumn,
            this.ageDataGridViewTextBoxColumn,
            this.rankDataGridViewTextBoxColumn,
            this.rankValueDataGridViewTextBoxColumn,
            this.senseiDataGridViewTextBoxColumn,
            this.dojoDataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.memebersBindingSource;
            this.dataGridView1.Location = new System.Drawing.Point(12, 12);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(776, 218);
            this.dataGridView1.TabIndex = 2;
            // 
            // memberIdDataGridViewTextBoxColumn
            // 
            this.memberIdDataGridViewTextBoxColumn.DataPropertyName = "member id";
            this.memberIdDataGridViewTextBoxColumn.HeaderText = "member id";
            this.memberIdDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.memberIdDataGridViewTextBoxColumn.Name = "memberIdDataGridViewTextBoxColumn";
            // 
            // lastNameDataGridViewTextBoxColumn
            // 
            this.lastNameDataGridViewTextBoxColumn.DataPropertyName = "last name";
            this.lastNameDataGridViewTextBoxColumn.HeaderText = "last name";
            this.lastNameDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.lastNameDataGridViewTextBoxColumn.Name = "lastNameDataGridViewTextBoxColumn";
            this.lastNameDataGridViewTextBoxColumn.Width = 94;
            // 
            // firstNameDataGridViewTextBoxColumn
            // 
            this.firstNameDataGridViewTextBoxColumn.DataPropertyName = "first name";
            this.firstNameDataGridViewTextBoxColumn.HeaderText = "first name";
            this.firstNameDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.firstNameDataGridViewTextBoxColumn.Name = "firstNameDataGridViewTextBoxColumn";
            this.firstNameDataGridViewTextBoxColumn.Width = 93;
            // 
            // ageDataGridViewTextBoxColumn
            // 
            this.ageDataGridViewTextBoxColumn.DataPropertyName = "age";
            this.ageDataGridViewTextBoxColumn.HeaderText = "age";
            this.ageDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.ageDataGridViewTextBoxColumn.Name = "ageDataGridViewTextBoxColumn";
            this.ageDataGridViewTextBoxColumn.Width = 60;
            // 
            // rankDataGridViewTextBoxColumn
            // 
            this.rankDataGridViewTextBoxColumn.DataPropertyName = "rank";
            this.rankDataGridViewTextBoxColumn.HeaderText = "rank";
            this.rankDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.rankDataGridViewTextBoxColumn.Name = "rankDataGridViewTextBoxColumn";
            this.rankDataGridViewTextBoxColumn.Width = 62;
            // 
            // rankValueDataGridViewTextBoxColumn
            // 
            this.rankValueDataGridViewTextBoxColumn.DataPropertyName = "rank value";
            this.rankValueDataGridViewTextBoxColumn.HeaderText = "rank value";
            this.rankValueDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.rankValueDataGridViewTextBoxColumn.Name = "rankValueDataGridViewTextBoxColumn";
            this.rankValueDataGridViewTextBoxColumn.Width = 98;
            // 
            // senseiDataGridViewTextBoxColumn
            // 
            this.senseiDataGridViewTextBoxColumn.DataPropertyName = "sensei";
            this.senseiDataGridViewTextBoxColumn.HeaderText = "sensei";
            this.senseiDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.senseiDataGridViewTextBoxColumn.Name = "senseiDataGridViewTextBoxColumn";
            this.senseiDataGridViewTextBoxColumn.Width = 76;
            // 
            // dojoDataGridViewTextBoxColumn
            // 
            this.dojoDataGridViewTextBoxColumn.DataPropertyName = "dojo";
            this.dojoDataGridViewTextBoxColumn.HeaderText = "dojo";
            this.dojoDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.dojoDataGridViewTextBoxColumn.Name = "dojoDataGridViewTextBoxColumn";
            this.dojoDataGridViewTextBoxColumn.Width = 63;
            // 
            // memebersBindingSource
            // 
            this.memebersBindingSource.DataMember = "Memebers";
            this.memebersBindingSource.DataSource = this.igokfgmembersDataSetBindingSource1;
            // 
            // igokfgmembersDataSetBindingSource1
            // 
            this.igokfgmembersDataSetBindingSource1.DataSource = this.igokfg_membersDataSet;
            this.igokfgmembersDataSetBindingSource1.Position = 0;
            // 
            // igokfg_membersDataSet
            // 
            this.igokfg_membersDataSet.DataSetName = "igokfg_membersDataSet";
            this.igokfg_membersDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // tb_Dojo
            // 
            this.tb_Dojo.Font = new System.Drawing.Font("Arial Narrow", 13.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.tb_Dojo.Location = new System.Drawing.Point(547, 409);
            this.tb_Dojo.Name = "tb_Dojo";
            this.tb_Dojo.Size = new System.Drawing.Size(204, 34);
            this.tb_Dojo.TabIndex = 31;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Arial Narrow", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label8.Location = new System.Drawing.Point(413, 412);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(55, 27);
            this.label8.TabIndex = 30;
            this.label8.Text = "Dojo";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Arial Narrow", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label7.Location = new System.Drawing.Point(413, 371);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(72, 27);
            this.label7.TabIndex = 29;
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
            this.cb_Sensei.Location = new System.Drawing.Point(547, 368);
            this.cb_Sensei.Name = "cb_Sensei";
            this.cb_Sensei.Size = new System.Drawing.Size(204, 35);
            this.cb_Sensei.TabIndex = 28;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Arial Narrow", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label6.Location = new System.Drawing.Point(413, 330);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(113, 27);
            this.label6.TabIndex = 27;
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
            this.cb_RankValue.Location = new System.Drawing.Point(547, 327);
            this.cb_RankValue.Name = "cb_RankValue";
            this.cb_RankValue.Size = new System.Drawing.Size(204, 35);
            this.cb_RankValue.TabIndex = 26;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Arial Narrow", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label5.Location = new System.Drawing.Point(413, 289);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(58, 27);
            this.label5.TabIndex = 25;
            this.label5.Text = "Rank";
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
            this.cb_Rank.Location = new System.Drawing.Point(547, 286);
            this.cb_Rank.Name = "cb_Rank";
            this.cb_Rank.Size = new System.Drawing.Size(204, 35);
            this.cb_Rank.TabIndex = 24;
            // 
            // tb_Age
            // 
            this.tb_Age.Font = new System.Drawing.Font("Arial Narrow", 13.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.tb_Age.Location = new System.Drawing.Point(193, 406);
            this.tb_Age.Name = "tb_Age";
            this.tb_Age.Size = new System.Drawing.Size(204, 34);
            this.tb_Age.TabIndex = 23;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Arial Narrow", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label4.Location = new System.Drawing.Point(61, 409);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(48, 27);
            this.label4.TabIndex = 22;
            this.label4.Text = "Age";
            // 
            // tb_FirstName
            // 
            this.tb_FirstName.Font = new System.Drawing.Font("Arial Narrow", 13.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.tb_FirstName.Location = new System.Drawing.Point(193, 366);
            this.tb_FirstName.Name = "tb_FirstName";
            this.tb_FirstName.Size = new System.Drawing.Size(204, 34);
            this.tb_FirstName.TabIndex = 21;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Arial Narrow", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label3.Location = new System.Drawing.Point(59, 369);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(109, 27);
            this.label3.TabIndex = 20;
            this.label3.Text = "First Name";
            // 
            // tb_LastName
            // 
            this.tb_LastName.Font = new System.Drawing.Font("Arial Narrow", 13.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.tb_LastName.Location = new System.Drawing.Point(193, 326);
            this.tb_LastName.Name = "tb_LastName";
            this.tb_LastName.Size = new System.Drawing.Size(204, 34);
            this.tb_LastName.TabIndex = 19;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial Narrow", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.Location = new System.Drawing.Point(61, 329);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(107, 27);
            this.label2.TabIndex = 18;
            this.label2.Text = "Last Name";
            // 
            // tb_MemberID
            // 
            this.tb_MemberID.Font = new System.Drawing.Font("Arial Narrow", 13.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.tb_MemberID.Location = new System.Drawing.Point(193, 286);
            this.tb_MemberID.Name = "tb_MemberID";
            this.tb_MemberID.Size = new System.Drawing.Size(204, 34);
            this.tb_MemberID.TabIndex = 17;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial Narrow", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(61, 289);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(109, 27);
            this.label1.TabIndex = 16;
            this.label1.Text = "Member ID";
            // 
            // igokfgmembersDataSetBindingSource
            // 
            this.igokfgmembersDataSetBindingSource.DataSource = this.igokfg_membersDataSet;
            this.igokfgmembersDataSetBindingSource.Position = 0;
            // 
            // memebersTableAdapter
            // 
            this.memebersTableAdapter.ClearBeforeFill = true;
            // 
            // btn_Back
            // 
            this.btn_Back.AutoEllipsis = true;
            this.btn_Back.Cursor = System.Windows.Forms.Cursors.Default;
            this.btn_Back.Font = new System.Drawing.Font("Arial Narrow", 10.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btn_Back.Location = new System.Drawing.Point(619, 233);
            this.btn_Back.Name = "btn_Back";
            this.btn_Back.Size = new System.Drawing.Size(132, 47);
            this.btn_Back.TabIndex = 33;
            this.btn_Back.Text = "Back";
            this.btn_Back.UseVisualStyleBackColor = true;
            this.btn_Back.Click += new System.EventHandler(this.btn_Back_Click);
            // 
            // btn_Insert
            // 
            this.btn_Insert.AutoEllipsis = true;
            this.btn_Insert.Cursor = System.Windows.Forms.Cursors.Default;
            this.btn_Insert.Font = new System.Drawing.Font("Arial Narrow", 10.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btn_Insert.Location = new System.Drawing.Point(64, 233);
            this.btn_Insert.Name = "btn_Insert";
            this.btn_Insert.Size = new System.Drawing.Size(150, 47);
            this.btn_Insert.TabIndex = 32;
            this.btn_Insert.Text = "Insert";
            this.btn_Insert.UseVisualStyleBackColor = true;
            this.btn_Insert.Click += new System.EventHandler(this.btn_Insert_Click);
            // 
            // btn_Update
            // 
            this.btn_Update.AutoEllipsis = true;
            this.btn_Update.Cursor = System.Windows.Forms.Cursors.Default;
            this.btn_Update.Font = new System.Drawing.Font("Arial Narrow", 10.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btn_Update.Location = new System.Drawing.Point(247, 233);
            this.btn_Update.Name = "btn_Update";
            this.btn_Update.Size = new System.Drawing.Size(150, 47);
            this.btn_Update.TabIndex = 34;
            this.btn_Update.Text = "Update";
            this.btn_Update.UseVisualStyleBackColor = true;
            this.btn_Update.Click += new System.EventHandler(this.btn_Update_Click);
            // 
            // btn_Delete
            // 
            this.btn_Delete.AutoEllipsis = true;
            this.btn_Delete.Cursor = System.Windows.Forms.Cursors.Default;
            this.btn_Delete.Font = new System.Drawing.Font("Arial Narrow", 10.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btn_Delete.Location = new System.Drawing.Point(433, 233);
            this.btn_Delete.Name = "btn_Delete";
            this.btn_Delete.Size = new System.Drawing.Size(150, 47);
            this.btn_Delete.TabIndex = 35;
            this.btn_Delete.Text = "Delete";
            this.btn_Delete.UseVisualStyleBackColor = true;
            this.btn_Delete.Click += new System.EventHandler(this.btn_Delete_Click);
            // 
            // Form7
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(802, 453);
            this.Controls.Add(this.btn_Delete);
            this.Controls.Add(this.btn_Update);
            this.Controls.Add(this.btn_Back);
            this.Controls.Add(this.btn_Insert);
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
            this.Controls.Add(this.dataGridView1);
            this.Name = "Form7";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Edit Users";
            this.Load += new System.EventHandler(this.Form7_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.memebersBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.igokfgmembersDataSetBindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.igokfg_membersDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.igokfgmembersDataSetBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.TextBox tb_Dojo;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox cb_Sensei;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox cb_RankValue;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cb_Rank;
        private System.Windows.Forms.TextBox tb_Age;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox tb_FirstName;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox tb_LastName;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tb_MemberID;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.BindingSource igokfgmembersDataSetBindingSource;
        private igokfg_membersDataSet igokfg_membersDataSet;
        private System.Windows.Forms.BindingSource igokfgmembersDataSetBindingSource1;
        private System.Windows.Forms.BindingSource memebersBindingSource;
        private igokfg_membersDataSetTableAdapters.MemebersTableAdapter memebersTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn memberIdDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn lastNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn firstNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ageDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn rankDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn rankValueDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn senseiDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn dojoDataGridViewTextBoxColumn;
        private System.Windows.Forms.Button btn_Back;
        private System.Windows.Forms.Button btn_Insert;
        private System.Windows.Forms.Button btn_Update;
        private System.Windows.Forms.Button btn_Delete;
    }
}