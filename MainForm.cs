
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace Week3_Prototype;

public class MainForm : Form
{
    private readonly DatabaseHelper db = new DatabaseHelper();

    private Label lblName;
    private TextBox txtName;

    private Label lblCourse;
    private ComboBox cmbCourse;

    private Label lblYear;
    private NumericUpDown numYear;

    private Button btnAdd;
    private Button btnUpdate;
    private Button btnRemove;

    private ListBox lstQueue;
    private Label lblStatus;

    public MainForm(string username)
    {
        // FORM SETTINGS
        Name = "frmQueueManager";
        Text = "Student Queue Manager - Welcome " + username;
        Size = new Size(650, 600);
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(550, 500);

        // STUDENT NAME
        lblName = new Label
        {
            Text = "Student Name:",
            Location = new Point(30, 25),
            AutoSize = true
        };

        txtName = new TextBox
        {
            Name = "txtName",
            Location = new Point(30, 50),
            Size = new Size(550, 30),
            Anchor = AnchorStyles.Top |
                     AnchorStyles.Left |
                     AnchorStyles.Right,
            MaxLength = 100,
            TabIndex = 0
        };

        // COURSE
        lblCourse = new Label
        {
            Text = "Course:",
            Location = new Point(30, 95),
            AutoSize = true
        };

        cmbCourse = new ComboBox
        {
            Name = "cmbCourse",
            Location = new Point(30, 120),
            Size = new Size(250, 30),
            DropDownStyle = ComboBoxStyle.DropDownList,
            TabIndex = 1
        };

        cmbCourse.Items.AddRange(new object[]
        {
            "BSIT",
            "BSCS",
            "BSEMC",
            "BSIS"
        });

        cmbCourse.SelectedIndex = 0;

        // YEAR LEVEL
        lblYear = new Label
        {
            Text = "Year Level:",
            Location = new Point(320, 95),
            AutoSize = true
        };

        numYear = new NumericUpDown
        {
            Name = "numYear",
            Location = new Point(320, 120),
            Size = new Size(100, 30),
            Minimum = 1,
            Maximum = 4,
            Value = 1,
            TabIndex = 2
        };

        // ADD BUTTON
        btnAdd = new Button
        {
            Name = "btnAdd",
            Text = "Add Student",
            Location = new Point(30, 175),
            Size = new Size(150, 40),
            TabIndex = 3
        };

        // UPDATE BUTTON
        btnUpdate = new Button
        {
            Name = "btnUpdate",
            Text = "Update Student",
            Location = new Point(195, 175),
            Size = new Size(150, 40),
            TabIndex = 4
        };

        // STUDENT LIST
        lstQueue = new ListBox
        {
            Name = "lstQueue",
            Location = new Point(30, 240),
            Size = new Size(550, 210),
            Anchor = AnchorStyles.Top |
                     AnchorStyles.Bottom |
                     AnchorStyles.Left |
                     AnchorStyles.Right,
            TabIndex = 5
        };

        // REMOVE BUTTON
        btnRemove = new Button
        {
            Name = "btnRemove",
            Text = "Remove Selected",
            Location = new Point(30, 465),
            Size = new Size(180, 40),
            Anchor = AnchorStyles.Bottom |
                     AnchorStyles.Left,
            TabIndex = 6
        };

        // STATUS LABEL
        lblStatus = new Label
        {
            Name = "lblStatus",
            Text = "Ready. Connecting to database...",
            Location = new Point(30, 525),
            AutoSize = true,
            Anchor = AnchorStyles.Bottom |
                     AnchorStyles.Left
        };

        // BUTTON EVENTS
        btnAdd.Click += btnAdd_Click;
        btnUpdate.Click += btnUpdate_Click;
        btnRemove.Click += btnRemove_Click;

        // ADD CONTROLS TO FORM
        Controls.Add(lblName);
        Controls.Add(txtName);

        Controls.Add(lblCourse);
        Controls.Add(cmbCourse);

        Controls.Add(lblYear);
        Controls.Add(numYear);

        Controls.Add(btnAdd);
        Controls.Add(btnUpdate);

        Controls.Add(lstQueue);
        Controls.Add(btnRemove);

        Controls.Add(lblStatus);

        AcceptButton = btnAdd;

        // SELECTION EVENT
        lstQueue.SelectedIndexChanged += lstQueue_SelectedIndexChanged;

        // LOAD DATABASE RECORDS
        LoadStudents();
    }

    // READ: LOAD STUDENTS FROM DATABASE
    private void LoadStudents()
    {
        try
        {
            lstQueue.DataSource = null;

            DataTable students = db.GetAllStudents();

            lstQueue.DataSource = students;
            lstQueue.DisplayMember = "FullName";
            lstQueue.ValueMember = "StudentId";

            lblStatus.Text =
                students.Rows.Count + " student(s) loaded from database.";
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "FULL DATABASE ERROR:\n\n" + ex.ToString(),
                "Database Diagnostic",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );

            lblStatus.Text = "Database connection failed.";
        }
    }

    // LOAD SELECTED STUDENT INFORMATION
    private void lstQueue_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (lstQueue.SelectedItem is DataRowView selectedStudent)
        {
            txtName.Text = selectedStudent["FullName"].ToString();

            cmbCourse.SelectedItem =
                selectedStudent["Course"].ToString();

            numYear.Value =
                Convert.ToDecimal(selectedStudent["YearLevel"]);
        }
    }

    // CREATE: ADD STUDENT
    private void btnAdd_Click(object? sender, EventArgs e)
    {
        string studentName = txtName.Text.Trim();

        if (string.IsNullOrWhiteSpace(studentName))
        {
            MessageBox.Show(
                "Please enter a student name.",
                "Invalid Input",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );

            txtName.Focus();
            return;
        }

        if (cmbCourse.SelectedItem == null)
        {
            MessageBox.Show("Please select a course.");
            return;
        }

        string course = cmbCourse.SelectedItem.ToString()!;
        int yearLevel = (int)numYear.Value;

        try
        {
            db.AddStudent(studentName, course, yearLevel);

            LoadStudents();

            txtName.Clear();
            cmbCourse.SelectedIndex = 0;
            numYear.Value = 1;

            lblStatus.Text =
                studentName + " successfully added to database.";
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "FULL DATABASE ERROR:\n\n" + ex.ToString(),
                "Database Diagnostic",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
    }

    // UPDATE: MODIFY SELECTED STUDENT
    private void btnUpdate_Click(object? sender, EventArgs e)
    {
        if (lstQueue.SelectedItem is not DataRowView selectedStudent)
        {
            MessageBox.Show(
                "Please select a student to update.",
                "No Selection",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            return;
        }

        string studentName = txtName.Text.Trim();

        if (string.IsNullOrWhiteSpace(studentName))
        {
            MessageBox.Show("Student name cannot be empty.");
            txtName.Focus();
            return;
        }

        if (cmbCourse.SelectedItem == null)
        {
            MessageBox.Show("Please select a course.");
            return;
        }

        int studentId = Convert.ToInt32(
            selectedStudent["StudentId"]
        );

        string course = cmbCourse.SelectedItem.ToString()!;
        int yearLevel = (int)numYear.Value;

        try
        {
            db.UpdateStudent(
                studentId,
                studentName,
                course,
                yearLevel
            );

            LoadStudents();

            lblStatus.Text =
                studentName + " successfully updated.";
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "FULL DATABASE ERROR:\n\n" + ex.ToString(),
                "Database Diagnostic",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
    }

    // DELETE: REMOVE STUDENT
    private void btnRemove_Click(object? sender, EventArgs e)
    {
        if (lstQueue.SelectedItem is not DataRowView selectedStudent)
        {
            MessageBox.Show(
                "Please select a student to remove.",
                "No Selection",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            return;
        }

        int studentId = Convert.ToInt32(
            selectedStudent["StudentId"]
        );

        string studentName =
            selectedStudent["FullName"].ToString()!;

        DialogResult result = MessageBox.Show(
            "Are you sure you want to remove " +
            studentName + "?",
            "Confirm Removal",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        );

        if (result != DialogResult.Yes)
        {
            lblStatus.Text = "Removal cancelled.";
            return;
        }

        try
        {
            db.DeleteStudent(studentId);

            LoadStudents();

            txtName.Clear();

            lblStatus.Text =
                studentName + " successfully removed from database.";
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "FULL DATABASE ERROR:\n\n" + ex.ToString(),
                "Database Diagnostic",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
    }
}
