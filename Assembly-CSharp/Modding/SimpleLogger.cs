// Decompiled with JetBrains decompiler
// Type: Modding.SimpleLogger
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace Modding;

/// <inheritdoc />
/// <summary>
///     Provides access to the logging system with a formatted prefix of a given name "[Name] - Message".  This
///     is useful when you have a class that can't inherit from Loggable where you want easy logging.
/// </summary>
public class SimpleLogger : Loggable
{
  /// <inheritdoc />
  /// <summary>Constructs a Loggable Class with a given Name</summary>
  /// <param name="name"></param>
  public SimpleLogger(string name) => this.ClassName = name;
}
