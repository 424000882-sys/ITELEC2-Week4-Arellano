using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;

namespace Week4_CRUD;

public class StudentRepository
{
    private readonly string _connectionString;

    public StudentRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public List<Student> GetAll()
    {
        var students = new List<Student>();

        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(
            "SELECT StudentId, FullName, Course, YearLevel FROM dbo.Students ORDER BY StudentId",
            connection);

        connection.Open();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            students.Add(new Student
            {
                StudentId = reader.GetInt32(0),
                FullName = reader.GetString(1),
                Course = reader.GetString(2),
                YearLevel = reader.GetInt32(3)
            });
        }

        return students;
    }

    public int Add(Student student)
    {
        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(
            "INSERT INTO dbo.Students (FullName, Course, YearLevel) VALUES (@FullName, @Course, @YearLevel)",
            connection);

        command.Parameters.Add("@FullName", SqlDbType.NVarChar, 100).Value = student.FullName;
        command.Parameters.Add("@Course", SqlDbType.NVarChar, 20).Value = student.Course;
        command.Parameters.Add("@YearLevel", SqlDbType.Int).Value = student.YearLevel;

        connection.Open();
        return command.ExecuteNonQuery();
    }

    public int Update(Student student)
    {
        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(
            "UPDATE dbo.Students SET FullName = @FullName, Course = @Course, YearLevel = @YearLevel WHERE StudentId = @StudentId",
            connection);

        command.Parameters.Add("@FullName", SqlDbType.NVarChar, 100).Value = student.FullName;
        command.Parameters.Add("@Course", SqlDbType.NVarChar, 20).Value = student.Course;
        command.Parameters.Add("@YearLevel", SqlDbType.Int).Value = student.YearLevel;
        command.Parameters.Add("@StudentId", SqlDbType.Int).Value = student.StudentId;

        connection.Open();
        return command.ExecuteNonQuery();
    }

    public int Delete(int studentId)
    {
        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(
            "DELETE FROM dbo.Students WHERE StudentId = @StudentId",
            connection);

        command.Parameters.Add("@StudentId", SqlDbType.Int).Value = studentId;

        connection.Open();
        return command.ExecuteNonQuery();
    }
}