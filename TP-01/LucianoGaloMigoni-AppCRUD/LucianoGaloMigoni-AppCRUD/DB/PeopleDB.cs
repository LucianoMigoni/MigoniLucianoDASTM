using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using System.Windows.Forms; // ojo, lo necesitás para MessageBox

namespace LucianoGaloMigoni_AppCRUD.DB
{
    public class PeopleDB
    {
        // Cadena de conexión
        private readonly string connectionString =
            "Data Source=DESKTOP-8O58N7P\\SQLEXPRESS;" +
            "Initial Catalog=CrudWindowsForms;" +
            "Integrated Security=True;" +
            "TrustServerCertificate=True;";

        // Método para verificar conexión
        public bool Ok()
        {
            try
            {
                using SqlConnection connection = new(connectionString);
                connection.Open();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }
        }

        // Método GET (obtiene todas las personas)
        public List<People> Get()
        {
            List<People> people = [];

            string query = "SELECT id, name, age FROM Personas";

            using SqlConnection connection = new(connectionString);
            using SqlCommand command = new(query, connection);

            try
            {
                connection.Open();
                using SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    People oPeople = new()
                    {
                        Id = reader.GetInt32(0),
                        Nombre = reader.GetString(1),
                        Edad = reader.GetInt32(2)
                    };

                    people.Add(oPeople);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error en base de datos: " + ex.Message);
            }

            return people;
        }

        // Método ADD
        public void Add(string name, int age)
        {
            string query = "INSERT INTO Personas (name, age) VALUES (@name, @age)";

            using SqlConnection connection = new(connectionString);
            using SqlCommand command = new(query, connection);

            command.Parameters.AddWithValue("@name", name);
            command.Parameters.AddWithValue("@age", age);

            try
            {
                connection.Open();
                command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Error en base de datos: " + ex.Message);
            }
        }

        // Método UPDATE
        public void Update(string name, int age, int id)
        {
            string query = "UPDATE Personas SET name=@name, age=@age WHERE id=@id";

            using SqlConnection connection = new(connectionString);
            using SqlCommand command = new(query, connection);

            command.Parameters.AddWithValue("@name", name);
            command.Parameters.AddWithValue("@age", age);
            command.Parameters.AddWithValue("@id", id);

            try
            {
                connection.Open();
                command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Error en base de datos: " + ex.Message);
            }
        }

        // Método DELETE
        public void Delete(int id)
        {
            string query = "DELETE FROM Personas WHERE id=@id";

            string reseedQuery = @"
                SELECT Id AS OldId, name, age INTO #PersonasTmp FROM dbo.Personas;
                TRUNCATE TABLE dbo.Personas;
                INSERT INTO dbo.Personas (name, age)
                SELECT name, age FROM #PersonasTmp ORDER BY OldId;
                DROP TABLE #PersonasTmp;";


            using SqlConnection connection = new(connectionString);
            using SqlCommand reseedCmd = new(reseedQuery, connection);
            using SqlCommand command = new(query, connection);


            command.Parameters.AddWithValue("@id", id);

            try
            {
                connection.Open();
                command.ExecuteNonQuery();
                reseedCmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Error en base de datos: " + ex.Message);
            }
        }

        // Clase People (entidad)
        public class People
        {
            public int Id { get; set; }
            public string Nombre { get; set; } = string.Empty;
            public int Edad { get; set; }
        }
    }
}
