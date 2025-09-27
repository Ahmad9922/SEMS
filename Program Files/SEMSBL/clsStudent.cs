using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using SEMSBL;

/// <summary>
/// Business layer class that represents a student and encapsulates domain logic
/// for creating, updating, finding, and querying students. 
/// Inherits from clsPersons and persists via clsStudentDataAccess.
/// </summary>
public class clsStudent : clsPerson
{
    #region Enums / Mode

    /// <summary>
    /// Object persistence mode.
    /// </summary>
    public new enum enMode
    {
        /// <summary>
        /// New student (not saved yet).
        /// </summary>
        AddNew = 1,
        /// <summary>
        /// Existing student (updates only).
        /// </summary>
        Update = 2
    }

    #endregion

    #region Properties

    public int? StudentID { get; set; }
    public string SeatNumber { get; set; }
    public clsClass Class { get; set; }
    public clsCommittee Committee { get; set; }
    public bool IsActive { get; set; }

    /// <summary>
    /// Current object mode (AddNew/Update).
    /// </summary>
    public new enMode Mode { get; private set; }

    #endregion

    #region Constructors

    /// <summary>
    /// Private constructor to create a new student (AddNew mode).
    /// </summary>
    private clsStudent()
    {
        StudentID = null;
        FirstName = "";
        LastName = "";
        SeatNumber = "";
        Class = null;
        Committee = null;
        IsActive = true;
        this.Mode = enMode.AddNew;
    }

    /// <summary>
    /// Private constructor to materialize an existing student from DAL data (Update mode).
    /// </summary>
    /// <param name="StudentData">DAL DTO loaded from database.</param>
    private clsStudent(clsStudentDataAccess.clsStudentData StudentData)
    {
        StudentID = StudentData.StudentID;
        PersonID = StudentData.PersonID;
        FirstName = StudentData.FirstName;
        LastName = StudentData.LastName;
        SeatNumber = StudentData.SeatNumber;
        Class = clsClass.Find(StudentData.ClassID);
        Committee = clsCommittee.Find(StudentData.CommitteeID);
        IsActive = StudentData.IsActive;
        this.Mode = enMode.Update;
    }

    #endregion

    #region Persistence (private)

    /// <summary>
    /// Adds the current student and its underlying person to the database.
    /// </summary>
    /// <returns>True if added; otherwise, false.</returns>
    private bool _Add()
    {
        clsStudentDataAccess.clsStudentData StudentData = new clsStudentDataAccess.clsStudentData
        {
            FirstName = this.FirstName,
            LastName = this.LastName,
            SeatNumber = this.SeatNumber,
            ClassID = this.Class.ClassID.Value,
            CommitteeID = this.Committee.CommitteeID.Value,
            IsActive = this.IsActive
        };

        this.StudentID = clsStudentDataAccess.Add(StudentData);
        return this.StudentID != null;
    }

    /// <summary>
    /// Updates the current student and its underlying person in the database.
    /// </summary>
    /// <returns>True if updated; otherwise, false.</returns>
    private bool _Update()
    {
        clsStudentDataAccess.clsStudentData StudentData = new clsStudentDataAccess.clsStudentData
        {
            StudentID = this.StudentID,
            FirstName = this.FirstName,
            LastName = this.LastName,
            PersonID = this.PersonID.Value,
            SeatNumber = this.SeatNumber,
            ClassID = this.Class.ClassID.Value,
            CommitteeID = this.Committee.CommitteeID.Value,
            IsActive = this.IsActive
        };

        return clsStudentDataAccess.Update(StudentData);
    }

    #endregion

    #region Persistence (public)

    /// <summary>
    /// Saves the student:
    /// - If in AddNew mode, inserts person and student, then switches to Update mode.
    /// - If in Update mode, updates both person and student records.
    /// </summary>
    /// <returns>True if the operation succeeded; otherwise, false.</returns>
    public new bool Save()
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
    /// Deletes the current student (and optionally its person if required).
    /// </summary>
    /// <returns>True if deletion succeeded; otherwise, false.</returns>
    public bool Delete()
    {
        return clsStudentDataAccess.Delete(StudentID.Value);
    }

    /// <summary>
    /// Deletes the current student (and optionally its person if required).
    /// </summary>
    /// <returns>True if deletion succeeded; otherwise, false.</returns>
    public bool DeleteBySeatNumber()
    {
        return clsStudentDataAccess.DeleteBySeatNumber(SeatNumber);
    }

    #endregion

    #region Finders / Factory (static)

    /// <summary>
    /// Finds a student by its identifier.
    /// </summary>
    /// <param name="StudentID">Student identifier.</param>
    /// <returns>clsStudent instance if found; otherwise, null.</returns>
    public static clsStudent Find(int StudentID)
    {
        clsStudentDataAccess.clsStudentData StudentData = new clsStudentDataAccess.clsStudentData { StudentID = StudentID };
        if (clsStudentDataAccess.GetByID(StudentData))
        {
            return new clsStudent(StudentData);
        }
        else
        {
            return null;
        }
    }

    /// <summary>
    /// Finds a student by Seat Number.
    /// </summary>
    /// <param name="SeatNumber">Seat Number.</param>
    /// <returns>clsStudent instance if found; otherwise, null.</returns>
    public static clsStudent Find(string SeatNumber)
    {
        clsStudentDataAccess.clsStudentData StudentData = new clsStudentDataAccess.clsStudentData { SeatNumber = SeatNumber };

        if (clsStudentDataAccess.GetBySeatNumber(StudentData))
        {
            return new clsStudent(StudentData);
        }
        else
        {
            return null;
        }
    }

    /// <summary>
    /// Factory: creates a new student (AddNew mode) without persisting.
    /// </summary>
    /// <returns>New clsStudent in AddNew mode.</returns>
    public static clsStudent AddNewStudent()
    {
        return new clsStudent();
    }

    /// <summary>
    /// Static delete by identifier.
    /// </summary>
    /// <param name="StudentID">Student identifier.</param>
    /// <returns>True if deletion succeeded; otherwise, false.</returns>
    public static bool Delete(int StudentID)
    {
        return clsStudentDataAccess.Delete(StudentID);
    }

    public static bool DeleteBySeatNumber(string SeatNumber)
    {
        return clsStudentDataAccess.DeleteBySeatNumber(SeatNumber);
    }

    #endregion

    #region Existence / Lists (static)

    /// <summary>
    /// Checks whether a student exists by its identifier.
    /// </summary>
    /// <param name="StudentID">Student identifier.</param>
    /// <returns>True if exists; otherwise, false.</returns>
    public static bool IsExist(int StudentID)
    {
        return clsStudentDataAccess.IsExist(StudentID);
    }

    /// <summary>
    /// Checks whether a student exists by its seat number.
    /// </summary>
    /// <param name="SeatNumber">Student seat number.</param>
    /// <returns>True if exists; otherwise, false.</returns>
    public static bool IsExist(string SeatNumber)
    {
        return clsStudentDataAccess.IsExist(SeatNumber);
    }

    /// <summary>
    /// Retrieves a list of students as DataTable (via DAL view/selection).
    /// </summary>
    /// <returns>DataTable with students details.</returns>
    public static DataTable GetList()
    {
        return clsStudentDataAccess.GetList();
    }

    /// <summary>
    /// Retrieves all students as domain objects.
    /// </summary>
    /// <returns>List of clsStudent.</returns>
    public static List<clsStudent> GetStudents()
    {
        return clsStudentDataAccess.GetStudents().Select(S => new clsStudent(S)).ToList();
    }

    #endregion
}



