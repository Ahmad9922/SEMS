using System;
using Dotools;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

/// <summary>
/// Data Access Layer for Committees table.
/// Provides CRUD operations and query helpers for committees.
/// Relies on clsAdoQueryExecutor for executing parameterized SQL and mapping results.
/// </summary>
public static class clsCommitteeDataAccess
{
    #region DTO

    /// <summary>
    /// Represents a committee record mapped to the Committees table.
    /// </summary>
    public class clsCommitteeData
    {
        public int? CommitteeID { get; set; }
        public int CommitteeNumber { get; set; }
        public string CommitteeName { get; set; }
    }

    #endregion

    #region CRUD

    /// <summary>
    /// Retrieves a committee by CommitteeID and fills the provided DTO if found.
    /// </summary>
    /// <param name="CommitteeData">Input: CommitteeID must be set. Output: remaining fields are populated if found.</param>
    /// <returns>true if a record is found; otherwise, false.</returns>
    public static bool GetByID(clsCommitteeData CommitteeData)
    {
        string SP = "GetCommitteeByID";

        return clsStoredProcedureExecutor.Read(SP, CommitteeData, new SqlParameter("@CommitteeID", CommitteeData.CommitteeID));
    }

    /// <summary>
    /// Retrieves a committee by CommitteeID and fills the provided DTO if found.
    /// </summary>
    /// <param name="CommitteeData">Input: CommitteeID must be set. Output: remaining fields are populated if found.</param>
    /// <returns>true if a record is found; otherwise, false.</returns>
    public static bool GetByCommitteeNumber(clsCommitteeData CommitteeData)
    {
        string SP = "GetCommitteeByID";

        return clsStoredProcedureExecutor.Read(SP, CommitteeData, new SqlParameter("@CommitteeNumber", CommitteeData.CommitteeNumber));
    }

    /// <summary>
    /// Inserts a new committee and returns the generated CommitteeID.
    /// </summary>
    /// <param name="CommitteeData">
    /// Required fields: CommitteeNumber, CommitteeName.
    /// </param>
    /// <returns>The newly generated CommitteeID.</returns>
    public static int? Add(clsCommitteeData CommitteeData)
    {
        string SP = @"AddCommittee";

        return clsStoredProcedureExecutor.Create(SP, CommitteeData);
    }

    /// <summary>
    /// Updates an existing committee by CommitteeID.
    /// </summary>
    /// <param name="CommitteeData">DTO with CommitteeID and fields to update.</param>
    /// <returns>true if one or more rows were affected; otherwise, false.</returns>
    public static bool Update(clsCommitteeData CommitteeData)
    {
        string SP = @"UpdateCommittee";

        return clsStoredProcedureExecutor.Update(SP, CommitteeData);
    }

    /// <summary>
    /// Deletes a committee by its CommitteeID.
    /// </summary>
    /// <param name="CommitteeID">Committee identifier.</param>
    /// <returns>true if a row was deleted; otherwise, false.</returns>
    public static bool Delete(int CommitteeID)
    {
        string Query = @"DELETE FROM [Committees] WHERE CommitteeID = @CommitteeID;";

        return clsAdoExecutor.ExecuteQuery(Command =>
        {
            return clsAdoExecutor.ExecuteNonQuery(Command);

        }, Query, new SqlParameter("@CommitteeID", CommitteeID)) > 0;
    }

    #endregion

    #region Lists / Queries

    /// <summary>
    /// Gets a list of all committees.
    /// </summary>
    /// <returns>DataTable containing committee details.</returns>
    public static DataTable GetList()
    {
        string Query = @"SELECT * FROM Committees";

        return clsAdoExecutor.ExecuteQuery(Command =>
        {
            return clsAdoExecutor.ExecuteReader(Command);

        }, Query);
    }

    /// <summary>
    /// Gets all committees as a list of DTOs.
    /// </summary>
    /// <returns>List of clsCommitteeData.</returns>
    public static List<clsCommitteeData> GetCommittees()
    {
        string Query = @"SELECT * FROM Committees";

        return clsAdoExecutor.ExecuteQuery(Command =>
        {
            return clsAdoExecutor.ExecuteReader<clsCommitteeData>(Command);

        }, Query);
    }

    #endregion

    #region Checks / Counters / Maintenance

    /// <summary>
    /// Checks if a committee exists by CommitteeID.
    /// </summary>
    /// <param name="CommitteeID">Committee identifier.</param>
    /// <returns>true if exists; otherwise, false.</returns>
    public static bool IsExist(int CommitteeID)
    {
        string Query = @"SELECT R = 1 FROM Committees WHERE CommitteeID = @CommitteeID";

        return clsAdoExecutor.ExecuteQuery(Command =>
        {
            return clsAdoExecutor.ExecuteScalar(Command);

        }, Query, new SqlParameter("@CommitteeID", CommitteeID)) != null;
    }

    /// <summary>
    /// Checks if a committee exists by CommitteeNumber.
    /// </summary>
    /// <param name="CommitteeNumber">Committee number.</param>
    /// <returns>true if exists; otherwise, false.</returns>
    public static bool IsExistByCommitteeNumber(int CommitteeNumber)
    {
        string Query = @"SELECT R = 1 FROM Committees WHERE CommitteeNumber = @CommitteeNumber";

        return clsAdoExecutor.ExecuteQuery(Command =>
        {
            return clsAdoExecutor.ExecuteScalar(Command);

        }, Query, new SqlParameter("@CommitteeNumber", CommitteeNumber)) != null;
    }

    #endregion
}


