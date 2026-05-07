using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MIST450FinalExamClassLibrarySeets
{
    public class Course
    {
        [Key]

        public int CourseId { get; set; }

        [Required]

        public string CourseName { get; set; }

        [Required]
        public string CourseCode { get; set; }
        public string Description { get; set; }
        public List<Prerequisite> Prerequisites { get; set; } = new List<Prerequisite>();
        public List<CourseProgram> Courses { get; set; } = new List<CourseProgram> { };

        public Course(string courseName, string courseCode, int credits)
        {
            this.CourseName = courseName;
            this.CourseCode = courseCode;
        }
        public Course()
        {
            
        }

    }
}
