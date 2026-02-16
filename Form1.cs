using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace WorkOut
{
    public partial class Form1 : Form
    {
        private List<Exercise> exercises = new List<Exercise>();

        public Form1()
        {
            InitializeComponent();
            InitializeIntensityComboBox();
            InitializeStatusComboBox();
        }

        private void InitializeIntensityComboBox()
        {
            cmbIntensity.Items.AddRange(new object[] { "Low", "Medium", "High" });
            cmbIntensity.SelectedIndex = 0;
        }

        private void InitializeStatusComboBox()
        {
            cmbStatus.Items.AddRange(new object[] { "Pending", "In Progress", "Completed" });
            cmbStatus.SelectedIndex = 0;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // Validate input
            if (string.IsNullOrWhiteSpace(txtExerciseID.Text))
            {
                MessageBox.Show("Please enter Exercise ID.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtExerciseName.Text))
            {
                MessageBox.Show("Please enter Exercise Name.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Create new exercise
            Exercise newExercise = new Exercise(
                txtExerciseID.Text.Trim(),
                txtExerciseName.Text.Trim(),
                cmbIntensity.SelectedItem.ToString(),
                cmbStatus.SelectedItem.ToString()
            );

            // Add to list
            exercises.Add(newExercise);

            // Add to ListBox
            lstExercises.Items.Add(newExercise.ToString());

            // Show success message
            MessageBox.Show("Exercise added successfully!", "Success", 
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Clear input fields
            ClearInputFields();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearInputFields();
            MessageBox.Show("All fields cleared.", "Clear", 
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to exit?", 
                "Exit Confirmation", 
                MessageBoxButtons.YesNo, 
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void ClearInputFields()
        {
            txtExerciseID.Clear();
            txtExerciseName.Clear();
            cmbIntensity.SelectedIndex = 0;
            cmbStatus.SelectedIndex = 0;
            txtExerciseID.Focus();
        }

        // Button hover effects for better UX
        private void btnAdd_MouseEnter(object sender, EventArgs e)
        {
            btnAdd.BackColor = System.Drawing.Color.FromArgb(39, 174, 96);
        }

        private void btnAdd_MouseLeave(object sender, EventArgs e)
        {
            btnAdd.BackColor = System.Drawing.Color.FromArgb(46, 204, 113);
        }

        private void btnClear_MouseEnter(object sender, EventArgs e)
        {
            btnClear.BackColor = System.Drawing.Color.FromArgb(243, 156, 18);
        }

        private void btnClear_MouseLeave(object sender, EventArgs e)
        {
            btnClear.BackColor = System.Drawing.Color.FromArgb(241, 196, 15);
        }

        private void btnExit_MouseEnter(object sender, EventArgs e)
        {
            btnExit.BackColor = System.Drawing.Color.FromArgb(192, 57, 43);
        }

        private void btnExit_MouseLeave(object sender, EventArgs e)
        {
            btnExit.BackColor = System.Drawing.Color.FromArgb(231, 76, 60);
        }
    }
}
