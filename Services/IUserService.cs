using System;
using System.Collections.Generic;
using System.Text;
using TeamFlowWeb.DTOs;
using TeamFlowWeb.Models;

namespace TeamFlowWeb.Services
{
    public interface IUserService
    {
        Task<User?> RegisterUserService(User request, string password);
        Task<User?> Login(string email, string password);
        Task<List<UserDropdownDTO>> GetAllUsersNameService();

    }
}
