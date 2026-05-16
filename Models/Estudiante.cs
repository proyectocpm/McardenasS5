using System;
using System.Collections.Generic;
using System.Text;
using SQLite;

namespace McardenasS5.Models
{
    public class Estudiante
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string Nombres { get; set; }
        public string Apellidos { get; set; }
        public string Carrera { get; set; }
        public int Edad { get; set; }
    }
}
