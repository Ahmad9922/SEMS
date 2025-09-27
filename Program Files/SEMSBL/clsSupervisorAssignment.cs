using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// Business layer class that represents a supervisor assignment and encapsulates domain logic
/// for creating, updating, finding, and querying supervisor assignments. Persists via clsSupervisorAssignmentsDataAccess.
/// </summary>
public class clsSupervisorAssignment
{
    #region Enums / Mode

    /// <summary>
    /// Object persistence mode.
    /// </summary>
    public enum enMode
    {
        /// <summary>
        /// New supervisor assignment (not saved yet).
        /// </summary>
        AddNew = 1,
        /// <summary>
        /// Existing supervisor assignment (updates only).
        /// </summary>
        Update = 2
    }

    #endregion

    #region Properties

    public int? SupervisorAssignmentID { get; set; }
    public clsSupervisor Supervisor { get; set; }
    public clsCommittee Committee { get; set; }
    public clsScheduleDetail ScheduleDetail { get; set; }

    /// <summary>
    /// Current object mode (AddNew/Update).
    /// </summary>
    public enMode Mode { get; private set; }

    #endregion

    #region Constructors

    /// <summary>
    /// Private constructor to create a new supervisor assignment (AddNew mode).
    /// </summary>
    private clsSupervisorAssignment()
    {
        SupervisorAssignmentID = null;
        Supervisor = null;
        Committee = null;
        ScheduleDetail = null;
        this.Mode = enMode.AddNew;
    }

    /// <summary>
    /// Private constructor to materialize an existing supervisor assignment from DAL data (Update mode).
    /// </summary>
    /// <param name="SupervisorAssignmentData">DAL DTO loaded from database.</param>
    private clsSupervisorAssignment(clsSupervisorAssignmentDataAccess.clsSupervisorAssignmentData SupervisorAssignmentData)
    {
        SupervisorAssignmentID = SupervisorAssignmentData.SupervisorAssignmentID;
        Supervisor = clsSupervisor.Find(SupervisorAssignmentData.SupervisorID);
        Committee = clsCommittee.Find(SupervisorAssignmentData.CommitteeID);
        ScheduleDetail = clsScheduleDetail.Find(SupervisorAssignmentData.ScheduleDetailID);
        this.Mode = enMode.Update;
    }

    #endregion

    #region Persistence (private)

    /// <summary>
    /// Adds the current supervisor assignment to the database and sets <see cref="SupervisorAssignmentID"/> on success.
    /// </summary>
    /// <returns>True if added; otherwise, false.</returns>
    private bool _Add()
    {
        clsSupervisorAssignmentDataAccess.clsSupervisorAssignmentData SupervisorAssignmentData = new clsSupervisorAssignmentDataAccess.clsSupervisorAssignmentData
        {
            SupervisorID = this.Supervisor.SupervisorID.Value,
            CommitteeID = this.Committee.CommitteeID.Value,
            ScheduleDetailID = this.ScheduleDetail.ScheduleDetailID.Value
        };
        this.SupervisorAssignmentID = clsSupervisorAssignmentDataAccess.Add(SupervisorAssignmentData);
        return this.SupervisorAssignmentID != null;
    }

    /// <summary>
    /// Updates the current supervisor assignment in the database.
    /// </summary>
    /// <returns>True if updated; otherwise, false.</returns>
    private bool _Update()
    {
        clsSupervisorAssignmentDataAccess.clsSupervisorAssignmentData SupervisorAssignmentData = new clsSupervisorAssignmentDataAccess.clsSupervisorAssignmentData
        {
            SupervisorAssignmentID = this.SupervisorAssignmentID,
            SupervisorID = this.Supervisor.SupervisorID.Value,
            CommitteeID = this.Committee.CommitteeID.Value,
            ScheduleDetailID = this.ScheduleDetail.ScheduleDetailID.Value
        };
        return clsSupervisorAssignmentDataAccess.Update(SupervisorAssignmentData);
    }

    #endregion

    #region Persistence (public)

    /// <summary>
    /// Saves the supervisor assignment:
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
    /// Deletes the current supervisor assignment by <see cref="SupervisorAssignmentID"/>.
    /// </summary>
    /// <returns>True if deletion succeeded; otherwise, false.</returns>
    public bool Delete()
    {
        return clsSupervisorAssignmentDataAccess.Delete(SupervisorAssignmentID.Value);
    }

    #endregion

    #region Finders / Factory (static)

    /// <summary>
    /// Finds a supervisor assignment by its identifier.
    /// </summary>
    /// <param name="SupervisorAssignmentID">Supervisor assignment identifier.</param>
    /// <returns>clsSupervisorAssignments instance if found; otherwise, null.</returns>
    public static clsSupervisorAssignment Find(int SupervisorAssignmentID)
    {
        clsSupervisorAssignmentDataAccess.clsSupervisorAssignmentData SupervisorAssignmentData = new clsSupervisorAssignmentDataAccess.clsSupervisorAssignmentData { SupervisorAssignmentID = SupervisorAssignmentID };
        if (clsSupervisorAssignmentDataAccess.GetByID(SupervisorAssignmentData))
        {
            return new clsSupervisorAssignment(SupervisorAssignmentData);
        }
        else
        {
            return null;
        }
    }

    /// <summary>
    /// Factory: creates a new supervisor assignment (AddNew mode) without persisting.
    /// </summary>
    /// <returns>New clsSupervisorAssignments in AddNew mode.</returns>
    public static clsSupervisorAssignment AddNewSupervisorAssignment()
    {
        return new clsSupervisorAssignment();
    }

    /// <summary>
    /// Static delete by identifier.
    /// </summary>
    /// <param name="SupervisorAssignmentID">Supervisor assignment identifier.</param>
    /// <returns>True if deletion succeeded; otherwise, false.</returns>
    public static bool Delete(int SupervisorAssignmentID)
    {
        return clsSupervisorAssignmentDataAccess.Delete(SupervisorAssignmentID);
    }

    #endregion

    #region Existence / Lists (static)

    /// <summary>
    /// Checks whether a supervisor assignment exists by its identifier.
    /// </summary>
    /// <param name="SupervisorAssignmentID">Supervisor assignment identifier.</param>
    /// <returns>True if exists; otherwise, false.</returns>
    public static bool IsExist(int SupervisorAssignmentID)
    {
        return clsSupervisorAssignmentDataAccess.IsExist(SupervisorAssignmentID);
    }

    /// <summary>
    /// Retrieves a list of supervisor assignments as DataTable (via DAL view/selection).
    /// </summary>
    /// <returns>DataTable with supervisor assignment details.</returns>
    public static DataTable GetList()
    {
        return clsSupervisorAssignmentDataAccess.GetList();
    }

    /// <summary>
    /// Retrieves all supervisor assignments as domain objects.
    /// </summary>
    /// <returns>List of clsSupervisorAssignments.</returns>
    public static List<clsSupervisorAssignment> GetSupervisorAssignments()
    {
        return clsSupervisorAssignmentDataAccess.GetSupervisorAssignments().Select(SA => new clsSupervisorAssignment(SA)).ToList();
    }

    #endregion
}


