using System;
using System.Collections.Generic;
using System.Text;

using SQLite;
using McardenasS5.Models;

namespace McardenasS5.Data
{
    public class EstudianteDatabase
    {
        readonly SQLiteAsyncConnection database;

        public EstudianteDatabase()
        {
            string dbPath = Path.Combine(FileSystem.AppDataDirectory, "estudiantes.db3");

            database = new SQLiteAsyncConnection(dbPath);

            database.CreateTableAsync<Estudiante>().Wait();
        }

        public Task<List<Estudiante>> ObtenerEstudiantes()
        {
            return database.Table<Estudiante>().ToListAsync();
        }

        public Task<int> GuardarEstudiante(Estudiante estudiante)
        {
            if (estudiante.Id != 0)
            {
                return database.UpdateAsync(estudiante);
            }
            else
            {
                return database.InsertAsync(estudiante);
            }
        }

        public Task<int> EliminarEstudiante(Estudiante estudiante)
        {
            return database.DeleteAsync(estudiante);
        }
    }
}