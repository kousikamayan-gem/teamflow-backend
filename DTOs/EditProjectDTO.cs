using System;

namespace TeamFlowWeb.DTOs;

public class EditProjectDTO
{
        // ProjectName
        public string ProjectName { get; set; } = string.Empty;
        // Description
        public string? Description { get; set; }
}
