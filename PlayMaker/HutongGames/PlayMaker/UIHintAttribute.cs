// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.UIHintAttribute
// Assembly: PlayMaker, Version=1.6.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 29EB59FA-5C99-43CD-8F33-6DB074533D31
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\PlayMaker.dll

using System;

#nullable disable
namespace HutongGames.PlayMaker;

[AttributeUsage(AttributeTargets.All)]
public sealed class UIHintAttribute : Attribute
{
  private readonly UIHint hint;

  public UIHint Hint => this.hint;

  public UIHintAttribute(UIHint hint) => this.hint = hint;
}
