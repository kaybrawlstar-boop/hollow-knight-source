// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.ArrayListActions
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

public abstract class ArrayListActions : CollectionsActions
{
  internal PlayMakerArrayListProxy proxy;

  protected bool SetUpArrayListProxyPointer(GameObject aProxyGO, string nameReference)
  {
    if ((Object) aProxyGO == (Object) null)
      return false;
    this.proxy = this.GetArrayListProxyPointer(aProxyGO, nameReference, false);
    return (Object) this.proxy != (Object) null;
  }

  protected bool SetUpArrayListProxyPointer(PlayMakerArrayListProxy aProxy, string nameReference)
  {
    if ((Object) aProxy == (Object) null)
      return false;
    this.proxy = this.GetArrayListProxyPointer(aProxy.gameObject, nameReference, false);
    return (Object) this.proxy != (Object) null;
  }

  public bool isProxyValid()
  {
    if ((Object) this.proxy == (Object) null)
    {
      this.LogError("ArrayList proxy is null");
      return false;
    }
    if (this.proxy.arrayList != null)
      return true;
    this.LogError("ArrayList undefined");
    return false;
  }
}
