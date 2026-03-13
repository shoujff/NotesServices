using Microsoft.AspNetCore.Mvc;
using NotesApp.Models;
using NotesApp.Services;

namespace NotesApp.Controllers
{
    public class NotesController : Controller
    {
        private readonly NoteService _noteService;

        public NotesController(NoteService noteService)
        {
            _noteService = noteService;
        }

        public IActionResult Index()
        {
            var notes = _noteService.GetAll();
            return View(notes);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Note note)
        {
            if (ModelState.IsValid)
            {
                _noteService.Add(note);
                return RedirectToAction("Index");
            }
            return View(note);
        }

        public IActionResult Edit(int id)
        {
            var note = _noteService.GetById(id);
            if (note == null)
                return NotFound();
            return View(note);
        }

        [HttpPost]
        public IActionResult Edit(Note note)
        {
            if (ModelState.IsValid)
            {
                _noteService.Update(note);
                return RedirectToAction("Index");
            }
            return View(note);
        }

        public IActionResult Delete(int id)
        {
            var note = _noteService.GetById(id);
            if (note == null)
                return NotFound();
            return View(note);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            _noteService.Delete(id);
            return RedirectToAction("Index");
        }
    }
}