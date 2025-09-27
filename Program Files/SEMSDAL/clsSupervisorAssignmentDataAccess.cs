using System;
using Dotools;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

/// <summary>
/// Data Access Layer for SupervisorAssignments table.
/// Provides CRUD operations and query helpers for supervisor assignments.
/// Relies on clsStoredProcedureExecutor for executing parameterized SQL and mapping results.
/// </summary>
public static class clsSupervisorAssignmentDataAccess
{
    #region DTO

    /// <summary>
    /// Represents a supervisor assignment record mapped to the SupervisorAssignments table.
    /// </summary>
    public class clsSupervisorAssignmentData
    {
        public int? SupervisorAssignmentID { get; set; }
        public int SupervisorID { get; set; }
        public int CommitteeID { get; set; }
        public int ScheduleDetailID { get; set; }
    }

    #endregion

    #region CRUD

    /// <summary>
    /// Retrieves a supervisor assignment by SupervisorAssignmentID and fills the provided DTO if found.
    /// </summary>
    /// <param name="SupervisorAssignmentData">Input: SupervisorAssignmentID must be set. Output: remaining fields are populated if found.</param>
    /// <returns>true if a record is found; otherwise, false.</returns>
    public static bool GetByID(clsSupervisorAssignmentData SupervisorAssignmentData)
    {
        string SP = "GetSupervisorAssignmentByID";

        return clsStoredProcedureExecutor.Read(SP, SupervisorAssignmentData, new SqlParameter("@SupervisorAssignmentID", SupervisorAssignmentData.SupervisorAssignmentID));
    }

    /// <summary>
    /// Inserts a new supervisor assignment and returns the generated SupervisorAssignmentID.
    /// </summary>
    /// <param name="SupervisorAssignmentData">
    /// Required fields: SupervisorID, CommitteeID, ScheduleDetailID.
    /// </param>
    /// <returns>The newly generated SupervisorAssignmentID.</returns>
    public static int? Add(clsSupervisorAssignmentData SupervisorAssignmentData)
    {
        string SP = @"AddSupervisorAssignment";

        return clsStoredProcedureExecutor.Create(SP, SupervisorAssignmentData);
    }

    /// <summary>
    /// Updates an existing supervisor assignment by SupervisorAssignmentID.
    /// </summary>
    /// <param name="SupervisorAssignmentData">DTO with SupervisorAssignmentID and fields to update.</param>
    /// <returns>true if one or more rows were affected; otherwise, false.</returns>
    public static bool Update(clsSupervisorAssignmentData SupervisorAssignmentData)
    {
        string SP = @"UpdateSupervisorAssignment";

        return clsStoredProcedureExecutor.Update(SP, SupervisorAssignmentData);
    }

    /// <summary>
    /// Deletes a supervisor assignment by its SupervisorAssignmentID.
    /// </summary>
    /// <param name="SupervisorAssignmentID">Supervisor assignment identifier.</param>
    /// <returns>true if a row was deleted; otherwise, false.</returns>
    public static bool Delete(int SupervisorAssignmentID)
    {
        string Query = @"DELETE FROM [SupervisorAssignments] WHERE SupervisorAssignmentID = @SupervisorAssignmentID;";

        return clsAdoExecutor.ExecuteQuery(Command =>
        {
            return clsAdoExecutor.ExecuteNonQuery(Command);

        }, Query, new SqlParameter("@SupervisorAssignmentID", SupervisorAssignmentID)) > 0;
    }

    #endregion

    #region Lists / Queries

    /// <summary>
    /// Gets a list of all supervisor assignments.
    /// </summary>
    /// <returns>DataTable containing supervisor assignment details.</returns>
    public static DataTable GetList()
    {
        string Query = @"SELECT * FROM SupervisorAssignments";

        return clsAdoExecutor.ExecuteQuery(Command =>
        {
            return clsAdoExecutor.ExecuteReader(Command);

        }, Query);
    }

    /// <summary>
    /// Gets all supervisor assignments as a list of DTOs.
    /// </summary>
    /// <returns>List of clsSupervisorAssignmentData.</returns>
    public static List<clsSupervisorAssignmentData> GetSupervisorAssignments()
    {
        string Query = @"SELECT * FROM SupervisorAssignments";

        return clsAdoExecutor.ExecuteQuery(Command =>
        {
            return clsAdoExecutor.ExecuteReader<clsSupervisorAssignmentData>(Command);

        }, Query);
    }

    #endregion

    #region Checks / Counters / Maintenance

    /// <summary>
    /// Checks if a supervisor assignment exists by SupervisorAssignmentID.
    /// </summary>
    /// <param name="SupervisorAssignmentID">Supervisor assignment identifier.</param>
    /// <returns>true if exists; otherwise, false.</returns>
    public static bool IsExist(int SupervisorAssignmentID)
    {
        string Query = @"SELECT R = 1 FROM SupervisorAssignments WHERE SupervisorAssignmentID = @SupervisorAssignmentID";

        return clsAdoExecutor.ExecuteQuery(Command =>
        {
            return clsAdoExecutor.ExecuteScalar(Command);

        }, Query, new SqlParameter("@SupervisorAssignmentID", SupervisorAssignmentID)) != null;
    }

    #endregion
}


