using System.Net;
using FluentValidation.Results;

namespace JiraApi.Shared.Api;

public class ApiResponse<T>
{
    public T? Result { get; set; }
    public string Message { get; set; } = string.Empty;
    public bool Success { get; set; }
    public ErrorResponse? Errors { get; set; }
    public PaginationMetadata? Pagination { get; set; }

    public static ApiResponse<T> SuccessResponse(T result, string message = "Success")
    {
        return new ApiResponse<T> { Result = result, Message = message, Success = true };
    }

    public static ApiResponse<T> ErrorResponse(T? result, string message = "Error")
    {
        return new ApiResponse<T> { Result = result, Message = message, Success = false };
    }


    public static ApiResponse<T> ValidationErrorResponse(ValidationResult validationResult)
    {
        var errors = validationResult.Errors.Select(err =>
            new { err.PropertyName, err.ErrorMessage });
        return new ApiResponse<T>
        {
            Errors = new ErrorResponse
            {
                Status = HttpStatusCode.BadRequest,
                Errors = validationResult.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(e => e.ErrorMessage).ToList()
                    )
            },


            Success = false
        };
    }
}

public class ErrorResponse
{
    public HttpStatusCode Status { get; set; }
    public Dictionary<string, List<string>> Errors { get; set; } = new();
}

public class PaginationMetadata
{
    public int TotalCount { get; set; }
    public int SkipCount { get; set; }
    public int PageSize { get; set; }
    public int CurrentPage { get; set; }
    public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
    public bool HasPrevious => CurrentPage > 1;
    public bool HasNext => CurrentPage < TotalPages;
}