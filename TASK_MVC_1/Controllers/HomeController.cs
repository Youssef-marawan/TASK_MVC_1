using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Diagnostics;
using System.Linq;
using TASK_MVC_1.Models;



namespace TASK_MVC_1.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index(DoctorFilterVM doctorFilter,int page = 1)
        {
            SampleDataDoctor Db = new SampleDataDoctor();

            List<string> specializations = new List<string> {
                "Cardiology","Pediatrics","Dermatology","Orthopedics","Neurology"
            };

            var doctors = Db.doctors.AsEnumerable();
            

            if (doctorFilter.Specialization is not null && doctorFilter.Specialization != "null") { 
                doctors = doctors.Where(d => d.Specialization == doctorFilter.Specialization);
            }
            if (doctorFilter.Name is not null)
            {
                doctors = doctors.Where(d => d.Name == doctorFilter.Name);
            }

            ViewBag.totalPages = Math.Ceiling(Db.doctors.Count() / 2.0);
            ViewBag.currentPage = page;
            doctors = doctors.Skip((page - 1) * 2).Take(2);


            var model = new dataModelVM
            {
                Doctors = doctors,
                Specializations = specializations
            };
            return View(model);
        }

        public IActionResult GetDepartmentDetails(int id)
        {
            SampleDataDoctor Db = new SampleDataDoctor();
            var dep = Db.doctors[id-1];
            var images = Db.DepartmentImage[id-1];
            if (dep == null)
                return NotFound();

            return Json(new
            {
                name = dep.Specialization,
                img = images,
                
            });
        }
        public IActionResult Appointment() {
            SampleDataDoctor Db = new SampleDataDoctor();
            return View(Db.doctors);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
