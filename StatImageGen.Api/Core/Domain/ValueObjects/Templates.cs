using CSharpFunctionalExtensions;
using ErrorOr;

namespace StatImageGen.Api.Core.Domain.ValueObjects;

public class Templates : ValueObject
{
    public static readonly Templates Undefined = new(nameof(Undefined));
    public static readonly Templates User = new(nameof(User));
    public static readonly Templates Junior = new(nameof(Junior));
    public static readonly Templates Hacker = new(nameof(Hacker));

    private static readonly Templates[] _all = [Undefined, User, Junior, Hacker];

    public static string[] Values
        => _all.Select(s => s.Value).ToArray();
    public string Value { get; }
    private Templates(string value)
    {
        Value = value;
    }

    public static ErrorOr<ValueObject> Create(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return Error.Failure("Value is requiered");

        var status = input.Trim().ToLower();

        if (_all.Any(a => a.Value.ToLower() == status) == false)
            return Error.Failure("Value is invalid");

        return new Templates(status);
    }

    protected override IEnumerable<IComparable> GetEqualityComponents()
    {
        yield return Undefined;
        yield return User;
        yield return Junior;
        yield return Hacker;
    }
}