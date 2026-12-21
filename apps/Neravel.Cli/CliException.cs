namespace Neravel.Cli;

/// <summary>A problem with the user's input. The message is shown as it is, and the exit code is 1.</summary>
internal sealed class CliException : Exception
{
    public CliException()
    {
    }

    public CliException(string message)
        : base(message)
    {
    }

    public CliException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
