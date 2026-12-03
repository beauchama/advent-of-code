namespace AdventOfCode.App;

internal readonly record struct Outcome<T>(T Value, bool NotDone, Exception? Error)
    where T : struct
{
    public bool Succeeded => !NotDone && Error is null;

    public static Outcome<T> Try(Func<T> attempt)
    {
        try
        {
            return new Outcome<T>(attempt(), NotDone: false, Error: null);
        }
        catch (NotImplementedException)
        {
            return new Outcome<T>(default, NotDone: true, Error: null);
        }
        catch (Exception exception)
        {
            return new Outcome<T>(default, NotDone: false, exception);
        }
    }
}
