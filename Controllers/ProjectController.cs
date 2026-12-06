using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;
using TeamFlowWeb.DTOs;
using TeamFlowWeb.Models;
using TeamFlowWeb.Services;

namespace TeamFlowWeb.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProjectController : ControllerBase
    {
        private readonly ProjectService _projectService;
        public ProjectController(ProjectService projectService)
        {
            _projectService = projectService;
        }

        [Authorize]
        [HttpPost("createProject")]
        public async Task<IActionResult> CreateProject(NewProject project)
        {
            var newProject = new Project
            {
                ProjectName = project.ProjectName,
                Description = project.Description,
                OwnerId = project.OwnerId
            };
            var response = await _projectService.AddProject(newProject);
            if (!response.IsSuccess)
            {
                return BadRequest(new
                {
                    message = response.ErrorMessage
                });
            }
            return Ok(response.Data);
        }
        [Authorize]
        [HttpPost("createTask")]
        public async Task<IActionResult> CreateTask(NewTask task)
        {

            var newTask = new TaskItem
            {
                Title = task.Title,
                Description = task.Description,
                Priority = task.Priority,
                ProjectId = task.ProjectId,
                AssignedToUserId = task.AssignedToUserId
            };
            var respone = await _projectService.AddTask(newTask);
            if(!respone.IsSuccess)
            {
                return BadRequest( new
                {
                    message = respone.ErrorMessage
                });
            }
            return Ok(respone.Data);
        }

        [Authorize]
        [HttpGet("myprojects")]
        public async Task<IActionResult> GetProjects()
        {
            var currentUserClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if(!int.TryParse(currentUserClaim, out int userId))
            {
               return Unauthorized();
            }
            var response = await _projectService.GetAllProjects(userId);
            return Ok(response);
        }

        [Authorize]
        [HttpGet("projectsname")]

        public async Task<IActionResult> GetAllProjectNames()
        {
            var response = await _projectService.GetAllProjectNameService();
            return Ok(response);
        }
        [Authorize]
        [HttpGet("currentProject/{projectId}")]
        public async Task<IActionResult> GetTasksByProjectId(int projectId)
        {
            var response = await _projectService.GetProjectByProjectIdService(projectId);
            if (response == null)
            {
                return NotFound();
            }
            return Ok(response);
        }
        [Authorize]
        [HttpGet("mytasks")]
        public async Task<IActionResult> GetTasksByUserId()
        {
            var currentUserClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if(!int.TryParse(currentUserClaim, out int userId))
             {
                return Unauthorized();
            }
            var response = await _projectService.GetTasksByUserIdService(userId);
        
            return Ok(response);
        }
        [Authorize]
        [HttpGet("task/{taskId}")]
        public async Task<IActionResult> GetTaskByTaskId(int taskId)
        {
            var task = await _projectService.GetTaskByTaskIdService(taskId);
            if (task == null)
            {
                return NotFound("Task not found");
            }
            return Ok(new TaskDTO
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                DueDate = task.DueDate,
                Status = task.Status,
                Priority = task.Priority,
                ProjectId = task.ProjectId,
                AssignedToUserId = task.AssignedToUserId,
                CreatedAt = task.CreatedAt,
                AssignedToUserName= task.AssignedToUser != null
                ? task.AssignedToUser.Name
                : "Unassigned"
            });
        }
        [Authorize]
        [HttpDelete("task/{taskId}")]
        public async Task<IActionResult> DeleteTaskByTaskId(int taskId)
        {
            var result = await _projectService.DeleteTaskByTaskIdService(taskId);
            if(!result)
            {
                return NotFound( new {deleted = false});
            }
            return Ok( new {message = "Deleted successfully", deleted = true});
        }

        [Authorize]
        [HttpDelete("project/{projectId}")]
        public async Task<IActionResult> DeleteProjectByProjectId(int projectId)
        {
            var currentUserClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if(!int.TryParse(currentUserClaim, out int userId))
            {
               return Unauthorized();
            }
            var result = await _projectService.DeleteProjectByProjectIdService(projectId, userId);
            if(!result.IsSuccess)
            {
                return NotFound(result);
            }
            return Ok(result);
        }

        [Authorize]
        [HttpPut("task/{taskId}")]
        public async Task<IActionResult> UpdateTask(EditTaskDTO editTask , int taskId)
        {
            var result = await _projectService.EditTask(editTask, taskId);
            if (!result.IsSuccess)
            {
                return NotFound( new {isUpdated = result.IsSuccess , message = result.ErrorMessage});
            }
            return Ok( new {isUpdated = result.IsSuccess , message = "Task updated successfully"});
        }

        [Authorize]
        [HttpPut("project/{projectId}")]
        public async Task<IActionResult> UpdateProject(EditProjectDTO editProject, int projectId)
        {
            var ClaimUser = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if(!int.TryParse(ClaimUser, out int userId))
            {
                return Unauthorized();
            }
            var result = await _projectService.EditProject(editProject, projectId, userId);
            if(!result.IsSuccess)
            {
                return NotFound(result);
            }
            return Ok(result);
        }

    }
}
