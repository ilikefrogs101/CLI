using System;

namespace ilikefrogs101.CLI;
public static class StandardParsers {
    public static object ParseString(string input) {
        return input.ToString();
    }
    public static object ParseInt(string input) {
        return int.Parse(input);
    }
    public static object ParseFloat(string input) {
        return float.Parse(input);
    }
    public static object ParseBool(string input) {
        return bool.Parse(input);
    }
}