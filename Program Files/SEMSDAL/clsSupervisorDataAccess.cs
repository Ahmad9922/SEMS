using System;
using Dotools;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

/// <summary>
/// Data Access Layer for Supervisors table.
/// Provides CRUD operations and query helpers for supervisors.
/// Relies on clsAdoQueryExecutor for executing parameterized SQL and mapping results.
/// </summary>
public static class clsSupervisorDataAccess
{
    #region DTO

    /// <summary>
    /// Represents a supervisor record mapped to the Supervisors table.
    /// </summary>
    public class clsSupervisorData
    {
        public int? SupervisorID { get; set; }
        public int PersonID { get; set; }
    }

    #endregion

    #region CRUD

    /// <summary>
    /// Retrieves a supervisor by SupervisorID and fills the provided DTO if found.
    /// </summary>
    /// <param name="SupervisorData">Input: SupervisorID must be set. Output: remaining fields are populated if found.</param>
    /// <returns>true if a record is found; otherwise, false.</returns>
    public static bool GetByID(clsSupervisorData SupervisorData)
    {
        string SP = "GetSupervisorByID";

        return clsStoredProcedureExecutor.Read(SP, SupervisorData, new SqlParameter("@SupervisorID", SupervisorData.SupervisorID));
    }

    /// <summary>
    /// Inserts a new supervisor and returns the generated SupervisorID.
    /// </summary>
    /// <param name="SupervisorData">
    /// Required fields: PersonID.
    /// </param>
    /// <returns>The newly generated SupervisorID.</returns>
    public static int? Add(clsSupervisorData SupervisorData)
    {
        string SP = @"AddSupervisor";

        return clsStoredProcedureExecutor.Create(SP, SupervisorData);
    }

    /// <summary>
    /// Updates an existing supervisor by SupervisorID.
    /// </summary>
    /// <param name="SupervisorData">DTO with SupervisorID and fields to update.</param>
    /// <returns>true if one or more rows were affected; otherwise, false.</returns>
    public static bool Update(clsSupervisorData SupervisorData)
    {
        string SP = @"UpdateSupervisor";

        return clsStoredProcedureExecutor.Update(SP, SupervisorData);
    }

    /// <summary>
    /// Deletes a supervisor by its SupervisorID.
    /// </summary>
    /// <param name="SupervisorID">Supervisor identifier.</param>
    /// <returns>true if a row was deleted; otherwise, false.</returns>
    public static bool Delete(int SupervisorID)
    {
        string Query = @"DELETE FROM [Supervisors] WHERE SupervisorID = @SupervisorID;";

        return clsAdoExecutor.ExecuteQuery(Command =>
        {
            return clsAdoExecutor.ExecuteNonQuery(Command);

        }, Query, new SqlParameter("@SupervisorID", SupervisorID)) > 0;
    }

    #endregion

    #region Lists / Queries

    /// <summary>
    /// Gets a list of all supervisors.
    /// </summary>
    /// <returns>DataTable containing supervisor details.</returns>
    public static DataTable GetList()
    {
        string Query = @"SELECT * FROM Supervisors";

        return clsAdoExecutor.ExecuteQuery(Command =>
        {
            return clsAdoExecutor.ExecuteReader(Command);

        }, Query);
    }

    /// <summary>
    /// Gets all supervisors as a list of DTOs.
    /// </summary>
    /// <returns>List of clsSupervisorData.</returns>
    public static List<clsSupervisorData> GetSupervisors()
    {
        string Query = @"SELECT * FROM Supervisors";

        return clsAdoExecutor.ExecuteQuery(Command =>
        {
            return clsAdoExecutor.ExecuteReader<clsSupervisorData>(Command);

        }, Query);
    }

    #endregion

    #region Checks / Counters / Maintenance

    /// <summary>
    /// Checks if a supervisor exists by SupervisorID.
    /// </summary>
    /// <param name="SupervisorID">Supervisor identifier.</param>
    /// <returns>true if exists; otherwise, false.</returns>
    public static bool IsExist(int SupervisorID)
    {
        string Query = @"SELECT R = 1 FROM Supervisors WHERE SupervisorID = @SupervisorID";

        return clsAdoExecutor.ExecuteQuery(Command =>
        {
            return clsAdoExecutor.ExecuteScalar(Command);

        }, Query, new SqlParameter("@SupervisorID", SupervisorID)) != null;
    }

    /// <summary>
    /// Checks if a supervisor exists by SupervisorName.
    /// </summary>
    /// <param name="SupervisorName">Supervisor name.</param>
    /// <returns>true if exists; otherwise, false.</returns>
    public static bool IsExistByPersonID(int PersonID)
    {
        string Query = @"SELECT R = 1 FROM Supervisors WHERE PersonID = @PersonID";

        return clsAdoExecutor.ExecuteQuery(Command =>
        {
            return clsAdoExecutor.ExecuteScalar(Command);

        }, Query, new SqlParameter("@PersonID", PersonID)) != null;
    }

    #endregion
}


