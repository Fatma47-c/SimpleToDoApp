using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleToDoApp
{
    internal class TaskItem
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public bool IsDone { get; set; }

        public TaskItem(int id, string title)
        {
            Id = id;
            Title = title;
            IsDone = false;
        }
    }
}
