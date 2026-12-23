// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.HashTableActions
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

public abstract class HashTableActions : CollectionsActions
{
  internal PlayMakerHashTableProxy proxy;

  protected bool SetUpHashTableProxyPointer(GameObject aProxyGO, string nameReference)
  {
    if ((Object) aProxyGO == (Object) null)
      return false;
    this.proxy = this.GetHashTableProxyPointer(aProxyGO, nameReference, false);
    return (Object) this.proxy != (Object) null;
  }

  protected bool SetUpHashTableProxyPointer(PlayMakerHashTableProxy aProxy, string nameReference)
  {
    if ((Object) aProxy == (Object) null)
      return false;
    this.proxy = this.GetHashTableProxyPointer(aProxy.gameObject, nameReference, false);
    return (Object) this.proxy != (Object) null;
  }

  protected bool isProxyValid()
  {
    if ((Object) this.proxy == (Object) null)
    {
      Debug.LogError((object) "HashTable proxy is null");
      return false;
    }
    if (this.proxy.hashTable != null)
      return true;
    Debug.LogError((object) "HashTable undefined");
    return false;
  }
}
