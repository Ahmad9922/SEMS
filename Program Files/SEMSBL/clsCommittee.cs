using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// Business layer class that represents a committee and encapsulates domain logic
/// for creating, updating, finding, and querying committees. Persists via clsCommitteesDataAccess.
/// </summary>
public class clsCommittee
{
    #region Enums / Mode

    /// <summary>
    /// Object persistence mode.
    /// </summary>
    public enum enMode
    {
        /// <summary>
        /// New committee (not saved yet).
        /// </summary>
        AddNew = 1,
        /// <summary>
        /// Existing committee (updates only).
        /// </summary>
        Update = 2
    }

    #endregion

    #region Properties

    public int? CommitteeID { get; set; }
    public int CommitteeNumber { get; set; }
    public string CommitteeName { get; set; }

    /// <summary>
    /// Current object mode (AddNew/Update).
    /// </summary>
    public enMode Mode { get; private set; }

    #endregion

    #region Constructors

    /// <summary>
    /// Private constructor to create a new committee (AddNew mode).
    /// </summary>
    private clsCommittee()
    {
        CommitteeID = null;
        CommitteeNumber = 0;
        CommitteeName = "";
        this.Mode = enMode.AddNew;
    }

    /// <summary>
    /// Private constructor to materialize an existing committee from DAL data (Update mode).
    /// </summary>
    /// <param name="CommitteeData">DAL DTO loaded from database.</param>
    private clsCommittee(clsCommitteeDataAccess.clsCommitteeData CommitteeData)
    {
        CommitteeID = CommitteeData.CommitteeID;
        CommitteeNumber = CommitteeData.CommitteeNumber;
        CommitteeName = CommitteeData.CommitteeName;
        this.Mode = enMode.Update;
    }

    #endregion

    #region Persistence (private)

    /// <summary>
    /// Adds the current committee to the database and sets <see cref="CommitteeID"/> on success.
    /// </summary>
    /// <returns>True if added; otherwise, false.</returns>
    private bool _Add()
    {
        clsCommitteeDataAccess.clsCommitteeData CommitteeData = new clsCommitteeDataAccess.clsCommitteeData
        {
            CommitteeNumber = this.CommitteeNumber,
            CommitteeName = this.CommitteeName
        };
        this.CommitteeID = clsCommitteeDataAccess.Add(CommitteeData);
        return this.CommitteeID != null;
    }

    /// <summary>
    /// Updates the current committee in the database.
    /// </summary>
    /// <returns>True if updated; otherwise, false.</returns>
    private bool _Update()
    {
        clsCommitteeDataAccess.clsCommitteeData CommitteeData = new clsCommitteeDataAccess.clsCommitteeData
        {
            CommitteeID = this.CommitteeID,
            CommitteeNumber = this.CommitteeNumber,
            CommitteeName = this.CommitteeName
        };
        return clsCommitteeDataAccess.Update(CommitteeData);
    }

    #endregion

    #region Persistence (public)

    /// <summary>
    /// Saves the committee:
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
    /// Deletes the current committee by <see cref="CommitteeID"/>.
    /// </summary>
    /// <returns>True if deletion succeeded; otherwise, false.</returns>
    public bool Delete()
    {
        return clsCommitteeDataAccess.Delete(CommitteeID.Value);
    }

    #endregion

    #region Finders / Factory (static)

    /// <summary>
    /// Finds a committee by its identifier.
    /// </summary>
    /// <param name="CommitteeID">Committee identifier.</param>
    /// <returns>clsCommittees instance if found; otherwise, null.</returns>
    public static clsCommittee Find(int CommitteeID)
    {
        clsCommitteeDataAccess.clsCommitteeData CommitteeData = new clsCommitteeDataAccess.clsCommitteeData { CommitteeID = CommitteeID };
        if (clsCommitteeDataAccess.GetByID(CommitteeData))
        {
            return new clsCommittee(CommitteeData);
        }
        else
        {
            return null;
        }
    }

    /// <summary>
    /// Finds a committee by Committee Number.
    /// </summary>
    /// <param name="CommitteeNumber">Committee Number.</param>
    /// <returns>clsCommittees instance if found; otherwise, null.</returns>
    public static clsCommittee FindByCommitteeNumber(int CommitteeNumber)
    {
        clsCommitteeDataAccess.clsCommitteeData CommitteeData = new clsCommitteeDataAccess.clsCommitteeData { CommitteeNumber = CommitteeNumber };
        if (clsCommitteeDataAccess.GetByCommitteeNumber(CommitteeData))
        {
            return new clsCommittee(CommitteeData);
        }
        else
        {
            return null;
        }
    }

    /// <summary>
    /// Factory: creates a new committee (AddNew mode) without persisting.
    /// </summary>
    /// <returns>New clsCommittees in AddNew mode.</returns>
    public static clsCommittee AddNewCommittee()
    {
        return new clsCommittee();
    }

    /// <summary>
    /// Static delete by identifier.
    /// </summary>
    /// <param name="CommitteeID">Committee identifier.</param>
    /// <returns>True if deletion succeeded; otherwise, false.</returns>
    public static bool Delete(int CommitteeID)
    {
        return clsCommitteeDataAccess.Delete(CommitteeID);
    }

    #endregion

    #region Existence / Lists (static)

    /// <summary>
    /// Checks whether a committee exists by its identifier.
    /// </summary>
    /// <param name="CommitteeID">Committee identifier.</param>
    /// <returns>True if exists; otherwise, false.</returns>
    public static bool IsExist(int CommitteeID)
    {
        return clsCommitteeDataAccess.IsExist(CommitteeID);
    }

    /// <summary>
    /// Checks whether a committee exists by its number.
    /// </summary>
    /// <param name="CommitteeNumber">Committee number.</param>
    /// <returns>True if exists; otherwise, false.</returns>
    public static bool IsExistByCommitteeNumber(int CommitteeNumber)
    {
        return clsCommitteeDataAccess.IsExistByCommitteeNumber(CommitteeNumber);
    }

    /// <summary>
    /// Retrieves a list of committees as DataTable (via DAL view/selection).
    /// </summary>
    /// <returns>DataTable with committees details.</returns>
    public static DataTable GetList()
    {
        return clsCommitteeDataAccess.GetList();
    }

    /// <summary>
    /// Retrieves all committees as domain objects.
    /// </summary>
    /// <returns>List of clsCommittees.</returns>
    public static List<clsCommittee> GetCommittees()
    {
        return clsCommitteeDataAccess.GetCommittees().Select(C => new clsCommittee(C)).ToList();
    }

    #endregion
}


