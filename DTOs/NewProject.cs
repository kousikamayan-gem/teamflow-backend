using System;
using System.Collections.Generic;
using System.Text;
using TeamFlowWeb.Models;

namespace TeamFlowWeb.DTOs
{
    public class NewProject
    {
        // Name
        public string ProjectName { get; set; } = string.Empty;
        // Description
        public string? Description { get; set; }
        // OwnerId
        public int OwnerId { get; set; }
    }
}
