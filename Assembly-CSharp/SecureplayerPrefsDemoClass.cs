// Decompiled with JetBrains decompiler
// Type: SecureplayerPrefsDemoClass
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;

#nullable disable
[Serializable]
public class SecureplayerPrefsDemoClass
{
  public string playID { get; set; }

  public int type { get; set; }

  public bool incremental { get; set; }

  public SecureplayerPrefsDemoClass()
  {
    this.playID = "";
    this.type = 0;
    this.incremental = false;
  }
}
