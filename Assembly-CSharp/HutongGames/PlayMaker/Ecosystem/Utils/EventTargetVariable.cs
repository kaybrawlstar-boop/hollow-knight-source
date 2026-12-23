// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Ecosystem.Utils.EventTargetVariable
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;

#nullable disable
namespace HutongGames.PlayMaker.Ecosystem.Utils;

[AttributeUsage(AttributeTargets.All)]
public class EventTargetVariable : Attribute
{
  public string variable;

  public EventTargetVariable(string variable) => this.variable = variable;
}
