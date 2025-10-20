# TransformationMapping

This .NET class library provides a generic method to transform an input JSON object to an output JSON object by mapping fields using a user-supplied mapping function.

## Usage

- Use the static method `Mapper.MapJson<TInput, TOutput>(string inputJson, Func<TInput, TOutput> mapFunc)`.
- `TInput` and `TOutput` are your input/output types.
- `inputJson` is a JSON string representing the input object.
- `mapFunc` is a function that maps a `TInput` to a `TOutput`.
- The result is a JSON string representing the output object.

## Example

```csharp
public class InputObj { public string? Name { get; set; } }
public class OutputObj { public string? Greeting { get; set; } }

string inputJson = "{\"Name\":\"Alice\"}";
string outputJson = Mapper.MapJson<InputObj, OutputObj>(inputJson, input => new OutputObj { Greeting = $"Hello, {input.Name}!" });
// outputJson: {"Greeting":"Hello, Alice!"}
```
