using System;
using System.Collections.Generic;
using System.Text;
using TeamFlowWeb.Models;

namespace TeamFlowWeb.DTOs
{
    public class NewTask
    {
        // Task Title
        public string Title { get; set; } = string.Empty;
        // Task Description
        public string Description { get; set; } = string.Empty;
        // Priority
        public Priority Priority { get; set; }
        // Project Id
        public int ProjectId {get; set; }
        // AssignedToUserId
        public int AssignedToUserId { get; set; }
    }
}
