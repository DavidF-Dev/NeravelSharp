using System.CommandLine;
using System.CommandLine.Help;
using System.CommandLine.Invocation;
using Neravel.Cli.Commands;

namespace Neravel.Cli;

/// <summary>Wires the commands to System.CommandLine and runs them.</summary>
internal static class CliApp
{
    public const int Success = 0;
    public const int InputError = 1;
    public const int UsageError = 2;

    public static int Run(string[] args, CliContext context)
    {
        Dictionary<Command, string[]> examples = [];
        RootCommand root = BuildRoot(context, examples);

        HelpOption help = root.Options.OfType<HelpOption>().Single();
        help.Action = new ExamplesHelpAction((HelpAction)help.Action!, examples);

        ParseResult result = root.Parse(args);
        if (result.Errors.Count > 0 && result.Action is ParseErrorAction)
        {
            foreach (System.CommandLine.Parsing.ParseError error in result.Errors)
            {
                context.Error.WriteLine($"neravel: {error.Message}");
            }

            string command = result.CommandResult.Command == root ? "neravel" : $"neravel {result.CommandResult.Command.Name}";
            context.Error.WriteLine($"Run '{command} --help' for usage.");
            return UsageError;
        }

        return result.Invoke(new InvocationConfiguration { Output = context.Out, Error = context.Error });
    }

    private static RootCommand BuildRoot(CliContext context, Dictionary<Command, string[]> examples)
    {
        RootCommand root = new("Neravel dates and times: 26 months of 14 days, and a clock of 100 Neravel hours a day.");
        Option<string> rootZone = ZoneOption("Time zone to read the clock in, as an IANA name. Default: the local zone.");
        Option<string> rootFormat = FormatOption();
        root.Options.Add(rootZone);
        root.Options.Add(rootFormat);
        root.SetAction(r => Guard(context, () => NowCommand.Run(context, r.GetValue(rootZone), r.GetValue(rootFormat))));
        examples[root] = FormatsAndExamples("neravel", "neravel now --zone Asia/Tokyo", "neravel cal", "neravel convert 2027-01-15", "neravel about");

        root.Subcommands.Add(Now(context, examples));
        root.Subcommands.Add(Calendar(context, examples));
        root.Subcommands.Add(Year(context, examples));
        root.Subcommands.Add(Convert(context, examples));
        root.Subcommands.Add(Duration(context, examples));
        root.Subcommands.Add(About(context, examples));
        return root;
    }

    private static Command Now(CliContext context, Dictionary<Command, string[]> examples)
    {
        Option<string> zone = ZoneOption("Time zone to read the clock in, as an IANA name. Default: the local zone.");
        Option<string> format = FormatOption();
        Command command = new("now", "Show the current Neravel date and time. This is also what 'neravel' on its own does.") { zone, format };
        command.SetAction(r => Guard(context, () => NowCommand.Run(context, r.GetValue(zone), r.GetValue(format))));
        examples[command] = FormatsAndExamples("neravel now", "neravel now --format long", "neravel now --format percent", "neravel now --zone Europe/Madrid");
        return command;
    }

    private static Command Calendar(CliContext context, Dictionary<Command, string[]> examples)
    {
        Argument<string> year = new("year") { Description = "Year, 1 to 9999. Default: this year.", Arity = ArgumentArity.ZeroOrOne };
        Argument<string> month = new("month") { Description = "Month letter (B) or name (Bernal), in any case. Default: this month.", Arity = ArgumentArity.ZeroOrOne };
        Option<string> zone = ZoneOption("Time zone that decides today's date. Default: the local zone.");
        Command command = new("cal", "Show a month as a calendar: two weeks, with the civil date under each day.") { year, month, zone };
        command.SetAction(r => Guard(context, () => CalendarCommand.Run(context, r.GetValue(year), r.GetValue(month), r.GetValue(zone))));
        examples[command] = Examples("neravel cal", "neravel cal 2027 B", "neravel cal Bernal", "neravel cal 2028 Z");
        return command;
    }

    private static Command Year(CliContext context, Dictionary<Command, string[]> examples)
    {
        Argument<string> year = new("year") { Description = "Year, 1 to 9999. Default: this year.", Arity = ArgumentArity.ZeroOrOne };
        Option<string> zone = ZoneOption("Time zone that decides today's date. Default: the local zone.");
        Command command = new("year", "Show the 26 months of a year in their 13 pairs, with civil dates, and the threshold days.") { year, zone };
        command.SetAction(r => Guard(context, () => YearCommand.Run(context, r.GetValue(year), r.GetValue(zone))));
        examples[command] = Examples("neravel year", "neravel year 2028");
        return command;
    }

    private static Command Convert(CliContext context, Dictionary<Command, string[]> examples)
    {
        Argument<string[]> value = new("value")
        {
            Description = "A Neravel date (2027-B01), date and time (2027-B01 500:000) or time (625:000); "
                + "or a civil date (2027-01-15), date and time (2027-01-15T15:03) or time (15:03).",
            Arity = ArgumentArity.OneOrMore,
        };
        Option<string> zone = ZoneOption("Time zone for a civil date and time that ends in Z or an offset. Default: the local zone.");
        Command command = new("convert", "Convert a date or time between Neravel and civil. The direction is worked out from the value.") { value, zone };
        command.SetAction(r => Guard(context, () => ConvertCommand.Run(context, r.GetValue(value) ?? [], r.GetValue(zone))));
        examples[command] = Examples(
            "neravel convert 2027-01-15",
            "neravel convert 2027-B01",
            "neravel convert 2027-01-15T15:03",
            "neravel convert 2027-B01 500:000",
            "neravel convert 15:03",
            "neravel convert 625:000",
            "neravel convert 2027-01-15T12:00Z --zone Asia/Tokyo");
        return command;
    }

    private static Command Duration(CliContext context, Dictionary<Command, string[]> examples)
    {
        Argument<string[]> value = new("value")
        {
            Description = "A Neravel duration (6.25nh, 625nmin, 62500ticks, 6.25%) or a civil one (1:30, 1:30:15, 90m, 1h30m, 8h, 45s, 2d, 500ms).",
            Arity = ArgumentArity.OneOrMore,
        };
        Command command = new("duration", "Convert a length of time between civil units and Neravel units.") { value };
        command.SetAction(r => Guard(context, () => DurationCommand.Run(context, r.GetValue(value) ?? [])));
        examples[command] = Examples("neravel duration 90m", "neravel duration 1:30", "neravel duration 6.25nh", "neravel duration 20 nmin");
        return command;
    }

    private static Command About(CliContext context, Dictionary<Command, string[]> examples)
    {
        Command command = new("about", "Explain the Neravel calendar and clock in plain words.");
        command.Aliases.Add("explain");
        command.SetAction(_ => AboutCommand.Run(context));
        examples[command] = Examples("neravel about");
        return command;
    }

    private static Option<string> ZoneOption(string description) =>
        new("--zone", "-z") { Description = description, HelpName = "id" };

    private static Option<string> FormatOption()
    {
        Option<string> option = new("--format", "-f")
        {
            Description = $"How to write the reading. Default: {NowFormat.Default}. The formats are listed below.",
            HelpName = "name",
        };
        option.AcceptOnlyFromAmong([.. NowFormat.All.Select(f => f.Name)]);
        return option;
    }

    private static string[] Examples(params string[] lines) => ["Examples:", .. lines.Select(l => $"  {l}")];

    private static string[] FormatsAndExamples(params string[] lines)
    {
        int width = NowFormat.All.Max(f => f.Name.Length);
        return ["Formats:", .. NowFormat.All.Select(f => $"  {f.Name.PadRight(width)}  {f.Description}"), "", .. Examples(lines)];
    }

    private static int Guard(CliContext context, Func<int> action)
    {
        try
        {
            return action();
        }
        catch (CliException ex)
        {
            context.Error.WriteLine($"neravel: {ex.Message}");
            return InputError;
        }
    }

    /// <summary>Shows the usual help, then the command's extra sections, such as examples.</summary>
    private sealed class ExamplesHelpAction(HelpAction inner, Dictionary<Command, string[]> sections) : SynchronousCommandLineAction
    {
        public override bool ClearsParseErrors => true;

        public override int Invoke(ParseResult parseResult)
        {
            int exitCode = inner.Invoke(parseResult);
            if (sections.TryGetValue(parseResult.CommandResult.Command, out string[]? lines))
            {
                TextWriter output = parseResult.InvocationConfiguration.Output;
                foreach (string line in lines)
                {
                    output.WriteLine(line);
                }

                output.WriteLine();
            }

            return exitCode;
        }
    }
}
