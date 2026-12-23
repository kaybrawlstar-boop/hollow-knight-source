// Decompiled with JetBrains decompiler
// Type: GUIBlendModes.BlendMaterials
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace GUIBlendModes;

public static class BlendMaterials
{
  public static Material[] Materials;
  public static bool Initialized;

  public static void Initialize()
  {
    BlendMaterials.Materials = new Material[84];
    BlendMode blendMode;
    for (int index1 = 0; index1 < 21; ++index1)
    {
      Material[] materials = BlendMaterials.Materials;
      int index2 = index1;
      blendMode = (BlendMode) (index1 + 1);
      Material material = Resources.Load<Material>("UIBlend" + blendMode.ToString());
      materials[index2] = material;
    }
    for (int index3 = 21; index3 < 42; ++index3)
    {
      Material[] materials = BlendMaterials.Materials;
      int index4 = index3;
      blendMode = (BlendMode) (index3 - 20);
      Material material = Resources.Load<Material>($"UIBlend{blendMode.ToString()}Optimized");
      materials[index4] = material;
    }
    for (int index5 = 42; index5 < 63 /*0x3F*/; ++index5)
    {
      Material[] materials = BlendMaterials.Materials;
      int index6 = index5;
      blendMode = (BlendMode) (index5 - 41);
      Material material = Resources.Load<Material>("UIFontBlend" + blendMode.ToString());
      materials[index6] = material;
    }
    for (int index7 = 63 /*0x3F*/; index7 < 84; ++index7)
    {
      Material[] materials = BlendMaterials.Materials;
      int index8 = index7;
      blendMode = (BlendMode) (index7 - 62);
      Material material = Resources.Load<Material>($"UIFontBlend{blendMode.ToString()}Optimized");
      materials[index8] = material;
    }
    BlendMaterials.Initialized = true;
  }

  public static Material GetMaterial(BlendMode mode, bool font, bool optimized)
  {
    if (!BlendMaterials.Initialized)
      BlendMaterials.Initialize();
    return font ? (mode != BlendMode.Normal ? BlendMaterials.Materials[(int) (mode - 1 + (optimized ? 63 /*0x3F*/ : 42))] : (Material) null) : (mode != BlendMode.Normal ? BlendMaterials.Materials[(int) (mode - 1 + (optimized ? 21 : 0))] : (Material) null);
  }
}
