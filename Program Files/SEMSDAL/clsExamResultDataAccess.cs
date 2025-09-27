using System;
using Dotools;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

/// <summary>
/// Data Access Layer for ExamResults table.
/// Provides CRUD operations and query helpers for exam results.
/// Relies on clsAdoQueryExecutor for executing parameterized SQL and mapping results.
/// </summary>
public static class clsExamResultDataAccess
{
    #region DTO

    /// <summary>
    /// Represents an exam result record mapped to the ExamResults table.
    /// </summary>
    public class clsExamResultData
    {
        public int? ResultID { get; set; }
        public int StudentID { get; set; }
        public int ExamID { get; set; }
        public decimal Score { get; set; }
    }

    #endregion

    #region CRUD

    /// <summary>
    /// Retrieves an exam result by ResultID and fills the provided DTO if found.
    /// </summary>
    /// <param name="ExamResultData">Input: ResultID must be set. Output: remaining fields are populated if found.</param>
    /// <returns>true if a record is found; otherwise, false.</returns>
    public static bool GetByID(clsExamResultData ExamResultData)
    {
        string SP = "GetExamResultByID";

        return clsStoredProcedureExecutor.Read(SP, ExamResultData, new SqlParameter("@ResultID", ExamResultData.ResultID));
    }

    /// <summary>
    /// Inserts a new exam result and returns the generated ResultID.
    /// </summary>
    /// <param name="ExamResultData">
    /// Required fields: StudentID, ExamID, Score.
    /// </param>
    /// <returns>The newly generated ResultID.</returns>
    public static int? Add(clsExamResultData ExamResultData)
    {
        string SP = @"AddExamResult";

        return clsStoredProcedureExecutor.Create(SP, ExamResultData);
    }

    /// <summary>
    /// Updates an existing exam result by ResultID.
    /// </summary>
    /// <param name="ExamResultData">DTO with ResultID and fields to update.</param>
    /// <returns>true if one or more rows were affected; otherwise, false.</returns>
    public static bool Update(clsExamResultData ExamResultData)
    {
        string SP = @"UpdateExamResult";

        return clsStoredProcedureExecutor.Update(SP, ExamResultData);
    }

    /// <summary>
    /// Deletes an exam result by its ResultID.
    /// </summary>
    /// <param name="ResultID">Result identifier.</param>
    /// <returns>true if a row was deleted; otherwise, false.</returns>
    public static bool Delete(int ResultID)
    {
        string Query = @"DELETE FROM [ExamResults] WHERE ResultID = @ResultID;";

        return clsAdoExecutor.ExecuteQuery(Command =>
        {
            return clsAdoExecutor.ExecuteNonQuery(Command);

        }, Query, new SqlParameter("@ResultID", ResultID)) > 0;
    }

    #endregion

    #region Lists / Queries

    /// <summary>
    /// Gets a list of all exam results.
    /// </summary>
    /// <returns>DataTable containing exam result details.</returns>
    public static DataTable GetList()
    {
        string Query = @"SELECT * FROM ExamResults";

        return clsAdoExecutor.ExecuteQuery(Command =>
        {
            return clsAdoExecutor.ExecuteReader(Command);

        }, Query);
    }

    /// <summary>
    /// Gets all exam results as a list of DTOs.
    /// </summary>
    /// <returns>List of clsExamResultData.</returns>
    public static List<clsExamResultData> GetExamResults()
    {
        string Query = @"SELECT * FROM ExamResults";

        return clsAdoExecutor.ExecuteQuery(Command =>
        {
            return clsAdoExecutor.ExecuteReader<clsExamResultData>(Command);

        }, Query);
    }

    #endregion

    #region Checks / Counters / Maintenance

    /// <summary>
    /// Checks if an exam result exists by ResultID.
    /// </summary>
    /// <param name="ResultID">Result identifier.</param>
    /// <returns>true if exists; otherwise, false.</returns>
    public static bool IsExist(int ResultID)
    {
        string Query = @"SELECT R = 1 FROM ExamResults WHERE ResultID = @ResultID";

        return clsAdoExecutor.ExecuteQuery(Command =>
        {
            return clsAdoExecutor.ExecuteScalar(Command);

        }, Query, new SqlParameter("@ResultID", ResultID)) != null;
    }

    #endregion
}


