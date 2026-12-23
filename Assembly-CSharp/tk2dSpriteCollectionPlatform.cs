// Decompiled with JetBrains decompiler
// Type: tk2dSpriteCollectionPlatform
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;

#nullable disable
[Serializable]
public class tk2dSpriteCollectionPlatform
{
  public string name = "";
  public tk2dSpriteCollection spriteCollection;

  public bool Valid => this.name.Length > 0 && (UnityEngine.Object) this.spriteCollection != (UnityEngine.Object) null;

  public void CopyFrom(tk2dSpriteCollectionPlatform source)
  {
    this.name = source.name;
    this.spriteCollection = source.spriteCollection;
  }
}
