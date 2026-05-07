using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using MIST450FinalExamClassLibrarySeets;
using MIST450FinalExamMVCSeets.Models;
using MIST450FinalExamMVCSeets.ViewModels;



namespace MIST450FinalExamMVCSeets.Controllers
{
    public class CourseController : Controller
    {
        private ICourseRepo icourseRepo;
        public CourseController (ICourseRepo courseRepo)
        {
            this.icourseRepo = courseRepo;
        }
        public IActionResult SearchCourse(SearchCourseViewModel viewModel)
        {
            List<Course> courses = this.icourseRepo.GetAllCourses();


        }
    }
}
