using System;
using Dotools;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

/// <summary>
/// Data Access Layer for SubjectClasses table.
/// Provides CRUD operations and query helpers for subject-class relationships.
/// Relies on clsStoredProcedureExecutor for executing parameterized SQL and mapping results.
/// </summary>
public static class clsSubjectClassesDataAccess
{
    #region DTO

    /// <summary>
    /// Represents a subject-class record mapped to the SubjectClasses table.
    /// </summary>
    public class clsSubjectClassData
    {
        public int? SubjectClassID { get; set; } // «·„› «Õ «·√”«”Ì
        public int SubjectID { get; set; }
        public int ClassID { get; set; }
    }

    #endregion

    #region CRUD

    /// <summary>
    /// Retrieves a subject-class relationship by SubjectClassID and fills the provided DTO if found.
    /// </summary>
    /// <param name="SubjectClassID">Primary key identifier.</param>
    /// <param name="SubjectClassData">Output: fields are populated if found.</param>
    /// <returns>true if a record is found; otherwise, false.</returns>
    public static bool GetByID(clsSubjectClassData SubjectClassData)
    {
        string SP = "GetSubjectClassByID";

        return clsStoredProcedureExecutor.Read(SP, SubjectClassData, new SqlParameter("@SubjectClassID", SubjectClassData.SubjectClassID));
    }

    public static bool GetByClassIDAndSubjectID(clsSubjectClassData SubjectClassData)
    {
        string SP = "GetSubjectClassByClassIDAndSubjectID";

        return clsStoredProcedureExecutor.Read(SP, SubjectClassData,
            new SqlParameter("@ClassID", SubjectClassData.ClassID),
            new SqlParameter("@SubjectID", SubjectClassData.SubjectID));
    }

    /// <summary>
    /// Inserts a new subject-class relationship and returns the generated SubjectClassID.
    /// </summary>
    /// <param name="SubjectClassData">
    /// Required fields: SubjectID, ClassID.
    /// </param>
    /// <returns>The newly generated SubjectClassID.</returns>
    public static int? Add(clsSubjectClassData SubjectClassData)
    {
        string SP = @"AddSubjectClass";

        return clsStoredProcedureExecutor.Create(SP, SubjectClassData);
    }

    /// <summary>
    /// Updates an existing subject-class relationship by SubjectClassID.
    /// </summary>
    /// <param name="SubjectClassData">DTO with fields to update (must include SubjectClassID).</param>
    /// <returns>true if one or more rows were affected; otherwise, false.</returns>
    public static bool Update(clsSubjectClassData SubjectClassData)
    {
        string SP = @"UpdateSubjectClass";

        return clsStoredProcedureExecutor.Update(SP, SubjectClassData);
    }

    /// <summary>
    /// Deletes a subject-class relationship by SubjectID and ClassID.
    /// </summary>
    /// <param name="SubjectID">Subject identifier.</param>
    /// <param name="ClassID">Class identifier.</param>
    /// <returns>true if the relationship was deleted; otherwise, false.</returns>
    public static bool Delete(int SubjectID, int ClassID)
    {
        string Query = @"DELETE FROM [SubjectClasses] WHERE SubjectID = @SubjectID AND ClassID = @ClassID;";

        return clsAdoExecutor.ExecuteQuery(Command =>
        {
            return clsAdoExecutor.ExecuteNonQuery(Command);

        }, Query, new SqlParameter[]
        {
            new SqlParameter("@SubjectID", SubjectID),
            new SqlParameter("@ClassID", ClassID)
        }) > 0;
    }

    public static bool DeleteSubjectClasses(int SubjectID)
    {
        string SP = @"DeleteSubjectClasses";

        return clsStoredProcedureExecutor.Delete(SP, new SqlParameter("@SubjectID", SubjectID));
    }

    #endregion

    #region Lists / Queries

    /// <summary>
    /// Gets a list of all subject-class relationships.
    /// </summary>
    /// <returns>DataTable containing subject-class details.</returns>
    public static DataTable GetList()
    {
        string Query = @"SELECT * FROM SubjectClasses";

        return clsAdoExecutor.ExecuteQuery(Command =>
        {
            return clsAdoExecutor.ExecuteReader(Command);

        }, Query);
    }

    /// <summary>
    /// Gets all subject-class relationships as a list of DTOs.
    /// </summary>
    /// <returns>List of clsSubjectClassData.</returns>
    public static List<clsSubjectClassData> GetSubjectClasses()
    {
        string Query = @"SELECT * FROM SubjectClasses";

        return clsAdoExecutor.ExecuteQuery(Command =>
        {
            return clsAdoExecutor.ExecuteReader<clsSubjectClassData>(Command);

        }, Query);
    }

    #endregion

    #region Checks / Counters / Maintenance

    /// <summary>
    /// Checks if a subject-class relationship exists.
    /// </summary>
    /// <param name="SubjectID">Subject identifier.</param>
    /// <param name="ClassID">Class identifier.</param>
    /// <returns>true if exists; otherwise, false.</returns>
    public static bool IsExist(int SubjectID, int ClassID)
    {
        string Query = @"SELECT R = 1 FROM SubjectClasses WHERE SubjectID = @SubjectID AND ClassID = @ClassID";

        return clsAdoExecutor.ExecuteQuery(Command =>
        {
            return clsAdoExecutor.ExecuteScalar(Command);

        }, Query, new SqlParameter[]
        {
            new SqlParameter("@SubjectID", SubjectID),
            new SqlParameter("@ClassID", ClassID)

        }) != null;
    }

    #endregion
}


