// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.CollectionsActions
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[HutongGames.PlayMaker.Tooltip("Collections base action - don't use!")]
public abstract class CollectionsActions : FsmStateAction
{
  protected PlayMakerHashTableProxy GetHashTableProxyPointer(
    GameObject aProxy,
    string nameReference,
    bool silent)
  {
    if ((Object) aProxy == (Object) null)
    {
      if (!silent)
        Debug.LogError((object) "Null Proxy");
      return (PlayMakerHashTableProxy) null;
    }
    PlayMakerHashTableProxy[] components = aProxy.GetComponents<PlayMakerHashTableProxy>();
    if (components.Length > 1)
    {
      if (nameReference == "" && !silent)
        Debug.LogWarning((object) "Several HashTable Proxies coexists on the same GameObject and no reference is given to find the expected HashTable");
      foreach (PlayMakerHashTableProxy tableProxyPointer in components)
      {
        if (tableProxyPointer.referenceName == nameReference)
          return tableProxyPointer;
      }
      if (nameReference != "")
      {
        if (!silent)
          Debug.LogError((object) $"HashTable Proxy not found for reference <{nameReference}>");
        return (PlayMakerHashTableProxy) null;
      }
    }
    else if (components.Length != 0)
    {
      if (!(nameReference != "") || !(nameReference != components[0].referenceName))
        return components[0];
      if (!silent)
        Debug.LogError((object) "HashTable Proxy reference do not match");
      return (PlayMakerHashTableProxy) null;
    }
    if (!silent)
      Debug.LogError((object) "HashTable not found");
    return (PlayMakerHashTableProxy) null;
  }

  protected PlayMakerArrayListProxy GetArrayListProxyPointer(
    GameObject aProxy,
    string nameReference,
    bool silent)
  {
    if ((Object) aProxy == (Object) null)
    {
      if (!silent)
        Debug.LogError((object) "Null Proxy");
      return (PlayMakerArrayListProxy) null;
    }
    PlayMakerArrayListProxy[] components = aProxy.GetComponents<PlayMakerArrayListProxy>();
    if (components.Length > 1)
    {
      if (nameReference == "" && !silent)
        Debug.LogError((object) "Several ArrayList Proxies coexists on the same GameObject and no reference is given to find the expected ArrayList");
      foreach (PlayMakerArrayListProxy listProxyPointer in components)
      {
        if (listProxyPointer.referenceName == nameReference)
          return listProxyPointer;
      }
      if (nameReference != "")
      {
        if (!silent)
          this.LogError($"ArrayList Proxy not found for reference <{nameReference}>");
        return (PlayMakerArrayListProxy) null;
      }
    }
    else if (components.Length != 0)
    {
      if (!(nameReference != "") || !(nameReference != components[0].referenceName))
        return components[0];
      if (!silent)
        Debug.LogError((object) "ArrayList Proxy reference do not match");
      return (PlayMakerArrayListProxy) null;
    }
    if (!silent)
      this.LogError("ArrayList proxy not found");
    return (PlayMakerArrayListProxy) null;
  }

  public enum FsmVariableEnum
  {
    FsmGameObject,
    FsmInt,
    FsmFloat,
    FsmString,
    FsmBool,
    FsmVector2,
    FsmVector3,
    FsmRect,
    FsmQuaternion,
    FsmColor,
    FsmMaterial,
    FsmTexture,
    FsmObject,
  }
}
