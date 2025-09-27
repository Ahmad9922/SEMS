using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// Business layer class that represents an exam schedule and encapsulates domain logic
/// for creating, updating, finding, and querying exam schedules. Persists via clsExamSchedulesDataAccess.
/// </summary>
public class clsExamSchedule
{
    #region Enums / Mode

    /// <summary>
    /// Object persistence mode.
    /// </summary>
    public enum enMode
    {
        /// <summary>
        /// New exam schedule (not saved yet).
        /// </summary>
        AddNew = 1,
        /// <summary>
        /// Existing exam schedule (updates only).
        /// </summary>
        Update = 2
    }

    #endregion

    #region Properties

    public int? ScheduleID { get; set; }
    public clsClass Class { get; set; }
    public string ScheduleDescription { get; set; }
    public DateTime StartDate { get; set; }

    /// <summary>
    /// Current object mode (AddNew/Update).
    /// </summary>
    public enMode Mode { get; private set; }

    #endregion

    #region Constructors

    /// <summary>
    /// Private constructor to create a new exam schedule (AddNew mode).
    /// </summary>
    private clsExamSchedule()
    {
        ScheduleID = null;
        Class = null;
        ScheduleDescription = "";
        StartDate = DateTime.Now;
        this.Mode = enMode.AddNew;
    }

    /// <summary>
    /// Private constructor to materialize an existing exam schedule from DAL data (Update mode).
    /// </summary>
    /// <param name="ExamScheduleData">DAL DTO loaded from database.</param>
    private clsExamSchedule(clsExamScheduleDataAccess.clsExamScheduleData ExamScheduleData)
    {
        ScheduleID = ExamScheduleData.ScheduleID;
        Class = clsClass.Find(ExamScheduleData.ClassID);
        ScheduleDescription = ExamScheduleData.ScheduleDescription;
        StartDate = ExamScheduleData.StartDate;
        this.Mode = enMode.Update;
    }

    #endregion

    #region Persistence (private)

    /// <summary>
    /// Adds the current exam schedule to the database and sets <see cref="ScheduleID"/> on success.
    /// </summary>
    /// <returns>True if added; otherwise, false.</returns>
    private bool _Add()
    {
        clsExamScheduleDataAccess.clsExamScheduleData ExamScheduleData = new clsExamScheduleDataAccess.clsExamScheduleData
        {
            ClassID = this.Class.ClassID.Value,
            ScheduleDescription = this.ScheduleDescription,
            StartDate = this.StartDate
        };
        this.ScheduleID = clsExamScheduleDataAccess.Add(ExamScheduleData);
        return this.ScheduleID != null;
    }

    /// <summary>
    /// Updates the current exam schedule in the database.
    /// </summary>
    /// <returns>True if updated; otherwise, false.</returns>
    private bool _Update()
    {
        clsExamScheduleDataAccess.clsExamScheduleData ExamScheduleData = new clsExamScheduleDataAccess.clsExamScheduleData
        {
            ScheduleID = this.ScheduleID,
            ClassID = this.Class.ClassID.Value,
            ScheduleDescription = this.ScheduleDescription,
            StartDate = this.StartDate
        };
        return clsExamScheduleDataAccess.Update(ExamScheduleData);
    }

    #endregion

    #region Persistence (public)

    /// <summary>
    /// Saves the exam schedule:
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
    /// Deletes the current exam schedule by <see cref="ScheduleID"/>.
    /// </summary>
    /// <returns>True if deletion succeeded; otherwise, false.</returns>
    public bool Delete()
    {
        return clsExamScheduleDataAccess.Delete(ScheduleID.Value);
    }

    #endregion

    #region Finders / Factory (static)

    /// <summary>
    /// Finds an exam schedule by its identifier.
    /// </summary>
    /// <param name="ScheduleID">Schedule identifier.</param>
    /// <returns>clsExamSchedules instance if found; otherwise, null.</returns>
    public static clsExamSchedule Find(int ScheduleID)
    {
        clsExamScheduleDataAccess.clsExamScheduleData ExamScheduleData = new clsExamScheduleDataAccess.clsExamScheduleData { ScheduleID = ScheduleID };
        if (clsExamScheduleDataAccess.GetByID(ExamScheduleData))
        {
            return new clsExamSchedule(ExamScheduleData);
        }
        else
        {
            return null;
        }
    }

    /// <summary>
    /// Factory: creates a new exam schedule (AddNew mode) without persisting.
    /// </summary>
    /// <returns>New clsExamSchedules in AddNew mode.</returns>
    public static clsExamSchedule AddNewExamSchedule()
    {
        return new clsExamSchedule();
    }

    /// <summary>
    /// Static delete by identifier.
    /// </summary>
    /// <param name="ScheduleID">Schedule identifier.</param>
    /// <returns>True if deletion succeeded; otherwise, false.</returns>
    public static bool Delete(int ScheduleID)
    {
        return clsExamScheduleDataAccess.Delete(ScheduleID);
    }

    #endregion

    #region Existence / Lists (static)

    /// <summary>
    /// Checks whether an exam schedule exists by its identifier.
    /// </summary>
    /// <param name="ScheduleID">Schedule identifier.</param>
    /// <returns>True if exists; otherwise, false.</returns>
    public static bool IsExist(int ScheduleID)
    {
        return clsExamScheduleDataAccess.IsExist(ScheduleID);
    }

    /// <summary>
    /// Retrieves a list of exam schedules as DataTable (via DAL view/selection).
    /// </summary>
    /// <returns>DataTable with exam schedule details.</returns>
    public static DataTable GetList()
    {
        return clsExamScheduleDataAccess.GetList();
    }

    /// <summary>
    /// Retrieves all exam schedules as domain objects.
    /// </summary>
    /// <returns>List of clsExamSchedules.</returns>
    public static List<clsExamSchedule> GetExamSchedules()
    {
        return clsExamScheduleDataAccess.GetExamSchedules().Select(ES => new clsExamSchedule(ES)).ToList();
    }

    #endregion
}


