// Decompiled with JetBrains decompiler
// Type: TMPro.ShaderUtilities
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
namespace TMPro;

public static class ShaderUtilities
{
  public static int ID_MainTex;
  public static int ID_FaceTex;
  public static int ID_FaceColor;
  public static int ID_FaceDilate;
  public static int ID_Shininess;
  public static int ID_UnderlayColor;
  public static int ID_UnderlayOffsetX;
  public static int ID_UnderlayOffsetY;
  public static int ID_UnderlayDilate;
  public static int ID_UnderlaySoftness;
  public static int ID_WeightNormal;
  public static int ID_WeightBold;
  public static int ID_OutlineTex;
  public static int ID_OutlineWidth;
  public static int ID_OutlineSoftness;
  public static int ID_OutlineColor;
  public static int ID_GradientScale;
  public static int ID_ScaleX;
  public static int ID_ScaleY;
  public static int ID_PerspectiveFilter;
  public static int ID_TextureWidth;
  public static int ID_TextureHeight;
  public static int ID_BevelAmount;
  public static int ID_GlowColor;
  public static int ID_GlowOffset;
  public static int ID_GlowPower;
  public static int ID_GlowOuter;
  public static int ID_LightAngle;
  public static int ID_EnvMap;
  public static int ID_EnvMatrix;
  public static int ID_EnvMatrixRotation;
  public static int ID_MaskCoord;
  public static int ID_ClipRect;
  public static int ID_MaskSoftnessX;
  public static int ID_MaskSoftnessY;
  public static int ID_VertexOffsetX;
  public static int ID_VertexOffsetY;
  public static int ID_UseClipRect;
  public static int ID_StencilID;
  public static int ID_StencilOp;
  public static int ID_StencilComp;
  public static int ID_StencilReadMask;
  public static int ID_StencilWriteMask;
  public static int ID_ShaderFlags;
  public static int ID_ScaleRatio_A;
  public static int ID_ScaleRatio_B;
  public static int ID_ScaleRatio_C;
  public static string Keyword_Bevel = "BEVEL_ON";
  public static string Keyword_Glow = "GLOW_ON";
  public static string Keyword_Underlay = "UNDERLAY_ON";
  public static string Keyword_Ratios = "RATIOS_OFF";
  public static string Keyword_MASK_SOFT = "MASK_SOFT";
  public static string Keyword_MASK_HARD = "MASK_HARD";
  public static string Keyword_MASK_TEX = "MASK_TEX";
  public static string Keyword_Outline = "OUTLINE_ON";
  public static string ShaderTag_ZTestMode = "unity_GUIZTestMode";
  public static string ShaderTag_CullMode = "_CullMode";
  private static float m_clamp = 1f;
  public static bool isInitialized = false;

  public static void GetShaderPropertyIDs()
  {
    if (ShaderUtilities.isInitialized)
      return;
    ShaderUtilities.isInitialized = true;
    ShaderUtilities.ID_MainTex = Shader.PropertyToID("_MainTex");
    ShaderUtilities.ID_FaceTex = Shader.PropertyToID("_FaceTex");
    ShaderUtilities.ID_FaceColor = Shader.PropertyToID("_FaceColor");
    ShaderUtilities.ID_FaceDilate = Shader.PropertyToID("_FaceDilate");
    ShaderUtilities.ID_Shininess = Shader.PropertyToID("_FaceShininess");
    ShaderUtilities.ID_UnderlayColor = Shader.PropertyToID("_UnderlayColor");
    ShaderUtilities.ID_UnderlayOffsetX = Shader.PropertyToID("_UnderlayOffsetX");
    ShaderUtilities.ID_UnderlayOffsetY = Shader.PropertyToID("_UnderlayOffsetY");
    ShaderUtilities.ID_UnderlayDilate = Shader.PropertyToID("_UnderlayDilate");
    ShaderUtilities.ID_UnderlaySoftness = Shader.PropertyToID("_UnderlaySoftness");
    ShaderUtilities.ID_WeightNormal = Shader.PropertyToID("_WeightNormal");
    ShaderUtilities.ID_WeightBold = Shader.PropertyToID("_WeightBold");
    ShaderUtilities.ID_OutlineTex = Shader.PropertyToID("_OutlineTex");
    ShaderUtilities.ID_OutlineWidth = Shader.PropertyToID("_OutlineWidth");
    ShaderUtilities.ID_OutlineSoftness = Shader.PropertyToID("_OutlineSoftness");
    ShaderUtilities.ID_OutlineColor = Shader.PropertyToID("_OutlineColor");
    ShaderUtilities.ID_GradientScale = Shader.PropertyToID("_GradientScale");
    ShaderUtilities.ID_ScaleX = Shader.PropertyToID("_ScaleX");
    ShaderUtilities.ID_ScaleY = Shader.PropertyToID("_ScaleY");
    ShaderUtilities.ID_PerspectiveFilter = Shader.PropertyToID("_PerspectiveFilter");
    ShaderUtilities.ID_TextureWidth = Shader.PropertyToID("_TextureWidth");
    ShaderUtilities.ID_TextureHeight = Shader.PropertyToID("_TextureHeight");
    ShaderUtilities.ID_BevelAmount = Shader.PropertyToID("_Bevel");
    ShaderUtilities.ID_LightAngle = Shader.PropertyToID("_LightAngle");
    ShaderUtilities.ID_EnvMap = Shader.PropertyToID("_Cube");
    ShaderUtilities.ID_EnvMatrix = Shader.PropertyToID("_EnvMatrix");
    ShaderUtilities.ID_EnvMatrixRotation = Shader.PropertyToID("_EnvMatrixRotation");
    ShaderUtilities.ID_GlowColor = Shader.PropertyToID("_GlowColor");
    ShaderUtilities.ID_GlowOffset = Shader.PropertyToID("_GlowOffset");
    ShaderUtilities.ID_GlowPower = Shader.PropertyToID("_GlowPower");
    ShaderUtilities.ID_GlowOuter = Shader.PropertyToID("_GlowOuter");
    ShaderUtilities.ID_MaskCoord = Shader.PropertyToID("_MaskCoord");
    ShaderUtilities.ID_ClipRect = Shader.PropertyToID("_ClipRect");
    ShaderUtilities.ID_UseClipRect = Shader.PropertyToID("_UseClipRect");
    ShaderUtilities.ID_MaskSoftnessX = Shader.PropertyToID("_MaskSoftnessX");
    ShaderUtilities.ID_MaskSoftnessY = Shader.PropertyToID("_MaskSoftnessY");
    ShaderUtilities.ID_VertexOffsetX = Shader.PropertyToID("_VertexOffsetX");
    ShaderUtilities.ID_VertexOffsetY = Shader.PropertyToID("_VertexOffsetY");
    ShaderUtilities.ID_StencilID = Shader.PropertyToID("_Stencil");
    ShaderUtilities.ID_StencilOp = Shader.PropertyToID("_StencilOp");
    ShaderUtilities.ID_StencilComp = Shader.PropertyToID("_StencilComp");
    ShaderUtilities.ID_StencilReadMask = Shader.PropertyToID("_StencilReadMask");
    ShaderUtilities.ID_StencilWriteMask = Shader.PropertyToID("_StencilWriteMask");
    ShaderUtilities.ID_ShaderFlags = Shader.PropertyToID("_ShaderFlags");
    ShaderUtilities.ID_ScaleRatio_A = Shader.PropertyToID("_ScaleRatioA");
    ShaderUtilities.ID_ScaleRatio_B = Shader.PropertyToID("_ScaleRatioB");
    ShaderUtilities.ID_ScaleRatio_C = Shader.PropertyToID("_ScaleRatioC");
  }

  public static void UpdateShaderRatios(Material mat, bool isBold)
  {
    bool flag = !((IEnumerable<string>) mat.shaderKeywords).Contains<string>(ShaderUtilities.Keyword_Ratios);
    float num1 = mat.GetFloat(ShaderUtilities.ID_GradientScale);
    float num2 = mat.GetFloat(ShaderUtilities.ID_FaceDilate);
    float num3 = mat.GetFloat(ShaderUtilities.ID_OutlineWidth);
    float num4 = mat.GetFloat(ShaderUtilities.ID_OutlineSoftness);
    float num5 = !isBold ? mat.GetFloat(ShaderUtilities.ID_WeightNormal) * 2f / num1 : mat.GetFloat(ShaderUtilities.ID_WeightBold) * 2f / num1;
    float num6 = Mathf.Max(1f, num5 + num2 + num3 + num4);
    float num7 = flag ? (float) (((double) num1 - (double) ShaderUtilities.m_clamp) / ((double) num1 * (double) num6)) : 1f;
    mat.SetFloat(ShaderUtilities.ID_ScaleRatio_A, num7);
    if (mat.HasProperty(ShaderUtilities.ID_GlowOffset))
    {
      float num8 = mat.GetFloat(ShaderUtilities.ID_GlowOffset);
      float num9 = mat.GetFloat(ShaderUtilities.ID_GlowOuter);
      float num10 = (float) (((double) num5 + (double) num2) * ((double) num1 - (double) ShaderUtilities.m_clamp));
      float num11 = Mathf.Max(1f, num8 + num9);
      float num12 = flag ? Mathf.Max(0.0f, num1 - ShaderUtilities.m_clamp - num10) / (num1 * num11) : 1f;
      mat.SetFloat(ShaderUtilities.ID_ScaleRatio_B, num12);
    }
    if (!mat.HasProperty(ShaderUtilities.ID_UnderlayOffsetX))
      return;
    float f1 = mat.GetFloat(ShaderUtilities.ID_UnderlayOffsetX);
    float f2 = mat.GetFloat(ShaderUtilities.ID_UnderlayOffsetY);
    float num13 = mat.GetFloat(ShaderUtilities.ID_UnderlayDilate);
    float num14 = mat.GetFloat(ShaderUtilities.ID_UnderlaySoftness);
    float num15 = (float) (((double) num5 + (double) num2) * ((double) num1 - (double) ShaderUtilities.m_clamp));
    float num16 = Mathf.Max(1f, Mathf.Max(Mathf.Abs(f1), Mathf.Abs(f2)) + num13 + num14);
    float num17 = flag ? Mathf.Max(0.0f, num1 - ShaderUtilities.m_clamp - num15) / (num1 * num16) : 1f;
    mat.SetFloat(ShaderUtilities.ID_ScaleRatio_C, num17);
  }

  public static Vector4 GetFontExtent(Material material) => Vector4.zero;

  public static bool IsMaskingEnabled(Material material)
  {
    return !((Object) material == (Object) null) && material.HasProperty(ShaderUtilities.ID_ClipRect) && (((IEnumerable<string>) material.shaderKeywords).Contains<string>(ShaderUtilities.Keyword_MASK_SOFT) || ((IEnumerable<string>) material.shaderKeywords).Contains<string>(ShaderUtilities.Keyword_MASK_HARD) || ((IEnumerable<string>) material.shaderKeywords).Contains<string>(ShaderUtilities.Keyword_MASK_TEX));
  }

  public static float GetPadding(Material material, bool enableExtraPadding, bool isBold)
  {
    if (!ShaderUtilities.isInitialized)
      ShaderUtilities.GetShaderPropertyIDs();
    if ((Object) material == (Object) null)
      return 0.0f;
    int padding = enableExtraPadding ? 4 : 0;
    if (!material.HasProperty(ShaderUtilities.ID_GradientScale))
      return (float) padding;
    Vector4 zero1 = Vector4.zero;
    Vector4 zero2 = Vector4.zero;
    float num1 = 0.0f;
    float num2 = 0.0f;
    float num3 = 0.0f;
    float num4 = 0.0f;
    float num5 = 0.0f;
    float num6 = 0.0f;
    float num7 = 0.0f;
    float num8 = 0.0f;
    ShaderUtilities.UpdateShaderRatios(material, isBold);
    string[] shaderKeywords = material.shaderKeywords;
    if (material.HasProperty(ShaderUtilities.ID_ScaleRatio_A))
      num4 = material.GetFloat(ShaderUtilities.ID_ScaleRatio_A);
    if (material.HasProperty(ShaderUtilities.ID_FaceDilate))
      num1 = material.GetFloat(ShaderUtilities.ID_FaceDilate) * num4;
    if (material.HasProperty(ShaderUtilities.ID_OutlineSoftness))
      num2 = material.GetFloat(ShaderUtilities.ID_OutlineSoftness) * num4;
    if (material.HasProperty(ShaderUtilities.ID_OutlineWidth))
      num3 = material.GetFloat(ShaderUtilities.ID_OutlineWidth) * num4;
    float a = num3 + num2 + num1;
    if (material.HasProperty(ShaderUtilities.ID_GlowOffset) && ((IEnumerable<string>) shaderKeywords).Contains<string>(ShaderUtilities.Keyword_Glow))
    {
      if (material.HasProperty(ShaderUtilities.ID_ScaleRatio_B))
        num5 = material.GetFloat(ShaderUtilities.ID_ScaleRatio_B);
      num7 = material.GetFloat(ShaderUtilities.ID_GlowOffset) * num5;
      num8 = material.GetFloat(ShaderUtilities.ID_GlowOuter) * num5;
    }
    float b1 = Mathf.Max(a, num1 + num7 + num8);
    if (material.HasProperty(ShaderUtilities.ID_UnderlaySoftness) && ((IEnumerable<string>) shaderKeywords).Contains<string>(ShaderUtilities.Keyword_Underlay))
    {
      if (material.HasProperty(ShaderUtilities.ID_ScaleRatio_C))
        num6 = material.GetFloat(ShaderUtilities.ID_ScaleRatio_C);
      float num9 = material.GetFloat(ShaderUtilities.ID_UnderlayOffsetX) * num6;
      float num10 = material.GetFloat(ShaderUtilities.ID_UnderlayOffsetY) * num6;
      float num11 = material.GetFloat(ShaderUtilities.ID_UnderlayDilate) * num6;
      float num12 = material.GetFloat(ShaderUtilities.ID_UnderlaySoftness) * num6;
      zero1.x = Mathf.Max(zero1.x, num1 + num11 + num12 - num9);
      zero1.y = Mathf.Max(zero1.y, num1 + num11 + num12 - num10);
      zero1.z = Mathf.Max(zero1.z, num1 + num11 + num12 + num9);
      zero1.w = Mathf.Max(zero1.w, num1 + num11 + num12 + num10);
    }
    zero1.x = Mathf.Max(zero1.x, b1);
    zero1.y = Mathf.Max(zero1.y, b1);
    zero1.z = Mathf.Max(zero1.z, b1);
    zero1.w = Mathf.Max(zero1.w, b1);
    zero1.x += (float) padding;
    zero1.y += (float) padding;
    zero1.z += (float) padding;
    zero1.w += (float) padding;
    zero1.x = Mathf.Min(zero1.x, 1f);
    zero1.y = Mathf.Min(zero1.y, 1f);
    zero1.z = Mathf.Min(zero1.z, 1f);
    zero1.w = Mathf.Min(zero1.w, 1f);
    zero2.x = (double) zero2.x < (double) zero1.x ? zero1.x : zero2.x;
    zero2.y = (double) zero2.y < (double) zero1.y ? zero1.y : zero2.y;
    zero2.z = (double) zero2.z < (double) zero1.z ? zero1.z : zero2.z;
    zero2.w = (double) zero2.w < (double) zero1.w ? zero1.w : zero2.w;
    float num13 = material.GetFloat(ShaderUtilities.ID_GradientScale);
    zero1 *= num13;
    float b2 = Mathf.Max(zero1.x, zero1.y);
    float b3 = Mathf.Max(zero1.z, b2);
    return Mathf.Max(zero1.w, b3) + 0.5f;
  }

  public static float GetPadding(Material[] materials, bool enableExtraPadding, bool isBold)
  {
    if (!ShaderUtilities.isInitialized)
      ShaderUtilities.GetShaderPropertyIDs();
    if (materials == null)
      return 0.0f;
    int padding = enableExtraPadding ? 4 : 0;
    if (!materials[0].HasProperty(ShaderUtilities.ID_GradientScale))
      return (float) padding;
    Vector4 zero1 = Vector4.zero;
    Vector4 zero2 = Vector4.zero;
    float num1 = 0.0f;
    float num2 = 0.0f;
    float num3 = 0.0f;
    float num4 = 0.0f;
    float num5 = 0.0f;
    float num6 = 0.0f;
    float num7 = 0.0f;
    float num8 = 0.0f;
    for (int index = 0; index < materials.Length; ++index)
    {
      ShaderUtilities.UpdateShaderRatios(materials[index], isBold);
      string[] shaderKeywords = materials[index].shaderKeywords;
      if (materials[index].HasProperty(ShaderUtilities.ID_ScaleRatio_A))
        num4 = materials[index].GetFloat(ShaderUtilities.ID_ScaleRatio_A);
      if (materials[index].HasProperty(ShaderUtilities.ID_FaceDilate))
        num1 = materials[index].GetFloat(ShaderUtilities.ID_FaceDilate) * num4;
      if (materials[index].HasProperty(ShaderUtilities.ID_OutlineSoftness))
        num2 = materials[index].GetFloat(ShaderUtilities.ID_OutlineSoftness) * num4;
      if (materials[index].HasProperty(ShaderUtilities.ID_OutlineWidth))
        num3 = materials[index].GetFloat(ShaderUtilities.ID_OutlineWidth) * num4;
      float a = num3 + num2 + num1;
      if (materials[index].HasProperty(ShaderUtilities.ID_GlowOffset) && ((IEnumerable<string>) shaderKeywords).Contains<string>(ShaderUtilities.Keyword_Glow))
      {
        if (materials[index].HasProperty(ShaderUtilities.ID_ScaleRatio_B))
          num5 = materials[index].GetFloat(ShaderUtilities.ID_ScaleRatio_B);
        num7 = materials[index].GetFloat(ShaderUtilities.ID_GlowOffset) * num5;
        num8 = materials[index].GetFloat(ShaderUtilities.ID_GlowOuter) * num5;
      }
      float b = Mathf.Max(a, num1 + num7 + num8);
      if (materials[index].HasProperty(ShaderUtilities.ID_UnderlaySoftness) && ((IEnumerable<string>) shaderKeywords).Contains<string>(ShaderUtilities.Keyword_Underlay))
      {
        if (materials[index].HasProperty(ShaderUtilities.ID_ScaleRatio_C))
          num6 = materials[index].GetFloat(ShaderUtilities.ID_ScaleRatio_C);
        float num9 = materials[index].GetFloat(ShaderUtilities.ID_UnderlayOffsetX) * num6;
        float num10 = materials[index].GetFloat(ShaderUtilities.ID_UnderlayOffsetY) * num6;
        float num11 = materials[index].GetFloat(ShaderUtilities.ID_UnderlayDilate) * num6;
        float num12 = materials[index].GetFloat(ShaderUtilities.ID_UnderlaySoftness) * num6;
        zero1.x = Mathf.Max(zero1.x, num1 + num11 + num12 - num9);
        zero1.y = Mathf.Max(zero1.y, num1 + num11 + num12 - num10);
        zero1.z = Mathf.Max(zero1.z, num1 + num11 + num12 + num9);
        zero1.w = Mathf.Max(zero1.w, num1 + num11 + num12 + num10);
      }
      zero1.x = Mathf.Max(zero1.x, b);
      zero1.y = Mathf.Max(zero1.y, b);
      zero1.z = Mathf.Max(zero1.z, b);
      zero1.w = Mathf.Max(zero1.w, b);
      zero1.x += (float) padding;
      zero1.y += (float) padding;
      zero1.z += (float) padding;
      zero1.w += (float) padding;
      zero1.x = Mathf.Min(zero1.x, 1f);
      zero1.y = Mathf.Min(zero1.y, 1f);
      zero1.z = Mathf.Min(zero1.z, 1f);
      zero1.w = Mathf.Min(zero1.w, 1f);
      zero2.x = (double) zero2.x < (double) zero1.x ? zero1.x : zero2.x;
      zero2.y = (double) zero2.y < (double) zero1.y ? zero1.y : zero2.y;
      zero2.z = (double) zero2.z < (double) zero1.z ? zero1.z : zero2.z;
      zero2.w = (double) zero2.w < (double) zero1.w ? zero1.w : zero2.w;
    }
    float num13 = materials[0].GetFloat(ShaderUtilities.ID_GradientScale);
    zero1 *= num13;
    float b1 = Mathf.Max(zero1.x, zero1.y);
    float b2 = Mathf.Max(zero1.z, b1);
    return Mathf.Max(zero1.w, b2) + 0.25f;
  }
}
