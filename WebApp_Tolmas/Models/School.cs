using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApp_Tolmas.Models {
    public class School {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public string City { get; set; }

        // בית ספר אחד - להרבה כיתות.
        public List<Classroom> Classrooms { get; set; } = new List<Classroom>();

        // Derived view data: students belong to the school through their classroom.
        [NotMapped]
        public ICollection<Student> Students { get; set; } = new List<Student>();
    }
}