using System;
using Dotools;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

/// <summary>
/// Data Access Layer for Classes table.
/// Provides CRUD operations and query helpers for classes.
/// Relies on clsAdoQueryExecutor for executing parameterized SQL and mapping results.
/// </summary>
public static class clsClassDataAccess
{
    #region DTO

    /// <summary>
    /// Represents a class record mapped to the Classes table.
    /// </summary>
    public class clsClassData
    {
        public int? ClassID { get; set; }
        public string ClassName { get; set; }
        public bool IsActive { get; set; }
    }

    #endregion

    #region CRUD

    /// <summary>
    /// Retrieves a class by ClassID and fills the provided DTO if found.
    /// </summary>
    /// <param name="ClassData">Input: ClassID must be set. Output: remaining fields are populated if found.</param>
    /// <returns>true if a record is found; otherwise, false.</returns>
    public static bool GetByID(clsClassData ClassData)
    {
        string SP = "GetClassByID";

        return clsStoredProcedureExecutor.Read(SP, ClassData, new SqlParameter("@ClassID", ClassData.ClassID));
    }

    /// <summary>
    /// Retrieves a class by ClassName and fills the provided DTO if found.
    /// </summary>
    /// <param name="ClassData">Input: ClassName must be set. Output: remaining fields are populated if found.</param>
    /// <returns>true if a record is found; otherwise, false.</returns>
    public static bool GetByClassName(clsClassData ClassData)
    {
        string SP = "GetClassByClassName";

        return clsStoredProcedureExecutor.Read(SP, ClassData, new SqlParameter("@ClassName", ClassData.ClassName));
    }

    /// <summary>
    /// Inserts a new class and returns the generated ClassID.
    /// </summary>
    /// <param name="ClassData">
    /// Required fields: ClassName, IsActive.
    /// </param>
    /// <returns>The newly generated ClassID.</returns>
    public static int? Add(clsClassData ClassData)
    {
        string SP = @"AddClass";

        return clsStoredProcedureExecutor.Create(SP, ClassData);
    }

    /// <summary>
    /// Updates an existing class by ClassID.
    /// </summary>
    /// <param name="ClassData">DTO with ClassID and fields to update.</param>
    /// <returns>true if one or more rows were affected; otherwise, false.</returns>
    public static bool Update(clsClassData ClassData)
    {
        string SP = @"UpdateClass";

        return clsStoredProcedureExecutor.Update(SP, ClassData);
    }

    /// <summary>
    /// Deletes a class by its ClassID.
    /// </summary>
    /// <param name="ClassID">Class identifier.</param>
    /// <returns>true if a row was deleted; otherwise, false.</returns>
    public static bool Delete(int ClassID)
    {
        string Query = @"DELETE FROM [Classes] WHERE ClassID = @ClassID;";

        return clsAdoExecutor.ExecuteQuery(Command =>
        {
            return clsAdoExecutor.ExecuteNonQuery(Command);

        }, Query, new SqlParameter("@ClassID", ClassID)) > 0;
    }

    #endregion

    #region Lists / Queries

    /// <summary>
    /// Gets a list of all classes.
    /// </summary>
    /// <returns>DataTable containing class details.</returns>
    public static DataTable GetList()
    {
        string Query = @"SELECT * FROM Classes";

        return clsAdoExecutor.ExecuteQuery(Command =>
        {
            return clsAdoExecutor.ExecuteReader(Command);

        }, Query);
    }

    /// <summary>
    /// Gets all classes as a list of DTOs.
    /// </summary>
    /// <returns>List of clsClassData.</returns>
    public static List<clsClassData> GetClasses()
    {
        string Query = @"SELECT * FROM Classes";

        return clsAdoExecutor.ExecuteQuery(Command =>
        {
            return clsAdoExecutor.ExecuteReader<clsClassData>(Command);

        }, Query);
    }

    #endregion

    #region Checks / Counters / Maintenance

    /// <summary>
    /// Checks if a class exists by ClassID.
    /// </summary>
    /// <param name="ClassID">Class identifier.</param>
    /// <returns>true if exists; otherwise, false.</returns>
    public static bool IsExist(int ClassID)
    {
        string Query = @"SELECT R = 1 FROM Classes WHERE ClassID = @ClassID";

        return clsAdoExecutor.ExecuteQuery(Command =>
        {
            return clsAdoExecutor.ExecuteScalar(Command);

        }, Query, new SqlParameter("@ClassID", ClassID)) != null;
    }

    #endregion
}


