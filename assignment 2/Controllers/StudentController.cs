using assignment_2.Models;
using Microsoft.AspNetCore.Mvc;


public class StudentsController : Controller
{
    private static List<Student> students = new List<Student>
    {
        new Student { IdNo = 485, Fname = "khaled", FexamMark = 75, ScexamMark = 25, FnexamMark = 90 },
        new Student { IdNo = 382, Fname = "mohammad", FexamMark = 10, ScexamMark = 3, FnexamMark = 12 },
        new Student { IdNo = 714, Fname = "mousa", FexamMark = 56, ScexamMark = 56, FnexamMark = 20 }
    };

    public ActionResult Index()
    {
        return View(students);
    }

    [HttpPost]
    public ActionResult Add(Student student)
    {
        if (student != null)
        {
            students.Add(student);
        }
        return RedirectToAction("Index");
    }

    [HttpPost]
    public ActionResult Delete(int id)
    {
        var Student = students.FirstOrDefault(s => s.IdNo == id);
        if (Student != null)
        {
            students.Remove(Student);
        }
        return RedirectToAction("Index");
    }
}
