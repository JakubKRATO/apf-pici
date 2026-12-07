using System.Diagnostics;
using ContactBook.Entities;
using ContactBook.Models;
using Microsoft.AspNetCore.Mvc;
using ContactBook.Interface.Service;

namespace ContactBook.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IContactService _contactService;

        public HomeController(ILogger<HomeController> logger, IContactService contactService)
        {
            _logger = logger;
            _contactService = contactService;
        }

        public IActionResult Index()
        {
            var contacts = _contactService.GetAll();
            return View(contacts);
        }
        public IActionResult Tags()
        {
            var tags = _contactService.GetAllTags();
            return View(tags);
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


        public IActionResult Add()
        {
            return View();
        }
        public IActionResult Edit(int id)
        {
            var contact = _contactService.GetById(id);
            return View(contact);
        }

        [HttpPost]
        public IActionResult Add(Contact contact)
        {
            _contactService.Add(contact);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Edit(Contact contact)
        {
             _contactService.Update(contact);
             return RedirectToAction("Index");
        }
        public IActionResult Detail(int id)
        {
            var contact = _contactService.GetById(id);

            if (contact.Id == 0)
            {
                return NotFound();
            }

            return View(contact);
        }

        public IActionResult Delete(int id)
        {
            var contact = _contactService.Delete(id);
            return RedirectToAction("Index");
        }


        [HttpPost]
        public IActionResult AddNote(int contactId, string note)
        {
            _contactService.AddNote(contactId, note);
            return RedirectToAction("Detail", new { id = contactId });
        }
        [HttpPost]
        public IActionResult DeleteNote(int noteId, int contactId)
        {
            _contactService.DeleteNote(noteId);

            return RedirectToAction("Detail", new { id = contactId });
        }
        [HttpPost]
        public IActionResult EditNote(int noteId, int contactId, string value)
        {
            _contactService.EditNote(noteId, value);

            return RedirectToAction("Detail", new { id = contactId });
        }
    }
}
