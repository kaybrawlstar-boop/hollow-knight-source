// Decompiled with JetBrains decompiler
// Type: tk2dSpriteAnimationFrame
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;

#nullable disable
[Serializable]
public class tk2dSpriteAnimationFrame
{
  public tk2dSpriteCollectionData spriteCollection;
  public int spriteId;
  public bool triggerEvent;
  public string eventInfo = "";
  public int eventInt;
  public float eventFloat;

  public void CopyFrom(tk2dSpriteAnimationFrame source) => this.CopyFrom(source, true);

  public void CopyTriggerFrom(tk2dSpriteAnimationFrame source)
  {
    this.triggerEvent = source.triggerEvent;
    this.eventInfo = source.eventInfo;
    this.eventInt = source.eventInt;
    this.eventFloat = source.eventFloat;
  }

  public void ClearTrigger()
  {
    this.triggerEvent = false;
    this.eventInt = 0;
    this.eventFloat = 0.0f;
    this.eventInfo = "";
  }

  public void CopyFrom(tk2dSpriteAnimationFrame source, bool full)
  {
    this.spriteCollection = source.spriteCollection;
    this.spriteId = source.spriteId;
    if (!full)
      return;
    this.CopyTriggerFrom(source);
  }
}
