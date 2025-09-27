using System;
using Dotools;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

/// <summary>
/// Data Access Layer for ScheduleDetails table.
/// Provides CRUD operations and query helpers for schedule details.
/// Relies on clsAdoQueryExecutor for executing parameterized SQL and mapping results.
/// </summary>
public static class clsScheduleDetailDataAccess
{
    #region DTO

    /// <summary>
    /// Represents a schedule detail record mapped to the ScheduleDetails table.
    /// </summary>
    public class clsScheduleDetailData
    {
        public int? ScheduleDetailID { get; set; }
        public int ScheduleID { get; set; }
        public byte DayOfWeek { get; set; }
        public DateTime ExamDate { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public int ExamID { get; set; }
        public int SubjectID { get; set; }
    }

    #endregion

    #region CRUD

    /// <summary>
    /// Retrieves a schedule detail by ScheduleDetailID and fills the provided DTO if found.
    /// </summary>
    /// <param name="ScheduleDetailData">Input: ScheduleDetailID must be set. Output: remaining fields are populated if found.</param>
    /// <returns>true if a record is found; otherwise, false.</returns>
    public static bool GetByID(clsScheduleDetailData ScheduleDetailData)
    {
        string SP = "GetScheduleDetailByID";

        return clsStoredProcedureExecutor.Read(SP, ScheduleDetailData, new SqlParameter("@ScheduleDetailID", ScheduleDetailData.ScheduleDetailID));
    }

    /// <summary>
    /// Inserts a new schedule detail and returns the generated ScheduleDetailID.
    /// </summary>
    /// <param name="ScheduleDetailData">
    /// Required fields: ScheduleID, DayOfWeek, ExamDate, StartTime, EndTime, ExamID.
    /// </param>
    /// <returns>The newly generated ScheduleDetailID.</returns>
    public static int? Add(clsScheduleDetailData ScheduleDetailData)
    {
        string SP = @"AddScheduleDetail";

        return clsStoredProcedureExecutor.Create(SP, ScheduleDetailData);
    }

    /// <summary>
    /// Updates an existing schedule detail by ScheduleDetailID.
    /// </summary>
    /// <param name="ScheduleDetailData">DTO with ScheduleDetailID and fields to update.</param>
    /// <returns>true if one or more rows were affected; otherwise, false.</returns>
    public static bool Update(clsScheduleDetailData ScheduleDetailData)
    {
        string SP = @"UpdateScheduleDetail";

        return clsStoredProcedureExecutor.Update(SP, ScheduleDetailData);
    }

    /// <summary>
    /// Deletes a schedule detail by its ScheduleDetailID.
    /// </summary>
    /// <param name="ScheduleDetailID">Schedule detail identifier.</param>
    /// <returns>true if a row was deleted; otherwise, false.</returns>
    public static bool Delete(int ScheduleDetailID)
    {
        string Query = @"DELETE FROM [ScheduleDetails] WHERE ScheduleDetailID = @ScheduleDetailID;";

        return clsAdoExecutor.ExecuteQuery(Command =>
        {
            return clsAdoExecutor.ExecuteNonQuery(Command);

        }, Query, new SqlParameter("@ScheduleDetailID", ScheduleDetailID)) > 0;
    }

    #endregion

    #region Lists / Queries

    /// <summary>
    /// Gets a list of all schedule details.
    /// </summary>
    /// <returns>DataTable containing schedule detail details.</returns>
    public static DataTable GetList()
    {
        string Query = @"SELECT * FROM ScheduleDetails";

        return clsAdoExecutor.ExecuteQuery(Command =>
        {
            return clsAdoExecutor.ExecuteReader(Command);

        }, Query);
    }

    /// <summary>
    /// Gets all schedule details as a list of DTOs.
    /// </summary>
    /// <returns>List of clsScheduleDetailData.</returns>
    public static List<clsScheduleDetailData> GetScheduleDetails()
    {
        string Query = @"SELECT * FROM ScheduleDetails";

        return clsAdoExecutor.ExecuteQuery(Command =>
        {
            return clsAdoExecutor.ExecuteReader<clsScheduleDetailData>(Command);

        }, Query);
    }

    #endregion

    #region Checks / Counters / Maintenance

    /// <summary>
    /// Checks if a schedule detail exists by ScheduleDetailID.
    /// </summary>
    /// <param name="ScheduleDetailID">Schedule detail identifier.</param>
    /// <returns>true if exists; otherwise, false.</returns>
    public static bool IsExist(int ScheduleDetailID)
    {
        string Query = @"SELECT R = 1 FROM ScheduleDetails WHERE ScheduleDetailID = @ScheduleDetailID";

        return clsAdoExecutor.ExecuteQuery(Command =>
        {
            return clsAdoExecutor.ExecuteScalar(Command);

        }, Query, new SqlParameter("@ScheduleDetailID", ScheduleDetailID)) != null;
    }

    #endregion
}
