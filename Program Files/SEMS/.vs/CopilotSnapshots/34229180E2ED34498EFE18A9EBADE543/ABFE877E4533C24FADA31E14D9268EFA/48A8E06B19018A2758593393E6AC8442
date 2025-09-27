using Dotools;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SEMSDAL
{
    /// <summary>
    /// Data Access Layer for Persons table.
    /// Provides CRUD operations and query helpers for persons.
    /// Relies on clsAdoQueryExecutor for executing parameterized SQL and mapping results.
    /// </summary>
    public static class clsPersonDataAccess
    {
        #region DTO

        /// <summary>
        /// Represents a person record mapped to the Persons table.
        /// </summary>
        public class clsPersonData
        {
            public int? PersonID { get; set; }
            public string FirstName { get; set; }
            public string LastName { get; set; }
        }

        #endregion

        #region CRUD

        /// <summary>
        /// Retrieves a person by PersonID and fills the provided DTO if found.
        /// </summary>
        /// <param name="PersonData">Input: PersonID must be set. Output: remaining fields are populated if found.</param>
        /// <returns>true if a record is found; otherwise, false.</returns>
        public static bool GetByID(clsPersonData PersonData)
        {
            string Query = "SELECT * FROM Persons WHERE PersonID = @PersonID;";

            return clsAdoExecutor.ExecuteQuery(Command =>
            {
                return clsAdoExecutor.ExecuteReader(Command, PersonData);

            }, Query, new SqlParameter("@PersonID", PersonData.PersonID));
        }

        /// <summary>
        /// Inserts a new person and returns the generated PersonID.
        /// </summary>
        /// <param name="PersonData">
        /// Required fields: FirstName, LastName.
        /// </param>
        /// <returns>The newly generated PersonID.</returns>
        public static int? Add(clsPersonData PersonData)
        {
            string Query = @"
        INSERT INTO [dbo].[Persons] 
            ([FirstName], [LastName])
        VALUES 
            (@FirstName, @LastName)
        SELECT SCOPE_IDENTITY();";

            object result = clsAdoExecutor.ExecuteQuery(Command =>
            {
                return clsAdoExecutor.ExecuteScalar(Command);
            }, Query, PersonData);
            return result != null ? (int?)Convert.ToInt32(result) : null;
        }

        /// <summary>
        /// Updates an existing person by PersonID.
        /// </summary>
        /// <param name="PersonData">DTO with PersonID and fields to update.</param>
        /// <returns>true if one or more rows were affected; otherwise, false.</returns>
        public static bool Update(clsPersonData PersonData)
        {
            string Query = @"
        UPDATE [dbo].[Persons] SET 
            [FirstName] = @FirstName,
            [LastName] = @LastName
        WHERE PersonID = @PersonID";

            return clsAdoExecutor.ExecuteQuery(Command =>
            {
                return clsAdoExecutor.ExecuteNonQuery(Command);

            }, Query, PersonData) > 0;
        }

        /// <summary>
        /// Deletes a person by its PersonID.
        /// </summary>
        /// <param name="PersonID">Person identifier.</param>
        /// <returns>true if a row was deleted; otherwise, false.</returns>
        public static bool Delete(int PersonID)
        {
            string Query = @"DELETE FROM [Persons] WHERE PersonID = @PersonID;";

            return clsAdoExecutor.ExecuteQuery(Command =>
            {
                return clsAdoExecutor.ExecuteNonQuery(Command);

            }, Query, new SqlParameter("@PersonID", PersonID)) > 0;
        }

        #endregion

        #region Lists / Queries

        /// <summary>
        /// Gets a list of all persons.
        /// </summary>
        /// <returns>DataTable containing person details.</returns>
        public static DataTable GetList()
        {
            string Query = @"SELECT * FROM Persons";

            return clsAdoExecutor.ExecuteQuery(Command =>
            {
                return clsAdoExecutor.ExecuteReader(Command);

            }, Query);
        }

        /// <summary>
        /// Gets all persons as a list of DTOs.
        /// </summary>
        /// <returns>List of clsPersonData.</returns>
        public static List<clsPersonData> GetPersons()
        {
            string Query = @"SELECT * FROM Persons";

            return clsAdoExecutor.ExecuteQuery(Command =>
            {
                return clsAdoExecutor.ExecuteReader<clsPersonData>(Command);

            }, Query);
        }

        #endregion

        #region Checks / Counters / Maintenance

        /// <summary>
        /// Checks if a person exists by PersonID.
        /// </summary>
        /// <param name="PersonID">Person identifier.</param>
        /// <returns>true if exists; otherwise, false.</returns>
        public static bool IsExist(int PersonID)
        {
            string Query = @"SELECT R = 1 FROM Persons WHERE PersonID = @PersonID";

            return clsAdoExecutor.ExecuteQuery(Command =>
            {
                return clsAdoExecutor.ExecuteScalar(Command);

            }, Query, new SqlParameter("@PersonID", PersonID)) != null;
        }

        #endregion
    }

}
