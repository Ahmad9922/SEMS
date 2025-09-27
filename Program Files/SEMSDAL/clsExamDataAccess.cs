using System;
using Dotools;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

/// <summary>
/// Data Access Layer for Exams table.
/// Provides CRUD operations and query helpers for exams.
/// Relies on clsAdoQueryExecutor for executing parameterized SQL and mapping results.
/// </summary>
public static class clsExamDataAccess
{
    #region DTO

    /// <summary>
    /// Represents an exam record mapped to the Exams table.
    /// </summary>
    public class clsExamData
    {
        public int? ExamID { get; set; }
        public int SubjectID { get; set; }
        public string ExamTitle { get; set; }
        public string QuestionText { get; set; }
        public decimal FullMark { get; set; }
        public decimal PassingMark { get; set; }
    }

    #endregion

    #region CRUD

    /// <summary>
    /// Retrieves an exam by ExamID and fills the provided DTO if found.
    /// </summary>
    /// <param name="ExamData">Input: ExamID must be set. Output: remaining fields are populated if found.</param>
    /// <returns>true if a record is found; otherwise, false.</returns>
    public static bool GetByID(clsExamData ExamData)
    {
        string SP = "GetExamByID";

        return clsStoredProcedureExecutor.Read(SP, ExamData, new SqlParameter("@ExamID", ExamData.ExamID));
    }

    /// <summary>
    /// Inserts a new exam and returns the generated ExamID.
    /// </summary>
    /// <param name="ExamData">
    /// Required fields: SubjectID, ExamTitle, QuestionText, FullMark, PassingMark.
    /// </param>
    /// <returns>The newly generated ExamID.</returns>
    public static int? Add(clsExamData ExamData)
    {
        string SP = @"AddExam";

        return clsStoredProcedureExecutor.Create(SP, ExamData);
    }

    /// <summary>
    /// Updates an existing exam by ExamID.
    /// </summary>
    /// <param name="ExamData">DTO with ExamID and fields to update.</param>
    /// <returns>true if one or more rows were affected; otherwise, false.</returns>
    public static bool Update(clsExamData ExamData)
    {
        string SP = @"UpdateExam";

        return clsStoredProcedureExecutor.Update(SP, ExamData);
    }

    /// <summary>
    /// Deletes an exam by its ExamID.
    /// </summary>
    /// <param name="ExamID">Exam identifier.</param>
    /// <returns>true if a row was deleted; otherwise, false.</returns>
    public static bool Delete(int ExamID)
    {
        string Query = @"DELETE FROM [Exams] WHERE ExamID = @ExamID;";

        return clsAdoExecutor.ExecuteQuery(Command =>
        {
            return clsAdoExecutor.ExecuteNonQuery(Command);

        }, Query, new SqlParameter("@ExamID", ExamID)) > 0;
    }

    #endregion

    #region Lists / Queries

    /// <summary>
    /// Gets a list of all exams.
    /// </summary>
    /// <returns>DataTable containing exam details.</returns>
    public static DataTable GetList()
    {
        string Query = @"SELECT * FROM Exams";

        return clsAdoExecutor.ExecuteQuery(Command =>
        {
            return clsAdoExecutor.ExecuteReader(Command);

        }, Query);
    }

    /// <summary>
    /// Gets all exams as a list of DTOs.
    /// </summary>
    /// <returns>List of clsExamData.</returns>
    public static List<clsExamData> GetExams()
    {
        string Query = @"SELECT * FROM Exams";

        return clsAdoExecutor.ExecuteQuery(Command =>
        {
            return clsAdoExecutor.ExecuteReader<clsExamData>(Command);

        }, Query);
    }

    #endregion

    #region Checks / Counters / Maintenance

    /// <summary>
    /// Checks if an exam exists by ExamID.
    /// </summary>
    /// <param name="ExamID">Exam identifier.</param>
    /// <returns>true if exists; otherwise, false.</returns>
    public static bool IsExist(int ExamID)
    {
        string Query = @"SELECT R = 1 FROM Exams WHERE ExamID = @ExamID";

        return clsAdoExecutor.ExecuteQuery(Command =>
        {
            return clsAdoExecutor.ExecuteScalar(Command);

        }, Query, new SqlParameter("@ExamID", ExamID)) != null;
    }

    #endregion
}


