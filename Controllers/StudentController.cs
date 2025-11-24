using Microsoft.AspNetCore.Mvc;
using StudentManagementMVC.Models;
using System.Collections.Generic;
using System.Linq;

namespace StudentManagementMVC.Controllers
{
    public class StudentController : Controller
    {
        private static List<Student> students = new List<Student>
        {
            new Student { Id = 1, Name = "Kesavan", Course = "C#", Marks = 90 },
            new Student { Id = 2, Name = "Jay",    Course = "Python", Marks = 45 },
            new Student { Id = 3, Name = "Vino",  Course = "AWS", Marks = 75 }
        };

        public IActionResult Index()
        {
            return View(students);
        }

        public IActionResult Details(int id)
        {
            var student = students.FirstOrDefault(s => s.Id == id);

            if (student == null)
                return NotFound("Student not found!");

            return View(student);
        }
    }
}
