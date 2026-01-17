using System;
using System.Collections.Generic;

namespace UserManagement.Application.Common
{
    public class Result<T>
    {
        public bool IsSuccess { get; }
        public T? Value { get; }
        public string? ErrorCode { get; }
        public string? Message { get; }
        public Dictionary<string, string[]>? ValidationErrors { get; }

        protected Result(bool isSuccess, T? value, string? errorCode, string? message, Dictionary<string, string[]>? validationErrors)
        {
            IsSuccess = isSuccess;
            Value = value;
            ErrorCode = errorCode;
            Message = message;
            ValidationErrors = validationErrors;
        }

        public static Result<T> Success(T value) => new(true, value, null, null, null);
        
        public static Result<T> Failure(string errorCode, string message) => new(false, default, errorCode, message, null);

        public static Result<T> ValidationError(Dictionary<string, string[]> errors) => new(false, default, "VALIDATION_ERROR", "One or more validation errors occurred.", errors);
    }

    public class Result : Result<bool>
    {
        private Result(bool isSuccess, string? errorCode, string? message) : base(isSuccess, isSuccess, errorCode, message, null) { }

        public static Result Success() => new(true, null, null);
        public static new Result Failure(string errorCode, string message) => new(false, errorCode, message);
    }
}
