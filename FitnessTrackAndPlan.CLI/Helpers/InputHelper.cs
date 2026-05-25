namespace FitnessTrackAndPlan.CLI.Helpers;

public static class InputHelper
{
    public static string GetArgumentValue(string[] args, string name)
    {
        for (int i = 1; i < args.Length; i++)
        {
            if (args[i] == name)
            {
                if (i + 1 >= args.Length)
                {
                    throw new ArgumentException("not existing value");
                }
                return args[i + 1];
            }
        }
        throw new ArgumentException($"Argument {name} not found");
    }
}