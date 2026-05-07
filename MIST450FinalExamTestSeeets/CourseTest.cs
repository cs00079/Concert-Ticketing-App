using System;
using System.Collections.Generic;
using MIST450FinalExamClassLibrarySeets;
using MIST450FinalExamMVCSeets.Controllers;
using MIST450FinalExamMVCSeets.Models;
using MIST450FinalExamMVCSeets.ViewModels;
using Moq;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MIST450FinalExamTestSeeets
{
    public class CourseTest
    {
        private Mock<ICourseRepo> mockCourseRepo;
        private CourseController controller;

        public CourseTest()
        {
            this.mockCourseRepo = new Mock<ICourseRepo>();
            this.controller = new CourseController(this.mockCourseRepo.Object);

        }
        [Fact]
        public void ShouldSearchCoursesByName()
        {
            int expected 1;
            SearchCoursesViewModel viewModel = new SearchCoursesViewModel();
            
        }
    }
}
