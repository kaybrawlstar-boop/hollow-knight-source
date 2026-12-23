// Decompiled with JetBrains decompiler
// Type: TMPro.TMP_MaterialManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace TMPro;

public static class TMP_MaterialManager
{
  private static List<TMP_MaterialManager.MaskingMaterial> m_materialList = new List<TMP_MaterialManager.MaskingMaterial>();
  private static Dictionary<long, TMP_MaterialManager.FallbackMaterial> m_fallbackMaterials = new Dictionary<long, TMP_MaterialManager.FallbackMaterial>();
  private static Dictionary<int, long> m_fallbackMaterialLookup = new Dictionary<int, long>();
  private static List<long> m_fallbackCleanupList = new List<long>();

  public static Material GetStencilMaterial(Material baseMaterial, int stencilID)
  {
    if (!baseMaterial.HasProperty(ShaderUtilities.ID_StencilID))
    {
      Debug.LogWarning((object) "Selected Shader does not support Stencil Masking. Please select the Distance Field or Mobile Distance Field Shader.");
      return baseMaterial;
    }
    int instanceId = baseMaterial.GetInstanceID();
    for (int index = 0; index < TMP_MaterialManager.m_materialList.Count; ++index)
    {
      if (TMP_MaterialManager.m_materialList[index].baseMaterial.GetInstanceID() == instanceId && TMP_MaterialManager.m_materialList[index].stencilID == stencilID)
      {
        ++TMP_MaterialManager.m_materialList[index].count;
        return TMP_MaterialManager.m_materialList[index].stencilMaterial;
      }
    }
    Material stencilMaterial = new Material(baseMaterial);
    stencilMaterial.hideFlags = HideFlags.HideAndDontSave;
    stencilMaterial.shaderKeywords = baseMaterial.shaderKeywords;
    ShaderUtilities.GetShaderPropertyIDs();
    stencilMaterial.SetFloat(ShaderUtilities.ID_StencilID, (float) stencilID);
    stencilMaterial.SetFloat(ShaderUtilities.ID_StencilComp, 4f);
    TMP_MaterialManager.m_materialList.Add(new TMP_MaterialManager.MaskingMaterial()
    {
      baseMaterial = baseMaterial,
      stencilMaterial = stencilMaterial,
      stencilID = stencilID,
      count = 1
    });
    return stencilMaterial;
  }

  public static void ReleaseStencilMaterial(Material stencilMaterial)
  {
    int instanceId = stencilMaterial.GetInstanceID();
    for (int index = 0; index < TMP_MaterialManager.m_materialList.Count; ++index)
    {
      if (TMP_MaterialManager.m_materialList[index].stencilMaterial.GetInstanceID() == instanceId)
      {
        if (TMP_MaterialManager.m_materialList[index].count > 1)
        {
          --TMP_MaterialManager.m_materialList[index].count;
          break;
        }
        UnityEngine.Object.DestroyImmediate((UnityEngine.Object) TMP_MaterialManager.m_materialList[index].stencilMaterial);
        TMP_MaterialManager.m_materialList.RemoveAt(index);
        stencilMaterial = (Material) null;
        break;
      }
    }
  }

  public static Material GetBaseMaterial(Material stencilMaterial)
  {
    int index = TMP_MaterialManager.m_materialList.FindIndex((Predicate<TMP_MaterialManager.MaskingMaterial>) (item => (UnityEngine.Object) item.stencilMaterial == (UnityEngine.Object) stencilMaterial));
    return index == -1 ? (Material) null : TMP_MaterialManager.m_materialList[index].baseMaterial;
  }

  public static Material SetStencil(Material material, int stencilID)
  {
    material.SetFloat(ShaderUtilities.ID_StencilID, (float) stencilID);
    if (stencilID == 0)
      material.SetFloat(ShaderUtilities.ID_StencilComp, 8f);
    else
      material.SetFloat(ShaderUtilities.ID_StencilComp, 4f);
    return material;
  }

  public static void AddMaskingMaterial(
    Material baseMaterial,
    Material stencilMaterial,
    int stencilID)
  {
    int index = TMP_MaterialManager.m_materialList.FindIndex((Predicate<TMP_MaterialManager.MaskingMaterial>) (item => (UnityEngine.Object) item.stencilMaterial == (UnityEngine.Object) stencilMaterial));
    if (index == -1)
    {
      TMP_MaterialManager.m_materialList.Add(new TMP_MaterialManager.MaskingMaterial()
      {
        baseMaterial = baseMaterial,
        stencilMaterial = stencilMaterial,
        stencilID = stencilID,
        count = 1
      });
    }
    else
    {
      stencilMaterial = TMP_MaterialManager.m_materialList[index].stencilMaterial;
      ++TMP_MaterialManager.m_materialList[index].count;
    }
  }

  public static void RemoveStencilMaterial(Material stencilMaterial)
  {
    int index = TMP_MaterialManager.m_materialList.FindIndex((Predicate<TMP_MaterialManager.MaskingMaterial>) (item => (UnityEngine.Object) item.stencilMaterial == (UnityEngine.Object) stencilMaterial));
    if (index == -1)
      return;
    TMP_MaterialManager.m_materialList.RemoveAt(index);
  }

  public static void ReleaseBaseMaterial(Material baseMaterial)
  {
    int index = TMP_MaterialManager.m_materialList.FindIndex((Predicate<TMP_MaterialManager.MaskingMaterial>) (item => (UnityEngine.Object) item.baseMaterial == (UnityEngine.Object) baseMaterial));
    if (index == -1)
      Debug.Log((object) ("No Masking Material exists for " + baseMaterial.name));
    else if (TMP_MaterialManager.m_materialList[index].count > 1)
    {
      --TMP_MaterialManager.m_materialList[index].count;
      Debug.Log((object) $"Removed (1) reference to {TMP_MaterialManager.m_materialList[index].stencilMaterial.name}. There are {TMP_MaterialManager.m_materialList[index].count.ToString()} references left.");
    }
    else
    {
      Debug.Log((object) $"Removed last reference to {TMP_MaterialManager.m_materialList[index].stencilMaterial.name} with ID {TMP_MaterialManager.m_materialList[index].stencilMaterial.GetInstanceID().ToString()}");
      UnityEngine.Object.DestroyImmediate((UnityEngine.Object) TMP_MaterialManager.m_materialList[index].stencilMaterial);
      TMP_MaterialManager.m_materialList.RemoveAt(index);
    }
  }

  public static void ClearMaterials()
  {
    if (TMP_MaterialManager.m_materialList.Count<TMP_MaterialManager.MaskingMaterial>() == 0)
    {
      Debug.Log((object) "Material List has already been cleared.");
    }
    else
    {
      for (int index = 0; index < TMP_MaterialManager.m_materialList.Count<TMP_MaterialManager.MaskingMaterial>(); ++index)
      {
        UnityEngine.Object.DestroyImmediate((UnityEngine.Object) TMP_MaterialManager.m_materialList[index].stencilMaterial);
        TMP_MaterialManager.m_materialList.RemoveAt(index);
      }
    }
  }

  public static int GetStencilID(GameObject obj)
  {
    int num = 0;
    List<Mask> maskList = TMP_ListPool<Mask>.Get();
    obj.GetComponentsInParent<Mask>(false, (List<Mask>) maskList);
    for (int index = 0; index < maskList.Count; ++index)
    {
      if (maskList[index].MaskEnabled())
        ++num;
    }
    TMP_ListPool<Mask>.Release(maskList);
    return Mathf.Min((1 << num) - 1, (int) byte.MaxValue);
  }

  public static Material GetFallbackMaterial(Material sourceMaterial, Material targetMaterial)
  {
    int instanceId1 = sourceMaterial.GetInstanceID();
    Texture texture = targetMaterial.GetTexture(ShaderUtilities.ID_MainTex);
    int instanceId2 = texture.GetInstanceID();
    long key = (long) instanceId1 << 32 /*0x20*/ | (long) (uint) instanceId2;
    TMP_MaterialManager.FallbackMaterial fallbackMaterial1;
    if (TMP_MaterialManager.m_fallbackMaterials.TryGetValue(key, out fallbackMaterial1))
      return fallbackMaterial1.fallbackMaterial;
    Material fallbackMaterial2 = new Material(sourceMaterial);
    fallbackMaterial2.hideFlags = HideFlags.HideAndDontSave;
    fallbackMaterial2.SetTexture(ShaderUtilities.ID_MainTex, texture);
    fallbackMaterial2.SetFloat(ShaderUtilities.ID_GradientScale, targetMaterial.GetFloat(ShaderUtilities.ID_GradientScale));
    fallbackMaterial2.SetFloat(ShaderUtilities.ID_TextureWidth, targetMaterial.GetFloat(ShaderUtilities.ID_TextureWidth));
    fallbackMaterial2.SetFloat(ShaderUtilities.ID_TextureHeight, targetMaterial.GetFloat(ShaderUtilities.ID_TextureHeight));
    fallbackMaterial2.SetFloat(ShaderUtilities.ID_WeightNormal, targetMaterial.GetFloat(ShaderUtilities.ID_WeightNormal));
    fallbackMaterial2.SetFloat(ShaderUtilities.ID_WeightBold, targetMaterial.GetFloat(ShaderUtilities.ID_WeightBold));
    TMP_MaterialManager.m_fallbackMaterials.Add(key, new TMP_MaterialManager.FallbackMaterial()
    {
      baseID = instanceId1,
      baseMaterial = sourceMaterial,
      fallbackMaterial = fallbackMaterial2,
      count = 0
    });
    TMP_MaterialManager.m_fallbackMaterialLookup.Add(fallbackMaterial2.GetInstanceID(), key);
    return fallbackMaterial2;
  }

  public static void AddFallbackMaterialReference(Material targetMaterial)
  {
    if ((UnityEngine.Object) targetMaterial == (UnityEngine.Object) null)
      return;
    int instanceId = targetMaterial.GetInstanceID();
    long key;
    TMP_MaterialManager.FallbackMaterial fallbackMaterial;
    if (!TMP_MaterialManager.m_fallbackMaterialLookup.TryGetValue(instanceId, out key) || !TMP_MaterialManager.m_fallbackMaterials.TryGetValue(key, out fallbackMaterial))
      return;
    ++fallbackMaterial.count;
  }

  public static void RemoveFallbackMaterialReference(Material targetMaterial)
  {
    if ((UnityEngine.Object) targetMaterial == (UnityEngine.Object) null)
      return;
    int instanceId = targetMaterial.GetInstanceID();
    long key;
    TMP_MaterialManager.FallbackMaterial fallbackMaterial;
    if (!TMP_MaterialManager.m_fallbackMaterialLookup.TryGetValue(instanceId, out key) || !TMP_MaterialManager.m_fallbackMaterials.TryGetValue(key, out fallbackMaterial))
      return;
    --fallbackMaterial.count;
    if (fallbackMaterial.count >= 1)
      return;
    TMP_MaterialManager.m_fallbackCleanupList.Add(key);
  }

  public static void CleanupFallbackMaterials()
  {
    for (int index = 0; index < TMP_MaterialManager.m_fallbackCleanupList.Count; ++index)
    {
      long fallbackCleanup = TMP_MaterialManager.m_fallbackCleanupList[index];
      TMP_MaterialManager.FallbackMaterial fallbackMaterial1;
      if (TMP_MaterialManager.m_fallbackMaterials.TryGetValue(fallbackCleanup, out fallbackMaterial1) && fallbackMaterial1.count < 1)
      {
        Material fallbackMaterial2 = fallbackMaterial1.fallbackMaterial;
        UnityEngine.Object.DestroyImmediate((UnityEngine.Object) fallbackMaterial2);
        TMP_MaterialManager.m_fallbackMaterials.Remove(fallbackCleanup);
        TMP_MaterialManager.m_fallbackMaterialLookup.Remove(fallbackMaterial2.GetInstanceID());
      }
    }
  }

  public static void ReleaseFallbackMaterial(Material fallackMaterial)
  {
    if ((UnityEngine.Object) fallackMaterial == (UnityEngine.Object) null)
      return;
    int instanceId = fallackMaterial.GetInstanceID();
    long key;
    TMP_MaterialManager.FallbackMaterial fallbackMaterial;
    if (!TMP_MaterialManager.m_fallbackMaterialLookup.TryGetValue(instanceId, out key) || !TMP_MaterialManager.m_fallbackMaterials.TryGetValue(key, out fallbackMaterial))
      return;
    if (fallbackMaterial.count > 1)
    {
      --fallbackMaterial.count;
    }
    else
    {
      UnityEngine.Object.DestroyImmediate((UnityEngine.Object) fallbackMaterial.fallbackMaterial);
      TMP_MaterialManager.m_fallbackMaterials.Remove(key);
      TMP_MaterialManager.m_fallbackMaterialLookup.Remove(instanceId);
      fallackMaterial = (Material) null;
    }
  }

  public static void CopyMaterialPresetProperties(Material source, Material destination)
  {
    Texture texture = destination.GetTexture(ShaderUtilities.ID_MainTex);
    float num1 = destination.GetFloat(ShaderUtilities.ID_GradientScale);
    float num2 = destination.GetFloat(ShaderUtilities.ID_TextureWidth);
    float num3 = destination.GetFloat(ShaderUtilities.ID_TextureHeight);
    float num4 = destination.GetFloat(ShaderUtilities.ID_WeightNormal);
    float num5 = destination.GetFloat(ShaderUtilities.ID_WeightBold);
    destination.CopyPropertiesFromMaterial(source);
    destination.shaderKeywords = source.shaderKeywords;
    destination.SetTexture(ShaderUtilities.ID_MainTex, texture);
    destination.SetFloat(ShaderUtilities.ID_GradientScale, num1);
    destination.SetFloat(ShaderUtilities.ID_TextureWidth, num2);
    destination.SetFloat(ShaderUtilities.ID_TextureHeight, num3);
    destination.SetFloat(ShaderUtilities.ID_WeightNormal, num4);
    destination.SetFloat(ShaderUtilities.ID_WeightBold, num5);
  }

  private class FallbackMaterial
  {
    public int baseID;
    public Material baseMaterial;
    public Material fallbackMaterial;
    public int count;
  }

  private class MaskingMaterial
  {
    public Material baseMaterial;
    public Material stencilMaterial;
    public int count;
    public int stencilID;
  }
}
