using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;
namespace WebApplication1.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            ViewData["Title"] = "Home";
            ViewData["FullName"] = "Stephanie Mendoza";
            ViewData["JobTitle"] = "Aspiring Software Developer";
            ViewData["IntroText"] = "I am a passionate Information Technology student dedicated to learning modern technologies, writing clean code, and designing clean layouts. Welcome to my personal space where I showcase my growth, academic projects, and programming journey.";
            return View();
        }
        public IActionResult About()
        {
            ViewData["Title"] = "About Me";
            ViewData["BioParagraph1"] = "I am currently a 3rd-year Information Technology student at Lyceum of Alabang, Inc. Throughout my academic journey, I have developed a strong analytical mindset and hands-on skills in various programming paradigms. I enjoy building simple desktop applications, styling web components, and understanding how data is structured and processed.";
            ViewData["BioParagraph2"] = "My career goal is to excel as a UI/UX Designer or a Software Developer, bridging the gap between attractive design and reliable backend logic. Outside of school and coding, I spend my time playing digital games, which helps keep my logical thinking sharp and teaches me a lot about modern interface design trends.";
            ViewData["Degree"] = "Bachelor of Science in Information Technology";
            ViewData["School"] = "Lyceum of Alabang, Inc. | 2026 - Present";
            return View();
        }
        public IActionResult Skills()
        {
            ViewData["Title"] = "Skills";
            ViewData["Languages"] = "C#, Java, Python, VB.Net";
            ViewData["WebTech"] = "HTML, CSS, Bootstrap 5";
            ViewData["Databases"] = "MS Access";
            ViewData["DevTools"] = "Git, GitHub, Visual Studio, VS Code";
            return View();
        }
        public IActionResult Projects()
        {
            ViewData["Title"] = "Projects";
            // Project 1 Data
            ViewData["P1Title"] = "Student Enrollment & Info System";
            ViewData["P1Desc"] = "A Windows Forms desktop application used to store, manage, and process basic student enrollment details with a local storage backup.";
            ViewData["P1Tech"] = "C#, Windows Forms";
            // Project 2 Data
            ViewData["P2Title"] = "Sales & Inventory Manager";
            ViewData["P2Desc"] = "A lightweight business application designed to track products, log sales transactions, and monitor current stock levels.";
            ViewData["P2Tech"] = "VB.Net, MS Access";
            // Project 3 Data
            ViewData["P3Title"] = "Responsive Personal Portfolio";
            ViewData["P3Desc"] = "A sleek and modern single-page portfolio website designed to showcase academic records, skills, and projects dynamically.";
            ViewData["P3Tech"] = "ASP.NET Core MVC, Bootstrap 5";
            return View();
        }
        public IActionResult Contact()
        {
            ViewData["Title"] = "Contact Me";
            ViewData["Email"] = "stephanie@gmail.com";
            ViewData["Mobile"] = "+63 912 345 6789";
            ViewData["GitHub"] = "github.com/stephanie-mendoza189";
            ViewData["GitHubUrl"] = "https://github.com/stephanie-mendoza189";
            ViewData["LinkedIn"] = "linkedin.com/in/stephanie-mendoza";
            ViewData["LinkedInUrl"] = "https://linkedin.com/in/stephanie-mendoza";
            return View();
        }
        public IActionResult Privacy()
        {
            return View();
        }
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}