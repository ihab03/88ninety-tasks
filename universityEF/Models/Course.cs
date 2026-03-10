using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace universityEF.Models
{
    public class Course
    {

            public int CourseId { get; set; }
            public string CourseName { get; set; }
            public DateTime StartDate { get; set; }
            public DateTime EndDate { get; set; }

            // Foreign key to the User table for the teacher
            public int? TeacherId { get; set; }
            public User Teacher { get; set; }

            // Foreign key to the Syllabus table
            public int? SyllabusId { get; set; }
            public Syllabus Syllabus { get; set; }
            // Navigation property for the assignments related to this course
            public List<Assignment> Assignments { get; set; }

    }
}
