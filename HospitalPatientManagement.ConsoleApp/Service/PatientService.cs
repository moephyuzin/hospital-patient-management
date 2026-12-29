using HospitalPatientManagement.ConsoleApp.Dto;
using Microsoft.Data.SqlClient;

namespace HospitalPatientManagement.ConsoleApp.Service
{
    public class PatientService
    {
        private readonly string _connectionString;

        public PatientService()
        {
            SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder()
            {
                DataSource = "localhost",          // Server Name
                InitialCatalog = "Hospital",       // Database Name
                UserID = "sa",                     // User ID
                Password = "sasa@123",             // Password
                TrustServerCertificate = true
            };

            _connectionString = builder.ConnectionString;
        }

        // ========== CREATE ==========
        public bool AddPatient(Patient patient)
        {
            try
            {
                using SqlConnection connection = new SqlConnection(_connectionString);
                connection.Open();

                string query = @"INSERT INTO Patients (PatientName, Age, Gender, Phone) 
                             VALUES (@PatientName, @Age, @Gender, @Phone)";

                using SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@PatientName", patient.PatientName);
                command.Parameters.AddWithValue("@Age", patient.Age);
                command.Parameters.AddWithValue("@Gender", patient.Gender);
                command.Parameters.AddWithValue("@Phone", patient.Phone);

                int result = command.ExecuteNonQuery();
                return result > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
                return false;
            }
        }

        // ========== READ ==========
        public List<Patient> GetAllPatients()
        {
            List<Patient> patients = new List<Patient>();

            try
            {
                using SqlConnection connection = new SqlConnection(_connectionString);
                connection.Open();

                string query = "SELECT PatientId, PatientName, Age, Gender, Phone FROM Patients ORDER BY PatientId";

                using SqlCommand command = new SqlCommand(query, connection);
                using SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    patients.Add(new Patient
                    {
                        PatientId = reader.GetInt32(0),
                        PatientName = reader.GetString(1),
                        Age = reader.GetInt32(2),
                        Gender = reader.GetString(3),
                        Phone = reader.GetString(4)
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }

            return patients;
        }

        // ========== READ BY ID ==========
        public Patient? GetPatientById(int patientId)
        {
            try
            {
                using SqlConnection connection = new SqlConnection(_connectionString);
                connection.Open();

                string query = "SELECT PatientId, PatientName, Age, Gender, Phone FROM Patients WHERE PatientId = @PatientId";

                using SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@PatientId", patientId);

                using SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    return new Patient
                    {
                        PatientId = reader.GetInt32(0),
                        PatientName = reader.GetString(1),
                        Age = reader.GetInt32(2),
                        Gender = reader.GetString(3),
                        Phone = reader.GetString(4)
                    };
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }

            return null;
        }

        // ========== UPDATE ==========
        public bool UpdatePatient(Patient patient)
        {
            try
            {
                using SqlConnection connection = new SqlConnection(_connectionString);
                connection.Open();

                string query = @"UPDATE Patients 
                             SET PatientName = @PatientName, 
                                 Age = @Age, 
                                 Gender = @Gender, 
                                 Phone = @Phone 
                             WHERE PatientId = @PatientId";

                using SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@PatientId", patient.PatientId);
                command.Parameters.AddWithValue("@PatientName", patient.PatientName);
                command.Parameters.AddWithValue("@Age", patient.Age);
                command.Parameters.AddWithValue("@Gender", patient.Gender);
                command.Parameters.AddWithValue("@Phone", patient.Phone);

                int result = command.ExecuteNonQuery();
                return result > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
                return false;
            }
        }

        // ========== DELETE ==========
        public bool DeletePatient(int patientId)
        {
            try
            {
                using SqlConnection connection = new SqlConnection(_connectionString);
                connection.Open();

                string query = "DELETE FROM Patients WHERE PatientId = @PatientId";

                using SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@PatientId", patientId);

                int result = command.ExecuteNonQuery();
                return result > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
                return false;
            }
        }
    }
}
