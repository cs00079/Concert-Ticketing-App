using System.Collections.Generic;
using MIST450FinalExamClassLibrarySeets;

namespace MIST450FinalExamMVCSeets.ViewModels
{
    public class SearchCoursesViewModel
    {
      
        public string CourseName { get; set; }
        public bool? HasPrerequisites { get; set; }
        public int? DegreeProgramId { get; set; }
        public List<Course> SearchResult{ get; set; }
    }
}