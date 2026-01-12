namespace Lab3
{
    partial class Form5_ViewForm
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
            this.dtGV1 = new System.Windows.Forms.DataGridView();
            this.memberIdDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lastNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.firstNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ageDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.rankDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.rankValueDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.senseiDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dojoDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.memebersBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.igokfg_membersDataSet = new Lab3.igokfg_membersDataSet();
            this.memebersTableAdapter = new Lab3.igokfg_membersDataSetTableAdapters.MemebersTableAdapter();
            this.btn_Query = new System.Windows.Forms.Button();
            this.btn_Back = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dtGV1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.memebersBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.igokfg_membersDataSet)).BeginInit();
            this.SuspendLayout();
            // 
            // dtGV1
            // 
            this.dtGV1.AutoGenerateColumns = false;
            this.dtGV1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dtGV1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtGV1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.memberIdDataGridViewTextBoxColumn,
            this.lastNameDataGridViewTextBoxColumn,
            this.firstNameDataGridViewTextBoxColumn,
            this.ageDataGridViewTextBoxColumn,
            this.rankDataGridViewTextBoxColumn,
            this.rankValueDataGridViewTextBoxColumn,
            this.senseiDataGridViewTextBoxColumn,
            this.dojoDataGridViewTextBoxColumn});
            this.dtGV1.DataSource = this.memebersBindingSource;
            this.dtGV1.Location = new System.Drawing.Point(12, 12);
            this.dtGV1.Name = "dtGV1";
            this.dtGV1.RowHeadersWidth = 51;
            this.dtGV1.RowTemplate.Height = 24;
            this.dtGV1.Size = new System.Drawing.Size(776, 382);
            this.dtGV1.TabIndex = 0;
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
            this.memebersBindingSource.DataSource = this.igokfg_membersDataSet;
            // 
            // igokfg_membersDataSet
            // 
            this.igokfg_membersDataSet.DataSetName = "igokfg_membersDataSet";
            this.igokfg_membersDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // memebersTableAdapter
            // 
            this.memebersTableAdapter.ClearBeforeFill = true;
            // 
            // btn_Query
            // 
            this.btn_Query.AutoEllipsis = true;
            this.btn_Query.Cursor = System.Windows.Forms.Cursors.Default;
            this.btn_Query.Font = new System.Drawing.Font("Arial Narrow", 10.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btn_Query.Location = new System.Drawing.Point(12, 400);
            this.btn_Query.Name = "btn_Query";
            this.btn_Query.Size = new System.Drawing.Size(132, 47);
            this.btn_Query.TabIndex = 7;
            this.btn_Query.Text = "Query";
            this.btn_Query.UseVisualStyleBackColor = true;
            this.btn_Query.Click += new System.EventHandler(this.btn_Query_Click);
            // 
            // btn_Back
            // 
            this.btn_Back.AutoEllipsis = true;
            this.btn_Back.Cursor = System.Windows.Forms.Cursors.Default;
            this.btn_Back.Font = new System.Drawing.Font("Arial Narrow", 10.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btn_Back.Location = new System.Drawing.Point(656, 400);
            this.btn_Back.Name = "btn_Back";
            this.btn_Back.Size = new System.Drawing.Size(132, 47);
            this.btn_Back.TabIndex = 8;
            this.btn_Back.Text = "Back";
            this.btn_Back.UseVisualStyleBackColor = true;
            this.btn_Back.Click += new System.EventHandler(this.btn_Back_Click);
            // 
            // Form5_ViewForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(802, 453);
            this.Controls.Add(this.btn_Back);
            this.Controls.Add(this.btn_Query);
            this.Controls.Add(this.dtGV1);
            this.Name = "Form5_ViewForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "View Database";
            this.Load += new System.EventHandler(this.Form5_ViewForm_Load_1);
            ((System.ComponentModel.ISupportInitialize)(this.dtGV1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.memebersBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.igokfg_membersDataSet)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        public System.Windows.Forms.DataGridView dtGV1;
        private igokfg_membersDataSet igokfg_membersDataSet;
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
        private System.Windows.Forms.Button btn_Query;
        private System.Windows.Forms.Button btn_Back;
    }
}