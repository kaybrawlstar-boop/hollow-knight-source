// Decompiled with JetBrains decompiler
// Type: Language.LocalizedAsset
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace Language;

public class LocalizedAsset : MonoBehaviour
{
  public Object localizeTarget;

  public void Awake() => LocalizedAsset.LocalizeAsset(this.localizeTarget);

  public void LocalizeAsset() => LocalizedAsset.LocalizeAsset(this.localizeTarget);

  public static void LocalizeAsset(Object target)
  {
    if (target == (Object) null)
      Debug.LogError((object) "LocalizedAsset target is null");
    else if (((object) target).GetType() == typeof (Material))
    {
      Material material = (Material) target;
      if (!((Object) material.mainTexture != (Object) null))
        return;
      Texture asset = (Texture) Language.Language.GetAsset(material.mainTexture.name);
      if (!((Object) asset != (Object) null))
        return;
      material.mainTexture = asset;
    }
    else if (((object) target).GetType() == typeof (MeshRenderer))
    {
      MeshRenderer meshRenderer = (MeshRenderer) target;
      if (!((Object) meshRenderer.material.mainTexture != (Object) null))
        return;
      Texture asset = (Texture) Language.Language.GetAsset(meshRenderer.material.mainTexture.name);
      if (!((Object) asset != (Object) null))
        return;
      meshRenderer.material.mainTexture = asset;
    }
    else
      Debug.LogError((object) ("Could not localize this object type: " + ((object) target).GetType()?.ToString()));
  }
}
