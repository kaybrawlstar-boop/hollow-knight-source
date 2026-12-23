// Decompiled with JetBrains decompiler
// Type: ButtonSkin
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using GlobalEnums;
using UnityEngine;

#nullable disable
public class ButtonSkin
{
  public Sprite sprite;
  public string symbol;
  public ButtonSkinType skinType;

  public ButtonSkin(Sprite startSprite, string startSymbol, ButtonSkinType startSkinType)
  {
    this.sprite = startSprite;
    this.symbol = startSymbol;
    this.skinType = startSkinType;
  }
}
