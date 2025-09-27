using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// Business layer class that represents a schedule detail and encapsulates domain logic
/// for creating, updating, finding, and querying schedule details. Persists via clsScheduleDetailsDataAccess.
/// </summary>
public class clsScheduleDetail
{
    #region Enums / Mode

    /// <summary>
    /// Object persistence mode.
    /// </summary>
    public enum enMode
    {
        /// <summary>
        /// New schedule detail (not saved yet).
        /// </summary>
        AddNew = 1,
        /// <summary>
        /// Existing schedule detail (updates only).
        /// </summary>
        Update = 2
    }

    #endregion

    #region Properties

    public int? ScheduleDetailID { get; set; }
    public clsExamSchedule Schedule { get; set; }
    public DayOfWeek DayOfWeek { get; set; }
    public DateTime ExamDate { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public clsExam Exam { get; set; }
    public clsSubject Subject { get; set; }

    /// <summary>
    /// Current object mode (AddNew/Update).
    /// </summary>
    public enMode Mode { get; private set; }

    #endregion

    #region Constructors

    /// <summary>
    /// Private constructor to create a new schedule detail (AddNew mode).
    /// </summary>
    private clsScheduleDetail()
    {
        ScheduleDetailID = null;
        Schedule = null;
        DayOfWeek = DateTime.Now.DayOfWeek;
        ExamDate = DateTime.Now.Date;
        StartTime = TimeSpan.Zero;
        EndTime = TimeSpan.Zero;
        Exam = null;
        Subject = null;
        this.Mode = enMode.AddNew;
    }

    /// <summary>
    /// Private constructor to materialize an existing schedule detail from DAL data (Update mode).
    /// </summary>
    /// <param name="ScheduleDetailData">DAL DTO loaded from database.</param>
    private clsScheduleDetail(clsScheduleDetailDataAccess.clsScheduleDetailData ScheduleDetailData)
    {
        ScheduleDetailID = ScheduleDetailData.ScheduleDetailID;
        Schedule = clsExamSchedule.Find(ScheduleDetailData.ScheduleID);
        DayOfWeek = (DayOfWeek)ScheduleDetailData.DayOfWeek;
        ExamDate = ScheduleDetailData.ExamDate;
        StartTime = ScheduleDetailData.StartTime;
        EndTime = ScheduleDetailData.EndTime;
        Exam = clsExam.Find(ScheduleDetailData.ExamID);
        Subject = clsSubject.Find(ScheduleDetailData.SubjectID);
        this.Mode = enMode.Update;
    }

    #endregion

    #region Persistence (private)

    /// <summary>
    /// Adds the current schedule detail to the database and sets <see cref="ScheduleDetailID"/> on success.
    /// </summary>
    /// <returns>True if added; otherwise, false.</returns>
    private bool _Add()
    {
        clsScheduleDetailDataAccess.clsScheduleDetailData ScheduleDetailData = new clsScheduleDetailDataAccess.clsScheduleDetailData
        {
            ScheduleID = this.Schedule.ScheduleID.Value,
            DayOfWeek = (byte)this.DayOfWeek,
            ExamDate = this.ExamDate,
            StartTime = this.StartTime,
            EndTime = this.EndTime,
            ExamID = this.Exam.ExamID.Value,
            SubjectID = this.Subject.SubjectID.Value
        };

        this.ScheduleDetailID = clsScheduleDetailDataAccess.Add(ScheduleDetailData);
        return this.ScheduleDetailID != null;
    }

    /// <summary>
    /// Updates the current schedule detail in the database.
    /// </summary>
    /// <returns>True if updated; otherwise, false.</returns>
    private bool _Update()
    {
        clsScheduleDetailDataAccess.clsScheduleDetailData ScheduleDetailData = new clsScheduleDetailDataAccess.clsScheduleDetailData
        {
            ScheduleDetailID = this.ScheduleDetailID,
            ScheduleID = this.Schedule.ScheduleID.Value,
            DayOfWeek = (byte)this.DayOfWeek,
            ExamDate = this.ExamDate,
            StartTime = this.StartTime,
            EndTime = this.EndTime,
            ExamID = this.Exam.ExamID.Value,
            SubjectID = this.Subject.SubjectID.Value
        };
        return clsScheduleDetailDataAccess.Update(ScheduleDetailData);
    }

    #endregion

    #region Persistence (public)

    /// <summary>
    /// Saves the schedule detail:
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
    /// Deletes the current schedule detail by <see cref="ScheduleDetailID"/>.
    /// </summary>
    /// <returns>True if deletion succeeded; otherwise, false.</returns>
    public bool Delete()
    {
        return clsScheduleDetailDataAccess.Delete(ScheduleDetailID.Value);
    }

    #endregion

    #region Finders / Factory (static)

    /// <summary>
    /// Finds a schedule detail by its identifier.
    /// </summary>
    /// <param name="ScheduleDetailID">Schedule detail identifier.</param>
    /// <returns>clsScheduleDetails instance if found; otherwise, null.</returns>
    public static clsScheduleDetail Find(int ScheduleDetailID)
    {
        clsScheduleDetailDataAccess.clsScheduleDetailData ScheduleDetailData = new clsScheduleDetailDataAccess.clsScheduleDetailData { ScheduleDetailID = ScheduleDetailID };
        if (clsScheduleDetailDataAccess.GetByID(ScheduleDetailData))
        {
            return new clsScheduleDetail(ScheduleDetailData);
        }
        else
        {
            return null;
        }
    }

    /// <summary>
    /// Factory: creates a new schedule detail (AddNew mode) without persisting.
    /// </summary>
    /// <returns>New clsScheduleDetails in AddNew mode.</returns>
    public static clsScheduleDetail AddNewScheduleDetail()
    {
        return new clsScheduleDetail();
    }

    /// <summary>
    /// Static delete by identifier.
    /// </summary>
    /// <param name="ScheduleDetailID">Schedule detail identifier.</param>
    /// <returns>True if deletion succeeded; otherwise, false.</returns>
    public static bool Delete(int ScheduleDetailID)
    {
        return clsScheduleDetailDataAccess.Delete(ScheduleDetailID);
    }

    #endregion

    #region Existence / Lists (static)

    /// <summary>
    /// Checks whether a schedule detail exists by its identifier.
    /// </summary>
    /// <param name="ScheduleDetailID">Schedule detail identifier.</param>
    /// <returns>True if exists; otherwise, false.</returns>
    public static bool IsExist(int ScheduleDetailID)
    {
        return clsScheduleDetailDataAccess.IsExist(ScheduleDetailID);
    }

    /// <summary>
    /// Retrieves a list of schedule details as DataTable (via DAL view/selection).
    /// </summary>
    /// <returns>DataTable with schedule details.</returns>
    public static DataTable GetList()
    {
        return clsScheduleDetailDataAccess.GetList();
    }

    /// <summary>
    /// Retrieves all schedule details as domain objects.
    /// </summary>
    /// <returns>List of clsScheduleDetails.</returns>
    public static List<clsScheduleDetail> GetScheduleDetails()
    {
        return clsScheduleDetailDataAccess.GetScheduleDetails().Select(SD => new clsScheduleDetail(SD)).ToList();
    }

    #endregion
}
