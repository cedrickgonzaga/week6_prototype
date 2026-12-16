
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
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
    private Button btnExport;

    private ListBox lstQueue;
    private Label lblStatus;
    private Label lblVersion;

    private bool isLoadingCourse = false;

    private string SettingsFolder =>
        Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.ApplicationData
            ),
            "StudentQueueManager"
        );

    private string LastCourseFile =>
        Path.Combine(SettingsFolder, "last-course.txt");

    public MainForm(string username)
    {
        Name = "frmQueueManager";
        Text = "Student Queue Manager - Welcome " + username;
        Size = new Size(650, 600);
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(550, 500);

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

        btnAdd = new Button
        {
            Name = "btnAdd",
            Text = "Add Student",
            Location = new Point(30, 175),
            Size = new Size(150, 40),
            TabIndex = 3
        };

        btnUpdate = new Button
        {
            Name = "btnUpdate",
            Text = "Update Student",
            Location = new Point(195, 175),
            Size = new Size(150, 40),
            TabIndex = 4
        };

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

        btnExport = new Button
        {
            Name = "btnExport",
            Text = "Export to CSV",
            Location = new Point(225, 465),
            Size = new Size(150, 40),
            Anchor = AnchorStyles.Bottom |
                     AnchorStyles.Left,
            TabIndex = 7
        };

        lblStatus = new Label
        {
            Name = "lblStatus",
            Text = "Ready. Connecting to database...",
            Location = new Point(30, 525),
            AutoSize = true,
            Anchor = AnchorStyles.Bottom |
                     AnchorStyles.Left
        };

        // APPLICATION VERSION
        lblVersion = new Label
        {
            Name = "lblVersion",
            Text = "Version: " +
                   System.Windows.Forms.Application.ProductVersion,
            Location = new Point(30, 550),
            AutoSize = true,
            ForeColor = Color.Gray,
            Anchor = AnchorStyles.Bottom |
                     AnchorStyles.Left
        };

        AppLogger.Log("INFO", "Main application opened by user: " + username);

        LoadLastSelectedCourse();

        btnAdd.Click += btnAdd_Click;
        btnUpdate.Click += btnUpdate_Click;
        btnRemove.Click += btnRemove_Click;
        btnExport.Click += btnExport_Click;

        cmbCourse.SelectedIndexChanged +=
            cmbCourse_SelectedIndexChanged;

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
        Controls.Add(btnExport);
        Controls.Add(lblStatus);
        Controls.Add(lblVersion);

        AcceptButton = btnAdd;

        lstQueue.SelectedIndexChanged +=
            lstQueue_SelectedIndexChanged;

        LoadStudents();
    }

    // LOAD LAST SELECTED COURSE
    private void LoadLastSelectedCourse()
    {
        isLoadingCourse = true;

        try
        {
            if (File.Exists(LastCourseFile))
            {
                string savedCourse =
                    File.ReadAllText(LastCourseFile).Trim();

                int courseIndex =
                    cmbCourse.Items.IndexOf(savedCourse);

                if (courseIndex >= 0)
                {
                    cmbCourse.SelectedIndex = courseIndex;
                }
            }
        }
        catch (UnauthorizedAccessException)
        {
            AppLogger.Log("ERROR", "Permission denied while reading saved course setting.");

            MessageBox.Show(
                "The application does not have permission to read the saved course setting.",
                "Settings Access Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );
        }
        catch (IOException ex)
        {
            AppLogger.Log("ERROR", "Failed to read saved course setting: " + ex.Message);

            MessageBox.Show(
                "The saved course setting could not be read.",
                "Settings Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );
        }
        finally
        {
            isLoadingCourse = false;
        }
    }

    // SAVE LAST SELECTED COURSE
    private void SaveLastSelectedCourse()
    {
        if (cmbCourse.SelectedItem == null)
            return;

        try
        {
            Directory.CreateDirectory(SettingsFolder);

            File.WriteAllText(
                LastCourseFile,
                cmbCourse.SelectedItem.ToString()!
            );

            AppLogger.Log("INFO", "Course setting saved successfully.");
        }
        catch (UnauthorizedAccessException)
        {
            AppLogger.Log("ERROR", "Permission denied while saving course setting.");

            MessageBox.Show(
                "The application does not have permission to save the course setting.",
                "Settings Access Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );
        }
        catch (IOException ex)
        {
            AppLogger.Log("ERROR", "Failed to save course setting: " + ex.Message);

            MessageBox.Show(
                "The course setting could not be saved.",
                "Settings Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );
        }
    }

    // COURSE SELECTION EVENT
    private void cmbCourse_SelectedIndexChanged(
        object? sender,
        EventArgs e
    )
    {
        if (!isLoadingCourse)
        {
            SaveLastSelectedCourse();
        }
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
                students.Rows.Count +
                " student(s) loaded from database.";

            AppLogger.Log("INFO", "Student records loaded successfully.");
        }
        catch (Exception ex)
        {
            AppLogger.Log("ERROR", "Failed to load student records: " + ex.Message);

            MessageBox.Show(
                "The student records could not be loaded. Please check the database connection.",
                "Database Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );

            lblStatus.Text = "Database connection failed.";
        }
    }

    // LOAD SELECTED STUDENT INFORMATION
    private void lstQueue_SelectedIndexChanged(
        object? sender,
        EventArgs e
    )
    {
        if (lstQueue.SelectedItem is DataRowView selectedStudent)
        {
            txtName.Text =
                selectedStudent["FullName"].ToString();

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

            AppLogger.Log("INFO", "Student record added successfully.");

            LoadStudents();

            txtName.Clear();
            numYear.Value = 1;

            lblStatus.Text =
                studentName + " successfully added to database.";
        }
        catch (Exception ex)
        {
            AppLogger.Log("ERROR", "Failed to add student record: " + ex.Message);

            MessageBox.Show(
                "The student record could not be added.",
                "Database Error",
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

            AppLogger.Log("INFO", "Student record updated successfully.");

            LoadStudents();

            lblStatus.Text =
                studentName + " successfully updated.";
        }
        catch (Exception ex)
        {
            AppLogger.Log("ERROR", "Failed to update student record: " + ex.Message);

            MessageBox.Show(
                "The student record could not be updated.",
                "Database Error",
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

            AppLogger.Log("INFO", "Student record deleted successfully.");

            LoadStudents();

            txtName.Clear();

            lblStatus.Text =
                studentName + " successfully removed from database.";
        }
        catch (Exception ex)
        {
            AppLogger.Log("ERROR", "Failed to delete student record: " + ex.Message);

            MessageBox.Show(
                "The student record could not be removed.",
                "Database Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
    }

    // EXPORT DATABASE RECORDS TO CSV
    private void btnExport_Click(object? sender, EventArgs e)
    {
        using (SaveFileDialog saveDialog = new SaveFileDialog())
        {
            saveDialog.Title = "Export Student Records";
            saveDialog.Filter = "CSV files (*.csv)|*.csv";
            saveDialog.FileName = "StudentRecords.csv";
            saveDialog.DefaultExt = "csv";
            saveDialog.AddExtension = true;

            if (saveDialog.ShowDialog() != DialogResult.OK)
            {
                lblStatus.Text = "CSV export cancelled.";
                return;
            }

            try
            {
                DataTable students = db.GetAllStudents();

                StringBuilder csv = new StringBuilder();

                csv.AppendLine(
                    "StudentId,FullName,Course,YearLevel"
                );

                foreach (DataRow student in students.Rows)
                {
                    string studentId =
                        student["StudentId"].ToString() ?? "";

                    string fullName =
                        student["FullName"].ToString() ?? "";

                    string course =
                        student["Course"].ToString() ?? "";

                    string yearLevel =
                        student["YearLevel"].ToString() ?? "";

                    csv.AppendLine(
                        studentId + "," +
                        EscapeCsv(fullName) + "," +
                        EscapeCsv(course) + "," +
                        yearLevel
                    );
                }

                File.WriteAllText(
                    saveDialog.FileName,
                    csv.ToString(),
                    Encoding.UTF8
                );

                AppLogger.Log("INFO", "Student CSV export completed successfully.");

                lblStatus.Text =
                    students.Rows.Count +
                    " student record(s) exported successfully.";

                MessageBox.Show(
                    "CSV export completed successfully!\n\nSaved to:\n" +
                    saveDialog.FileName,
                    "Export Successful",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (UnauthorizedAccessException)
            {
                AppLogger.Log("ERROR", "Permission denied during CSV export.");

                MessageBox.Show(
                    "The application does not have permission to save the CSV file.",
                    "Export Permission Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                lblStatus.Text = "CSV export failed: access denied.";
            }
            catch (IOException ex)
            {
                AppLogger.Log("ERROR", "CSV export failed: " + ex.Message);

                MessageBox.Show(
                    "The CSV file could not be saved. Check whether the file is already open.",
                    "Export Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                lblStatus.Text = "CSV export failed.";
            }
            catch (Exception ex)
            {
                AppLogger.Log("ERROR", "Unexpected CSV export error: " + ex.Message);

                MessageBox.Show(
                    "An unexpected error occurred during CSV export:\n\n" +
                    ex.Message,
                    "Export Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                lblStatus.Text = "CSV export failed.";
            }
        }
    }

    // ESCAPE CSV TEXT FIELDS
    private string EscapeCsv(string value)
    {
        return "\"" + value.Replace("\"", "\"\"") + "\"";
    }
}
