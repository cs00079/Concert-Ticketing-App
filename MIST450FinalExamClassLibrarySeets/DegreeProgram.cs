using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MIST450FinalExamClassLibrarySeets
{
    public class DegreeProgram
    {
        [Key]

        public int DegreeProgramId { get; set; }
        [Required]
        public string DegreeProgramName { get; set; }
        public string Department { get; set; }
        public List<CourseProgram> CoursePrograms { get; set; } = new List<CourseProgram>();

        public DegreeProgram(string programName, string department)

        {
            this.DegreeProgramName = programName;
            this.Department = department;
        }

        public DegreeProgram()
        {

        }

    }
}
