// Decompiled with JetBrains decompiler
// Type: HutongGames.Utility.StringUtils
// Assembly: PlayMaker, Version=1.6.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 29EB59FA-5C99-43CD-8F33-6DB074533D31
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\PlayMaker.dll

using System.Text.RegularExpressions;

#nullable disable
namespace HutongGames.Utility;

public static class StringUtils
{
  public static string IncrementStringCounter(string s)
  {
    Match match = Regex.Match(s, "(?<Name>.*)\\s(?<Number>[0-9]+)$");
    if (!match.Success)
      return s + " 2";
    int length = match.Groups["Number"].Length;
    int result;
    if (!int.TryParse(match.Groups["Number"].Value, out result))
      result = 1;
    return $"{match.Groups["Name"].Value} {(result + 1).ToString("D" + (object) length)}";
  }
}
