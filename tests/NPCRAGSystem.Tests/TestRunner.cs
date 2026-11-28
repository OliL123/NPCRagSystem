namespace NPCRAGSystem.Tests;

// Minimal test harness: no framework, no packages. Each test is a named action; Eq/True throw
// on failure. Run with `dotnet run --project tests/NPCRAGSystem.Tests`.
public static class T
{
	private static int _passed, _failed;
	private static readonly List<string> Failures = new();

	public static void Run(string name, Action test)
	{
		try { test(); _passed++; Console.WriteLine($"  pass  {name}"); }
		catch (Exception ex) { _failed++; Failures.Add($"{name}: {ex.Message}"); Console.WriteLine($"  FAIL  {name}: {ex.Message}"); }
	}

	public static void Eq<TV>(TV got, TV want, string? what = null)
	{
		if (!EqualityComparer<TV>.Default.Equals(got, want))
			throw new Exception($"{what ?? "value"}: got [{got}], want [{want}]");
	}

	public static void True(bool cond, string what)
	{
		if (!cond) throw new Exception(what);
	}

	public static int Summary()
	{
		Console.WriteLine($"\n{_passed} passed, {_failed} failed.");
		foreach (var f in Failures) Console.WriteLine($"  - {f}");
		return _failed;
	}
}
