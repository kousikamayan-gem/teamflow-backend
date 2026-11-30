using System;
using Microsoft.VisualBasic;
using TeamFlowWeb.Models;

namespace TeamFlowWeb.DTOs
{
    public class TaskDTO
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description {get; set; }
        public int AssignedToUserId { get; set; }
        public string AssignedToUserName { get; set; }
        public int ProjectId { get; set; }
        public Status Status { get; set; }
        public Priority Priority { get; set; }
        public DateTime? DueDate {get; set; }
        public DateTime CreatedAt {get; set;}
    }
}