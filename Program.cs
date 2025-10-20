
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.IO;

public interface IMappingRule<TInput, TOutput>
{
    void Apply(TInput input, TOutput output);
}

public class InputObj { public string? Name { get; set; } public string? LastName { get; set; } }
public class OutputObj { public string? Greeting { get; set; } = "Hello"; public string? Farewell { get; set; } = "Goodbye"; public string? Third { get; set; } = "Third"; }


public class PropertyMappingRule<TInput, TOutput> : IMappingRule<TInput, TOutput>
{
    private readonly string _inputProperty;
    private readonly string _outputProperty;
    private readonly Func<string?, TInput, TOutput, string> _valueFunc;
    public PropertyMappingRule(string inputProperty, string outputProperty, Func<string?, TInput, TOutput, string>? valueFunc = null)
    {
        _inputProperty = inputProperty;
        _outputProperty = outputProperty;
        _valueFunc = valueFunc ?? ((v, _, __) => v ?? string.Empty);
    }
    public void Apply(TInput input, TOutput output)
    {
        var inputType = typeof(TInput);
        var outputType = typeof(TOutput);
        var inputProp = inputType.GetProperty(_inputProperty);
        var outputProp = outputType.GetProperty(_outputProperty);
        if (inputProp != null && outputProp != null && outputProp.CanWrite)
        {
            var inputValue = inputProp.GetValue(input)?.ToString();
            if (!string.IsNullOrEmpty(inputValue))
                outputProp.SetValue(output, _valueFunc(inputValue, input, output));
        }
    }
}

public static class RuleApplier
{
    public static TOutput ApplyAll<TInput, TOutput>(TInput input, TOutput output, IEnumerable<IMappingRule<TInput, TOutput>> rules)
    {
        foreach (var rule in rules)
            rule.Apply(input, output);
        return output;
    }
}

class Program
{
    static void Main()
    {
        var inputJson = JsonSerializer.Serialize(new InputObj { Name = "Alice", LastName = "Landlord" });
        var outputJson = JsonSerializer.Serialize(new OutputObj ());
    

        var rules = new List<IMappingRule<InputObj, OutputObj>> {
            new PropertyMappingRule<InputObj, OutputObj>("LastName", "Farewell", (v, input, output) => $"Goodbye, {v}!"),
            new PropertyMappingRule<InputObj, OutputObj>("Name", "Greeting", (v, input, output) => $"Hello, {v}!")
        };
        var inputObj = JsonSerializer.Deserialize<InputObj>(inputJson);
        var outputObj = JsonSerializer.Deserialize<OutputObj>(outputJson);
        if (inputObj != null && outputObj != null)
        {
            var outObj = RuleApplier.ApplyAll(inputObj, outputObj, rules);
            outputJson = JsonSerializer.Serialize(outObj);
            Console.WriteLine(outputJson);
            File.WriteAllText("output.json", outputJson);
        }
    }
}