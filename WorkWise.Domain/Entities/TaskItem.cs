using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace WorkWise.Domain.Entities
{
    public class TaskItem
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime DueDate { get; set; }
        public bool IsCompleted { get; set; }
        //public Guid? AssignedUserId { get; set; }
        public Guid ProjectId { get; set; } //Foreign key
        public Project? Project{ get; set; } //Navigation prop
    }
}