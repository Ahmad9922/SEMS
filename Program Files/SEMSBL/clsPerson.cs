using SEMSDAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SEMSBL
{
    /// <summary>
    /// Business layer class that represents a person and encapsulates domain logic
    /// for creating, updating, finding, and querying persons. Persists via clsPersonsDataAccess.
    /// </summary>
    public class clsPerson
    {
        #region Enums / Mode

        /// <summary>
        /// Object persistence mode.
        /// </summary>
        public enum enMode
        {
            /// <summary>
            /// New person (not saved yet).
            /// </summary>
            AddNew = 1,
            /// <summary>
            /// Existing person (updates only).
            /// </summary>
            Update = 2
        }

        #endregion

        #region Properties

        public int? PersonID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }

        /// <summary>
        /// Current object mode (AddNew/Update).
        /// </summary>
        public enMode Mode { get; private set; }

        #endregion

        #region Constructors

        /// <summary>
        /// Private constructor to create a new person (AddNew mode).
        /// </summary>
        protected clsPerson()
        {
            PersonID = null;
            FirstName = "";
            LastName = "";
            this.Mode = enMode.AddNew;
        }

        /// <summary>
        /// Private constructor to materialize an existing person from DAL data (Update mode).
        /// </summary>
        /// <param name="PersonData">DAL DTO loaded from database.</param>
        protected clsPerson(clsPersonDataAccess.clsPersonData PersonData)
        {
            PersonID = PersonData.PersonID;
            FirstName = PersonData.FirstName;
            LastName = PersonData.LastName;
            this.Mode = enMode.Update;
        }

        /// <summary>
        /// Private constructor to materialize an existing person from DAL data (Update mode).
        /// </summary>
        /// <param name="PersonData">DAL DTO loaded from database.</param>
        protected clsPerson(clsPerson Person)
        {
            PersonID = Person.PersonID;
            FirstName = Person.FirstName;
            LastName = Person.LastName;
            this.Mode = enMode.Update;
        }

        #endregion

        #region Persistence (private)

        /// <summary>
        /// Adds the current person to the database and sets <see cref="PersonID"/> on success.
        /// </summary>
        /// <returns>True if added; otherwise, false.</returns>
        private bool _Add()
        {
            clsPersonDataAccess.clsPersonData PersonData = new clsPersonDataAccess.clsPersonData
            {
                FirstName = this.FirstName,
                LastName = this.LastName
            };
            this.PersonID = clsPersonDataAccess.Add(PersonData);
            return this.PersonID != null;
        }

        /// <summary>
        /// Updates the current person in the database.
        /// </summary>
        /// <returns>True if updated; otherwise, false.</returns>
        private bool _Update()
        {
            clsPersonDataAccess.clsPersonData PersonData = new clsPersonDataAccess.clsPersonData
            {
                PersonID = this.PersonID,
                FirstName = this.FirstName,
                LastName = this.LastName
            };
            return clsPersonDataAccess.Update(PersonData);
        }

        #endregion

        #region Persistence (public)

        /// <summary>
        /// Saves the person:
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
        /// Deletes the current person by <see cref="PersonID"/>.
        /// </summary>
        /// <returns>True if deletion succeeded; otherwise, false.</returns>
        public bool Delete()
        {
            return clsPersonDataAccess.Delete(PersonID.Value);
        }

        #endregion

        #region Finders / Factory (static)

        /// <summary>
        /// Finds a person by its identifier.
        /// </summary>
        /// <param name="PersonID">Person identifier.</param>
        /// <returns>clsPersons instance if found; otherwise, null.</returns>
        public static clsPerson Find(int PersonID)
        {
            clsPersonDataAccess.clsPersonData PersonData = new clsPersonDataAccess.clsPersonData { PersonID = PersonID };
            if (clsPersonDataAccess.GetByID(PersonData))
            {
                return new clsPerson(PersonData);
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// Factory: creates a new person (AddNew mode) without persisting.
        /// </summary>
        /// <returns>New clsPersons in AddNew mode.</returns>
        public static clsPerson AddNewPerson()
        {
            return new clsPerson();
        }

        /// <summary>
        /// Static delete by identifier.
        /// </summary>
        /// <param name="PersonID">Person identifier.</param>
        /// <returns>True if deletion succeeded; otherwise, false.</returns>
        public static bool Delete(int PersonID)
        {
            return clsPersonDataAccess.Delete(PersonID);
        }

        #endregion

        #region Existence / Lists (static)

        /// <summary>
        /// Checks whether a person exists by its identifier.
        /// </summary>
        /// <param name="PersonID">Person identifier.</param>
        /// <returns>True if exists; otherwise, false.</returns>
        public static bool IsExist(int PersonID)
        {
            return clsPersonDataAccess.IsExist(PersonID);
        }

        /// <summary>
        /// Retrieves a list of persons as DataTable (via DAL view/selection).
        /// </summary>
        /// <returns>DataTable with persons details.</returns>
        public static DataTable GetList()
        {
            return clsPersonDataAccess.GetList();
        }

        /// <summary>
        /// Retrieves all persons as domain objects.
        /// </summary>
        /// <returns>List of clsPersons.</returns>
        public static List<clsPerson> GetPersons()
        {
            return clsPersonDataAccess.GetPersons().Select(P => new clsPerson(P)).ToList();
        }

        #endregion
    }
}
