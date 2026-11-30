using System;
namespace TeamFlowWeb.DTOs;

public class ServiceResult<T>
{
    public bool IsSuccess {get; set; }
    public string? ErrorMessage {get; set; }

    public T? Data {get; set; }

}