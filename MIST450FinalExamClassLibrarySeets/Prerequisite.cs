using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;

namespace MIST450FinalExamClassLibrarySeets
{
    public class Prerequisite
    {
        [Key]
        public int PrerequisiteId { get; set; }
        public int CourseId { get; set; }
        public int RequiredCourseId { get; set; }
        public Course Course { get; set; }
        public Course RequiredCourse { get; set; }

        public Prerequisite(int courseId, int requiredCourseId)
        {
            this.CourseId = courseId;
            this.RequiredCourseId = requiredCourseId;
        }
        public Prerequisite()
        {

        }
    }
}
