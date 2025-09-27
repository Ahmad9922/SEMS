using System;
using Dotools;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

/// <summary>
/// Data Access Layer for ExamSchedules table.
/// Provides CRUD operations and query helpers for exam schedules.
/// Relies on clsAdoQueryExecutor for executing parameterized SQL and mapping results.
/// </summary>
public static class clsExamScheduleDataAccess
{
    #region DTO

    /// <summary>
    /// Represents an exam schedule record mapped to the ExamSchedules table.
    /// </summary>
    public class clsExamScheduleData
    {
        public int? ScheduleID { get; set; }
        public int ClassID { get; set; }
        public string ScheduleDescription { get; set; }
        public DateTime StartDate { get; set; }
    }

    #endregion

    #region CRUD

    /// <summary>
    /// Retrieves an exam schedule by ScheduleID and fills the provided DTO if found.
    /// </summary>
    /// <param name="ExamScheduleData">Input: ScheduleID must be set. Output: remaining fields are populated if found.</param>
    /// <returns>true if a record is found; otherwise, false.</returns>
    public static bool GetByID(clsExamScheduleData ExamScheduleData)
    {
        string SP = "GetExamScheduleByID";

        return clsStoredProcedureExecutor.Read(SP, ExamScheduleData, new SqlParameter("@ScheduleID", ExamScheduleData.ScheduleID));
    }

    /// <summary>
    /// Inserts a new exam schedule and returns the generated ScheduleID.
    /// </summary>
    /// <param name="ExamScheduleData">
    /// Required fields: ClassID, ScheduleDescription, StartDate.
    /// </param>
    /// <returns>The newly generated ScheduleID.</returns>
    public static int? Add(clsExamScheduleData ExamScheduleData)
    {
        string SP = @"AddExamSchedule";

        return clsStoredProcedureExecutor.Create(SP, ExamScheduleData);
    }

    /// <summary>
    /// Updates an existing exam schedule by ScheduleID.
    /// </summary>
    /// <param name="ExamScheduleData">DTO with ScheduleID and fields to update.</param>
    /// <returns>true if one or more rows were affected; otherwise, false.</returns>
    public static bool Update(clsExamScheduleData ExamScheduleData)
    {
        string SP = @"UpdateExamSchedule";

        return clsStoredProcedureExecutor.Update(SP, ExamScheduleData);
    }

    /// <summary>
    /// Deletes an exam schedule by its ScheduleID.
    /// </summary>
    /// <param name="ScheduleID">Schedule identifier.</param>
    /// <returns>true if a row was deleted; otherwise, false.</returns>
    public static bool Delete(int ScheduleID)
    {
        string Query = @"DELETE FROM [ExamSchedules] WHERE ScheduleID = @ScheduleID;";

        return clsAdoExecutor.ExecuteQuery(Command =>
        {
            return clsAdoExecutor.ExecuteNonQuery(Command);

        }, Query, new SqlParameter("@ScheduleID", ScheduleID)) > 0;
    }

    #endregion

    #region Lists / Queries

    /// <summary>
    /// Gets a list of all exam schedules.
    /// </summary>
    /// <returns>DataTable containing exam schedule details.</returns>
    public static DataTable GetList()
    {
        string Query = @"SELECT * FROM ExamSchedules";

        return clsAdoExecutor.ExecuteQuery(Command =>
        {
            return clsAdoExecutor.ExecuteReader(Command);

        }, Query);
    }

    /// <summary>
    /// Gets all exam schedules as a list of DTOs.
    /// </summary>
    /// <returns>List of clsExamScheduleData.</returns>
    public static List<clsExamScheduleData> GetExamSchedules()
    {
        string Query = @"SELECT * FROM ExamSchedules";

        return clsAdoExecutor.ExecuteQuery(Command =>
        {
            return clsAdoExecutor.ExecuteReader<clsExamScheduleData>(Command);

        }, Query);
    }

    #endregion

    #region Checks / Counters / Maintenance

    /// <summary>
    /// Checks if an exam schedule exists by ScheduleID.
    /// </summary>
    /// <param name="ScheduleID">Schedule identifier.</param>
    /// <returns>true if exists; otherwise, false.</returns>
    public static bool IsExist(int ScheduleID)
    {
        string Query = @"SELECT R = 1 FROM ExamSchedules WHERE ScheduleID = @ScheduleID";

        return clsAdoExecutor.ExecuteQuery(Command =>
        {
            return clsAdoExecutor.ExecuteScalar(Command);

        }, Query, new SqlParameter("@ScheduleID", ScheduleID)) != null;
    }

    #endregion
}


