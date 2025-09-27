using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// Business layer class that represents a subject-class relationship and encapsulates domain logic
/// for creating, updating, finding, and querying subject-class relationships. 
/// Persists via clsSubjectClassesDataAccess.
/// </summary>
public class clsSubjectClass
{
    #region Enums / Mode

    /// <summary>
    /// Object persistence mode.
    /// </summary>
    public enum enMode
    {
        /// <summary>
        /// New subject-class relationship (not saved yet).
        /// </summary>
        AddNew = 1,
        /// <summary>
        /// Existing subject-class relationship (updates only).
        /// </summary>
        Update = 2
    }

    #endregion

    #region Properties

    public int? SubjectClassID { get; set; }
    public clsSubject Subject { get; set; }
    public clsClass Class { get; set; }

    /// <summary>
    /// Current object mode (AddNew/Update).
    /// </summary>
    public enMode Mode { get; private set; }

    #endregion

    #region Constructors

    /// <summary>
    /// Private constructor to create a new subject-class relationship (AddNew mode).
    /// </summary>
    private clsSubjectClass()
    {
        SubjectClassID = null;
        Subject = null;
        Class = null;
        this.Mode = enMode.AddNew;
    }

    /// <summary>
    /// Private constructor to materialize an existing subject-class relationship from DAL data (Update mode).
    /// </summary>
    /// <param name="SubjectClassData">DAL DTO loaded from database.</param>
    private clsSubjectClass(clsSubjectClassesDataAccess.clsSubjectClassData SubjectClassData)
    {
        SubjectClassID = SubjectClassData.SubjectClassID;
        Subject = clsSubject.Find(SubjectClassData.SubjectID);
        Class = clsClass.Find(SubjectClassData.ClassID);
        this.Mode = enMode.Update;
    }

    #endregion

    #region Persistence (private)

    /// <summary>
    /// Adds the current subject-class relationship to the database.
    /// </summary>
    /// <returns>True if added; otherwise, false.</returns>
    private bool _Add()
    {
        var SubjectClassData = new clsSubjectClassesDataAccess.clsSubjectClassData
        {
            SubjectID = this.Subject.SubjectID.Value,
            ClassID = this.Class.ClassID.Value
        };

        this.SubjectClassID = clsSubjectClassesDataAccess.Add(SubjectClassData);
        return this.SubjectClassID != null;
    }

    /// <summary>
    /// Updates the current subject-class relationship in the database.
    /// </summary>
    /// <returns>True if updated; otherwise, false.</returns>
    private bool _Update()
    {
        var SubjectClassData = new clsSubjectClassesDataAccess.clsSubjectClassData
        {
            SubjectClassID = this.SubjectClassID,
            SubjectID = this.Subject.SubjectID.Value,
            ClassID = this.Class.ClassID.Value
        };

        return clsSubjectClassesDataAccess.Update(SubjectClassData);
    }

    #endregion

    #region Persistence (public)

    /// <summary>
    /// Saves the subject-class relationship:
    /// - If in AddNew mode, inserts and switches to Update mode on success.
    /// - If in Update mode, updates the record.
    /// </summary>
    /// <returns>True if the operation succeeded; otherwise, false.</returns>
    public bool Save()
    {
        switch (Mode)
        {
            case enMode.AddNew:
                if (_Add())
                {
                    Mode = enMode.Update;
                    return true;
                }
                return false;

            case enMode.Update:
                return _Update();
        }
        return false;
    }

    /// <summary>
    /// Deletes the current subject-class relationship.
    /// </summary>
    /// <returns>True if deletion succeeded; otherwise, false.</returns>
    public bool Delete()
    {
        return clsSubjectClassesDataAccess.Delete(Subject.SubjectID.Value, Class.ClassID.Value);
    }

    public bool DeleteSubjectClasses()
    {
        return clsSubjectClassesDataAccess.DeleteSubjectClasses(Subject.SubjectID.Value);
    }

    #endregion

    #region Finders / Factory (static)

    /// <summary>
    /// Finds a subject-class relationship by its identifier.
    /// </summary>
    /// <param name="SubjectClassID">SubjectClass identifier.</param>
    /// <returns>clsSubjectClass instance if found; otherwise, null.</returns>
    public static clsSubjectClass Find(int SubjectClassID)
    {
        var SubjectClassData = new clsSubjectClassesDataAccess.clsSubjectClassData { SubjectClassID = SubjectClassID };
        if (clsSubjectClassesDataAccess.GetByID(SubjectClassData))
        {
            return new clsSubjectClass(SubjectClassData);
        }
        else
        {
            return null;
        }
    }

    /// <summary>
    /// Finds a subject-class relationship by subject and class identifiers.
    /// </summary>
    /// <param name="SubjectID">Subject identifier.</param>
    /// <param name="ClassID">Class identifier.</param>
    /// <returns>clsSubjectClass instance if found; otherwise, null.</returns>
    public static clsSubjectClass Find(int SubjectID, int ClassID)
    {
        var SubjectClassData = new clsSubjectClassesDataAccess.clsSubjectClassData { SubjectID = SubjectID, ClassID = ClassID };
        if (clsSubjectClassesDataAccess.GetByClassIDAndSubjectID(SubjectClassData))
        {
            return new clsSubjectClass(SubjectClassData);
        }
        else
        {
            return null;
        }
    }

    /// <summary>
    /// Factory: creates a new subject-class relationship (AddNew mode) without persisting.
    /// </summary>
    /// <returns>New clsSubjectClass in AddNew mode.</returns>
    public static clsSubjectClass AddNewSubjectClass()
    {
        return new clsSubjectClass();
    }

    /// <summary>
    /// Static delete by identifiers.
    /// </summary>
    /// <param name="SubjectID">Subject identifier.</param>
    /// <param name="ClassID">Class identifier.</param>
    /// <returns>True if deletion succeeded; otherwise, false.</returns>
    public static bool Delete(int SubjectID, int ClassID)
    {
        return clsSubjectClassesDataAccess.Delete(SubjectID, ClassID);
    }

    #endregion

    #region Existence / Lists (static)

    /// <summary>
    /// Checks whether a subject-class relationship exists by its identifiers.
    /// </summary>
    /// <param name="SubjectID">Subject identifier.</param>
    /// <param name="ClassID">Class identifier.</param>
    /// <returns>True if exists; otherwise, false.</returns>
    public static bool IsExist(int SubjectID, int ClassID)
    {
        return clsSubjectClassesDataAccess.IsExist(SubjectID, ClassID);
    }

    /// <summary>
    /// Retrieves a list of subject-class relationships as DataTable (via DAL view/selection).
    /// </summary>
    /// <returns>DataTable with subject-class details.</returns>
    public static DataTable GetList()
    {
        return clsSubjectClassesDataAccess.GetList();
    }

    /// <summary>
    /// Retrieves all subject-class relationships as domain objects.
    /// </summary>
    /// <returns>List of clsSubjectClass.</returns>
    public static List<clsSubjectClass> GetSubjectClasses()
    {
        return clsSubjectClassesDataAccess.GetSubjectClasses().Select(SC => new clsSubjectClass(SC)).ToList();
    }

    #endregion
}


