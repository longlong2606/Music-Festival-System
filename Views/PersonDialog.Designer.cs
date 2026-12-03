#nullable enable
using System.Drawing;
using System.Windows.Forms;

namespace FestivalOperations.Views
{
    partial class PersonDialog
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
            this.lblTitle = new Label();
            this.lblRole = new Label();
            this.cmbRole = new ComboBox();
            this.lblName = new Label();
            this.txtName = new TextBox();
            this.lblTel = new Label();
            this.txtTel = new TextBox();
            this.lblEmail = new Label();
            this.txtEmail = new TextBox();

            this.grpPerformer = new GroupBox();
            this.lblFee = new Label();
            this.numFee = new NumericUpDown();
            this.lblGenres = new Label();
            this.txtGenres = new TextBox();
            this.lblGenreHint = new Label();

            this.grpCrew = new GroupBox();
            this.lblEmpType = new Label();
            this.cmbEmpType = new ComboBox();
            this.lblHourlyRate = new Label();
            this.numHourlyRate = new NumericUpDown();
            this.lblWeeklyHours = new Label();
            this.numWeeklyHours = new NumericUpDown();
            this.lblHoursHint = new Label();

            this.grpVendor = new GroupBox();
            this.lblStallName = new Label();
            this.txtStallName = new TextBox();
            this.lblCategories = new Label();
            this.txtCategories = new TextBox();
            this.lblCatHint = new Label();

            this.btnSave = new Button();
            this.btnCancel = new Button();

            ((System.ComponentModel.ISupportInitialize)(this.numFee)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numHourlyRate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numWeeklyHours)).BeginInit();
            this.grpPerformer.SuspendLayout();
            this.grpCrew.SuspendLayout();
            this.grpVendor.SuspendLayout();
            this.SuspendLayout();

            Color bgDark = Color.FromArgb(25, 27, 32);
            Color bgHeader = Color.FromArgb(30, 45, 63);
            Color bgInput = Color.FromArgb(17, 18, 21);
            Color textMain = Color.FromArgb(243, 244, 246);
            Color textLabel = Color.FromArgb(203, 213, 225);
            Color textHint = Color.FromArgb(148, 163, 184);

            // lblTitle
            this.lblTitle.BackColor = bgHeader;
            this.lblTitle.Dock = DockStyle.Top;
            this.lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            this.lblTitle.ForeColor = Color.White;
            this.lblTitle.Location = new Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Padding = new Padding(15, 0, 0, 0);
            this.lblTitle.Size = new Size(484, 48);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Participant Record Details";
            this.lblTitle.TextAlign = ContentAlignment.MiddleLeft;

            // lblRole
            this.lblRole.AutoSize = true;
            this.lblRole.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblRole.ForeColor = textLabel;
            this.lblRole.Location = new Point(20, 62);
            this.lblRole.Name = "lblRole";
            this.lblRole.Text = "Role :";

            // cmbRole
            this.cmbRole.BackColor = bgInput;
            this.cmbRole.ForeColor = textMain;
            this.cmbRole.FlatStyle = FlatStyle.Flat;
            this.cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbRole.Font = new Font("Segoe UI", 9.5F);
            this.cmbRole.FormattingEnabled = true;
            this.cmbRole.Items.AddRange(new object[] { "Performer", "Crew", "Vendor" });
            this.cmbRole.Location = new Point(120, 59);
            this.cmbRole.Name = "cmbRole";
            this.cmbRole.Size = new Size(340, 26);
            this.cmbRole.TabIndex = 2;
            this.cmbRole.SelectedIndexChanged += new System.EventHandler(this.CmbRole_SelectedIndexChanged);

            // lblName
            this.lblName.AutoSize = true;
            this.lblName.Font = new Font("Segoe UI", 9.5F);
            this.lblName.ForeColor = textLabel;
            this.lblName.Location = new Point(20, 97);
            this.lblName.Name = "lblName";
            this.lblName.Text = "Full Name :";

            // txtName
            this.txtName.BackColor = bgInput;
            this.txtName.ForeColor = textMain;
            this.txtName.BorderStyle = BorderStyle.FixedSingle;
            this.txtName.Font = new Font("Segoe UI", 9.5F);
            this.txtName.Location = new Point(120, 94);
            this.txtName.Name = "txtName";
            this.txtName.Size = new Size(340, 24);
            this.txtName.TabIndex = 4;

            // lblTel
            this.lblTel.AutoSize = true;
            this.lblTel.Font = new Font("Segoe UI", 9.5F);
            this.lblTel.ForeColor = textLabel;
            this.lblTel.Location = new Point(20, 132);
            this.lblTel.Name = "lblTel";
            this.lblTel.Text = "Telephone :";

            // txtTel
            this.txtTel.BackColor = bgInput;
            this.txtTel.ForeColor = textMain;
            this.txtTel.BorderStyle = BorderStyle.FixedSingle;
            this.txtTel.Font = new Font("Segoe UI", 9.5F);
            this.txtTel.Location = new Point(120, 129);
            this.txtTel.Name = "txtTel";
            this.txtTel.Size = new Size(340, 24);
            this.txtTel.TabIndex = 6;

            // lblEmail
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new Font("Segoe UI", 9.5F);
            this.lblEmail.ForeColor = textLabel;
            this.lblEmail.Location = new Point(20, 167);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Text = "Email :";

            // txtEmail
            this.txtEmail.BackColor = bgInput;
            this.txtEmail.ForeColor = textMain;
            this.txtEmail.BorderStyle = BorderStyle.FixedSingle;
            this.txtEmail.Font = new Font("Segoe UI", 9.5F);
            this.txtEmail.Location = new Point(120, 164);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new Size(340, 24);
            this.txtEmail.TabIndex = 8;

            // grpPerformer
            this.grpPerformer.Controls.Add(this.lblGenreHint);
            this.grpPerformer.Controls.Add(this.txtGenres);
            this.grpPerformer.Controls.Add(this.lblGenres);
            this.grpPerformer.Controls.Add(this.numFee);
            this.grpPerformer.Controls.Add(this.lblFee);
            this.grpPerformer.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.grpPerformer.ForeColor = Color.FromArgb(196, 181, 253);
            this.grpPerformer.Location = new Point(20, 202);
            this.grpPerformer.Name = "grpPerformer";
            this.grpPerformer.Size = new Size(440, 130);
            this.grpPerformer.TabIndex = 9;
            this.grpPerformer.TabStop = false;
            this.grpPerformer.Text = "Performer Specific Details";

            this.lblFee.AutoSize = true;
            this.lblFee.Font = new Font("Segoe UI", 9F);
            this.lblFee.ForeColor = textLabel;
            this.lblFee.Location = new Point(15, 28);
            this.lblFee.Text = "Fixed Fee ($) :";

            this.numFee.BackColor = bgInput;
            this.numFee.ForeColor = textMain;
            this.numFee.BorderStyle = BorderStyle.FixedSingle;
            this.numFee.DecimalPlaces = 2;
            this.numFee.Font = new Font("Segoe UI", 9F);
            this.numFee.Location = new Point(110, 25);
            this.numFee.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.numFee.Size = new Size(310, 23);

            this.lblGenres.AutoSize = true;
            this.lblGenres.Font = new Font("Segoe UI", 9F);
            this.lblGenres.ForeColor = textLabel;
            this.lblGenres.Location = new Point(15, 63);
            this.lblGenres.Text = "Genres :";

            this.txtGenres.BackColor = bgInput;
            this.txtGenres.ForeColor = textMain;
            this.txtGenres.BorderStyle = BorderStyle.FixedSingle;
            this.txtGenres.Font = new Font("Segoe UI", 9F);
            this.txtGenres.Location = new Point(110, 60);
            this.txtGenres.Size = new Size(310, 23);

            this.lblGenreHint.AutoSize = true;
            this.lblGenreHint.Font = new Font("Segoe UI", 8F, FontStyle.Italic);
            this.lblGenreHint.ForeColor = textHint;
            this.lblGenreHint.Location = new Point(110, 90);
            this.lblGenreHint.Text = "* Enter genres separated by commas (e.g. Rock, EDM)";

            // grpCrew
            this.grpCrew.Controls.Add(this.lblHoursHint);
            this.grpCrew.Controls.Add(this.numWeeklyHours);
            this.grpCrew.Controls.Add(this.lblWeeklyHours);
            this.grpCrew.Controls.Add(this.numHourlyRate);
            this.grpCrew.Controls.Add(this.lblHourlyRate);
            this.grpCrew.Controls.Add(this.cmbEmpType);
            this.grpCrew.Controls.Add(this.lblEmpType);
            this.grpCrew.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.grpCrew.ForeColor = Color.FromArgb(94, 234, 212);
            this.grpCrew.Location = new Point(20, 202);
            this.grpCrew.Name = "grpCrew";
            this.grpCrew.Size = new Size(440, 130);
            this.grpCrew.TabIndex = 10;
            this.grpCrew.TabStop = false;
            this.grpCrew.Text = "Crew Member Specific Details";

            this.lblEmpType.AutoSize = true;
            this.lblEmpType.Font = new Font("Segoe UI", 9F);
            this.lblEmpType.ForeColor = textLabel;
            this.lblEmpType.Location = new Point(15, 25);
            this.lblEmpType.Text = "Emp. Type :";

            this.cmbEmpType.BackColor = bgInput;
            this.cmbEmpType.ForeColor = textMain;
            this.cmbEmpType.FlatStyle = FlatStyle.Flat;
            this.cmbEmpType.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbEmpType.Font = new Font("Segoe UI", 9F);
            this.cmbEmpType.FormattingEnabled = true;
            this.cmbEmpType.Items.AddRange(new object[] { "FullTime", "PartTime" });
            this.cmbEmpType.Location = new Point(110, 22);
            this.cmbEmpType.Size = new Size(120, 24);
            this.cmbEmpType.SelectedIndexChanged += new System.EventHandler(this.CmbEmpType_SelectedIndexChanged);

            this.lblHourlyRate.AutoSize = true;
            this.lblHourlyRate.Font = new Font("Segoe UI", 9F);
            this.lblHourlyRate.ForeColor = textLabel;
            this.lblHourlyRate.Location = new Point(245, 25);
            this.lblHourlyRate.Text = "Rate ($/hr) :";

            this.numHourlyRate.BackColor = bgInput;
            this.numHourlyRate.ForeColor = textMain;
            this.numHourlyRate.BorderStyle = BorderStyle.FixedSingle;
            this.numHourlyRate.DecimalPlaces = 2;
            this.numHourlyRate.Font = new Font("Segoe UI", 9F);
            this.numHourlyRate.Location = new Point(325, 22);
            this.numHourlyRate.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            this.numHourlyRate.Size = new Size(95, 23);

            this.lblWeeklyHours.AutoSize = true;
            this.lblWeeklyHours.Font = new Font("Segoe UI", 9F);
            this.lblWeeklyHours.ForeColor = textLabel;
            this.lblWeeklyHours.Location = new Point(15, 60);
            this.lblWeeklyHours.Text = "Weekly Hours :";

            this.numWeeklyHours.BackColor = bgInput;
            this.numWeeklyHours.ForeColor = textMain;
            this.numWeeklyHours.BorderStyle = BorderStyle.FixedSingle;
            this.numWeeklyHours.Font = new Font("Segoe UI", 9F);
            this.numWeeklyHours.Location = new Point(110, 58);
            this.numWeeklyHours.Maximum = new decimal(new int[] { 40, 0, 0, 0 });
            this.numWeeklyHours.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numWeeklyHours.Size = new Size(120, 23);
            this.numWeeklyHours.Value = new decimal(new int[] { 35, 0, 0, 0 });

            this.lblHoursHint.AutoSize = true;
            this.lblHoursHint.Font = new Font("Segoe UI", 8F, FontStyle.Italic);
            this.lblHoursHint.ForeColor = textHint;
            this.lblHoursHint.Location = new Point(15, 95);
            this.lblHoursHint.Text = "* FullTime: 25-40 hrs/wk | PartTime: 1-24 hrs/wk";

            // grpVendor
            this.grpVendor.Controls.Add(this.lblCatHint);
            this.grpVendor.Controls.Add(this.txtCategories);
            this.grpVendor.Controls.Add(this.lblCategories);
            this.grpVendor.Controls.Add(this.txtStallName);
            this.grpVendor.Controls.Add(this.lblStallName);
            this.grpVendor.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.grpVendor.ForeColor = Color.FromArgb(251, 146, 60);
            this.grpVendor.Location = new Point(20, 202);
            this.grpVendor.Name = "grpVendor";
            this.grpVendor.Size = new Size(440, 130);
            this.grpVendor.TabIndex = 11;
            this.grpVendor.TabStop = false;
            this.grpVendor.Text = "Vendor Specific Details";

            this.lblStallName.AutoSize = true;
            this.lblStallName.Font = new Font("Segoe UI", 9F);
            this.lblStallName.ForeColor = textLabel;
            this.lblStallName.Location = new Point(15, 28);
            this.lblStallName.Text = "Stall Name :";

            this.txtStallName.BackColor = bgInput;
            this.txtStallName.ForeColor = textMain;
            this.txtStallName.BorderStyle = BorderStyle.FixedSingle;
            this.txtStallName.Font = new Font("Segoe UI", 9F);
            this.txtStallName.Location = new Point(110, 25);
            this.txtStallName.Size = new Size(310, 23);

            this.lblCategories.AutoSize = true;
            this.lblCategories.Font = new Font("Segoe UI", 9F);
            this.lblCategories.ForeColor = textLabel;
            this.lblCategories.Location = new Point(15, 63);
            this.lblCategories.Text = "Categories :";

            this.txtCategories.BackColor = bgInput;
            this.txtCategories.ForeColor = textMain;
            this.txtCategories.BorderStyle = BorderStyle.FixedSingle;
            this.txtCategories.Font = new Font("Segoe UI", 9F);
            this.txtCategories.Location = new Point(110, 60);
            this.txtCategories.Size = new Size(310, 23);

            this.lblCatHint.AutoSize = true;
            this.lblCatHint.Font = new Font("Segoe UI", 8F, FontStyle.Italic);
            this.lblCatHint.ForeColor = textHint;
            this.lblCatHint.Location = new Point(110, 90);
            this.lblCatHint.Text = "* Enter categories separated by commas (e.g. Food, Merch)";

            // btnSave
            this.btnSave.BackColor = Color.FromArgb(30, 53, 77);
            this.btnSave.FlatAppearance.BorderColor = Color.FromArgb(50, 84, 120);
            this.btnSave.FlatAppearance.BorderSize = 1;
            this.btnSave.FlatStyle = FlatStyle.Flat;
            this.btnSave.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnSave.ForeColor = Color.White;
            this.btnSave.Location = new Point(245, 352);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new Size(108, 35);
            this.btnSave.TabIndex = 12;
            this.btnSave.Text = "Save Record";
            this.btnSave.Cursor = Cursors.Hand;
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.BtnSave_Click);

            // btnCancel
            this.btnCancel.BackColor = Color.FromArgb(32, 34, 39);
            this.btnCancel.DialogResult = DialogResult.Cancel;
            this.btnCancel.FlatAppearance.BorderColor = Color.FromArgb(52, 56, 66);
            this.btnCancel.FlatAppearance.BorderSize = 1;
            this.btnCancel.FlatStyle = FlatStyle.Flat;
            this.btnCancel.Font = new Font("Segoe UI", 9.5F);
            this.btnCancel.ForeColor = textMain;
            this.btnCancel.Location = new Point(360, 352);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new Size(100, 35);
            this.btnCancel.TabIndex = 13;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.Cursor = Cursors.Hand;
            this.btnCancel.UseVisualStyleBackColor = false;

            // PersonDialog Form
            this.AcceptButton = this.btnSave;
            this.BackColor = bgDark;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new Size(484, 405);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.grpVendor);
            this.Controls.Add(this.grpCrew);
            this.Controls.Add(this.grpPerformer);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.txtTel);
            this.Controls.Add(this.lblTel);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.cmbRole);
            this.Controls.Add(this.lblRole);
            this.Controls.Add(this.lblTitle);
            this.ForeColor = textMain;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "PersonDialog";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Music Festival System - Participant Form";
            ((System.ComponentModel.ISupportInitialize)(this.numFee)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numHourlyRate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numWeeklyHours)).EndInit();
            this.grpPerformer.ResumeLayout(false);
            this.grpPerformer.PerformLayout();
            this.grpCrew.ResumeLayout(false);
            this.grpCrew.PerformLayout();
            this.grpVendor.ResumeLayout(false);
            this.grpVendor.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private Label lblTitle = null!;
        private Label lblRole = null!;
        private ComboBox cmbRole = null!;
        private Label lblName = null!;
        private TextBox txtName = null!;
        private Label lblTel = null!;
        private TextBox txtTel = null!;
        private Label lblEmail = null!;
        private TextBox txtEmail = null!;
        private GroupBox grpPerformer = null!;
        private Label lblFee = null!;
        private NumericUpDown numFee = null!;
        private Label lblGenres = null!;
        private TextBox txtGenres = null!;
        private Label lblGenreHint = null!;
        private GroupBox grpCrew = null!;
        private Label lblEmpType = null!;
        private ComboBox cmbEmpType = null!;
        private Label lblHourlyRate = null!;
        private NumericUpDown numHourlyRate = null!;
        private Label lblWeeklyHours = null!;
        private NumericUpDown numWeeklyHours = null!;
        private Label lblHoursHint = null!;
        private GroupBox grpVendor = null!;
        private Label lblStallName = null!;
        private TextBox txtStallName = null!;
        private Label lblCategories = null!;
        private TextBox txtCategories = null!;
        private Label lblCatHint = null!;
        private Button btnSave = null!;
        private Button btnCancel = null!;
    }
}
