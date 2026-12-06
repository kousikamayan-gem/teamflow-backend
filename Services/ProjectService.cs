using Microsoft.AspNetCore.Http.HttpResults;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using TeamFlowWeb.Models;
using Microsoft.EntityFrameworkCore;
using TeamFlowWeb.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace TeamFlowWeb.Services
{
    public class ProjectService
    {
        private readonly ApplicationDbContext _dbContext;
        public ProjectService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<ServiceResult<Project>> AddProject(Project project)
        {
            var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Id == project.OwnerId);
            if (user == null)
            {
                return new ServiceResult<Project>
                {
                    IsSuccess = false,
                    ErrorMessage = "Owner not exists in the Users"
                };
            }
            _dbContext.Projects.Add(project);
            await _dbContext.SaveChangesAsync();
            var response = await _dbContext.Projects.FirstOrDefaultAsync(p => p.Id == project.Id);
            return new ServiceResult<Project>
            {
                IsSuccess = true,
                Data = response
            };
        }
        public async Task<ServiceResult<TaskItem>> AddTask(TaskItem task)
        {
            var project = await _dbContext.Projects.FirstOrDefaultAsync(p => p.Id == task.ProjectId);
            if(project == null)
            {
                return new ServiceResult<TaskItem>
                {
                    IsSuccess = false,
                    ErrorMessage = "Project Not found"

                };
            }
            var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Id == task.AssignedToUserId);
            if(user == null)
            {
                return new ServiceResult<TaskItem>
                {
                    IsSuccess = false,
                    ErrorMessage = "Assigned user not exist"
                };
            }
            if (!Enum.IsDefined(typeof(Priority), task.Priority))
            {
                return new ServiceResult<TaskItem>
                {
                    IsSuccess = false,
                    ErrorMessage = "Enum Type is not correct"
                };
            }
            task.Status = Status.Open;
            project.Tasks.Add(task);
            await _dbContext.SaveChangesAsync();
            var newTask = await _dbContext.Tasks.FirstOrDefaultAsync(t => t.Id == task.Id);
            return new ServiceResult<TaskItem>
            {
                IsSuccess = true,
                Data = newTask
            } ;
        }

        // Getting all projects for current user
        public async Task<List<ProjectDTO>> GetAllProjects(int userId)
        {
            return await _dbContext.Projects.Where(p => p.OwnerId == userId).Include(p=> p.Tasks).Select(p => new ProjectDTO
            {
                Id = p.Id,
                ProjectName = p.ProjectName,
                Description = p.Description,
                OwnerId = p.OwnerId,
                CreatedAt = p.CreatedAt,
                Tasks = p.Tasks.Select(t => new TaskDTO
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description,
                Status = t.Status,
                Priority = t.Priority,
                ProjectId = t.ProjectId,
                AssignedToUserId = t.AssignedToUserId,
                AssignedToUserName = t.AssignedToUser != null
                ? t.AssignedToUser.Name
                : "Unassigned",
                CreatedAt = t.CreatedAt,
                DueDate = t.DueDate
            }).ToList()
            })
        .ToListAsync();
        }
        // Getting all tasks in project
        // public async Task<ICollection<TaskItem>> GetTasksByProjectIdService(int projectId)
        // {
        //      var projectExists = await _dbContext.Projects.AnyAsync(p => p.Id == projectId);

        //     if (!projectExists)
        //     {
        //         return null;
        //     }

        //     return await _dbContext.Tasks.Where(t => t.ProjectId == projectId).ToListAsync();
        // }

        // Getting tasks for current user
        public async Task<List<TaskDTO>> GetTasksByUserIdService(int userId)
        {
            return await _dbContext.Tasks.Where(t => t.AssignedToUserId == userId).Select(t => new TaskDTO
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description,
                DueDate = t.DueDate,
                Status = t.Status,
                Priority = t.Priority,
                ProjectId = t.ProjectId,
                AssignedToUserId = t.AssignedToUserId,
                CreatedAt = t.CreatedAt,
                AssignedToUserName= t.AssignedToUser != null
                ? t.AssignedToUser.Name
                : "Unassigned"
            }).ToListAsync();
        }

        // Getting task by task Id
        public async Task<TaskItem> GetTaskByTaskIdService(int taskId)
        {
            return await _dbContext.Tasks.Include(t => t.AssignedToUser).FirstOrDefaultAsync(t=> t.Id == taskId);
        }
        // Gettting Project by project Id
        public async Task<ProjectDTO> GetProjectByProjectIdService(int projectId)
        {
            var response =  await _dbContext.Projects.Where(p => p.Id == projectId).Select(p => new ProjectDTO
            {
                Id = p.Id,
                ProjectName = p.ProjectName,
                Description = p.Description,
                OwnerId = p.OwnerId,
                CreatedAt = p.CreatedAt,
                Tasks =  p.Tasks.Select( t => new TaskDTO
                {
                    Id = t.Id,
                Title = t.Title,
                Description = t.Description,
                Status = t.Status,
                Priority = t.Priority,
                ProjectId = t.ProjectId,
                AssignedToUserId = t.AssignedToUserId,
                AssignedToUserName = t.AssignedToUser != null
                ? t.AssignedToUser.Name
                : "Unassigned",
                CreatedAt = t.CreatedAt,
                DueDate = t.DueDate
                }).ToList()}).FirstOrDefaultAsync();

                if(response == null)
            {
                return null;
            }
            return response;
        }
        public async Task<List<ProjectDropdownDTO>> GetAllProjectNameService()
        {
            return await _dbContext.Projects.Select(p => new ProjectDropdownDTO
            {
                Id = p.Id,
                ProjectName = p.ProjectName
            }).ToListAsync();
        }

        // Delete Task by task id
        public async Task<bool> DeleteTaskByTaskIdService(int taskId)
        {
            var task = await _dbContext.Tasks.FirstOrDefaultAsync(t=> t.Id == taskId);
            if(task == null)
            {
                return false;
            }
            _dbContext.Tasks.Remove(task);
            await _dbContext.SaveChangesAsync();
            return true;
        }

        // Delete project by project Id
        public async Task<ServiceResult<bool>> DeleteProjectByProjectIdService(int projectId, int userId)
        {
            var project = await _dbContext.Projects.FirstOrDefaultAsync(p => p.Id == projectId);
            if(project == null)
            {
                return new ServiceResult<bool>
                {
                    IsSuccess = false,
                    ErrorMessage = "Project Not Found"
                };
            }
            var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Id == project.OwnerId);
            if(user == null)
            {
                return new ServiceResult<bool>
                {
                    IsSuccess = false,
                    ErrorMessage = "User not exist"
                };
            }
            if(user.Id != userId)
            {
                return new ServiceResult<bool>
                {
                    IsSuccess = false,
                    ErrorMessage = "You're not authorized to delete"
                };
            }
            _dbContext.Projects.Remove(project);
            await _dbContext.SaveChangesAsync();
            return new ServiceResult<bool>
            {
                IsSuccess = true,
                ErrorMessage = "Project deleted Successfully!"
            };
        }

        // Edit Task
        public async Task<ServiceResult<TaskItem>> EditTask(EditTaskDTO editTask, int taskId)
        {
            var task = await _dbContext.Tasks.FirstOrDefaultAsync(t => t.Id == taskId);
            if(task == null)
            {
                return new ServiceResult<TaskItem>
                {
                    IsSuccess = false,
                    ErrorMessage = "Task not found"
                };
            }
            task.AssignedToUserId = editTask.AssignedToUserId;
            var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Id == task.AssignedToUserId);
            if (user == null)
            {
                return new ServiceResult<TaskItem>
                {
                    IsSuccess = false,
                    ErrorMessage = "Assigned user not exist"
                };
            }
            task.AssignedToUser = user;
            task.Title = editTask.Title;
            task.Description = editTask.Description;
            task.Status = editTask.Status;
            task.DueDate = editTask.DueDate;
            task.Priority = editTask.Priority;
            await _dbContext.SaveChangesAsync();
            return new ServiceResult<TaskItem>
            {
                IsSuccess = true,
                Data = task
            };
        }

        // Edit Project
        public async Task<ServiceResult<Project>> EditProject(EditProjectDTO editProject, int projectId, int userId)
        {
            var project = await _dbContext.Projects.FirstOrDefaultAsync(p => p.Id == projectId);
            if(project == null)
            {
                return new ServiceResult<Project>
                {
                    IsSuccess = false,
                    ErrorMessage = "Project Not Found"
                };
            }
            var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Id == project.OwnerId);
            if(user == null)
            {
                return new ServiceResult<Project>
                {
                    IsSuccess = false,
                    ErrorMessage = "User not exist"
                };
            }
            if(user.Id != userId)
            {
                return new ServiceResult<Project>
                {
                    IsSuccess = false,
                    ErrorMessage = "You're not authorized to edit"
                };
            }
            project.ProjectName = editProject.ProjectName;
            project.Description = editProject.Description;
            await _dbContext.SaveChangesAsync();
            return new ServiceResult<Project>
            {
                IsSuccess = true,
                ErrorMessage = "Project Saved Successfully!"
            };
        }

    }
}
