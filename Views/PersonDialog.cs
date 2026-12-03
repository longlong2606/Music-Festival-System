using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using FestivalOperations.Models;
using FestivalOperations.Services;

namespace FestivalOperations.Views
{
    public partial class PersonDialog : Form
    {
        private readonly IPersonService _service;
        private readonly Person? _existingPerson;
        private readonly bool _isEditMode;

        public PersonDialog(IPersonService service, string defaultRole = "Performer")
        {
            InitializeComponent();
            _service = service ?? throw new ArgumentNullException(nameof(service));
            _isEditMode = false;
            _existingPerson = null;

            lblTitle.Text = "Register New Participant";
            cmbRole.SelectedItem = defaultRole;
            cmbEmpType.SelectedIndex = 0;
            UpdateRolePanels();
        }

        public PersonDialog(IPersonService service, Person personToEdit)
        {
            InitializeComponent();
            _service = service ?? throw new ArgumentNullException(nameof(service));
            _existingPerson = personToEdit ?? throw new ArgumentNullException(nameof(personToEdit));
            _isEditMode = true;

            lblTitle.Text = $"Edit Record #{personToEdit.PersonID} ({personToEdit.Role})";
            btnSave.Text = "Update Record";

            // Populate common fields
            cmbRole.SelectedItem = personToEdit.Role;
            cmbRole.Enabled = false; // Role is immutable
            txtName.Text = personToEdit.Name;
            txtTel.Text = personToEdit.Telephone;
            txtEmail.Text = personToEdit.Email;

            // Populate role-specific fields
            if (personToEdit is Performer perf)
            {
                numFee.Value = Math.Max(numFee.Minimum, Math.Min(numFee.Maximum, perf.Fee));
                txtGenres.Text = string.Join(", ", perf.Genres);
            }
            else if (personToEdit is Crew crew)
            {
                cmbEmpType.SelectedItem = crew.EmploymentType;
                numHourlyRate.Value = Math.Max(numHourlyRate.Minimum, Math.Min(numHourlyRate.Maximum, crew.HourlyRate));
                AdjustHoursRange(crew.EmploymentType);
                numWeeklyHours.Value = Math.Max(numWeeklyHours.Minimum, Math.Min(numWeeklyHours.Maximum, crew.WeeklyHours));
            }
            else if (personToEdit is Vendor vendor)
            {
                txtStallName.Text = vendor.StallName;
                txtCategories.Text = string.Join(", ", vendor.Categories);
            }

            UpdateRolePanels();
        }

        private void CmbRole_SelectedIndexChanged(object? sender, EventArgs e)
        {
            UpdateRolePanels();
        }

        private void CmbEmpType_SelectedIndexChanged(object? sender, EventArgs e)
        {
            string type = cmbEmpType.SelectedItem?.ToString() ?? "FullTime";
            AdjustHoursRange(type);
        }

        private void AdjustHoursRange(string type)
        {
            if (type == "FullTime")
            {
                numWeeklyHours.Minimum = 25;
                numWeeklyHours.Maximum = 40;
                if (numWeeklyHours.Value < 25) numWeeklyHours.Value = 25;
                if (numWeeklyHours.Value > 40) numWeeklyHours.Value = 40;
                lblHoursHint.Text = "* FullTime: 25 - 40 hours per week";
            }
            else // PartTime
            {
                numWeeklyHours.Minimum = 1;
                numWeeklyHours.Maximum = 24;
                if (numWeeklyHours.Value < 1) numWeeklyHours.Value = 1;
                if (numWeeklyHours.Value > 24) numWeeklyHours.Value = 20;
                lblHoursHint.Text = "* PartTime: 1 - 24 hours per week";
            }
        }

        private void UpdateRolePanels()
        {
            string role = cmbRole.SelectedItem?.ToString() ?? "Performer";
            grpPerformer.Visible = (role == "Performer");
            grpCrew.Visible = (role == "Crew");
            grpVendor.Visible = (role == "Vendor");
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string tel = txtTel.Text.Trim();
            string email = txtEmail.Text.Trim();
            string role = cmbRole.SelectedItem?.ToString() ?? "Performer";

            // Basic common validation
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Please enter a valid Name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(tel))
            {
                MessageBox.Show("Please enter a contact Telephone.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTel.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(email) || !email.Contains("@") || !email.Contains("."))
            {
                MessageBox.Show("Please enter a valid Email address containing '@' and a domain.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return;
            }

            try
            {
                if (_isEditMode && _existingPerson != null)
                {
                    ExecuteUpdate(name, tel, email);
                }
                else
                {
                    ExecuteCreate(role, name, tel, email);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Database Connection Error:\n\n{ex.Message}\n\nPlease verify that your MySQL server is running and your root password is correct.",
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void ExecuteCreate(string role, string name, string tel, string email)
        {
            switch (role)
            {
                case "Performer":
                    var genres = txtGenres.Text.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();
                    if (genres.Count == 0)
                    {
                        MessageBox.Show("Please enter at least one genre for the performer.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtGenres.Focus();
                        return;
                    }

                    var perf = new Performer(0, name, tel, email, numFee.Value, genres);
                    var (pOk, pMsg, _) = _service.AddPerformer(perf);
                    if (pOk)
                    {
                        MessageBox.Show(pMsg, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        DialogResult = DialogResult.OK;
                        Close();
                    }
                    else
                    {
                        MessageBox.Show(pMsg, "Failed to Add Performer", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    break;

                case "Crew":
                    string empType = cmbEmpType.SelectedItem?.ToString() ?? "FullTime";
                    int hours = (int)numWeeklyHours.Value;
                    decimal rate = numHourlyRate.Value;
                    if (rate <= 0)
                    {
                        MessageBox.Show("Hourly rate must be greater than 0.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        numHourlyRate.Focus();
                        return;
                    }

                    var crew = new Crew(0, name, tel, email, rate, empType, hours);
                    var (cOk, cMsg, _) = _service.AddCrew(crew);
                    if (cOk)
                    {
                        MessageBox.Show(cMsg, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        DialogResult = DialogResult.OK;
                        Close();
                    }
                    else
                    {
                        MessageBox.Show(cMsg, "Failed to Add Crew", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    break;

                case "Vendor":
                    string stall = txtStallName.Text.Trim();
                    if (string.IsNullOrWhiteSpace(stall))
                    {
                        MessageBox.Show("Stall/Business name cannot be empty.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtStallName.Focus();
                        return;
                    }
                    var cats = txtCategories.Text.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();
                    if (cats.Count == 0)
                    {
                        MessageBox.Show("Please enter at least one product category for the vendor.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtCategories.Focus();
                        return;
                    }

                    var vendor = new Vendor(0, name, tel, email, stall, cats);
                    var (vOk, vMsg, _) = _service.AddVendor(vendor);
                    if (vOk)
                    {
                        MessageBox.Show(vMsg, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        DialogResult = DialogResult.OK;
                        Close();
                    }
                    else
                    {
                        MessageBox.Show(vMsg, "Failed to Add Vendor", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    break;
            }
        }

        private void ExecuteUpdate(string name, string tel, string email)
        {
            if (_existingPerson is Performer perf)
            {
                perf.Name = name;
                perf.Telephone = tel;
                perf.Email = email;
                perf.Fee = numFee.Value;

                var genres = txtGenres.Text.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();
                if (genres.Count > 0)
                {
                    perf.Genres = genres;
                }

                var (ok, msg) = _service.UpdatePerformer(perf);
                if (ok)
                {
                    MessageBox.Show(msg, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    MessageBox.Show(msg, "Update Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else if (_existingPerson is Crew crew)
            {
                crew.Name = name;
                crew.Telephone = tel;
                crew.Email = email;
                crew.HourlyRate = numHourlyRate.Value;
                string empType = cmbEmpType.SelectedItem?.ToString() ?? "FullTime";
                crew.SetEmploymentDetails(empType, (int)numWeeklyHours.Value);

                var (ok, msg) = _service.UpdateCrew(crew);
                if (ok)
                {
                    MessageBox.Show(msg, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    MessageBox.Show(msg, "Update Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else if (_existingPerson is Vendor vendor)
            {
                vendor.Name = name;
                vendor.Telephone = tel;
                vendor.Email = email;
                vendor.StallName = txtStallName.Text.Trim();

                var cats = txtCategories.Text.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();
                if (cats.Count > 0)
                {
                    vendor.Categories = cats;
                }

                var (ok, msg) = _service.UpdateVendor(vendor);
                if (ok)
                {
                    MessageBox.Show(msg, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    MessageBox.Show(msg, "Update Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
