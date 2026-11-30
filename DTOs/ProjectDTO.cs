using System;

namespace TeamFlowWeb.DTOs;

public class ProjectDTO
{
    // Project Id
        public int Id { get; set; }
        // Name
        public string ProjectName { get; set; } = string.Empty;
        // Description
        public string? Description { get; set; }
        // OwnerId
        public int OwnerId { get; set; }
        // Created At
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        // Tasks
        public List<TaskDTO> Tasks { get; set; } = new List<TaskDTO>();
}
