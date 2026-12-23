// Decompiled with JetBrains decompiler
// Type: InControl.Internal.CodeWriter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

#nullable disable
namespace InControl.Internal;

public class CodeWriter
{
  private const char newLine = '\n';
  private int indent;
  private readonly StringBuilder stringBuilder;

  public CodeWriter()
  {
    this.indent = 0;
    this.stringBuilder = new StringBuilder(4096 /*0x1000*/);
  }

  public void IncreaseIndent() => ++this.indent;

  public void DecreaseIndent() => --this.indent;

  public void Append(string code) => this.Append(false, code);

  public void Append(bool trim, string code)
  {
    if (trim)
      code = code.Trim();
    string[] strArray = Regex.Split(code, "\\r?\\n|\\n");
    int length = strArray.Length;
    for (int index = 0; index < length; ++index)
    {
      string source = strArray[index];
      if (!source.All<char>(new Func<char, bool>(char.IsWhiteSpace)))
      {
        this.stringBuilder.Append('\t', this.indent);
        this.stringBuilder.Append(source);
      }
      if (index < length - 1)
        this.stringBuilder.Append('\n');
    }
  }

  public void AppendLine(string code)
  {
    this.Append(code);
    this.stringBuilder.Append('\n');
  }

  public void AppendLine(int count) => this.stringBuilder.Append('\n', count);

  public void AppendFormat(string format, params object[] args)
  {
    this.Append(string.Format(format, args));
  }

  public void AppendLineFormat(string format, params object[] args)
  {
    this.AppendLine(string.Format(format, args));
  }

  public override string ToString() => this.stringBuilder.ToString();
}
