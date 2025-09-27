using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// Business layer class that represents a class and encapsulates domain logic
/// for creating, updating, finding, and querying classes. Persists via clsClassesDataAccess.
/// </summary>
public class clsClass
{
    #region Enums / Mode

    /// <summary>
    /// Object persistence mode.
    /// </summary>
    public enum enMode
    {
        /// <summary>
        /// New class (not saved yet).
        /// </summary>
        AddNew = 1,
        /// <summary>
        /// Existing class (updates only).
        /// </summary>
        Update = 2
    }

    #endregion

    #region Properties

    public int? ClassID { get; set; }
    public string ClassName { get; set; }
    public bool IsActive { get; set; }

    /// <summary>
    /// Current object mode (AddNew/Update).
    /// </summary>
    public enMode Mode { get; private set; }

    #endregion

    #region Constructors

    /// <summary>
    /// Private constructor to create a new class (AddNew mode).
    /// </summary>
    private clsClass()
    {
        ClassID = null;
        ClassName = "";
        IsActive = true;
        this.Mode = enMode.AddNew;
    }

    /// <summary>
    /// Private constructor to materialize an existing class from DAL data (Update mode).
    /// </summary>
    /// <param name="ClassData">DAL DTO loaded from database.</param>
    private clsClass(clsClassDataAccess.clsClassData ClassData)
    {
        ClassID = ClassData.ClassID;
        ClassName = ClassData.ClassName;
        IsActive = ClassData.IsActive;
        this.Mode = enMode.Update;
    }

    #endregion

    #region Persistence (private)

    /// <summary>
    /// Adds the current class to the database and sets <see cref="ClassID"/> on success.
    /// </summary>
    /// <returns>True if added; otherwise, false.</returns>
    private bool _Add()
    {
        clsClassDataAccess.clsClassData ClassData = new clsClassDataAccess.clsClassData
        {
            ClassName = this.ClassName,
            IsActive = this.IsActive
        };
        this.ClassID = clsClassDataAccess.Add(ClassData);
        return this.ClassID != null;
    }

    /// <summary>
    /// Updates the current class in the database.
    /// </summary>
    /// <returns>True if updated; otherwise, false.</returns>
    private bool _Update()
    {
        clsClassDataAccess.clsClassData ClassData = new clsClassDataAccess.clsClassData
        {
            ClassID = this.ClassID,
            ClassName = this.ClassName,
            IsActive = this.IsActive
        };
        return clsClassDataAccess.Update(ClassData);
    }

    #endregion

    #region Persistence (public)

    /// <summary>
    /// Saves the class:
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
    /// Deletes the current class by <see cref="ClassID"/>.
    /// </summary>
    /// <returns>True if deletion succeeded; otherwise, false.</returns>
    public bool Delete()
    {
        return clsClassDataAccess.Delete(ClassID.Value);
    }

    #endregion

    #region Finders / Factory (static)

    /// <summary>
    /// Finds a class by its identifier.
    /// </summary>
    /// <param name="ClassID">Class identifier.</param>
    /// <returns>clsClasses instance if found; otherwise, null.</returns>
    public static clsClass Find(int ClassID)
    {
        clsClassDataAccess.clsClassData ClassData = new clsClassDataAccess.clsClassData { ClassID = ClassID };
        if (clsClassDataAccess.GetByID(ClassData))
        {
            return new clsClass(ClassData);
        }
        else
        {
            return null;
        }
    }

    /// <summary>
    /// Finds a class by Class Name.
    /// </summary>
    /// <param name="ClassName">Class Name.</param>
    /// <returns>clsClasses instance if found; otherwise, null.</returns>
    public static clsClass Find(string ClassName)
    {
        clsClassDataAccess.clsClassData ClassData = new clsClassDataAccess.clsClassData { ClassName = ClassName };
        if (clsClassDataAccess.GetByClassName(ClassData))
        {
            return new clsClass(ClassData);
        }
        else
        {
            return null;
        }
    }

    /// <summary>
    /// Factory: creates a new class (AddNew mode) without persisting.
    /// </summary>
    /// <returns>New clsClasses in AddNew mode.</returns>
    public static clsClass AddNewClass()
    {
        return new clsClass();
    }

    /// <summary>
    /// Static delete by identifier.
    /// </summary>
    /// <param name="ClassID">Class identifier.</param>
    /// <returns>True if deletion succeeded; otherwise, false.</returns>
    public static bool Delete(int ClassID)
    {
        return clsClassDataAccess.Delete(ClassID);
    }

    #endregion

    #region Existence / Lists (static)

    /// <summary>
    /// Checks whether a class exists by its identifier.
    /// </summary>
    /// <param name="ClassID">Class identifier.</param>
    /// <returns>True if exists; otherwise, false.</returns>
    public static bool IsExist(int ClassID)
    {
        return clsClassDataAccess.IsExist(ClassID);
    }

    /// <summary>
    /// Retrieves a list of classes as DataTable (via DAL view/selection).
    /// </summary>
    /// <returns>DataTable with classes details.</returns>
    public static DataTable GetList()
    {
        return clsClassDataAccess.GetList();
    }

    /// <summary>
    /// Retrieves all classes as domain objects.
    /// </summary>
    /// <returns>List of clsClasses.</returns>
    public static List<clsClass> GetClasses()
    {
        return clsClassDataAccess.GetClasses().Select(C => new clsClass(C)).ToList();
    }

    #endregion
}


