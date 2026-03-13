using System.Collections.Generic;
using System.Linq;
using NotesApp.Models;

namespace NotesApp.Services
{
    public class NoteService
    {
        private readonly List<Note> _notes = new List<Note>();
        private int _nextId = 1;

        public List<Note> GetAll() => _notes;

        public Note GetById(int id) => _notes.FirstOrDefault(n => n.Id == id);

        public void Add(Note note)
        {
            note.Id = _nextId++;
            _notes.Add(note);
        }

        public void Update(Note note)
        {
            var existing = GetById(note.Id);
            if (existing != null)
            {
                existing.Content = note.Content;
            }
        }

        public void Delete(int id)
        {
            var note = GetById(id);
            if (note != null)
            {
                _notes.Remove(note);
            }
        }
    }
}