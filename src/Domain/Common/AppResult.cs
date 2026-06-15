namespace Domain.Common;

public class AppResult
{
    protected internal AppResult(bool isSuccess, AppError error)
    {
        if (isSuccess && error != AppError.None)
        {
            throw new InvalidOperationException();
        }
        if (!isSuccess && error == AppError.None)
        {
            throw new InvalidOperationException();
        }

        IsSuccess = isSuccess;
        Error = error;
    }

    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public AppError Error { get; }
    public static AppResult Success() => new(true, AppError.None);

    public static AppResult Failure(AppError error) => new(false, error);

    public static AppResult<TValue> Success<TValue>(TValue value) => new(value, true, AppError.None);

    public static AppResult<TValue> Failure<TValue>(AppError error) => new(default, false, error);

    public static AppResult<TValue> Create<TValue>(TValue? value) =>
        value is not null ? Success(value) : Failure<TValue>(AppError.NullValue);
}

public class AppResult<TValue> : AppResult
{
    private readonly TValue? _value;

    protected internal AppResult(TValue? value, bool isSuccess, AppError error)
        : base(isSuccess, error)
    {
        _value = value;
    }

    [NotNull]
    public TValue Value => IsSuccess
        ? _value!
        : throw new InvalidOperationException("The value of a failure result can not be accessed.");

    public static implicit operator AppResult<TValue>(TValue? value) => Create(value);
    public AppResult ToAppResult(TValue? value) => Create(value);
}