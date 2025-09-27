using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// Business layer class that represents an exam and encapsulates domain logic
/// for creating, updating, finding, and querying exams. Persists via clsExamsDataAccess.
/// </summary>
public class clsExam
{
    #region Enums / Mode

    /// <summary>
    /// Object persistence mode.
    /// </summary>
    public enum enMode
    {
        /// <summary>
        /// New exam (not saved yet).
        /// </summary>
        AddNew = 1,
        /// <summary>
        /// Existing exam (updates only).
        /// </summary>
        Update = 2
    }

    #endregion

    #region Properties

    public int? ExamID { get; set; }
    public clsSubject Subject { get; set; }
    public string ExamTitle { get; set; }
    public string QuestionText { get; set; }
    public decimal FullMark { get; set; }
    public decimal PassingMark { get; set; }

    /// <summary>
    /// Current object mode (AddNew/Update).
    /// </summary>
    public enMode Mode { get; private set; }

    #endregion

    #region Constructors

    /// <summary>
    /// Private constructor to create a new exam (AddNew mode).
    /// </summary>
    private clsExam()
    {
        ExamID = null;
        Subject = null;
        ExamTitle = "";
        QuestionText = "";
        FullMark = 0;
        PassingMark = 0;
        this.Mode = enMode.AddNew;
    }

    /// <summary>
    /// Private constructor to materialize an existing exam from DAL data (Update mode).
    /// </summary>
    /// <param name="ExamData">DAL DTO loaded from database.</param>
    private clsExam(clsExamDataAccess.clsExamData ExamData)
    {
        ExamID = ExamData.ExamID;
        Subject = clsSubject.Find(ExamData.SubjectID);
        ExamTitle = ExamData.ExamTitle;
        QuestionText = ExamData.QuestionText;
        FullMark = ExamData.FullMark;
        PassingMark = ExamData.PassingMark;
        this.Mode = enMode.Update;
    }

    #endregion

    #region Persistence (private)

    /// <summary>
    /// Adds the current exam to the database and sets <see cref="ExamID"/> on success.
    /// </summary>
    /// <returns>True if added; otherwise, false.</returns>
    private bool _Add()
    {
        clsExamDataAccess.clsExamData ExamData = new clsExamDataAccess.clsExamData
        {
            SubjectID = this.Subject.SubjectID.Value,
            ExamTitle = this.ExamTitle,
            QuestionText = this.QuestionText,
            FullMark = this.FullMark,
            PassingMark = this.PassingMark
        };
        this.ExamID = clsExamDataAccess.Add(ExamData);
        return this.ExamID != null;
    }

    /// <summary>
    /// Updates the current exam in the database.
    /// </summary>
    /// <returns>True if updated; otherwise, false.</returns>
    private bool _Update()
    {
        clsExamDataAccess.clsExamData ExamData = new clsExamDataAccess.clsExamData
        {
            ExamID = this.ExamID,
            SubjectID = this.Subject.SubjectID.Value,
            ExamTitle = this.ExamTitle,
            QuestionText = this.QuestionText,
            FullMark = this.FullMark,
            PassingMark = this.PassingMark
        };
        return clsExamDataAccess.Update(ExamData);
    }

    #endregion

    #region Persistence (public)

    /// <summary>
    /// Saves the exam:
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
    /// Deletes the current exam by <see cref="ExamID"/>.
    /// </summary>
    /// <returns>True if deletion succeeded; otherwise, false.</returns>
    public bool Delete()
    {
        return clsExamDataAccess.Delete(ExamID.Value);
    }

    #endregion

    #region Finders / Factory (static)

    /// <summary>
    /// Finds an exam by its identifier.
    /// </summary>
    /// <param name="ExamID">Exam identifier.</param>
    /// <returns>clsExams instance if found; otherwise, null.</returns>
    public static clsExam Find(int ExamID)
    {
        clsExamDataAccess.clsExamData ExamData = new clsExamDataAccess.clsExamData { ExamID = ExamID };
        if (clsExamDataAccess.GetByID(ExamData))
        {
            return new clsExam(ExamData);
        }
        else
        {
            return null;
        }
    }

    /// <summary>
    /// Factory: creates a new exam (AddNew mode) without persisting.
    /// </summary>
    /// <returns>New clsExams in AddNew mode.</returns>
    public static clsExam AddNewExam()
    {
        return new clsExam();
    }

    /// <summary>
    /// Static delete by identifier.
    /// </summary>
    /// <param name="ExamID">Exam identifier.</param>
    /// <returns>True if deletion succeeded; otherwise, false.</returns>
    public static bool Delete(int ExamID)
    {
        return clsExamDataAccess.Delete(ExamID);
    }

    #endregion

    #region Existence / Lists (static)

    /// <summary>
    /// Checks whether an exam exists by its identifier.
    /// </summary>
    /// <param name="ExamID">Exam identifier.</param>
    /// <returns>True if exists; otherwise, false.</returns>
    public static bool IsExist(int ExamID)
    {
        return clsExamDataAccess.IsExist(ExamID);
    }

    /// <summary>
    /// Retrieves a list of exams as DataTable (via DAL view/selection).
    /// </summary>
    /// <returns>DataTable with exams details.</returns>
    public static DataTable GetList()
    {
        return clsExamDataAccess.GetList();
    }

    /// <summary>
    /// Retrieves all exams as domain objects.
    /// </summary>
    /// <returns>List of clsExams.</returns>
    public static List<clsExam> GetExams()
    {
        return clsExamDataAccess.GetExams().Select(E => new clsExam(E)).ToList();
    }

    #endregion
}


