namespace Talabat.core.Shared.Results
{
    public class Result
    {
        protected Result(bool isSuccess, Error error)
        {
            if ((isSuccess && error != Error.None) || (!isSuccess && error == Error.None))
                throw new ArgumentException("Invalid result state", nameof(error));

            IsSuccess = isSuccess;
            Error = error;
        }

        public bool IsSuccess { get; }
        public bool IsFailure => !IsSuccess;
        public Error Error { get; }

        public static Result Success() => new(true, Error.None);

        public static Result Failure(Error error) => new(false, error);
    }

    public class Result<T> : Result
    {
        private readonly T? _value;

        protected internal Result(T value) : base(true, Error.None)
        {
            _value = value;
        }

        protected internal Result(Error error) : base(false, error)
        {
            _value = default;
        }

        public T Value => IsSuccess
            ? _value!
            : throw new InvalidOperationException("Cannot access value of a failed result.");

        public static Result<T> Success(T value) => new(value);

        public new static Result<T> Failure(Error error) => new(error);
    }
}