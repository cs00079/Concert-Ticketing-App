using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MIST450FinalExamClassLibrarySeets
{
    public class CourseProgram
    {
        [Key]
        public int ProgramCourseId { get; set; }
        public int DegreeProgramId { get; set; }
        public int CourseId { get; set; }
        public decimal MinimumGrade { get; set; }
        public bool IsRequired { get; set; }
        public DegreeProgram DegreeProgram { get; set; }
        public Course Course { get; set; }
        public CourseProgram(int degreeProgramId, int courseId, decimal minimumGrade, bool isRequired)
        {
            this.DegreeProgramId = degreeProgramId;
            this.CourseId = courseId;
            this.MinimumGrade = minimumGrade;
            this.IsRequired = isRequired;
        }
        public CourseProgram()
        {
        }
    }
}