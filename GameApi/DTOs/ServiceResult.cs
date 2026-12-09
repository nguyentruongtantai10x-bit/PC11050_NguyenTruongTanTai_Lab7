namespace GameApi.DTOs;

public class ServiceResult<T>
{
    public int Status { get; private set; }
    public string? Error { get; private set; }
    public T? Value { get; private set; }
    public bool Success => Error == null;

    public static ServiceResult<T> Ok(T value) => new() { Status = 200, Value = value };
    public static ServiceResult<T> Fail(int status, string error) => new() { Status = status, Error = error };
}
