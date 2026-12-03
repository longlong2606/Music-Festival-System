#nullable enable
using System;
using System.Drawing;
using System.Windows.Forms;

namespace FestivalOperations.Views
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            pnlHeader = new Panel();
            lblBadgePerformers = new Label();
            lblBadgeRecords = new Label();
            lblSubTitle = new Label();
            lblTitle = new Label();
            pnlToolbar = new Panel();
            btnExportCsv = new Button();
            btnReport = new Button();
            btnRefresh = new Button();
            cmbRoleFilter = new ComboBox();
            pnlSearchBox = new Panel();
            txtSearch = new TextBox();
            lblSearchIcon = new Label();
            btnDelete = new Button();
            btnEdit = new Button();
            btnAddNew = new Button();
            ctxAddMenu = new ContextMenuStrip(components);
            mnuAddPerformer = new ToolStripMenuItem();
            mnuAddCrew = new ToolStripMenuItem();
            mnuAddVendor = new ToolStripMenuItem();
            pnlContent = new Panel();
            dgvRecords = new DataGridView();
            colId = new DataGridViewTextBoxColumn();
            colRole = new DataGridViewTextBoxColumn();
            colName = new DataGridViewTextBoxColumn();
            colContact = new DataGridViewTextBoxColumn();
            colDetails = new DataGridViewTextBoxColumn();
            pnlFooter = new Panel();
            lblStatusDb = new Label();
            lblStatusCount = new Label();
            pnlHeader.SuspendLayout();
            pnlToolbar.SuspendLayout();
            pnlSearchBox.SuspendLayout();
            ctxAddMenu.SuspendLayout();
            pnlContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecords).BeginInit();
            pnlFooter.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(30, 45, 63);
            pnlHeader.Controls.Add(lblBadgePerformers);
            pnlHeader.Controls.Add(lblBadgeRecords);
            pnlHeader.Controls.Add(lblSubTitle);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1020, 76);
            pnlHeader.TabIndex = 0;
            // 
            // lblBadgePerformers
            // 
            lblBadgePerformers.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblBadgePerformers.BackColor = Color.FromArgb(42, 59, 80);
            lblBadgePerformers.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblBadgePerformers.ForeColor = Color.FromArgb(226, 232, 240);
            lblBadgePerformers.Location = new Point(884, 22);
            lblBadgePerformers.Name = "lblBadgePerformers";
            lblBadgePerformers.Size = new Size(112, 32);
            lblBadgePerformers.TabIndex = 0;
            lblBadgePerformers.Text = "0 performers";
            lblBadgePerformers.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblBadgeRecords
            // 
            lblBadgeRecords.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblBadgeRecords.BackColor = Color.FromArgb(42, 59, 80);
            lblBadgeRecords.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblBadgeRecords.ForeColor = Color.FromArgb(226, 232, 240);
            lblBadgeRecords.Location = new Point(772, 22);
            lblBadgeRecords.Name = "lblBadgeRecords";
            lblBadgeRecords.Size = new Size(102, 32);
            lblBadgeRecords.TabIndex = 1;
            lblBadgeRecords.Text = "0 records";
            lblBadgeRecords.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSubTitle
            // 
            lblSubTitle.AutoSize = true;
            lblSubTitle.Font = new Font("Segoe UI", 9.5F);
            lblSubTitle.ForeColor = Color.FromArgb(148, 163, 184);
            lblSubTitle.Location = new Point(25, 44);
            lblSubTitle.Name = "lblSubTitle";
            lblSubTitle.Size = new Size(0, 21);
            lblSubTitle.TabIndex = 2;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 15.5F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(24, 14);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(278, 36);
            lblTitle.TabIndex = 3;
            lblTitle.Text = "Music Festival System";
            // 
            // pnlToolbar
            // 
            pnlToolbar.BackColor = Color.FromArgb(22, 23, 26);
            pnlToolbar.Controls.Add(btnExportCsv);
            pnlToolbar.Controls.Add(btnReport);
            pnlToolbar.Controls.Add(btnRefresh);
            pnlToolbar.Controls.Add(cmbRoleFilter);
            pnlToolbar.Controls.Add(pnlSearchBox);
            pnlToolbar.Controls.Add(btnDelete);
            pnlToolbar.Controls.Add(btnEdit);
            pnlToolbar.Controls.Add(btnAddNew);
            pnlToolbar.Dock = DockStyle.Top;
            pnlToolbar.Location = new Point(0, 76);
            pnlToolbar.Name = "pnlToolbar";
            pnlToolbar.Size = new Size(1020, 62);
            pnlToolbar.TabIndex = 1;
            // 
            // btnExportCsv
            // 
            btnExportCsv.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnExportCsv.BackColor = Color.FromArgb(32, 34, 39);
            btnExportCsv.Cursor = Cursors.Hand;
            btnExportCsv.FlatAppearance.BorderColor = Color.FromArgb(52, 56, 66);
            btnExportCsv.FlatStyle = FlatStyle.Flat;
            btnExportCsv.Font = new Font("Segoe UI", 9.5F);
            btnExportCsv.ForeColor = Color.FromArgb(243, 244, 246);
            btnExportCsv.Location = new Point(880, 14);
            btnExportCsv.Name = "btnExportCsv";
            btnExportCsv.Size = new Size(116, 34);
            btnExportCsv.TabIndex = 7;
            btnExportCsv.Text = "⬇ CSV";
            btnExportCsv.UseVisualStyleBackColor = false;
            btnExportCsv.Click += BtnExportCsv_Click;
            // 
            // btnReport
            // 
            btnReport.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnReport.BackColor = Color.FromArgb(32, 34, 39);
            btnReport.Cursor = Cursors.Hand;
            btnReport.FlatAppearance.BorderColor = Color.FromArgb(52, 56, 66);
            btnReport.FlatStyle = FlatStyle.Flat;
            btnReport.Font = new Font("Segoe UI", 9.5F);
            btnReport.ForeColor = Color.FromArgb(243, 244, 246);
            btnReport.Location = new Point(762, 14);
            btnReport.Name = "btnReport";
            btnReport.Size = new Size(110, 34);
            btnReport.TabIndex = 6;
            btnReport.Text = "📄 Report";
            btnReport.UseVisualStyleBackColor = false;
            btnReport.Click += BtnReport_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRefresh.BackColor = Color.FromArgb(32, 34, 39);
            btnRefresh.Cursor = Cursors.Hand;
            btnRefresh.FlatAppearance.BorderColor = Color.FromArgb(52, 56, 66);
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnRefresh.ForeColor = Color.FromArgb(243, 244, 246);
            btnRefresh.Location = new Point(714, 14);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(40, 34);
            btnRefresh.TabIndex = 5;
            btnRefresh.Text = "↻";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += BtnRefresh_Click;
            // 
            // cmbRoleFilter
            // 
            cmbRoleFilter.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cmbRoleFilter.BackColor = Color.FromArgb(32, 34, 39);
            cmbRoleFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRoleFilter.FlatStyle = FlatStyle.Flat;
            cmbRoleFilter.Font = new Font("Segoe UI", 9.5F);
            cmbRoleFilter.ForeColor = Color.FromArgb(243, 244, 246);
            cmbRoleFilter.FormattingEnabled = true;
            cmbRoleFilter.Items.AddRange(new object[] { "All roles", "Performer", "Crew", "Vendor" });
            cmbRoleFilter.Location = new Point(594, 17);
            cmbRoleFilter.Name = "cmbRoleFilter";
            cmbRoleFilter.Size = new Size(112, 29);
            cmbRoleFilter.TabIndex = 4;
            cmbRoleFilter.SelectedIndexChanged += CmbRoleFilter_SelectedIndexChanged;
            // 
            // pnlSearchBox
            // 
            pnlSearchBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlSearchBox.BackColor = Color.FromArgb(18, 19, 22);
            pnlSearchBox.BorderStyle = BorderStyle.FixedSingle;
            pnlSearchBox.Controls.Add(txtSearch);
            pnlSearchBox.Controls.Add(lblSearchIcon);
            pnlSearchBox.Location = new Point(328, 14);
            pnlSearchBox.Name = "pnlSearchBox";
            pnlSearchBox.Size = new Size(256, 34);
            pnlSearchBox.TabIndex = 3;
            // 
            // txtSearch
            // 
            txtSearch.BackColor = Color.FromArgb(18, 19, 22);
            txtSearch.BorderStyle = BorderStyle.None;
            txtSearch.Dock = DockStyle.Fill;
            txtSearch.Font = new Font("Segoe UI", 9.5F);
            txtSearch.ForeColor = Color.FromArgb(243, 244, 246);
            txtSearch.Location = new Point(30, 0);
            txtSearch.Margin = new Padding(0, 6, 8, 0);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search name or email";
            txtSearch.Size = new Size(224, 22);
            txtSearch.TabIndex = 0;
            txtSearch.TextChanged += TxtSearch_TextChanged;
            txtSearch.KeyDown += TxtSearch_KeyDown;
            // 
            // lblSearchIcon
            // 
            lblSearchIcon.Dock = DockStyle.Left;
            lblSearchIcon.Font = new Font("Segoe UI", 10F);
            lblSearchIcon.ForeColor = Color.FromArgb(107, 114, 128);
            lblSearchIcon.Location = new Point(0, 0);
            lblSearchIcon.Name = "lblSearchIcon";
            lblSearchIcon.Size = new Size(30, 32);
            lblSearchIcon.TabIndex = 1;
            lblSearchIcon.Text = "🔍";
            lblSearchIcon.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(36, 22, 24);
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.FlatAppearance.BorderColor = Color.FromArgb(127, 41, 46);
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 9.5F);
            btnDelete.ForeColor = Color.FromArgb(248, 113, 113);
            btnDelete.Location = new Point(232, 14);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(88, 34);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "🗑 Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += BtnDelete_Click;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.FromArgb(32, 34, 39);
            btnEdit.Cursor = Cursors.Hand;
            btnEdit.FlatAppearance.BorderColor = Color.FromArgb(52, 56, 66);
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Font = new Font("Segoe UI", 9.5F);
            btnEdit.ForeColor = Color.FromArgb(243, 244, 246);
            btnEdit.Location = new Point(148, 14);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(76, 34);
            btnEdit.TabIndex = 1;
            btnEdit.Text = "✎ Edit";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += BtnEdit_Click;
            // 
            // btnAddNew
            // 
            btnAddNew.BackColor = Color.FromArgb(30, 53, 77);
            btnAddNew.Cursor = Cursors.Hand;
            btnAddNew.FlatAppearance.BorderColor = Color.FromArgb(50, 84, 120);
            btnAddNew.FlatStyle = FlatStyle.Flat;
            btnAddNew.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnAddNew.ForeColor = Color.White;
            btnAddNew.Location = new Point(24, 14);
            btnAddNew.Name = "btnAddNew";
            btnAddNew.Size = new Size(116, 34);
            btnAddNew.TabIndex = 0;
            btnAddNew.Text = "+ Add new  ▾";
            btnAddNew.UseVisualStyleBackColor = false;
            btnAddNew.Click += BtnAddNew_Click;
            // 
            // ctxAddMenu
            // 
            ctxAddMenu.BackColor = Color.FromArgb(31, 34, 40);
            ctxAddMenu.ForeColor = Color.FromArgb(243, 244, 246);
            ctxAddMenu.ImageScalingSize = new Size(20, 20);
            ctxAddMenu.Items.AddRange(new ToolStripItem[] { mnuAddPerformer, mnuAddCrew, mnuAddVendor });
            ctxAddMenu.Name = "ctxAddMenu";
            ctxAddMenu.ShowImageMargin = false;
            ctxAddMenu.Size = new Size(151, 76);
            // 
            // mnuAddPerformer
            // 
            mnuAddPerformer.ForeColor = Color.FromArgb(196, 181, 253);
            mnuAddPerformer.Name = "mnuAddPerformer";
            mnuAddPerformer.Size = new Size(150, 24);
            mnuAddPerformer.Text = "Add Performer";
            mnuAddPerformer.Click += BtnAddPerformer_Click;
            // 
            // mnuAddCrew
            // 
            mnuAddCrew.ForeColor = Color.FromArgb(94, 234, 212);
            mnuAddCrew.Name = "mnuAddCrew";
            mnuAddCrew.Size = new Size(150, 24);
            mnuAddCrew.Text = "Add Crew";
            mnuAddCrew.Click += BtnAddCrew_Click;
            // 
            // mnuAddVendor
            // 
            mnuAddVendor.ForeColor = Color.FromArgb(251, 146, 60);
            mnuAddVendor.Name = "mnuAddVendor";
            mnuAddVendor.Size = new Size(150, 24);
            mnuAddVendor.Text = "Add Vendor";
            mnuAddVendor.Click += BtnAddVendor_Click;
            // 
            // pnlContent
            // 
            pnlContent.BackColor = Color.FromArgb(22, 23, 26);
            pnlContent.Controls.Add(dgvRecords);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(0, 138);
            pnlContent.Name = "pnlContent";
            pnlContent.Padding = new Padding(12, 0, 12, 0);
            pnlContent.Size = new Size(1020, 440);
            pnlContent.TabIndex = 2;
            // 
            // dgvRecords
            // 
            dgvRecords.AllowUserToAddRows = false;
            dgvRecords.AllowUserToDeleteRows = false;
            dgvRecords.AllowUserToResizeRows = false;
            dgvRecords.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRecords.BackgroundColor = Color.FromArgb(22, 23, 26);
            dgvRecords.BorderStyle = BorderStyle.None;
            dgvRecords.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvRecords.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(22, 23, 26);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(156, 163, 175);
            dataGridViewCellStyle1.Padding = new Padding(10, 0, 10, 0);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(22, 23, 26);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(156, 163, 175);
            dgvRecords.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvRecords.ColumnHeadersHeight = 40;
            dgvRecords.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvRecords.Columns.AddRange(new DataGridViewColumn[] { colId, colRole, colName, colContact, colDetails });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(22, 23, 26);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.5F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(243, 244, 246);
            dataGridViewCellStyle2.Padding = new Padding(10, 6, 10, 6);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(14, 46, 86);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvRecords.DefaultCellStyle = dataGridViewCellStyle2;
            dgvRecords.Dock = DockStyle.Fill;
            dgvRecords.EnableHeadersVisualStyles = false;
            dgvRecords.GridColor = Color.FromArgb(38, 41, 48);
            dgvRecords.Location = new Point(12, 0);
            dgvRecords.MultiSelect = false;
            dgvRecords.Name = "dgvRecords";
            dgvRecords.ReadOnly = true;
            dgvRecords.RowHeadersVisible = false;
            dgvRecords.RowHeadersWidth = 51;
            dgvRecords.RowTemplate.Height = 54;
            dgvRecords.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRecords.Size = new Size(996, 440);
            dgvRecords.TabIndex = 0;
            dgvRecords.CellDoubleClick += DgvRecords_CellDoubleClick;
            dgvRecords.CellPainting += DgvRecords_CellPainting;
            // 
            // colId
            // 
            colId.FillWeight = 35F;
            colId.HeaderText = "ID";
            colId.MinimumWidth = 6;
            colId.Name = "colId";
            colId.ReadOnly = true;
            // 
            // colRole
            // 
            colRole.FillWeight = 68F;
            colRole.HeaderText = "Role";
            colRole.MinimumWidth = 6;
            colRole.Name = "colRole";
            colRole.ReadOnly = true;
            // 
            // colName
            // 
            colName.FillWeight = 115F;
            colName.HeaderText = "Name";
            colName.MinimumWidth = 6;
            colName.Name = "colName";
            colName.ReadOnly = true;
            // 
            // colContact
            // 
            colContact.FillWeight = 165F;
            colContact.HeaderText = "Contact";
            colContact.MinimumWidth = 6;
            colContact.Name = "colContact";
            colContact.ReadOnly = true;
            // 
            // colDetails
            // 
            colDetails.FillWeight = 185F;
            colDetails.HeaderText = "Details";
            colDetails.MinimumWidth = 6;
            colDetails.Name = "colDetails";
            colDetails.ReadOnly = true;
            // 
            // pnlFooter
            // 
            pnlFooter.BackColor = Color.FromArgb(22, 23, 26);
            pnlFooter.Controls.Add(lblStatusDb);
            pnlFooter.Controls.Add(lblStatusCount);
            pnlFooter.Dock = DockStyle.Bottom;
            pnlFooter.Location = new Point(0, 578);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Size = new Size(1020, 42);
            pnlFooter.TabIndex = 3;
            pnlFooter.Paint += PnlFooter_Paint;
            // 
            // lblStatusDb
            // 
            lblStatusDb.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblStatusDb.Cursor = Cursors.Hand;
            lblStatusDb.Font = new Font("Segoe UI", 9F);
            lblStatusDb.ForeColor = Color.FromArgb(107, 114, 128);
            lblStatusDb.Location = new Point(740, 12);
            lblStatusDb.Name = "lblStatusDb";
            lblStatusDb.Size = new Size(256, 18);
            lblStatusDb.TabIndex = 0;
            lblStatusDb.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblStatusCount
            // 
            lblStatusCount.AutoSize = true;
            lblStatusCount.Font = new Font("Segoe UI", 9.5F);
            lblStatusCount.ForeColor = Color.FromArgb(156, 163, 175);
            lblStatusCount.Location = new Point(24, 12);
            lblStatusCount.Name = "lblStatusCount";
            lblStatusCount.Size = new Size(171, 21);
            lblStatusCount.TabIndex = 1;
            lblStatusCount.Text = "Showing 0 of 0 records";
            // 
            // MainForm
            // 
            BackColor = Color.FromArgb(22, 23, 26);
            ClientSize = new Size(1020, 620);
            Controls.Add(pnlContent);
            Controls.Add(pnlToolbar);
            Controls.Add(pnlHeader);
            Controls.Add(pnlFooter);
            Font = new Font("Segoe UI", 9.5F);
            MinimumSize = new Size(920, 520);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Music Festival System";
            Load += MainForm_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlToolbar.ResumeLayout(false);
            pnlSearchBox.ResumeLayout(false);
            pnlSearchBox.PerformLayout();
            ctxAddMenu.ResumeLayout(false);
            pnlContent.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvRecords).EndInit();
            pnlFooter.ResumeLayout(false);
            pnlFooter.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader = null!;
        private Label lblTitle = null!;
        private Label lblSubTitle = null!;
        private Label lblBadgeRecords = null!;
        private Label lblBadgePerformers = null!;

        private Panel pnlToolbar = null!;
        private Button btnAddNew = null!;
        private ContextMenuStrip ctxAddMenu = null!;
        private ToolStripMenuItem mnuAddPerformer = null!;
        private ToolStripMenuItem mnuAddCrew = null!;
        private ToolStripMenuItem mnuAddVendor = null!;
        private Button btnEdit = null!;
        private Button btnDelete = null!;
        private Panel pnlSearchBox = null!;
        private Label lblSearchIcon = null!;
        private TextBox txtSearch = null!;
        private ComboBox cmbRoleFilter = null!;
        private Button btnRefresh = null!;
        private Button btnReport = null!;
        private Button btnExportCsv = null!;

        private Panel pnlContent = null!;
        private DataGridView dgvRecords = null!;
        private DataGridViewTextBoxColumn colId = null!;
        private DataGridViewTextBoxColumn colRole = null!;
        private DataGridViewTextBoxColumn colName = null!;
        private DataGridViewTextBoxColumn colContact = null!;
        private DataGridViewTextBoxColumn colDetails = null!;

        private Panel pnlFooter = null!;
        private Label lblStatusCount = null!;
        private Label lblStatusDb = null!;
    }
}
