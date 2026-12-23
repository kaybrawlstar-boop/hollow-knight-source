// Decompiled with JetBrains decompiler
// Type: TMPro.TMP_SpriteAsset
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TMPro;

public class TMP_SpriteAsset : TMP_Asset
{
  public static TMP_SpriteAsset m_defaultSpriteAsset;
  public Texture spriteSheet;
  public List<TMP_Sprite> spriteInfoList;
  private List<Sprite> m_sprites;

  public static TMP_SpriteAsset defaultSpriteAsset
  {
    get
    {
      if ((Object) TMP_SpriteAsset.m_defaultSpriteAsset == (Object) null)
        TMP_SpriteAsset.m_defaultSpriteAsset = UnityEngine.Resources.Load<TMP_SpriteAsset>("Sprite Assets/Default Sprite Asset");
      return TMP_SpriteAsset.m_defaultSpriteAsset;
    }
  }

  private void OnEnable()
  {
  }

  private Material GetDefaultSpriteMaterial()
  {
    ShaderUtilities.GetShaderPropertyIDs();
    Material defaultSpriteMaterial = new Material(Shader.Find("TextMeshPro/Sprite"));
    defaultSpriteMaterial.SetTexture(ShaderUtilities.ID_MainTex, this.spriteSheet);
    defaultSpriteMaterial.hideFlags = HideFlags.HideInHierarchy;
    return defaultSpriteMaterial;
  }

  public int GetSpriteIndex(int hashCode)
  {
    for (int index = 0; index < this.spriteInfoList.Count; ++index)
    {
      if (this.spriteInfoList[index].hashCode == hashCode)
        return index;
    }
    return -1;
  }
}
