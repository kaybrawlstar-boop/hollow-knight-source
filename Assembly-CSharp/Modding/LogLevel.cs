// Decompiled with JetBrains decompiler
// Type: Modding.LogLevel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using JetBrains.Annotations;

#nullable disable
namespace Modding;

/// <summary>What level should logs be done at?</summary>
[PublicAPI]
public enum LogLevel
{
  /// <summary>Finest Level of Logging - Developers Only</summary>
  Fine,
  /// <summary>Debug Level of Logging - Mostly Developers Only</summary>
  Debug,
  /// <summary>Normal Logging Level</summary>
  Info,
  /// <summary>Only Show Warnings and Above</summary>
  Warn,
  /// <summary>Only Show Full Errors</summary>
  Error,
  /// <summary>No Logging at all</summary>
  [UsedImplicitly] Off,
}
