using System;
using Dotools;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

/// <summary>
/// Data Access Layer for Students table.
/// Provides CRUD operations and query helpers for students.
/// Relies on clsAdoQueryExecutor for executing parameterized SQL and mapping results.
/// </summary>
public static class clsStudentDataAccess
{
    #region DTO

    /// <summary>
    /// Represents a student record mapped to the Students table.
    /// </summary>
    public class clsStudentData
    {
        public int? StudentID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string SeatNumber { get; set; }
        public int ClassID { get; set; }
        public int CommitteeID { get; set; }
        public bool IsActive { get; set; }
        public int PersonID { get; set; }
    }

    #endregion

    #region CRUD

    /// <summary>
    /// Retrieves a student by StudentID and fills the provided DTO if found.
    /// </summary>
    /// <param name="StudentData">Input: StudentID must be set. Output: remaining fields are populated if found.</param>
    /// <returns>true if a record is found; otherwise, false.</returns>
    public static bool GetByID(clsStudentData StudentData)
    {
        string SP = "GetStudentByID";

        return clsStoredProcedureExecutor.Read(SP, StudentData, new SqlParameter("@StudentID", StudentData.StudentID));
    }

    /// <summary>
    /// Retrieves a student by SeatNumber and fills the provided DTO if found.
    /// </summary>
    /// <param name="StudentData">Input: SeatNumber must be set. Output: remaining fields are populated if found.</param>
    /// <returns>true if a record is found; otherwise, false.</returns>
    public static bool GetBySeatNumber(clsStudentData StudentData)
    {
        string SP = "GetStudentBySeatNumber";

        return clsStoredProcedureExecutor.Read(SP, StudentData, new SqlParameter("@SeatNumber", StudentData.SeatNumber));
    }

    /// <summary>
    /// Inserts a new student and returns the generated StudentID.
    /// </summary>
    /// <param name="StudentData">
    /// Required fields: SeatNumber, ClassID, CommitteeID, IsActive, PersonID.
    /// </param>
    /// <returns>The newly generated StudentID.</returns>
    public static int? Add(clsStudentData StudentData)
    {
        string SP = @"AddStudent";

        return clsStoredProcedureExecutor.Create(SP, StudentData);
    }

    /// <summary>
    /// Updates an existing student by StudentID.
    /// </summary>
    /// <param name="StudentData">DTO with StudentID and fields to update.</param>
    /// <returns>true if one or more rows were affected; otherwise, false.</returns>
    public static bool Update(clsStudentData StudentData)
    {
        string SP = @"UpdateStudent";

        return clsStoredProcedureExecutor.Update(SP, StudentData);
    }

    /// <summary>
    /// Deletes a student by its StudentID.
    /// </summary>
    /// <param name="StudentID">Student identifier.</param>
    /// <returns>true if a row was deleted; otherwise, false.</returns>
    public static bool Delete(int StudentID)
    {
        string Query = @"DELETE FROM [Students] WHERE StudentID = @StudentID;";

        return clsAdoExecutor.ExecuteQuery(Command =>
        {
            return clsAdoExecutor.ExecuteNonQuery(Command);

        }, Query, new SqlParameter("@StudentID", StudentID)) > 0;
    }

    /// <summary>
    /// Deletes a student by its StudentID.
    /// </summary>
    /// <param name="StudentID">Student identifier.</param>
    /// <returns>true if a row was deleted; otherwise, false.</returns>
    public static bool DeleteBySeatNumber(string SeatNumber)
    {
        string Query = @"DELETE FROM [Students] WHERE SeatNumber = @SeatNumber;";

        return clsAdoExecutor.ExecuteQuery(Command =>
        {
            return clsAdoExecutor.ExecuteNonQuery(Command);

        }, Query, new SqlParameter("@SeatNumber", SeatNumber)) > 0;
    }

    #endregion

    #region Lists / Queries

    /// <summary>
    /// Gets a list of all students.
    /// </summary>
    /// <returns>DataTable containing student details.</returns>
    public static DataTable GetList()
    {
        string Query = @"SELECT Students.SeatNumber, CONCAT(Persons.FirstName, ' ', Persons.LastName) AS StudentName, Classes.ClassName, Committees.CommitteeName
                         FROM Students INNER JOIN
                         Persons ON Students.PersonID = Persons.PersonID INNER JOIN
                         Classes ON Students.ClassID = Classes.ClassID INNER JOIN
                         Committees ON Students.CommitteeID = Committees.CommitteeID";

        return clsAdoExecutor.ExecuteQuery(Command =>
        {
            return clsAdoExecutor.ExecuteReader(Command);

        }, Query);
    }

    /// <summary>
    /// Gets all students as a list of DTOs.
    /// </summary>
    /// <returns>List of clsStudentData.</returns>
    public static List<clsStudentData> GetStudents()
    {
        string Query = @"SELECT * FROM Students";

        return clsAdoExecutor.ExecuteQuery(Command =>
        {
            return clsAdoExecutor.ExecuteReader<clsStudentData>(Command);

        }, Query);
    }

    #endregion

    #region Checks / Counters / Maintenance

    /// <summary>
    /// Checks if a student exists by StudentID.
    /// </summary>
    /// <param name="StudentID">Student identifier.</param>
    /// <returns>true if exists; otherwise, false.</returns>
    public static bool IsExist(int StudentID)
    {
        string Query = @"SELECT R = 1 FROM Students WHERE StudentID = @StudentID";

        return clsAdoExecutor.ExecuteQuery(Command =>
        {
            return clsAdoExecutor.ExecuteScalar(Command);

        }, Query, new SqlParameter("@StudentID", StudentID)) != null;
    }

    /// <summary>
    /// Checks if a student exists by SeatNumber.
    /// </summary>
    /// <param name="SeatNumber">Student seat number.</param>
    /// <returns>true if exists; otherwise, false.</returns>
    public static bool IsExist(string SeatNumber)
    {
        string Query = @"SELECT R = 1 FROM Students WHERE SeatNumber = @SeatNumber";

        return clsAdoExecutor.ExecuteQuery(Command =>
        {
            return clsAdoExecutor.ExecuteScalar(Command);

        }, Query, new SqlParameter("@SeatNumber", SeatNumber)) != null;
    }

    #endregion
}


