// Decompiled with JetBrains decompiler
// Type: SetRandomSpriteId
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class SetRandomSpriteId : MonoBehaviour, IExternalDebris
{
  private tk2dSprite sprite;

  protected void Awake() => this.sprite = this.GetComponent<tk2dSprite>();

  public void Init()
  {
    if (!((Object) this.sprite != (Object) null))
      return;
    tk2dSpriteCollectionData collection = this.sprite.Collection;
    if (!((Object) collection != (Object) null))
      return;
    this.sprite.SetSprite(collection, Random.Range(0, collection.Count));
  }

  void IExternalDebris.InitExternalDebris() => this.Init();
}
