using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using FestivalOperations.DataAccess;
using FestivalOperations.Models;
using FestivalOperations.Services;

namespace FestivalOperations.Views
{
    public partial class MainForm : Form
    {
        private readonly IPersonService _service;
        private List<Person> _currentRecords = new();
        private int _totalRecordsCount = 0;

        /// <summary>
        /// Default constructor for Visual Studio Designer support.
        /// </summary>
        public MainForm()
        {
            InitializeComponent();
            _service = null!;
        }

        /// <summary>
        /// Main constructor with service dependency injection.
        /// </summary>
        public MainForm(IPersonService service)
        {
            InitializeComponent();
            _service = service ?? throw new ArgumentNullException(nameof(service));
        }

        private void MainForm_Load(object? sender, EventArgs e)
        {
            if (_service == null) return;
            lblStatusDb.Click += (s, ev) => PromptDbPassword();
            cmbRoleFilter.SelectedIndex = 0; // "All roles"
            LoadRecords();
        }

        public void LoadRecords()
        {
            if (_service == null) return;

            try
            {
                var allRecords = _service.GetAllRecords();
                _totalRecordsCount = allRecords.Count;
                int performerCount = allRecords.Count(r => r.Role == "Performer");

                lblBadgeRecords.Text = $"{_totalRecordsCount} records";
                lblBadgePerformers.Text = $"{performerCount} performers";

                string selectedRole = cmbRoleFilter.SelectedItem?.ToString() ?? "All roles";
                string query = txtSearch.Text.Trim();

                IEnumerable<Person> filtered = allRecords;
                if (selectedRole != "All roles")
                {
                    filtered = filtered.Where(r => r.Role.Equals(selectedRole, StringComparison.OrdinalIgnoreCase));
                }
                if (!string.IsNullOrWhiteSpace(query))
                {
                    filtered = filtered.Where(r =>
                        r.Name.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                        r.Email.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                        r.Telephone.Contains(query, StringComparison.OrdinalIgnoreCase));
                }

                _currentRecords = filtered.ToList();
                PopulateGrid(_currentRecords);

                lblStatusDb.Text = "";
                lblStatusDb.ForeColor = Color.FromArgb(107, 114, 128);
            }
            catch (Exception ex)
            {
                lblStatusDb.Text = "MySQL Disconnected (Click to set password)";
                lblStatusDb.ForeColor = Color.FromArgb(248, 113, 113);

                var choice = MessageBox.Show(
                    $"Cannot connect to MySQL database!\n\n" +
                    $"Message: {ex.Message}\n\n" +
                    $"Current connection:\n{DbConnectionFactory.ConnectionString}\n\n" +
                    $"Would you like to enter your MySQL root password now?",
                    "MySQL Connection Error",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (choice == DialogResult.Yes)
                {
                    PromptDbPassword();
                }
            }
        }

        public void PromptDbPassword()
        {
            using var form = new Form
            {
                Width = 440,
                Height = 210,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = "Configure MySQL Password",
                StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.FromArgb(25, 27, 32),
                ForeColor = Color.White
            };

            var lbl = new Label
            {
                Left = 20,
                Top = 18,
                Width = 380,
                Height = 35,
                ForeColor = Color.FromArgb(203, 213, 225),
                Text = "Enter password for MySQL user 'root' on localhost:3306:"
            };
            var txt = new TextBox
            {
                Left = 20,
                Top = 58,
                Width = 380,
                UseSystemPasswordChar = true,
                BackColor = Color.FromArgb(17, 18, 21),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F)
            };
            var btnOk = new Button
            {
                Text = "Connect",
                Left = 210,
                Width = 90,
                Height = 32,
                Top = 110,
                DialogResult = DialogResult.OK,
                BackColor = Color.FromArgb(30, 53, 77),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            var btnCancel = new Button
            {
                Text = "Cancel",
                Left = 310,
                Width = 90,
                Height = 32,
                Top = 110,
                DialogResult = DialogResult.Cancel,
                BackColor = Color.FromArgb(52, 56, 66),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            form.Controls.AddRange(new Control[] { lbl, txt, btnOk, btnCancel });
            form.AcceptButton = btnOk;
            form.CancelButton = btnCancel;

            if (form.ShowDialog(this) == DialogResult.OK)
            {
                string pwd = txt.Text;
                DbConnectionFactory.ConnectionString =
                    $"Server=localhost;Port=3306;Database=FestivalDB;User ID=root;Password={pwd};AllowUserVariables=True;";
                LoadRecords();
            }
        }

        private void PopulateGrid(List<Person> records)
        {
            dgvRecords.Rows.Clear();
            foreach (var p in records)
            {
                string contactStacked = $"{p.Email}\n{p.Telephone}";

                string details = p switch
                {
                    Performer perf => $"${perf.Fee:N0} · {(perf.Genres.Count > 0 ? string.Join(", ", perf.Genres) : "No genres")}",
                    Crew crew => $"{(crew.EmploymentType == "FullTime" ? "Full-time" : "Part-time")} · ${crew.HourlyRate:N2}/hr · {crew.WeeklyHours}h",
                    Vendor v => v.StallName,
                    _ => ""
                };

                dgvRecords.Rows.Add(p.PersonID, p.Role, p.Name, contactStacked, details);
            }

            if (dgvRecords.Rows.Count > 0)
            {
                dgvRecords.Rows[0].Selected = true;
            }

            lblStatusCount.Text = $"Showing {records.Count} of {_totalRecordsCount} records";
        }

        private void DgvRecords_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            bool isSelected = (e.State & DataGridViewElementStates.Selected) == DataGridViewElementStates.Selected;
            Color cellBg = isSelected ? Color.FromArgb(14, 46, 86) : Color.FromArgb(22, 23, 26);

            // Custom paint Role pill badge
            if (e.ColumnIndex == colRole.Index && e.Value != null)
            {
                e.Handled = true;
                using (var bgBrush = new SolidBrush(cellBg))
                {
                    e.Graphics?.FillRectangle(bgBrush, e.CellBounds);
                }

                string role = e.Value.ToString() ?? "";
                Color pillBg;
                Color pillFg;
                if (role == "Performer")
                {
                    pillBg = Color.FromArgb(55, 41, 99);
                    pillFg = Color.FromArgb(196, 181, 253);
                }
                else if (role == "Crew")
                {
                    pillBg = Color.FromArgb(15, 61, 54);
                    pillFg = Color.FromArgb(94, 234, 212);
                }
                else
                {
                    pillBg = Color.FromArgb(82, 39, 20);
                    pillFg = Color.FromArgb(251, 146, 60);
                }

                if (e.Graphics != null)
                {
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    int pillW = Math.Min(92, e.CellBounds.Width - 16);
                    int pillH = 24;
                    int pillX = e.CellBounds.X + 10;
                    int pillY = e.CellBounds.Y + (e.CellBounds.Height - pillH) / 2;
                    Rectangle pillRect = new Rectangle(pillX, pillY, pillW, pillH);

                    using var path = CreateRoundedRect(pillRect, 12);
                    using var pillBrush = new SolidBrush(pillBg);
                    e.Graphics.FillPath(pillBrush, path);

                    using var pillFont = new Font("Segoe UI", 8.5F, FontStyle.Bold);
                    TextRenderer.DrawText(e.Graphics, role, pillFont, pillRect, pillFg,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                }

                DrawBottomGridLine(e);
            }
            // Custom paint bold white Name
            else if (e.ColumnIndex == colName.Index && e.Value != null)
            {
                e.Handled = true;
                using (var bgBrush = new SolidBrush(cellBg))
                {
                    e.Graphics?.FillRectangle(bgBrush, e.CellBounds);
                }

                if (e.Graphics != null)
                {
                    using var boldFont = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                    Rectangle textRect = new Rectangle(e.CellBounds.X + 10, e.CellBounds.Y, e.CellBounds.Width - 14, e.CellBounds.Height);
                    TextRenderer.DrawText(e.Graphics, e.Value.ToString(), boldFont, textRect, Color.White,
                        TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
                }

                DrawBottomGridLine(e);
            }
            // Custom paint stacked Contact (Email bright + Telephone muted)
            else if (e.ColumnIndex == colContact.Index && e.Value != null)
            {
                e.Handled = true;
                using (var bgBrush = new SolidBrush(cellBg))
                {
                    e.Graphics?.FillRectangle(bgBrush, e.CellBounds);
                }

                string[] parts = e.Value.ToString()!.Split('\n');
                string email = parts.Length > 0 ? parts[0] : "";
                string phone = parts.Length > 1 ? parts[1] : "";

                if (e.Graphics != null)
                {
                    Rectangle topRect = new Rectangle(e.CellBounds.X + 10, e.CellBounds.Y + 8, e.CellBounds.Width - 14, 19);
                    Rectangle botRect = new Rectangle(e.CellBounds.X + 10, e.CellBounds.Y + 27, e.CellBounds.Width - 14, 17);

                    using var emailFont = new Font("Segoe UI", 9.5F, FontStyle.Regular);
                    using var phoneFont = new Font("Segoe UI", 8.5F, FontStyle.Regular);

                    TextRenderer.DrawText(e.Graphics, email, emailFont, topRect, Color.FromArgb(229, 231, 235),
                        TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.EndEllipsis);
                    TextRenderer.DrawText(e.Graphics, phone, phoneFont, botRect, Color.FromArgb(139, 148, 158),
                        TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.EndEllipsis);
                }

                DrawBottomGridLine(e);
            }
        }

        private static void DrawBottomGridLine(DataGridViewCellPaintingEventArgs e)
        {
            if (e.Graphics == null) return;
            using var pen = new Pen(Color.FromArgb(38, 41, 48), 1);
            e.Graphics.DrawLine(pen, e.CellBounds.Left, e.CellBounds.Bottom - 1, e.CellBounds.Right, e.CellBounds.Bottom - 1);
        }

        private static GraphicsPath CreateRoundedRect(Rectangle bounds, int radius)
        {
            int d = radius * 2;
            var path = new GraphicsPath();
            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        private void PnlFooter_Paint(object? sender, PaintEventArgs e)
        {
            using var pen = new Pen(Color.FromArgb(38, 41, 48), 1);
            e.Graphics.DrawLine(pen, 0, 0, pnlFooter.Width, 0);
        }

        private int? GetSelectedPersonId()
        {
            if (dgvRecords.SelectedRows.Count == 0) return null;
            var cellValue = dgvRecords.SelectedRows[0].Cells["colId"].Value;
            if (cellValue != null && int.TryParse(cellValue.ToString(), out int id))
            {
                return id;
            }
            return null;
        }

        // -------------------------------------------------------------
        // Event Handlers
        // -------------------------------------------------------------

        private void BtnAddNew_Click(object? sender, EventArgs e)
        {
            ctxAddMenu.Show(btnAddNew, new Point(0, btnAddNew.Height + 2));
        }

        private void BtnAddPerformer_Click(object? sender, EventArgs e)
        {
            using var dlg = new PersonDialog(_service, "Performer");
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                LoadRecords();
            }
        }

        private void BtnAddCrew_Click(object? sender, EventArgs e)
        {
            using var dlg = new PersonDialog(_service, "Crew");
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                LoadRecords();
            }
        }

        private void BtnAddVendor_Click(object? sender, EventArgs e)
        {
            using var dlg = new PersonDialog(_service, "Vendor");
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                LoadRecords();
            }
        }

        private void BtnEdit_Click(object? sender, EventArgs e)
        {
            int? id = GetSelectedPersonId();
            if (id == null)
            {
                MessageBox.Show("Please select a record in the table to edit.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                var person = _service.GetRecordById(id.Value);
                if (person == null)
                {
                    MessageBox.Show($"Record #{id.Value} not found in database.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    LoadRecords();
                    return;
                }

                using var dlg = new PersonDialog(_service, person);
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    LoadRecords();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvRecords_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                BtnEdit_Click(sender, EventArgs.Empty);
            }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            int? id = GetSelectedPersonId();
            if (id == null)
            {
                MessageBox.Show("Please select a record in the table to delete.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                var person = _service.GetRecordById(id.Value);
                if (person == null)
                {
                    MessageBox.Show($"Record #{id.Value} not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    LoadRecords();
                    return;
                }

                var result = MessageBox.Show(
                    $"Are you sure you want to permanently delete record #{person.PersonID} ({person.Name} - {person.Role})?\n\nThis action will also remove all associated genres/categories.",
                    "Confirm Deletion",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {
                    var (ok, msg) = _service.DeleteRecord(person.PersonID);
                    if (ok)
                    {
                        MessageBox.Show(msg, "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadRecords();
                    }
                    else
                    {
                        MessageBox.Show(msg, "Delete Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRefresh_Click(object? sender, EventArgs e)
        {
            txtSearch.Clear();
            cmbRoleFilter.SelectedIndex = 0;
            LoadRecords();
        }

        private void CmbRoleFilter_SelectedIndexChanged(object? sender, EventArgs e)
        {
            LoadRecords();
        }

        private void TxtSearch_TextChanged(object? sender, EventArgs e)
        {
            LoadRecords();
        }

        private void TxtSearch_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                LoadRecords();
            }
        }

        private void BtnReport_Click(object? sender, EventArgs e)
        {
            try
            {
                var (fees, payroll, total) = _service.GetFestivalCostReport();
                string reportMsg =
                    $"===========================================\n" +
                    $"   FESTIVAL FINANCIAL & STAFFING REPORT\n" +
                    $"===========================================\n\n" +
                    $"Total Personnel Registered : {total} people\n" +
                    $"Total Performer Fees       : {fees:C}\n" +
                    $"Estimated Weekly Crew Pay  : {payroll:C}\n" +
                    $"-------------------------------------------\n" +
                    $"Estimated 1-Week Operation : {(fees + payroll):C}\n\n" +
                    $"Database Engine: MySQL (FestivalDB)";

                MessageBox.Show(reportMsg, "Festival Cost Report", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Report error: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnExportCsv_Click(object? sender, EventArgs e)
        {
            try
            {
                var records = _service.GetAllRecords();
                if (records.Count == 0)
                {
                    MessageBox.Show("No records available to export.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                using var sfd = new SaveFileDialog();
                sfd.Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*";
                sfd.FileName = "festival_export.csv";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using var writer = new StreamWriter(sfd.FileName);
                        writer.WriteLine("PersonID,Role,Name,Telephone,Email,SpecificDetails");
                        foreach (var p in records)
                        {
                            string details = p switch
                            {
                                Performer perf => $"Fee: {perf.Fee} | Genres: {string.Join(";", perf.Genres)}",
                                Crew crew => $"Type: {crew.EmploymentType} | Rate: {crew.HourlyRate} | Hours: {crew.WeeklyHours}",
                                Vendor v => $"Stall: {v.StallName} | Categories: {string.Join(";", v.Categories)}",
                                _ => ""
                            };
                            writer.WriteLine($"{p.PersonID},\"{p.Role}\",\"{p.Name}\",\"{p.Telephone}\",\"{p.Email}\",\"{details}\"");
                        }
                        MessageBox.Show($"Exported {records.Count} records successfully to:\n{sfd.FileName}", "CSV Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Failed to export CSV: {ex.Message}", "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Export error: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
