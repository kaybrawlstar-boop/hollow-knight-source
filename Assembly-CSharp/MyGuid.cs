// Decompiled with JetBrains decompiler
// Type: MyGuid
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;

#nullable disable
[ExecuteInEditMode]
public class MyGuid : MonoBehaviour
{
  [SerializeField]
  private string guidAsString;
  private Guid _guid;

  public Guid guid
  {
    get
    {
      if (this._guid == Guid.Empty && !string.IsNullOrEmpty(this.guidAsString))
        this._guid = new Guid(this.guidAsString);
      return this._guid;
    }
  }

  public void Generate()
  {
    this._guid = Guid.NewGuid();
    this.guidAsString = this.guid.ToString();
  }

  public string GetGuid() => this.guidAsString;
}
