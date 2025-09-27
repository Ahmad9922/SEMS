using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// Business layer class that represents an exam result and encapsulates domain logic
/// for creating, updating, finding, and querying exam results. Persists via clsExamResultsDataAccess.
/// </summary>
public class clsExamResult
{
    #region Enums / Mode

    /// <summary>
    /// Object persistence mode.
    /// </summary>
    public enum enMode
    {
        /// <summary>
        /// New exam result (not saved yet).
        /// </summary>
        AddNew = 1,
        /// <summary>
        /// Existing exam result (updates only).
        /// </summary>
        Update = 2
    }

    #endregion

    #region Properties

    public int? ResultID { get; set; }
    public clsStudent Student { get; set; }
    public clsExam Exam { get; set; }
    public decimal Score { get; set; }

    /// <summary>
    /// Current object mode (AddNew/Update).
    /// </summary>
    public enMode Mode { get; private set; }

    #endregion

    #region Constructors

    /// <summary>
    /// Private constructor to create a new exam result (AddNew mode).
    /// </summary>
    private clsExamResult()
    {
        ResultID = null;
        Student = null;
        Exam = null;
        Score = 0;
        this.Mode = enMode.AddNew;
    }

    /// <summary>
    /// Private constructor to materialize an existing exam result from DAL data (Update mode).
    /// </summary>
    /// <param name="ExamResultData">DAL DTO loaded from database.</param>
    private clsExamResult(clsExamResultDataAccess.clsExamResultData ExamResultData)
    {
        ResultID = ExamResultData.ResultID;
        Student = clsStudent.Find(ExamResultData.StudentID);
        Exam = clsExam.Find(ExamResultData.ExamID);
        Score = ExamResultData.Score;
        this.Mode = enMode.Update;
    }

    #endregion

    #region Persistence (private)

    /// <summary>
    /// Adds the current exam result to the database and sets <see cref="ResultID"/> on success.
    /// </summary>
    /// <returns>True if added; otherwise, false.</returns>
    private bool _Add()
    {
        clsExamResultDataAccess.clsExamResultData ExamResultData = new clsExamResultDataAccess.clsExamResultData
        {
            StudentID = this.Student.StudentID.Value,
            ExamID = this.Exam.ExamID.Value,
            Score = this.Score
        };
        this.ResultID = clsExamResultDataAccess.Add(ExamResultData);
        return this.ResultID != null;
    }

    /// <summary>
    /// Updates the current exam result in the database.
    /// </summary>
    /// <returns>True if updated; otherwise, false.
    /// </summary>
    private bool _Update()
    {
        clsExamResultDataAccess.clsExamResultData ExamResultData = new clsExamResultDataAccess.clsExamResultData
        {
            ResultID = this.ResultID,
            StudentID = this.Student.StudentID.Value,
            ExamID = this.Exam.ExamID.Value,
            Score = this.Score
        };
        return clsExamResultDataAccess.Update(ExamResultData);
    }

    #endregion

    #region Persistence (public)

    /// <summary>
    /// Saves the exam result:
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
    /// Deletes the current exam result by <see cref="ResultID"/>.
    /// </summary>
    /// <returns>True if deletion succeeded; otherwise, false.</returns>
    public bool Delete()
    {
        return clsExamResultDataAccess.Delete(ResultID.Value);
    }

    #endregion

    #region Finders / Factory (static)

    /// <summary>
    /// Finds an exam result by its identifier.
    /// </summary>
    /// <param name="ResultID">Result identifier.</param>
    /// <returns>clsExamResults instance if found; otherwise, null.</returns>
    public static clsExamResult Find(int ResultID)
    {
        clsExamResultDataAccess.clsExamResultData ExamResultData = new clsExamResultDataAccess.clsExamResultData { ResultID = ResultID };
        if (clsExamResultDataAccess.GetByID(ExamResultData))
        {
            return new clsExamResult(ExamResultData);
        }
        else
        {
            return null;
        }
    }

    /// <summary>
    /// Factory: creates a new exam result (AddNew mode) without persisting.
    /// </summary>
    /// <returns>New clsExamResults in AddNew mode.</returns>
    public static clsExamResult AddNewExamResult()
    {
        return new clsExamResult();
    }

    /// <summary>
    /// Static delete by identifier.
    /// </summary>
    /// <param name="ResultID">Result identifier.</param>
    /// <returns>True if deletion succeeded; otherwise, false.</returns>
    public static bool Delete(int ResultID)
    {
        return clsExamResultDataAccess.Delete(ResultID);
    }

    #endregion

    #region Existence / Lists (static)

    /// <summary>
    /// Checks whether an exam result exists by its identifier.
    /// </summary>
    /// <param name="ResultID">Result identifier.</param>
    /// <returns>True if exists; otherwise, false.</returns>
    public static bool IsExist(int ResultID)
    {
        return clsExamResultDataAccess.IsExist(ResultID);
    }

    /// <summary>
    /// Retrieves a list of exam results as DataTable (via DAL view/selection).
    /// </summary>
    /// <returns>DataTable with exam results details.</returns>
    public static DataTable GetList()
    {
        return clsExamResultDataAccess.GetList();
    }

    /// <summary>
    /// Retrieves all exam results as domain objects.
    /// </summary>
    /// <returns>List of clsExamResults.</returns>
    public static List<clsExamResult> GetExamResults()
    {
        return clsExamResultDataAccess.GetExamResults().Select(ER => new clsExamResult(ER)).ToList();
    }

    #endregion
}


