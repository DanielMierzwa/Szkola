using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Notes.Data
{
    public class Category
    {
        [Key]
        public string Name { get; set; }
        public int MaxPriority { get; set; }
        public List<Note> Notes { get; set; } = new();
    }
}
