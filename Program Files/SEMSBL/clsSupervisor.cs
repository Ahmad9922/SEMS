using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using SEMSBL;

/// <summary>
/// Business layer class that represents a supervisor and encapsulates domain logic
/// for creating, updating, finding, and querying supervisors. Persists via clsSupervisorsDataAccess.
/// </summary>
public class clsSupervisor : clsPerson
{
    #region Enums / Mode

    /// <summary>
    /// Object persistence mode.
    /// </summary>
    public enum enMode
    {
        /// <summary>
        /// New supervisor (not saved yet).
        /// </summary>
        AddNew = 1,
        /// <summary>
        /// Existing supervisor (updates only).
        /// </summary>
        Update = 2
    }

    #endregion

    #region Properties

    public int? SupervisorID { get; set; }

    /// <summary>
    /// Current object mode (AddNew/Update).
    /// </summary>
    public enMode Mode { get; private set; }

    #endregion

    #region Constructors

    /// <summary>
    /// Private constructor to create a new supervisor (AddNew mode).
    /// </summary>
    private clsSupervisor()
    {
        SupervisorID = null;
        this.Mode = enMode.AddNew;
    }

    /// <summary>
    /// Private constructor to materialize an existing supervisor from DAL data (Update mode).
    /// </summary>
    /// <param name="SupervisorData">DAL DTO loaded from database.</param>
    private clsSupervisor(clsSupervisorDataAccess.clsSupervisorData SupervisorData)
    {
        SupervisorID = SupervisorData.SupervisorID;
        this.Mode = enMode.Update;
    }

    #endregion

    #region Persistence (private)

    /// <summary>
    /// Adds the current supervisor to the database and sets <see cref="SupervisorID"/> on success.
    /// </summary>
    /// <returns>True if added; otherwise, false.</returns>
    private bool _Add()
    {
        if (!base.Save())
            return false;

        clsSupervisorDataAccess.clsSupervisorData SupervisorData = new clsSupervisorDataAccess.clsSupervisorData
        {
            SupervisorID = this.SupervisorID,
            PersonID = this.PersonID.Value,
        };
        this.SupervisorID = clsSupervisorDataAccess.Add(SupervisorData);
        return this.SupervisorID != null;
    }

    /// <summary>
    /// Updates the current supervisor in the database.
    /// </summary>
    /// <returns>True if updated; otherwise, false.</returns>
    private bool _Update()
    {
        if (!base.Save())
            return false;

        clsSupervisorDataAccess.clsSupervisorData SupervisorData = new clsSupervisorDataAccess.clsSupervisorData
        {
            SupervisorID = this.SupervisorID,
            PersonID = this.PersonID.Value,
        };
        return clsSupervisorDataAccess.Update(SupervisorData);
    }

    #endregion

    #region Persistence (public)

    /// <summary>
    /// Saves the supervisor:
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
    /// Deletes the current supervisor by <see cref="SupervisorID"/>.
    /// </summary>
    /// <returns>True if deletion succeeded; otherwise, false.</returns>
    public bool Delete()
    {
        return clsSupervisorDataAccess.Delete(SupervisorID.Value);
    }

    #endregion

    #region Finders / Factory (static)

    /// <summary>
    /// Finds a supervisor by its identifier.
    /// </summary>
    /// <param name="SupervisorID">Supervisor identifier.</param>
    /// <returns>clsSupervisors instance if found; otherwise, null.</returns>
    public static clsSupervisor Find(int SupervisorID)
    {
        clsSupervisorDataAccess.clsSupervisorData SupervisorData = new clsSupervisorDataAccess.clsSupervisorData { SupervisorID = SupervisorID };
        if (clsSupervisorDataAccess.GetByID(SupervisorData))
        {
            return new clsSupervisor(SupervisorData);
        }
        else
        {
            return null;
        }
    }

    /// <summary>
    /// Factory: creates a new supervisor (AddNew mode) without persisting.
    /// </summary>
    /// <returns>New clsSupervisors in AddNew mode.</returns>
    public static clsSupervisor AddNewSupervisor()
    {
        return new clsSupervisor();
    }

    /// <summary>
    /// Static delete by identifier.
    /// </summary>
    /// <param name="SupervisorID">Supervisor identifier.</param>
    /// <returns>True if deletion succeeded; otherwise, false.</returns>
    public static bool Delete(int SupervisorID)
    {
        return clsSupervisorDataAccess.Delete(SupervisorID);
    }

    #endregion

    #region Existence / Lists (static)

    /// <summary>
    /// Checks whether a supervisor exists by its identifier.
    /// </summary>
    /// <param name="SupervisorID">Supervisor identifier.</param>
    /// <returns>True if exists; otherwise, false.</returns>
    public static bool IsExist(int SupervisorID)
    {
        return clsSupervisorDataAccess.IsExist(SupervisorID);
    }

    /// <summary>
    /// Checks whether a supervisor exists by its name.
    /// </summary>
    /// <param name="SupervisorName">Supervisor name.</param>
    /// <returns>True if exists; otherwise, false.</returns>
    public static bool IsExistByPersonID(int PersonID)
    {
        return clsSupervisorDataAccess.IsExistByPersonID(PersonID);
    }

    /// <summary>
    /// Retrieves a list of supervisors as DataTable (via DAL view/selection).
    /// </summary>
    /// <returns>DataTable with supervisors details.</returns>
    public static DataTable GetList()
    {
        return clsSupervisorDataAccess.GetList();
    }

    /// <summary>
    /// Retrieves all supervisors as domain objects.
    /// </summary>
    /// <returns>List of clsSupervisors.</returns>
    public static List<clsSupervisor> GetSupervisors()
    {
        return clsSupervisorDataAccess.GetSupervisors().Select(S => new clsSupervisor(S)).ToList();
    }

    #endregion
}


