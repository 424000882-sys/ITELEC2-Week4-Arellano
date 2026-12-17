using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Week4_CRUD;

public partial class Form1 : Form
{
    private readonly StudentRepository _repository = new(
        "Server=(localdb)\\MSSQLLocalDB;Database=ITELEC2_Week4_Test;Trusted_Connection=True;TrustServerCertificate=True;");

    private TextBox txtId = null!;
    private TextBox txtFullName = null!;
    private TextBox txtCourse = null!;
    private TextBox txtYearLevel = null!;
    private Button btnAdd = null!;
    private Button btnUpdate = null!;
    private Button btnDelete = null!;
    private Button btnClear = null!;
    private Button btnRefresh = null!;
    private DataGridView dgvStudents = null!;
    private Label lblStatus = null!;

    public Form1()
    {
        InitializeComponent();
        BuildInterface();
        LoadStudents();
    }

    private void BuildInterface()
    {
        Text = "Student CRUD Manager";
        Size = new Size(700, 460);
        MinimumSize = new Size(620, 400);
        StartPosition = FormStartPosition.CenterScreen;

        var lblId = new Label { Text = "Student ID:", Location = new Point(20, 22), AutoSize = true };
        txtId = new TextBox { Name = "txtId", Location = new Point(100, 19), Size = new Size(80, 25), ReadOnly = true };

        var lblFullName = new Label { Text = "Full Name:", Location = new Point(20, 56), AutoSize = true };
        txtFullName = new TextBox { Name = "txtFullName", Location = new Point(100, 53), Size = new Size(250, 25), TabIndex = 0 };

        var lblCourse = new Label { Text = "Course:", Location = new Point(370, 56), AutoSize = true };
        txtCourse = new TextBox { Name = "txtCourse", Location = new Point(425, 53), Size = new Size(90, 25), TabIndex = 1 };

        var lblYear = new Label { Text = "Year (1-4):", Location = new Point(530, 56), AutoSize = true };
        txtYearLevel = new TextBox { Name = "txtYearLevel", Location = new Point(600, 53), Size = new Size(60, 25), TabIndex = 2 };

        btnAdd = new Button { Name = "btnAdd", Text = "Add", Location = new Point(20, 92), Size = new Size(100, 30), TabIndex = 3 };
        btnAdd.Click += btnAdd_Click;

        btnUpdate = new Button { Name = "btnUpdate", Text = "Update", Location = new Point(130, 92), Size = new Size(100, 30), TabIndex = 4 };
        btnUpdate.Click += btnUpdate_Click;

        btnDelete = new Button { Name = "btnDelete", Text = "Delete", Location = new Point(240, 92), Size = new Size(100, 30), TabIndex = 5 };
        btnDelete.Click += btnDelete_Click;

        btnClear = new Button { Name = "btnClear", Text = "Clear", Location = new Point(350, 92), Size = new Size(100, 30), TabIndex = 6 };
        btnClear.Click += (_, _) => ClearInputs();

        btnRefresh = new Button { Name = "btnRefresh", Text = "Refresh", Location = new Point(460, 92), Size = new Size(100, 30), TabIndex = 7 };
        btnRefresh.Click += (_, _) => LoadStudents();

        dgvStudents = new DataGridView
        {
            Name = "dgvStudents",
            Location = new Point(20, 138),
            Size = new Size(640, 240),
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
            TabIndex = 8
        };
        dgvStudents.SelectionChanged += dgvStudents_SelectionChanged;

        lblStatus = new Label
        {
            Name = "lblStatus",
            Text = "Ready.",
            Location = new Point(20, 390),
            Size = new Size(640, 25),
            Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
        };

        Controls.AddRange(new Control[]
        {
            lblId, txtId,
            lblFullName, txtFullName,
            lblCourse, txtCourse,
            lblYear, txtYearLevel,
            btnAdd, btnUpdate, btnDelete, btnClear, btnRefresh,
            dgvStudents, lblStatus
        });
    }

    private void LoadStudents()
    {
        try
        {
            var students = _repository.GetAll();
            dgvStudents.DataSource = null;
            dgvStudents.DataSource = students;
            lblStatus.Text = $"Loaded {students.Count} student(s).";
        }
        catch (SqlException)
        {
            lblStatus.Text = "Database error: Unable to load records.";
            MessageBox.Show(
                "Could not connect to the database. Please make sure SQL Server LocalDB is running.",
                "Database Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        catch (Exception)
        {
            lblStatus.Text = "Unexpected error while loading records.";
            MessageBox.Show(
                "An unexpected error occurred while loading student records.",
                "Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private bool TryBuildStudent(bool requireId, out Student student)
    {
        student = new Student();

        if (requireId)
        {
            if (!int.TryParse(txtId.Text.Trim(), out int id))
            {
                ShowValidationError("Please select a student from the table first.");
                return false;
            }
            student.StudentId = id;
        }

        string fullName = txtFullName.Text.Trim();
        string course = txtCourse.Text.Trim();
        string yearText = txtYearLevel.Text.Trim();

        if (string.IsNullOrWhiteSpace(fullName) || fullName.Length > 100)
        {
            ShowValidationError("Full Name is required and must be 100 characters or fewer.");
            txtFullName.Focus();
            return false;
        }

        if (string.IsNullOrWhiteSpace(course) || course.Length > 20)
        {
            ShowValidationError("Course is required and must be 20 characters or fewer.");
            txtCourse.Focus();
            return false;
        }

        if (!int.TryParse(yearText, out int yearLevel))
        {
            ShowValidationError("Year Level must be a valid whole number (1 to 4).");
            txtYearLevel.Focus();
            return false;
        }

        if (yearLevel < 1 || yearLevel > 4)
        {
            ShowValidationError("Year Level must be between 1 and 4.");
            txtYearLevel.Focus();
            return false;
        }

        student.FullName = fullName;
        student.Course = course;
        student.YearLevel = yearLevel;
        return true;
    }

    private void ShowValidationError(string message)
    {
        lblStatus.Text = $"Validation error: {message}";
        MessageBox.Show(message, "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    private void btnAdd_Click(object? sender, EventArgs e)
    {
        if (!TryBuildStudent(false, out Student student))
            return;

        try
        {
            int rows = _repository.Add(student);
            if (rows == 1)
            {
                LoadStudents();
                ClearInputs();
                lblStatus.Text = $"Added '{student.FullName}'.";
            }
            else
            {
                lblStatus.Text = "No record was added.";
            }
        }
        catch (SqlException)
        {
            lblStatus.Text = "Database error: Could not add student.";
            MessageBox.Show(
                "A database error occurred while adding the student. Please verify your input and connection.",
                "Database Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void btnUpdate_Click(object? sender, EventArgs e)
    {
        if (!TryBuildStudent(true, out Student student))
            return;

        try
        {
            int rows = _repository.Update(student);
            if (rows == 1)
            {
                LoadStudents();
                lblStatus.Text = $"Updated Student ID {student.StudentId}.";
            }
            else
            {
                lblStatus.Text = $"Student ID {student.StudentId} was not found.";
            }
        }
        catch (SqlException)
        {
            lblStatus.Text = "Database error: Could not update student.";
            MessageBox.Show(
                "A database error occurred while updating the student.",
                "Database Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void btnDelete_Click(object? sender, EventArgs e)
    {
        if (!int.TryParse(txtId.Text.Trim(), out int id))
        {
            ShowValidationError("Please select a student from the table to delete.");
            return;
        }

        string name = txtFullName.Text.Trim();
        DialogResult result = MessageBox.Show(
            $"Are you sure you want to delete '{name}' (ID: {id})?",
            "Confirm Delete",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (result != DialogResult.Yes)
        {
            lblStatus.Text = "Delete canceled.";
            return;
        }

        try
        {
            int rows = _repository.Delete(id);
            if (rows == 1)
            {
                LoadStudents();
                ClearInputs();
                lblStatus.Text = $"Deleted Student ID {id}.";
            }
            else
            {
                lblStatus.Text = $"Student ID {id} was not found.";
            }
        }
        catch (SqlException)
        {
            lblStatus.Text = "Database error: Could not delete student.";
            MessageBox.Show(
                "A database error occurred while deleting the student.",
                "Database Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void dgvStudents_SelectionChanged(object? sender, EventArgs e)
    {
        if (dgvStudents.CurrentRow?.DataBoundItem is Student selected)
        {
            txtId.Text = selected.StudentId.ToString();
            txtFullName.Text = selected.FullName;
            txtCourse.Text = selected.Course;
            txtYearLevel.Text = selected.YearLevel.ToString();
        }
    }

    private void ClearInputs()
    {
        txtId.Clear();
        txtFullName.Clear();
        txtCourse.Clear();
        txtYearLevel.Clear();
        dgvStudents.ClearSelection();
        txtFullName.Focus();
    }
}