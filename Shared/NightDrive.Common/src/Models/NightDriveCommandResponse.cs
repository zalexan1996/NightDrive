using System.Data;
using Mediator.Net.Contracts;

namespace NightDrive.Common.Models;

public static class NightDriveCommandResponse
{
    public static NightDriveCommandResponse<T> Success<T>(T data)
    {
        return new NightDriveCommandResponse<T>()
        {
            Value = data
        };
    }

    public static NightDriveCommandResponse<T> Invalid<T>(string property, string error)
    {
        return new NightDriveCommandResponse<T>()
        {
            Errors = new Dictionary<string, string>()
            {
                {property, error}
            }
        };
    }
}

public class NightDriveCommandResponse<T> : IResponse
{
    public T? Value { get; set; }
    public bool IsValid => Value != null && Errors.Count == 0;

    public IDictionary<string, string> Errors { get; set; } = new Dictionary<string, string>();
}

public class NightDriveListResponse<T> : NightDriveCommandResponse<List<T>> { }

public static class NightDriveListResponse
{
    public static NightDriveListResponse<T> Success<T>(List<T> data)
    {
        return new NightDriveListResponse<T>()
        {
            Value = data
        };
    }

    public static NightDriveListResponse<T> Invalid<T>(string property, string error)
    {
        return new NightDriveListResponse<T>()
        {
            Errors = new Dictionary<string, string>()
            {
                {property, error}
            }
        };
    }
}