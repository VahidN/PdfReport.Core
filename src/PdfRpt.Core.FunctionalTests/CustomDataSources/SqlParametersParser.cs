using System.Data.Common;
using System.Text.RegularExpressions;
#if NET40
using PdfRpt.Core.Core.Helper;
#endif

namespace PdfRpt.Core.FunctionalTests.CustomDataSources;

/// <summary>
///     A class to parse defined parameters in sql statements automatically.
/// </summary>
public static class SqlParametersParser
{
    private const string Pattern = @"(?<Parameter>@\w*)";

    private static readonly Regex RegEx = new(Pattern, RegexOptions.IgnoreCase | RegexOptions.Compiled,
        TimeSpan.FromSeconds(value: 3));

    // Public Methods (3) 

    /// <summary>
    ///     Parsing defined parameters in sql statements and converting them to DbParameters automatically
    /// </summary>
    /// <param name="cmd">DbCommand</param>
    /// <param name="sqlWithAtSignParameters">sql statement with parameters started with @</param>
    /// <param name="parametersValues">parameter(s) value(s)</param>
    public static void ApplySafeParameters(DbCommand cmd, string sqlWithAtSignParameters,
        params object[]? parametersValues)
    {
        if (cmd is null)
        {
            throw new ArgumentNullException(nameof(cmd));
        }

        if (string.IsNullOrEmpty(sqlWithAtSignParameters))
        {
            return;
        }

        if (parametersValues is null || parametersValues.Length == 0)
        {
            return;
        }

        var parms = createParameters(cmd, sqlWithAtSignParameters, parametersValues);

        if (parms is null)
        {
            return;
        }

        foreach (var param in parms)
        {
            cmd.Parameters.Add(param);
        }
    }

    private static List<DbParameter>? createParameters(DbCommand cmd, string commandText, params object[]? paramValues)
    {
        if (string.IsNullOrEmpty(commandText))
        {
            return null;
        }

        if (paramValues is null || paramValues.Length is 0)
        {
            return null;
        }

        var coll = new List<DbParameter>();

        var idx = commandText.IndexOf(value: "@", StringComparison.CurrentCultureIgnoreCase);

        if (idx == -1)
        {
            return null;
        }

        var parmString = commandText.Substring(idx);
        parmString = parmString.Replace(oldValue: ",", newValue: " ,", StringComparison.Ordinal);
        var mc = RegEx.Matches(parmString);

        var matchesList = removeDuplicates(mc);

        if (matchesList.Count != paramValues.Length)
        {
            throw new ArgumentOutOfRangeException(nameof(paramValues));
        }

        for (var i = 0; i < matchesList.Count; i++)
        {
            var parm = cmd.CreateParameter();
            parm.ParameterName = matchesList[i];
            parm.Value = paramValues[i] ?? DBNull.Value;
            coll.Add(parm);
        }

        return coll;
    }

    private static List<string> removeDuplicates(MatchCollection ms)
    {
        var lstMatches = new List<string>();

        foreach (Match match in ms)
        {
            if (!lstMatches.Contains(match.Value))
            {
                lstMatches.Add(match.Value);
            }
        }

        return lstMatches;
    }
}
