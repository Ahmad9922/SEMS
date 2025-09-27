using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Xml.Linq;

/// <summary>
/// Business layer class that represents a subject and encapsulates domain logic
/// for creating, updating, finding, and querying subjects. Persists via clsSubjectsDataAccess.
/// </summary>
public class clsSubject
{
    #region Enums / Mode

    /// <summary>
    /// Object persistence mode.
    /// </summary>
    public enum enMode
    {
        /// <summary>
        /// New subject (not saved yet).
        /// </summary>
        AddNew = 1,
        /// <summary>
        /// Existing subject (updates only).
        /// </summary>
        Update = 2
    }

    #endregion

    #region Properties

    public int? SubjectID { get; set; }
    public string SubjectName { get; set; }

    /// <summary>
    /// Current object mode (AddNew/Update).
    /// </summary>
    public enMode Mode { get; private set; }

    #endregion

    #region Constructors

    /// <summary>
    /// Private constructor to create a new subject (AddNew mode).
    /// </summary>
    private clsSubject()
    {
        SubjectID = null;
        SubjectName = "";
        this.Mode = enMode.AddNew;
    }

    /// <summary>
    /// Private constructor to materialize an existing subject from DAL data (Update mode).
    /// </summary>
    /// <param name="SubjectData">DAL DTO loaded from database.</param>
    private clsSubject(clsSubjectDataAccess.clsSubjectData SubjectData)
    {
        SubjectID = SubjectData.SubjectID;
        SubjectName = SubjectData.SubjectName;
        this.Mode = enMode.Update;
    }

    #endregion

    #region Persistence (private)

    /// <summary>
    /// Adds the current subject to the database and sets <see cref="SubjectID"/> on success.
    /// </summary>
    /// <returns>True if added; otherwise, false.</returns>
    private bool _Add()
    {
        clsSubjectDataAccess.clsSubjectData SubjectData = new clsSubjectDataAccess.clsSubjectData
        {
            SubjectName = this.SubjectName
        };
        this.SubjectID = clsSubjectDataAccess.Add(SubjectData);
        return this.SubjectID != null;
    }

    /// <summary>
    /// Updates the current subject in the database.
    /// </summary>
    /// <returns>True if updated; otherwise, false.</returns>
    private bool _Update()
    {
        clsSubjectDataAccess.clsSubjectData SubjectData = new clsSubjectDataAccess.clsSubjectData
        {
            SubjectID = this.SubjectID,
            SubjectName = this.SubjectName
        };
        return clsSubjectDataAccess.Update(SubjectData);
    }

    #endregion

    #region Persistence (public)

    /// <summary>
    /// Saves the subject:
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
                else
                {
                    return false;
                }
            case enMode.Update:
                return _Update();
        }
        return false;
    }

    /// <summary>
    /// Deletes the current subject by <see cref="SubjectID"/>.
    /// </summary>
    /// <returns>True if deletion succeeded; otherwise, false.</returns>
    public bool Delete()
    {
        return clsSubjectDataAccess.Delete(SubjectID.Value);
    }

    public bool DeleteSubjectClasses()
    {
        return clsSubjectClassesDataAccess.DeleteSubjectClasses(SubjectID.Value);
    }

    #endregion

    #region Finders / Factory (static)

    /// <summary>
    /// Finds a subject by its identifier.
    /// </summary>
    /// <param name="SubjectID">Subject identifier.</param>
    /// <returns>clsSubjects instance if found; otherwise, null.</returns>
    public static clsSubject Find(int SubjectID)
    {
        clsSubjectDataAccess.clsSubjectData SubjectData = new clsSubjectDataAccess.clsSubjectData { SubjectID = SubjectID };
        if (clsSubjectDataAccess.GetByID(SubjectData))
        {
            return new clsSubject(SubjectData);
        }
        else
        {
            return null;
        }
    }

    /// <summary>
    /// Factory: creates a new subject (AddNew mode) without persisting.
    /// </summary>
    /// <returns>New clsSubjects in AddNew mode.</returns>
    public static clsSubject AddNewSubject()
    {
        return new clsSubject();
    }

    /// <summary>
    /// Static delete by identifier.
    /// </summary>
    /// <param name="SubjectID">Subject identifier.</param>
    /// <returns>True if deletion succeeded; otherwise, false.</returns>
    public static bool Delete(int SubjectID)
    {
        return clsSubjectDataAccess.Delete(SubjectID);
    }

    #endregion

    #region Existence / Lists (static)

    /// <summary>
    /// Checks whether a subject exists by its identifier.
    /// </summary>
    /// <param name="SubjectID">Subject identifier.</param>
    /// <returns>True if exists; otherwise, false.</returns>
    public static bool IsExist(int SubjectID)
    {
        return clsSubjectDataAccess.IsExist(SubjectID);
    }

    /// <summary>
    /// Checks whether a subject exists by its name.
    /// </summary>
    /// <param name="SubjectName">Subject name.</param>
    /// <returns>True if exists; otherwise, false.</returns>
    public static bool IsExist(string SubjectName)
    {
        return clsSubjectDataAccess.IsExist(SubjectName);
    }

    /// <summary>
    /// Retrieves a list of subjects as DataTable (via DAL view/selection).
    /// </summary>
    /// <returns>DataTable with subjects details.</returns>
    public static DataTable GetList()
    {
        return clsSubjectDataAccess.GetList();
    }

    /// <summary>
    /// Retrieves all subjects as domain objects.
    /// </summary>
    /// <returns>List of clsSubjects.</returns>
    public static List<clsSubject> GetSubjects()
    {
        return clsSubjectDataAccess.GetSubjects().Select(S => new clsSubject(S)).ToList();
    }

    #endregion
}


