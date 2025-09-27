using System;
using Dotools;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

/// <summary>
/// Data Access Layer for Subjects table.
/// Provides CRUD operations and query helpers for subjects.
/// Relies on clsAdoQueryExecutor for executing parameterized SQL and mapping results.
/// </summary>
public static class clsSubjectDataAccess
{
    #region DTO

    /// <summary>
    /// Represents a subject record mapped to the Subjects table.
    /// </summary>
    public class clsSubjectData
    {
        public int? SubjectID { get; set; }
        public string SubjectName { get; set; }
    }

    #endregion

    #region CRUD

    /// <summary>
    /// Retrieves a subject by SubjectID and fills the provided DTO if found.
    /// </summary>
    /// <param name="SubjectData">Input: SubjectID must be set. Output: remaining fields are populated if found.</param>
    /// <returns>true if a record is found; otherwise, false.</returns>
    public static bool GetByID(clsSubjectData SubjectData)
    {
        string SP = "GetSubjectByID";

        return clsStoredProcedureExecutor.Read(SP, SubjectData, new SqlParameter("@SubjectID", SubjectData.SubjectID));
    }

    /// <summary>
    /// Inserts a new subject and returns the generated SubjectID.
    /// </summary>
    /// <param name="SubjectData">
    /// Required fields: SubjectName.
    /// </param>
    /// <returns>The newly generated SubjectID.</returns>
    public static int? Add(clsSubjectData SubjectData)
    {
        string SP = @"AddSubject";

        return clsStoredProcedureExecutor.Create(SP, SubjectData);
    }

    /// <summary>
    /// Updates an existing subject by SubjectID.
    /// </summary>
    /// <param name="SubjectData">DTO with SubjectID and fields to update.</param>
    /// <returns>true if one or more rows were affected; otherwise, false.</returns>
    public static bool Update(clsSubjectData SubjectData)
    {
        string SP = @"UpdateSubject";

        return clsStoredProcedureExecutor.Update(SP, SubjectData);
    }

    /// <summary>
    /// Deletes a subject by its SubjectID.
    /// </summary>
    /// <param name="SubjectID">Subject identifier.</param>
    /// <returns>true if a row was deleted; otherwise, false.</returns>
    public static bool Delete(int SubjectID)
    {
        string Query = @"DELETE FROM [Subjects] WHERE SubjectID = @SubjectID;";

        return clsAdoExecutor.ExecuteQuery(Command =>
        {
            return clsAdoExecutor.ExecuteNonQuery(Command);

        }, Query, new SqlParameter("@SubjectID", SubjectID)) > 0;
    }

    #endregion

    #region Lists / Queries

    /// <summary>
    /// Gets a list of all subjects.
    /// </summary>
    /// <returns>DataTable containing subject details.</returns>
    public static DataTable GetList()
    {
        string Query = @"SELECT * FROM Subjects";

        return clsAdoExecutor.ExecuteQuery(Command =>
        {
            return clsAdoExecutor.ExecuteReader(Command);

        }, Query);
    }

    /// <summary>
    /// Gets all subjects as a list of DTOs.
    /// </summary>
    /// <returns>List of clsSubjectData.</returns>
    public static List<clsSubjectData> GetSubjects()
    {
        string Query = @"SELECT * FROM Subjects";

        return clsAdoExecutor.ExecuteQuery(Command =>
        {
            return clsAdoExecutor.ExecuteReader<clsSubjectData>(Command);

        }, Query);
    }

    #endregion

    #region Checks / Counters / Maintenance

    /// <summary>
    /// Checks if a subject exists by SubjectID.
    /// </summary>
    /// <param name="SubjectID">Subject identifier.</param>
    /// <returns>true if exists; otherwise, false.</returns>
    public static bool IsExist(int SubjectID)
    {
        string Query = @"SELECT R = 1 FROM Subjects WHERE SubjectID = @SubjectID";

        return clsAdoExecutor.ExecuteQuery(Command =>
        {
            return clsAdoExecutor.ExecuteScalar(Command);

        }, Query, new SqlParameter("@SubjectID", SubjectID)) != null;
    }

    /// <summary>
    /// Checks if a subject exists by SubjectName.
    /// </summary>
    /// <param name="SubjectName">Subject name.</param>
    /// <returns>true if exists; otherwise, false.</returns>
    public static bool IsExist(string SubjectName)
    {
        string Query = @"SELECT R = 1 FROM Subjects WHERE SubjectName = @SubjectName";

        return clsAdoExecutor.ExecuteQuery(Command =>
        {
            return clsAdoExecutor.ExecuteScalar(Command);

        }, Query, new SqlParameter("@SubjectName", SubjectName)) != null;
    }

    #endregion
}


