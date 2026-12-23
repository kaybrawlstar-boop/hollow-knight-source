// Decompiled with JetBrains decompiler
// Type: ToJ.Mask
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace ToJ;

[ExecuteInEditMode]
[AddComponentMenu("Alpha Mask")]
public class Mask : MonoBehaviour
{
  private bool shaderErrorLogged;
  [SerializeField]
  private Mask.MappingAxis _maskMappingWorldAxis = Mask.MappingAxis.Z;
  [SerializeField]
  private bool _invertAxis;
  [SerializeField]
  private bool _clampAlphaHorizontally;
  [SerializeField]
  private bool _clampAlphaVertically;
  [SerializeField]
  private float _clampingBorder = 0.01f;
  [SerializeField]
  private bool _useMaskAlphaChannel;
  private Shader _maskedSpriteWorldCoordsShader;
  private Shader _maskedUnlitWorldCoordsShader;

  public Mask.MappingAxis maskMappingWorldAxis
  {
    get => this._maskMappingWorldAxis;
    set
    {
      this.ChangeMappingAxis(value, this._maskMappingWorldAxis, this._invertAxis);
      this._maskMappingWorldAxis = value;
    }
  }

  public bool invertAxis
  {
    get => this._invertAxis;
    set
    {
      this.ChangeMappingAxis(this._maskMappingWorldAxis, this._maskMappingWorldAxis, value);
      this._invertAxis = value;
    }
  }

  public bool clampAlphaHorizontally
  {
    get => this._clampAlphaHorizontally;
    set
    {
      this.SetMaskBoolValueInMaterials("_ClampHoriz", value);
      this._clampAlphaHorizontally = value;
    }
  }

  public bool clampAlphaVertically
  {
    get => this._clampAlphaVertically;
    set
    {
      this.SetMaskBoolValueInMaterials("_ClampVert", value);
      this._clampAlphaVertically = value;
    }
  }

  public float clampingBorder
  {
    get => this._clampingBorder;
    set
    {
      this.SetMaskFloatValueInMaterials("_ClampBorder", value);
      this._clampingBorder = value;
    }
  }

  public bool useMaskAlphaChannel
  {
    get => this._useMaskAlphaChannel;
    set
    {
      this.SetMaskBoolValueInMaterials("_UseAlphaChannel", value);
      this._useMaskAlphaChannel = value;
    }
  }

  private void Start()
  {
    this._maskedSpriteWorldCoordsShader = Shader.Find("Alpha Masked/Sprites Alpha Masked - World Coords");
    this._maskedUnlitWorldCoordsShader = Shader.Find("Alpha Masked/Unlit Alpha Masked - World Coords");
    MeshRenderer component = this.GetComponent<MeshRenderer>();
    this.GetComponent<MeshFilter>();
    if (!Application.isPlaying || !((UnityEngine.Object) component != (UnityEngine.Object) null))
      return;
    component.enabled = false;
  }

  private void Update()
  {
    if ((UnityEngine.Object) this._maskedSpriteWorldCoordsShader == (UnityEngine.Object) null)
      this._maskedSpriteWorldCoordsShader = Shader.Find("Alpha Masked/Sprites Alpha Masked - World Coords");
    if ((UnityEngine.Object) this._maskedUnlitWorldCoordsShader == (UnityEngine.Object) null)
      this._maskedUnlitWorldCoordsShader = Shader.Find("Alpha Masked/Unlit Alpha Masked - World Coords");
    if ((UnityEngine.Object) this._maskedSpriteWorldCoordsShader == (UnityEngine.Object) null || (UnityEngine.Object) this._maskedUnlitWorldCoordsShader == (UnityEngine.Object) null)
    {
      if (this.shaderErrorLogged)
        return;
      Debug.LogError((object) "Shaders necessary for masking don't seem to be present in the project.");
    }
    else
    {
      if (!this.transform.hasChanged)
        return;
      this.transform.hasChanged = false;
      if (this.maskMappingWorldAxis == Mask.MappingAxis.X && ((double) Mathf.Abs(Mathf.DeltaAngle(this.transform.eulerAngles.x, 0.0f)) > 0.0099999997764825821 || (double) Mathf.Abs(Mathf.DeltaAngle(this.transform.eulerAngles.y, this.invertAxis ? -90f : 90f)) > 0.0099999997764825821))
      {
        Debug.Log((object) "You cannot edit X and Y values of the Mask transform rotation!");
        this.transform.eulerAngles = new Vector3(0.0f, this.invertAxis ? 270f : 90f, this.transform.eulerAngles.z);
      }
      else if (this.maskMappingWorldAxis == Mask.MappingAxis.Y && ((double) Mathf.Abs(Mathf.DeltaAngle(this.transform.eulerAngles.x, this.invertAxis ? -90f : 90f)) > 0.0099999997764825821 || (double) Mathf.Abs(Mathf.DeltaAngle(this.transform.eulerAngles.z, 0.0f)) > 0.0099999997764825821))
      {
        Debug.Log((object) "You cannot edit X and Z values of the Mask transform rotation!");
        this.transform.eulerAngles = new Vector3(this.invertAxis ? -90f : 90f, this.transform.eulerAngles.y, 0.0f);
      }
      else if (this.maskMappingWorldAxis == Mask.MappingAxis.Z && ((double) Mathf.Abs(Mathf.DeltaAngle(this.transform.eulerAngles.x, 0.0f)) > 0.0099999997764825821 || (double) Mathf.Abs(Mathf.DeltaAngle(this.transform.eulerAngles.y, this.invertAxis ? -180f : 0.0f)) > 0.0099999997764825821))
      {
        Debug.Log((object) "You cannot edit X and Y values of the Mask transform rotation!");
        this.transform.eulerAngles = new Vector3(0.0f, this.invertAxis ? -180f : 0.0f, this.transform.eulerAngles.z);
      }
      if (!((UnityEngine.Object) this.transform.parent != (UnityEngine.Object) null))
        return;
      Renderer[] componentsInChildren1 = this.transform.parent.gameObject.GetComponentsInChildren<Renderer>();
      Graphic[] componentsInChildren2 = this.transform.parent.gameObject.GetComponentsInChildren<Graphic>();
      List<Material> materialList = new List<Material>();
      Dictionary<Material, Graphic> dictionary = new Dictionary<Material, Graphic>();
      foreach (Renderer renderer in componentsInChildren1)
      {
        if ((UnityEngine.Object) renderer.gameObject != (UnityEngine.Object) this.gameObject)
        {
          foreach (Material sharedMaterial in renderer.sharedMaterials)
          {
            if (!materialList.Contains(sharedMaterial))
              materialList.Add(sharedMaterial);
          }
        }
      }
      foreach (Graphic graphic in componentsInChildren2)
      {
        if ((UnityEngine.Object) graphic.gameObject != (UnityEngine.Object) this.gameObject && !materialList.Contains(graphic.material))
        {
          materialList.Add(graphic.material);
          Canvas canvas = graphic.canvas;
          if (canvas.renderMode == RenderMode.ScreenSpaceOverlay || canvas.renderMode == RenderMode.ScreenSpaceCamera && (UnityEngine.Object) canvas.worldCamera == (UnityEngine.Object) null)
            dictionary.Add(materialList[materialList.Count - 1], graphic);
        }
      }
      foreach (Material key in materialList)
      {
        if (((object) key.shader).ToString() == ((object) this._maskedSpriteWorldCoordsShader).ToString() && key.shader.GetInstanceID() != this._maskedSpriteWorldCoordsShader.GetInstanceID())
        {
          Debug.Log((object) "There seems to be more than one masked shader in the project with the same display name, and it's preventing the mask from being properly applied.");
          this._maskedSpriteWorldCoordsShader = (Shader) null;
        }
        if (((object) key.shader).ToString() == ((object) this._maskedUnlitWorldCoordsShader).ToString() && key.shader.GetInstanceID() != this._maskedUnlitWorldCoordsShader.GetInstanceID())
        {
          Debug.Log((object) "There seems to be more than one masked shader in the project with the same display name, and it's preventing the mask from being properly applied.");
          this._maskedUnlitWorldCoordsShader = (Shader) null;
        }
        if ((UnityEngine.Object) key.shader == (UnityEngine.Object) this._maskedSpriteWorldCoordsShader || (UnityEngine.Object) key.shader == (UnityEngine.Object) this._maskedUnlitWorldCoordsShader)
        {
          key.DisableKeyword("_SCREEN_SPACE_UI");
          Vector2 vector2_1 = new Vector2(1f / this.transform.lossyScale.x, 1f / this.transform.lossyScale.y);
          Vector2 vector2_2 = Vector2.zero;
          float num1 = 0.0f;
          int num2 = 1;
          if (this.maskMappingWorldAxis == Mask.MappingAxis.X)
          {
            num2 = this.invertAxis ? 1 : -1;
            vector2_2 = new Vector2(-this.transform.position.z, -this.transform.position.y);
            num1 = (float) num2 * this.transform.eulerAngles.z;
          }
          else if (this.maskMappingWorldAxis == Mask.MappingAxis.Y)
          {
            vector2_2 = new Vector2(-this.transform.position.x, -this.transform.position.z);
            num1 = -this.transform.eulerAngles.y;
          }
          else if (this.maskMappingWorldAxis == Mask.MappingAxis.Z)
          {
            num2 = this.invertAxis ? -1 : 1;
            vector2_2 = new Vector2(-this.transform.position.x, -this.transform.position.y);
            num1 = (float) num2 * this.transform.eulerAngles.z;
          }
          RectTransform component = this.GetComponent<RectTransform>();
          if ((UnityEngine.Object) component != (UnityEngine.Object) null)
          {
            Rect rect = component.rect;
            vector2_2 += (Vector2) (this.transform.right * (component.pivot.x - 0.5f) * rect.width * this.transform.lossyScale.x + this.transform.up * (component.pivot.y - 0.5f) * rect.height * this.transform.lossyScale.y);
            vector2_1.x /= rect.width;
            vector2_1.y /= rect.height;
          }
          if (dictionary.ContainsKey(key))
          {
            vector2_2 = (Vector2) dictionary[key].transform.InverseTransformVector((Vector3) vector2_2);
            switch (this.maskMappingWorldAxis)
            {
              case Mask.MappingAxis.X:
                vector2_2.x *= dictionary[key].transform.lossyScale.z;
                vector2_2.y *= dictionary[key].transform.lossyScale.y;
                break;
              case Mask.MappingAxis.Y:
                vector2_2.x *= dictionary[key].transform.lossyScale.x;
                vector2_2.y *= dictionary[key].transform.lossyScale.z;
                break;
              case Mask.MappingAxis.Z:
                vector2_2.x *= dictionary[key].transform.lossyScale.x;
                vector2_2.y *= dictionary[key].transform.lossyScale.y;
                break;
            }
            Canvas canvas = dictionary[key].canvas;
            vector2_2 /= canvas.scaleFactor;
            vector2_2 = (Vector2) this.RotateVector((Vector3) vector2_2, dictionary[key].transform.eulerAngles);
            vector2_2 += canvas.GetComponent<RectTransform>().sizeDelta * 0.5f;
            vector2_1 *= canvas.scaleFactor;
            key.EnableKeyword("_SCREEN_SPACE_UI");
          }
          Vector2 mainTextureScale = this.gameObject.GetComponent<Renderer>().sharedMaterial.mainTextureScale;
          vector2_1.x *= mainTextureScale.x;
          vector2_1.y *= mainTextureScale.y;
          vector2_1.x *= (float) num2;
          Vector2 vector2_3 = vector2_2;
          float num3 = Mathf.Sin((float) (-(double) num1 * (Math.PI / 180.0)));
          float num4 = Mathf.Cos((float) (-(double) num1 * (Math.PI / 180.0)));
          vector2_2.x = (float) (((double) num4 * (double) vector2_3.x - (double) num3 * (double) vector2_3.y) * (double) vector2_1.x + 0.5 * (double) mainTextureScale.x);
          vector2_2.y = (float) (((double) num3 * (double) vector2_3.x + (double) num4 * (double) vector2_3.y) * (double) vector2_1.y + 0.5 * (double) mainTextureScale.y);
          vector2_2 += this.gameObject.GetComponent<Renderer>().sharedMaterial.mainTextureOffset;
          key.SetTextureOffset("_AlphaTex", vector2_2);
          key.SetTextureScale("_AlphaTex", vector2_1);
          key.SetFloat("_MaskRotation", num1 * ((float) Math.PI / 180f));
        }
      }
    }
  }

  private Vector3 RotateVector(Vector3 point, Vector3 angles) => Quaternion.Euler(angles) * point;

  private void SetMaskMappingAxisInMaterials(Mask.MappingAxis mappingAxis)
  {
    if ((UnityEngine.Object) this.transform.parent == (UnityEngine.Object) null)
      return;
    Renderer[] componentsInChildren1 = this.transform.parent.gameObject.GetComponentsInChildren<Renderer>();
    Graphic[] componentsInChildren2 = this.transform.parent.gameObject.GetComponentsInChildren<Graphic>();
    List<Material> materialList = new List<Material>();
    foreach (Renderer renderer in componentsInChildren1)
    {
      if ((UnityEngine.Object) renderer.gameObject != (UnityEngine.Object) this.gameObject)
      {
        foreach (Material sharedMaterial in renderer.sharedMaterials)
        {
          if (!materialList.Contains(sharedMaterial))
          {
            materialList.Add(sharedMaterial);
            this.SetMaskMappingAxisInMaterial(mappingAxis, sharedMaterial);
          }
        }
      }
    }
    foreach (Graphic graphic in componentsInChildren2)
    {
      if ((UnityEngine.Object) graphic.gameObject != (UnityEngine.Object) this.gameObject && !materialList.Contains(graphic.material))
      {
        materialList.Add(graphic.material);
        this.SetMaskMappingAxisInMaterial(mappingAxis, graphic.material);
      }
    }
  }

  public void SetMaskMappingAxisInMaterial(Mask.MappingAxis mappingAxis, Material material)
  {
    if (!((UnityEngine.Object) material.shader == (UnityEngine.Object) this._maskedSpriteWorldCoordsShader) && !((UnityEngine.Object) material.shader == (UnityEngine.Object) this._maskedUnlitWorldCoordsShader))
      return;
    switch (mappingAxis)
    {
      case Mask.MappingAxis.X:
        material.SetFloat("_Axis", 0.0f);
        material.EnableKeyword("_AXIS_X");
        material.DisableKeyword("_AXIS_Y");
        material.DisableKeyword("_AXIS_Z");
        break;
      case Mask.MappingAxis.Y:
        material.SetFloat("_Axis", 1f);
        material.DisableKeyword("_AXIS_X");
        material.EnableKeyword("_AXIS_Y");
        material.DisableKeyword("_AXIS_Z");
        break;
      case Mask.MappingAxis.Z:
        material.SetFloat("_Axis", 2f);
        material.DisableKeyword("_AXIS_X");
        material.DisableKeyword("_AXIS_Y");
        material.EnableKeyword("_AXIS_Z");
        break;
    }
  }

  private void SetMaskFloatValueInMaterials(string variable, float value)
  {
    if ((UnityEngine.Object) this.transform.parent == (UnityEngine.Object) null)
      return;
    Renderer[] componentsInChildren1 = this.transform.parent.gameObject.GetComponentsInChildren<Renderer>();
    Graphic[] componentsInChildren2 = this.transform.parent.gameObject.GetComponentsInChildren<Graphic>();
    List<Material> materialList = new List<Material>();
    foreach (Renderer renderer in componentsInChildren1)
    {
      if ((UnityEngine.Object) renderer.gameObject != (UnityEngine.Object) this.gameObject)
      {
        foreach (Material sharedMaterial in renderer.sharedMaterials)
        {
          if (!materialList.Contains(sharedMaterial))
          {
            materialList.Add(sharedMaterial);
            sharedMaterial.SetFloat(variable, value);
          }
        }
      }
    }
    foreach (Graphic graphic in componentsInChildren2)
    {
      if ((UnityEngine.Object) graphic.gameObject != (UnityEngine.Object) this.gameObject && !materialList.Contains(graphic.material))
      {
        materialList.Add(graphic.material);
        graphic.material.SetFloat(variable, value);
      }
    }
  }

  private void SetMaskBoolValueInMaterials(string variable, bool value)
  {
    if ((UnityEngine.Object) this.transform.parent == (UnityEngine.Object) null)
      return;
    Renderer[] componentsInChildren1 = this.transform.parent.gameObject.GetComponentsInChildren<Renderer>();
    Graphic[] componentsInChildren2 = this.transform.parent.gameObject.GetComponentsInChildren<Graphic>();
    List<Material> materialList = new List<Material>();
    foreach (Renderer renderer in componentsInChildren1)
    {
      if ((UnityEngine.Object) renderer.gameObject != (UnityEngine.Object) this.gameObject)
      {
        foreach (Material sharedMaterial in renderer.sharedMaterials)
        {
          if (!materialList.Contains(sharedMaterial))
          {
            materialList.Add(sharedMaterial);
            this.SetMaskBoolValueInMaterial(variable, value, sharedMaterial);
          }
        }
      }
    }
    foreach (Graphic graphic in componentsInChildren2)
    {
      if ((UnityEngine.Object) graphic.gameObject != (UnityEngine.Object) this.gameObject && !materialList.Contains(graphic.material))
      {
        materialList.Add(graphic.material);
        this.SetMaskBoolValueInMaterial(variable, value, graphic.material);
      }
    }
  }

  public void SetMaskBoolValueInMaterial(string variable, bool value, Material material)
  {
    if (!((UnityEngine.Object) material.shader == (UnityEngine.Object) this._maskedSpriteWorldCoordsShader) && !((UnityEngine.Object) material.shader == (UnityEngine.Object) this._maskedUnlitWorldCoordsShader))
      return;
    material.SetFloat(variable, value ? 1f : 0.0f);
    if (value)
      material.EnableKeyword(variable.ToUpper() + "_ON");
    else
      material.DisableKeyword(variable.ToUpper() + "_ON");
  }

  private void CreateAndAssignQuad(Mesh mesh, float minX = -0.5f, float maxX = 0.5f, float minY = -0.5f, float maxY = 0.5f)
  {
    Vector3[] vector3Array1 = new Vector3[4]
    {
      new Vector3(minX, minY, 0.0f),
      new Vector3(maxX, minY, 0.0f),
      new Vector3(minX, maxY, 0.0f),
      new Vector3(maxX, maxY, 0.0f)
    };
    mesh.vertices = vector3Array1;
    int[] numArray = new int[6]{ 0, 2, 1, 2, 3, 1 };
    mesh.triangles = numArray;
    Vector3[] vector3Array2 = new Vector3[4]
    {
      -Vector3.forward,
      -Vector3.forward,
      -Vector3.forward,
      -Vector3.forward
    };
    mesh.normals = vector3Array2;
    Vector2[] vector2Array = new Vector2[4]
    {
      new Vector2(0.0f, 0.0f),
      new Vector2(1f, 0.0f),
      new Vector2(0.0f, 1f),
      new Vector2(1f, 1f)
    };
    mesh.uv = vector2Array;
  }

  public void SetMaskRendererActive(bool value)
  {
    if (!((UnityEngine.Object) this.GetComponent<Renderer>() != (UnityEngine.Object) null))
      return;
    if (value)
      this.GetComponent<Renderer>().enabled = true;
    else
      this.GetComponent<Renderer>().enabled = false;
  }

  private void ChangeMappingAxis(
    Mask.MappingAxis currMaskMappingWorldAxis,
    Mask.MappingAxis prevMaskMappingWorldAxis,
    bool currInvertAxis)
  {
    switch (currMaskMappingWorldAxis)
    {
      case Mask.MappingAxis.X:
        if (prevMaskMappingWorldAxis == Mask.MappingAxis.Y)
        {
          this.transform.eulerAngles = new Vector3(0.0f, currInvertAxis ? -90f : 90f, this.transform.eulerAngles.y);
          break;
        }
        this.transform.eulerAngles = new Vector3(0.0f, currInvertAxis ? -90f : 90f, this.transform.eulerAngles.z);
        break;
      case Mask.MappingAxis.Y:
        if (prevMaskMappingWorldAxis == Mask.MappingAxis.Y)
        {
          this.transform.eulerAngles = new Vector3(currInvertAxis ? -90f : 90f, this.transform.eulerAngles.y, 0.0f);
          break;
        }
        this.transform.eulerAngles = new Vector3(currInvertAxis ? -90f : 90f, this.transform.eulerAngles.z, 0.0f);
        break;
      case Mask.MappingAxis.Z:
        if (prevMaskMappingWorldAxis == Mask.MappingAxis.Y)
        {
          this.transform.eulerAngles = new Vector3(0.0f, currInvertAxis ? -180f : 0.0f, this.transform.eulerAngles.y);
          break;
        }
        this.transform.eulerAngles = new Vector3(0.0f, currInvertAxis ? -180f : 0.0f, this.transform.eulerAngles.z);
        break;
    }
    this.SetMaskMappingAxisInMaterials(currMaskMappingWorldAxis);
  }

  public enum MappingAxis
  {
    X,
    Y,
    Z,
  }
}
