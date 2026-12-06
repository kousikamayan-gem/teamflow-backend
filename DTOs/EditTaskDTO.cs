using System;
using TeamFlowWeb.Models;

namespace TeamFlowWeb.DTOs;

public class EditTaskDTO
{
    public string Title { get; set; }
    public string Description { get; set; }
    public int AssignedToUserId { get; set; }
    public Status Status { get; set; }
    public Priority Priority { get; set; }
    
    public DateTime? DueDate { get; set; }
}
