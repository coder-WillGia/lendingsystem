using System;

namespace LendingSystem.Core.Modules.Customers.Application.UseCases
{
    public enum ResultErrorType
    {
        None,
        ValidationError,
        Conflict,
        NotFound,
        Unauthorized
    }

    public sealed class Result<T>
    {
        public bool IsSuccess { get; }
        public T? Value { get; }
        public ResultErrorType ErrorType { get; }
        public string? ErrorMessage { get; }

        private Result(bool isSuccess, T? value, ResultErrorType errorType, string? errorMessage)
        {
            IsSuccess = isSuccess;
            Value = value;
            ErrorType = errorType;
            ErrorMessage = errorMessage;
        }

        public static Result<T> Success(T value) => new(true, value, ResultErrorType.None, null);
        
        public static Result<T> Failure(ResultErrorType errorType, string errorMessage) => new(false, default, errorType, errorMessage);
    }
}
