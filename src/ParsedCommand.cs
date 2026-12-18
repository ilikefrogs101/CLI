using System;
using System.Collections.Immutable;

namespace ilikefrogs101.CLI;
public sealed record ParsedCommand (
    Action<CommandContext> Handler,
    CommandContext Context
) {
    public ParsedCommand() : this(
        null,
        new()
    ) {}

    public ParsedCommand WithHandler(Action<CommandContext> newHandler) {
        return this with {
            Handler = newHandler
        };
    }
    public ParsedCommand WithContext(CommandContext context) {
        return this with {
            Context = context
        };
    }
    public void Execute() {
        Handler.Invoke(Context);
    }
}
public sealed record CommandContext (
    ImmutableDictionary<string, object> Parameters,
    ImmutableDictionary<string, object> Options
) {
    public CommandContext() : this(
        ImmutableDictionary<string, object>.Empty,
        ImmutableDictionary<string, object>.Empty
    ) {}

    public CommandContext CombinedWith(CommandContext combineWith) {
        return this with {
            Parameters = Parameters.SetItems(combineWith.Parameters).ToImmutableDictionary(),
            Options = Options.SetItems(combineWith.Options).ToImmutableDictionary()
        };
    }
    public CommandContext WithParameter(string name, object value) {
        return this with {
            Parameters = Parameters.SetItem(name, value)
        };
    }
    public CommandContext WithOption(string name, object value) {
        return this with {
            Options = Options.SetItem(name, value)
        };
    }
    public ValueResult<T> GetParameterValue<T>(string parameterName) {
        if (Parameters.TryGetValue(parameterName, out object output) && output is T result) return ValueResult<T>.Some(result);

        return ValueResult<T>.None;
    }
    public ValueResult<T> GetOptionValue<T>(string optionName) {
        if (Options.TryGetValue(optionName, out object output) && output is T result) return ValueResult<T>.Some(result);
        
        return ValueResult<T>.None;
    }
}
public sealed record ValueResult<T>(
    bool Success,
    T Value
) {
    public static ValueResult<T> None => new(false, default);
    public static ValueResult<T> Some(T value) => new(true, value);
}