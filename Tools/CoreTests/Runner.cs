using System;
using System.Linq;
using System.Reflection;
using NUnit.Framework;

/// <summary>Minimal NUnit runner: runs every [Test] and [TestCase] in this assembly and prints failures.</summary>
public static class Runner
{
    public static int Main(string[] args)
    {
        string filter = args.Length > 0 ? args[0] : null;
        int passed = 0, failed = 0;
        var fixtures = typeof(Runner).Assembly.GetTypes()
            .Where(t => t.GetMethods().Any(m => m.GetCustomAttributes<TestAttribute>().Any() || m.GetCustomAttributes<TestCaseAttribute>().Any()))
            .OrderBy(t => t.Name);

        foreach (var type in fixtures)
        foreach (var method in type.GetMethods().OrderBy(m => m.MetadataToken))
        {
            var cases = method.GetCustomAttributes<TestCaseAttribute>().Select(c => c.Arguments).ToList();
            if (method.GetCustomAttributes<TestAttribute>().Any()) cases.Add(Array.Empty<object>());
            foreach (var arguments in cases)
            {
                string name = $"{type.Name}.{method.Name}" + (arguments.Length > 0 ? $"({string.Join(", ", arguments)})" : "");
                if (filter != null && !name.Contains(filter, StringComparison.OrdinalIgnoreCase)) continue;
                try
                {
                    var parameters = method.GetParameters();
                    var converted = arguments.Select((a, i) => a == null ? null : Convert.ChangeType(a, parameters[i].ParameterType)).ToArray();
                    method.Invoke(Activator.CreateInstance(type), converted);
                    passed++;
                }
                catch (Exception e)
                {
                    failed++;
                    var inner = e is TargetInvocationException tie && tie.InnerException != null ? tie.InnerException : e;
                    Console.WriteLine($"FAIL {name}\n     {inner.Message.Trim().Replace("\n", "\n     ")}");
                    if (!(inner is AssertionException)) Console.WriteLine("     " + inner.StackTrace?.Split('\n').FirstOrDefault()?.Trim());
                }
            }
        }
        Console.WriteLine($"\n{passed} passed, {failed} failed");
        return failed == 0 ? 0 : 1;
    }
}
