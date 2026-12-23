// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.FsmVariables
// Assembly: PlayMaker, Version=1.6.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 29EB59FA-5C99-43CD-8F33-6DB074533D31
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\PlayMaker.dll

using HutongGames.Utility;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker;

[Serializable]
public class FsmVariables
{
  [SerializeField]
  private FsmFloat[] floatVariables;
  [SerializeField]
  private FsmInt[] intVariables;
  [SerializeField]
  private FsmBool[] boolVariables;
  [SerializeField]
  private FsmString[] stringVariables;
  [SerializeField]
  private FsmVector2[] vector2Variables;
  [SerializeField]
  private FsmVector3[] vector3Variables;
  [SerializeField]
  private FsmColor[] colorVariables;
  [SerializeField]
  private FsmRect[] rectVariables;
  [SerializeField]
  private FsmQuaternion[] quaternionVariables;
  [SerializeField]
  private FsmGameObject[] gameObjectVariables;
  [SerializeField]
  private FsmObject[] objectVariables;
  [SerializeField]
  private FsmMaterial[] materialVariables;
  [SerializeField]
  private FsmTexture[] textureVariables;
  [SerializeField]
  private FsmArray[] arrayVariables;
  [SerializeField]
  private FsmEnum[] enumVariables;
  [SerializeField]
  private string[] categories = new string[1]{ "" };
  [SerializeField]
  private int[] variableCategoryIDs = new int[0];

  public static PlayMakerGlobals GlobalsComponent => PlayMakerGlobals.Instance;

  public static FsmVariables GlobalVariables => PlayMakerGlobals.Instance.Variables;

  public static bool GlobalVariablesSynced { get; set; }

  public string[] Categories
  {
    get => this.categories;
    set => this.categories = value;
  }

  public int[] CategoryIDs
  {
    get => this.variableCategoryIDs;
    set => this.variableCategoryIDs = value;
  }

  public NamedVariable[] GetAllNamedVariables()
  {
    List<NamedVariable> namedVariableList = new List<NamedVariable>();
    namedVariableList.AddRange((IEnumerable<NamedVariable>) this.FloatVariables);
    namedVariableList.AddRange((IEnumerable<NamedVariable>) this.IntVariables);
    namedVariableList.AddRange((IEnumerable<NamedVariable>) this.BoolVariables);
    namedVariableList.AddRange((IEnumerable<NamedVariable>) this.StringVariables);
    namedVariableList.AddRange((IEnumerable<NamedVariable>) this.Vector2Variables);
    namedVariableList.AddRange((IEnumerable<NamedVariable>) this.Vector3Variables);
    namedVariableList.AddRange((IEnumerable<NamedVariable>) this.RectVariables);
    namedVariableList.AddRange((IEnumerable<NamedVariable>) this.QuaternionVariables);
    namedVariableList.AddRange((IEnumerable<NamedVariable>) this.GameObjectVariables);
    namedVariableList.AddRange((IEnumerable<NamedVariable>) this.ObjectVariables);
    namedVariableList.AddRange((IEnumerable<NamedVariable>) this.MaterialVariables);
    namedVariableList.AddRange((IEnumerable<NamedVariable>) this.TextureVariables);
    namedVariableList.AddRange((IEnumerable<NamedVariable>) this.ColorVariables);
    namedVariableList.AddRange((IEnumerable<NamedVariable>) this.ArrayVariables);
    namedVariableList.AddRange((IEnumerable<NamedVariable>) this.EnumVariables);
    return namedVariableList.ToArray();
  }

  public NamedVariable[] GetAllNamedVariablesSorted()
  {
    List<NamedVariable> namedVariableList = new List<NamedVariable>((IEnumerable<NamedVariable>) this.GetAllNamedVariables());
    namedVariableList.Sort();
    return namedVariableList.ToArray();
  }

  public NamedVariable[] GetNamedVariables(VariableType type)
  {
    switch (type)
    {
      case VariableType.Unknown:
        return this.GetAllNamedVariables();
      case VariableType.Float:
        return (NamedVariable[]) this.FloatVariables;
      case VariableType.Int:
        return (NamedVariable[]) this.IntVariables;
      case VariableType.Bool:
        return (NamedVariable[]) this.BoolVariables;
      case VariableType.GameObject:
        return (NamedVariable[]) this.GameObjectVariables;
      case VariableType.String:
        return (NamedVariable[]) this.StringVariables;
      case VariableType.Vector2:
        return (NamedVariable[]) this.Vector2Variables;
      case VariableType.Vector3:
        return (NamedVariable[]) this.Vector3Variables;
      case VariableType.Color:
        return (NamedVariable[]) this.ColorVariables;
      case VariableType.Rect:
        return (NamedVariable[]) this.RectVariables;
      case VariableType.Material:
        return (NamedVariable[]) this.MaterialVariables;
      case VariableType.Texture:
        return (NamedVariable[]) this.TextureVariables;
      case VariableType.Quaternion:
        return (NamedVariable[]) this.QuaternionVariables;
      case VariableType.Object:
        return (NamedVariable[]) this.ObjectVariables;
      case VariableType.Array:
        return (NamedVariable[]) this.ArrayVariables;
      case VariableType.Enum:
        return (NamedVariable[]) this.EnumVariables;
      default:
        throw new ArgumentOutOfRangeException(nameof (type));
    }
  }

  public NamedVariable[] GetNamedVariablesSorted(VariableType type)
  {
    List<NamedVariable> namedVariableList = new List<NamedVariable>((IEnumerable<NamedVariable>) this.GetNamedVariables(type));
    namedVariableList.Sort();
    return namedVariableList.ToArray();
  }

  public bool Contains(string variableName)
  {
    foreach (NamedVariable allNamedVariable in this.GetAllNamedVariables())
    {
      if (allNamedVariable.Name == variableName)
        return true;
    }
    return false;
  }

  public bool Contains(NamedVariable variable)
  {
    foreach (NamedVariable allNamedVariable in this.GetAllNamedVariables())
    {
      if (allNamedVariable == variable)
        return true;
    }
    return false;
  }

  public NamedVariable[] GetNames(System.Type ofType)
  {
    if (ofType == typeof (FsmFloat))
      return (NamedVariable[]) this.FloatVariables;
    if (ofType == typeof (FsmInt))
      return (NamedVariable[]) this.IntVariables;
    if (ofType == typeof (FsmBool))
      return (NamedVariable[]) this.BoolVariables;
    if (ofType == typeof (FsmString))
      return (NamedVariable[]) this.StringVariables;
    if (ofType == typeof (FsmVector2))
      return (NamedVariable[]) this.Vector2Variables;
    if (ofType == typeof (FsmVector3))
      return (NamedVariable[]) this.Vector3Variables;
    if (ofType == typeof (FsmRect))
      return (NamedVariable[]) this.RectVariables;
    if (ofType == typeof (FsmQuaternion))
      return (NamedVariable[]) this.QuaternionVariables;
    if (ofType == typeof (FsmObject))
      return (NamedVariable[]) this.ObjectVariables;
    if (ofType == typeof (FsmMaterial))
      return (NamedVariable[]) this.MaterialVariables;
    if (ofType == typeof (FsmTexture))
      return (NamedVariable[]) this.TextureVariables;
    if (ofType == typeof (FsmColor))
      return (NamedVariable[]) this.ColorVariables;
    if (ofType == typeof (FsmGameObject))
      return (NamedVariable[]) this.GameObjectVariables;
    if (ofType == typeof (FsmArray))
      return (NamedVariable[]) this.ArrayVariables;
    return ofType == typeof (FsmEnum) ? (NamedVariable[]) this.EnumVariables : new NamedVariable[0];
  }

  public FsmVariables()
  {
  }

  public FsmVariables(FsmVariables source)
  {
    if (source == null)
      return;
    if (source.floatVariables != null)
    {
      this.floatVariables = new FsmFloat[source.floatVariables.Length];
      for (int index = 0; index < source.floatVariables.Length; ++index)
        this.floatVariables[index] = new FsmFloat(source.floatVariables[index]);
    }
    if (source.intVariables != null)
    {
      this.intVariables = new FsmInt[source.intVariables.Length];
      for (int index = 0; index < source.intVariables.Length; ++index)
        this.intVariables[index] = new FsmInt(source.intVariables[index]);
    }
    if (source.boolVariables != null)
    {
      this.boolVariables = new FsmBool[source.boolVariables.Length];
      for (int index = 0; index < source.boolVariables.Length; ++index)
        this.boolVariables[index] = new FsmBool(source.boolVariables[index]);
    }
    if (source.gameObjectVariables != null)
    {
      this.gameObjectVariables = new FsmGameObject[source.gameObjectVariables.Length];
      for (int index = 0; index < source.gameObjectVariables.Length; ++index)
        this.gameObjectVariables[index] = new FsmGameObject(source.gameObjectVariables[index]);
    }
    if (source.colorVariables != null)
    {
      this.colorVariables = new FsmColor[source.colorVariables.Length];
      for (int index = 0; index < source.colorVariables.Length; ++index)
        this.colorVariables[index] = new FsmColor(source.colorVariables[index]);
    }
    if (source.vector2Variables != null)
    {
      this.vector2Variables = new FsmVector2[source.vector2Variables.Length];
      for (int index = 0; index < source.vector2Variables.Length; ++index)
        this.vector2Variables[index] = new FsmVector2(source.vector2Variables[index]);
    }
    if (source.vector3Variables != null)
    {
      this.vector3Variables = new FsmVector3[source.vector3Variables.Length];
      for (int index = 0; index < source.vector3Variables.Length; ++index)
        this.vector3Variables[index] = new FsmVector3(source.vector3Variables[index]);
    }
    if (source.rectVariables != null)
    {
      this.rectVariables = new FsmRect[source.rectVariables.Length];
      for (int index = 0; index < source.rectVariables.Length; ++index)
        this.rectVariables[index] = new FsmRect(source.rectVariables[index]);
    }
    if (source.quaternionVariables != null)
    {
      this.quaternionVariables = new FsmQuaternion[source.quaternionVariables.Length];
      for (int index = 0; index < source.quaternionVariables.Length; ++index)
        this.quaternionVariables[index] = new FsmQuaternion(source.quaternionVariables[index]);
    }
    if (source.objectVariables != null)
    {
      this.objectVariables = new FsmObject[source.objectVariables.Length];
      for (int index = 0; index < source.objectVariables.Length; ++index)
        this.objectVariables[index] = new FsmObject(source.objectVariables[index]);
    }
    if (source.materialVariables != null)
    {
      this.materialVariables = new FsmMaterial[source.materialVariables.Length];
      for (int index = 0; index < source.materialVariables.Length; ++index)
        this.materialVariables[index] = new FsmMaterial((FsmObject) source.materialVariables[index]);
    }
    if (source.textureVariables != null)
    {
      this.textureVariables = new FsmTexture[source.textureVariables.Length];
      for (int index = 0; index < source.textureVariables.Length; ++index)
        this.textureVariables[index] = new FsmTexture((FsmObject) source.textureVariables[index]);
    }
    if (source.stringVariables != null)
    {
      this.stringVariables = new FsmString[source.stringVariables.Length];
      for (int index = 0; index < source.stringVariables.Length; ++index)
        this.stringVariables[index] = new FsmString(source.stringVariables[index]);
    }
    if (source.arrayVariables != null)
    {
      this.arrayVariables = new FsmArray[source.arrayVariables.Length];
      for (int index = 0; index < source.arrayVariables.Length; ++index)
        this.arrayVariables[index] = new FsmArray(source.arrayVariables[index]);
    }
    if (source.enumVariables != null)
    {
      this.enumVariables = new FsmEnum[source.enumVariables.Length];
      for (int index = 0; index < source.enumVariables.Length; ++index)
        this.enumVariables[index] = new FsmEnum(source.enumVariables[index]);
    }
    if (source.categories != null)
    {
      this.categories = new string[source.categories.Length];
      for (int index = 0; index < source.categories.Length; ++index)
        this.categories[index] = source.categories[index];
    }
    if (source.CategoryIDs != null)
    {
      this.CategoryIDs = new int[source.CategoryIDs.Length];
      for (int index = 0; index < source.CategoryIDs.Length; ++index)
        this.CategoryIDs[index] = source.CategoryIDs[index];
    }
    if (source.Categories == null)
      return;
    this.Categories = new string[source.Categories.Length];
    for (int index = 0; index < source.Categories.Length; ++index)
      this.Categories[index] = source.Categories[index];
  }

  public void OverrideVariableValues(FsmVariables source)
  {
    for (int index1 = 0; index1 < source.FloatVariables.Length; ++index1)
    {
      for (int index2 = 0; index2 < this.FloatVariables.Length; ++index2)
      {
        if (this.floatVariables[index2].ShowInInspector && source.floatVariables[index1].Name == this.floatVariables[index2].Name)
          this.floatVariables[index2].Value = source.floatVariables[index1].Value;
      }
    }
    for (int index3 = 0; index3 < source.IntVariables.Length; ++index3)
    {
      for (int index4 = 0; index4 < this.IntVariables.Length; ++index4)
      {
        if (this.intVariables[index4].ShowInInspector && source.intVariables[index3].Name == this.intVariables[index4].Name)
          this.intVariables[index4].Value = source.intVariables[index3].Value;
      }
    }
    for (int index5 = 0; index5 < source.BoolVariables.Length; ++index5)
    {
      for (int index6 = 0; index6 < this.BoolVariables.Length; ++index6)
      {
        if (this.boolVariables[index6].ShowInInspector && source.boolVariables[index5].Name == this.boolVariables[index6].Name)
          this.boolVariables[index6].Value = source.boolVariables[index5].Value;
      }
    }
    for (int index7 = 0; index7 < source.GameObjectVariables.Length; ++index7)
    {
      for (int index8 = 0; index8 < this.GameObjectVariables.Length; ++index8)
      {
        if (this.gameObjectVariables[index8].ShowInInspector && source.gameObjectVariables[index7].Name == this.gameObjectVariables[index8].Name)
          this.gameObjectVariables[index8].Value = source.gameObjectVariables[index7].Value;
      }
    }
    for (int index9 = 0; index9 < source.ColorVariables.Length; ++index9)
    {
      for (int index10 = 0; index10 < this.ColorVariables.Length; ++index10)
      {
        if (this.colorVariables[index10].ShowInInspector && source.colorVariables[index9].Name == this.colorVariables[index10].Name)
          this.colorVariables[index10].Value = source.colorVariables[index9].Value;
      }
    }
    for (int index11 = 0; index11 < source.Vector2Variables.Length; ++index11)
    {
      for (int index12 = 0; index12 < this.Vector2Variables.Length; ++index12)
      {
        if (this.vector2Variables[index12].ShowInInspector && source.vector2Variables[index11].Name == this.vector2Variables[index12].Name)
          this.vector2Variables[index12].Value = source.vector2Variables[index11].Value;
      }
    }
    for (int index13 = 0; index13 < source.Vector3Variables.Length; ++index13)
    {
      for (int index14 = 0; index14 < this.Vector3Variables.Length; ++index14)
      {
        if (this.vector3Variables[index14].ShowInInspector && source.vector3Variables[index13].Name == this.vector3Variables[index14].Name)
          this.vector3Variables[index14].Value = source.vector3Variables[index13].Value;
      }
    }
    for (int index15 = 0; index15 < source.RectVariables.Length; ++index15)
    {
      for (int index16 = 0; index16 < this.RectVariables.Length; ++index16)
      {
        if (this.rectVariables[index16].ShowInInspector && source.rectVariables[index15].Name == this.rectVariables[index16].Name)
          this.rectVariables[index16].Value = source.rectVariables[index15].Value;
      }
    }
    for (int index17 = 0; index17 < source.QuaternionVariables.Length; ++index17)
    {
      for (int index18 = 0; index18 < this.QuaternionVariables.Length; ++index18)
      {
        if (this.quaternionVariables[index18].ShowInInspector && source.quaternionVariables[index17].Name == this.quaternionVariables[index18].Name)
          this.quaternionVariables[index18].Value = source.quaternionVariables[index17].Value;
      }
    }
    for (int index19 = 0; index19 < source.ObjectVariables.Length; ++index19)
    {
      for (int index20 = 0; index20 < this.ObjectVariables.Length; ++index20)
      {
        if (this.objectVariables[index20].ShowInInspector && source.objectVariables[index19].Name == this.objectVariables[index20].Name)
          this.objectVariables[index20].Value = source.objectVariables[index19].Value;
      }
    }
    for (int index21 = 0; index21 < source.MaterialVariables.Length; ++index21)
    {
      for (int index22 = 0; index22 < this.MaterialVariables.Length; ++index22)
      {
        if (this.materialVariables[index22].ShowInInspector && source.materialVariables[index21].Name == this.materialVariables[index22].Name)
          this.materialVariables[index22].Value = source.materialVariables[index21].Value;
      }
    }
    for (int index23 = 0; index23 < source.TextureVariables.Length; ++index23)
    {
      for (int index24 = 0; index24 < this.TextureVariables.Length; ++index24)
      {
        if (this.textureVariables[index24].ShowInInspector && source.textureVariables[index23].Name == this.textureVariables[index24].Name)
          this.textureVariables[index24].Value = source.textureVariables[index23].Value;
      }
    }
    for (int index25 = 0; index25 < source.StringVariables.Length; ++index25)
    {
      for (int index26 = 0; index26 < this.StringVariables.Length; ++index26)
      {
        if (this.stringVariables[index26].ShowInInspector && source.stringVariables[index25].Name == this.stringVariables[index26].Name)
          this.stringVariables[index26].Value = source.stringVariables[index25].Value;
      }
    }
    for (int index27 = 0; index27 < source.ArrayVariables.Length; ++index27)
    {
      for (int index28 = 0; index28 < this.ArrayVariables.Length; ++index28)
      {
        if (this.arrayVariables[index28].ShowInInspector && source.arrayVariables[index27].Name == this.arrayVariables[index28].Name)
          this.arrayVariables[index28].CopyValues(source.arrayVariables[index27]);
      }
    }
    for (int index29 = 0; index29 < source.EnumVariables.Length; ++index29)
    {
      for (int index30 = 0; index30 < this.EnumVariables.Length; ++index30)
      {
        if (this.enumVariables[index30].ShowInInspector && source.enumVariables[index29].Name == this.enumVariables[index30].Name)
          this.enumVariables[index30].Value = source.enumVariables[index29].Value;
      }
    }
  }

  public void ApplyVariableValues(FsmVariables source)
  {
    if (source == null)
      return;
    for (int index = 0; index < source.FloatVariables.Length; ++index)
      this.floatVariables[index].Value = source.floatVariables[index].Value;
    for (int index = 0; index < source.IntVariables.Length; ++index)
      this.intVariables[index].Value = source.intVariables[index].Value;
    for (int index = 0; index < source.BoolVariables.Length; ++index)
      this.boolVariables[index].Value = source.boolVariables[index].Value;
    for (int index = 0; index < source.GameObjectVariables.Length; ++index)
      this.gameObjectVariables[index].Value = source.gameObjectVariables[index].Value;
    for (int index = 0; index < source.ColorVariables.Length; ++index)
      this.colorVariables[index].Value = source.colorVariables[index].Value;
    for (int index = 0; index < source.Vector2Variables.Length; ++index)
      this.vector2Variables[index].Value = source.vector2Variables[index].Value;
    for (int index = 0; index < source.Vector3Variables.Length; ++index)
      this.vector3Variables[index].Value = source.vector3Variables[index].Value;
    for (int index = 0; index < source.RectVariables.Length; ++index)
      this.rectVariables[index].Value = source.rectVariables[index].Value;
    for (int index = 0; index < source.QuaternionVariables.Length; ++index)
      this.quaternionVariables[index].Value = source.quaternionVariables[index].Value;
    for (int index = 0; index < source.ObjectVariables.Length; ++index)
      this.objectVariables[index].Value = source.objectVariables[index].Value;
    for (int index = 0; index < source.MaterialVariables.Length; ++index)
      this.materialVariables[index].Value = source.materialVariables[index].Value;
    for (int index = 0; index < source.TextureVariables.Length; ++index)
      this.textureVariables[index].Value = source.textureVariables[index].Value;
    for (int index = 0; index < source.StringVariables.Length; ++index)
      this.stringVariables[index].Value = source.stringVariables[index].Value;
    for (int index = 0; index < source.EnumVariables.Length; ++index)
      this.enumVariables[index].Value = source.enumVariables[index].Value;
    for (int index = 0; index < source.ArrayVariables.Length; ++index)
      this.arrayVariables[index].CopyValues(source.arrayVariables[index]);
  }

  public void ApplyVariableValuesCareful(FsmVariables source)
  {
    if (source == null)
      return;
    for (int index = 0; index < source.FloatVariables.Length; ++index)
    {
      FsmFloat fsmFloat = this.FindFsmFloat(source.floatVariables[index].Name);
      if (fsmFloat != null)
        fsmFloat.Value = source.floatVariables[index].Value;
    }
    for (int index = 0; index < source.IntVariables.Length; ++index)
    {
      FsmInt fsmInt = this.FindFsmInt(source.IntVariables[index].Name);
      if (fsmInt != null)
        fsmInt.Value = source.IntVariables[index].Value;
    }
    for (int index = 0; index < source.BoolVariables.Length; ++index)
    {
      FsmBool fsmBool = this.FindFsmBool(source.BoolVariables[index].Name);
      if (fsmBool != null)
        fsmBool.Value = source.BoolVariables[index].Value;
    }
    for (int index = 0; index < source.GameObjectVariables.Length; ++index)
    {
      FsmBool fsmBool = this.FindFsmBool(source.BoolVariables[index].Name);
      if (fsmBool != null)
        fsmBool.Value = source.BoolVariables[index].Value;
    }
    for (int index = 0; index < source.ColorVariables.Length; ++index)
    {
      FsmBool fsmBool = this.FindFsmBool(source.BoolVariables[index].Name);
      if (fsmBool != null)
        fsmBool.Value = source.BoolVariables[index].Value;
    }
    for (int index = 0; index < source.Vector2Variables.Length; ++index)
    {
      FsmBool fsmBool = this.FindFsmBool(source.BoolVariables[index].Name);
      if (fsmBool != null)
        fsmBool.Value = source.BoolVariables[index].Value;
    }
    for (int index = 0; index < source.Vector3Variables.Length; ++index)
    {
      FsmBool fsmBool = this.FindFsmBool(source.BoolVariables[index].Name);
      if (fsmBool != null)
        fsmBool.Value = source.BoolVariables[index].Value;
    }
    for (int index = 0; index < source.RectVariables.Length; ++index)
    {
      FsmRect fsmRect = this.FindFsmRect(source.RectVariables[index].Name);
      if (fsmRect != null)
        fsmRect.Value = source.RectVariables[index].Value;
    }
    for (int index = 0; index < source.QuaternionVariables.Length; ++index)
    {
      FsmQuaternion fsmQuaternion = this.FindFsmQuaternion(source.QuaternionVariables[index].Name);
      if (fsmQuaternion != null)
        fsmQuaternion.Value = source.QuaternionVariables[index].Value;
    }
    for (int index = 0; index < source.ObjectVariables.Length; ++index)
    {
      FsmObject fsmObject = this.FindFsmObject(source.ObjectVariables[index].Name);
      if (fsmObject != null)
        fsmObject.Value = source.ObjectVariables[index].Value;
    }
    for (int index = 0; index < source.MaterialVariables.Length; ++index)
    {
      FsmMaterial fsmMaterial = this.FindFsmMaterial(source.MaterialVariables[index].Name);
      if (fsmMaterial != null)
        fsmMaterial.Value = source.MaterialVariables[index].Value;
    }
    for (int index = 0; index < source.TextureVariables.Length; ++index)
    {
      FsmTexture fsmTexture = this.FindFsmTexture(source.TextureVariables[index].Name);
      if (fsmTexture != null)
        fsmTexture.Value = source.TextureVariables[index].Value;
    }
    for (int index = 0; index < source.StringVariables.Length; ++index)
    {
      FsmString fsmString = this.FindFsmString(source.StringVariables[index].Name);
      if (fsmString != null)
        fsmString.Value = source.StringVariables[index].Value;
    }
    for (int index = 0; index < source.EnumVariables.Length; ++index)
    {
      FsmEnum fsmEnum = this.FindFsmEnum(source.EnumVariables[index].Name);
      if (fsmEnum != null)
        fsmEnum.Value = source.EnumVariables[index].Value;
    }
    for (int index = 0; index < source.ArrayVariables.Length; ++index)
      this.FindFsmArray(source.ArrayVariables[index].Name)?.CopyValues(source.arrayVariables[index]);
  }

  public FsmFloat[] FloatVariables
  {
    get => this.floatVariables ?? Arrays<FsmFloat>.Empty;
    set => this.floatVariables = value;
  }

  public FsmInt[] IntVariables
  {
    get => this.intVariables ?? Arrays<FsmInt>.Empty;
    set => this.intVariables = value;
  }

  public FsmBool[] BoolVariables
  {
    get => this.boolVariables ?? Arrays<FsmBool>.Empty;
    set => this.boolVariables = value;
  }

  public FsmString[] StringVariables
  {
    get => this.stringVariables ?? Arrays<FsmString>.Empty;
    set => this.stringVariables = value;
  }

  public FsmVector2[] Vector2Variables
  {
    get => this.vector2Variables ?? Arrays<FsmVector2>.Empty;
    set => this.vector2Variables = value;
  }

  public FsmVector3[] Vector3Variables
  {
    get => this.vector3Variables ?? Arrays<FsmVector3>.Empty;
    set => this.vector3Variables = value;
  }

  public FsmRect[] RectVariables
  {
    get => this.rectVariables ?? Arrays<FsmRect>.Empty;
    set => this.rectVariables = value;
  }

  public FsmQuaternion[] QuaternionVariables
  {
    get => this.quaternionVariables ?? Arrays<FsmQuaternion>.Empty;
    set => this.quaternionVariables = value;
  }

  public FsmColor[] ColorVariables
  {
    get => this.colorVariables ?? Arrays<FsmColor>.Empty;
    set => this.colorVariables = value;
  }

  public FsmGameObject[] GameObjectVariables
  {
    get => this.gameObjectVariables ?? Arrays<FsmGameObject>.Empty;
    set => this.gameObjectVariables = value;
  }

  public FsmArray[] ArrayVariables
  {
    get => this.arrayVariables ?? Arrays<FsmArray>.Empty;
    set => this.arrayVariables = value;
  }

  public FsmEnum[] EnumVariables
  {
    get => this.enumVariables ?? Arrays<FsmEnum>.Empty;
    set => this.enumVariables = value;
  }

  public FsmObject[] ObjectVariables
  {
    get => this.objectVariables ?? Arrays<FsmObject>.Empty;
    set => this.objectVariables = value;
  }

  public FsmMaterial[] MaterialVariables
  {
    get => this.materialVariables ?? Arrays<FsmMaterial>.Empty;
    set => this.materialVariables = value;
  }

  public FsmTexture[] TextureVariables
  {
    get => this.textureVariables ?? Arrays<FsmTexture>.Empty;
    set => this.textureVariables = value;
  }

  public NamedVariable GetVariable(string name)
  {
    foreach (FsmFloat floatVariable in this.FloatVariables)
    {
      if (floatVariable.Name == name)
        return (NamedVariable) floatVariable;
    }
    foreach (FsmInt intVariable in this.IntVariables)
    {
      if (intVariable.Name == name)
        return (NamedVariable) intVariable;
    }
    foreach (FsmBool boolVariable in this.BoolVariables)
    {
      if (boolVariable.Name == name)
        return (NamedVariable) boolVariable;
    }
    foreach (FsmVector2 vector2Variable in this.Vector2Variables)
    {
      if (vector2Variable.Name == name)
        return (NamedVariable) vector2Variable;
    }
    foreach (FsmVector3 vector3Variable in this.Vector3Variables)
    {
      if (vector3Variable.Name == name)
        return (NamedVariable) vector3Variable;
    }
    foreach (FsmString stringVariable in this.StringVariables)
    {
      if (stringVariable.Name == name)
        return (NamedVariable) stringVariable;
    }
    foreach (FsmRect rectVariable in this.RectVariables)
    {
      if (rectVariable.Name == name)
        return (NamedVariable) rectVariable;
    }
    foreach (FsmColor colorVariable in this.ColorVariables)
    {
      if (colorVariable.Name == name)
        return (NamedVariable) colorVariable;
    }
    foreach (FsmMaterial materialVariable in this.MaterialVariables)
    {
      if (materialVariable.Name == name)
        return (NamedVariable) materialVariable;
    }
    foreach (FsmTexture textureVariable in this.TextureVariables)
    {
      if (textureVariable.Name == name)
        return (NamedVariable) textureVariable;
    }
    foreach (FsmObject objectVariable in this.ObjectVariables)
    {
      if (objectVariable.Name == name)
        return (NamedVariable) objectVariable;
    }
    foreach (FsmGameObject gameObjectVariable in this.GameObjectVariables)
    {
      if (gameObjectVariable.Name == name)
        return (NamedVariable) gameObjectVariable;
    }
    foreach (FsmQuaternion quaternionVariable in this.QuaternionVariables)
    {
      if (quaternionVariable.Name == name)
        return (NamedVariable) quaternionVariable;
    }
    foreach (FsmEnum enumVariable in this.EnumVariables)
    {
      if (enumVariable.Name == name)
        return (NamedVariable) enumVariable;
    }
    foreach (FsmArray arrayVariable in this.ArrayVariables)
    {
      if (arrayVariable.Name == name)
        return (NamedVariable) arrayVariable;
    }
    if (FsmVariables.GlobalVariables != null)
    {
      foreach (FsmFloat floatVariable in FsmVariables.GlobalVariables.FloatVariables)
      {
        if (floatVariable.Name == name)
          return (NamedVariable) floatVariable;
      }
      foreach (FsmInt intVariable in FsmVariables.GlobalVariables.IntVariables)
      {
        if (intVariable.Name == name)
          return (NamedVariable) intVariable;
      }
      foreach (FsmBool boolVariable in FsmVariables.GlobalVariables.BoolVariables)
      {
        if (boolVariable.Name == name)
          return (NamedVariable) boolVariable;
      }
      foreach (FsmVector2 vector2Variable in FsmVariables.GlobalVariables.Vector2Variables)
      {
        if (vector2Variable.Name == name)
          return (NamedVariable) vector2Variable;
      }
      foreach (FsmVector3 vector3Variable in FsmVariables.GlobalVariables.Vector3Variables)
      {
        if (vector3Variable.Name == name)
          return (NamedVariable) vector3Variable;
      }
      foreach (FsmString stringVariable in FsmVariables.GlobalVariables.StringVariables)
      {
        if (stringVariable.Name == name)
          return (NamedVariable) stringVariable;
      }
      foreach (FsmRect rectVariable in FsmVariables.GlobalVariables.RectVariables)
      {
        if (rectVariable.Name == name)
          return (NamedVariable) rectVariable;
      }
      foreach (FsmColor colorVariable in FsmVariables.GlobalVariables.ColorVariables)
      {
        if (colorVariable.Name == name)
          return (NamedVariable) colorVariable;
      }
      foreach (FsmMaterial materialVariable in FsmVariables.GlobalVariables.MaterialVariables)
      {
        if (materialVariable.Name == name)
          return (NamedVariable) materialVariable;
      }
      foreach (FsmTexture textureVariable in FsmVariables.GlobalVariables.TextureVariables)
      {
        if (textureVariable.Name == name)
          return (NamedVariable) textureVariable;
      }
      foreach (FsmObject objectVariable in FsmVariables.GlobalVariables.ObjectVariables)
      {
        if (objectVariable.Name == name)
          return (NamedVariable) objectVariable;
      }
      foreach (FsmGameObject gameObjectVariable in FsmVariables.GlobalVariables.GameObjectVariables)
      {
        if (gameObjectVariable.Name == name)
          return (NamedVariable) gameObjectVariable;
      }
      foreach (FsmQuaternion quaternionVariable in FsmVariables.GlobalVariables.QuaternionVariables)
      {
        if (quaternionVariable.Name == name)
          return (NamedVariable) quaternionVariable;
      }
      foreach (FsmEnum enumVariable in FsmVariables.GlobalVariables.EnumVariables)
      {
        if (enumVariable.Name == name)
          return (NamedVariable) enumVariable;
      }
      foreach (FsmArray arrayVariable in FsmVariables.GlobalVariables.ArrayVariables)
      {
        if (arrayVariable.Name == name)
          return (NamedVariable) arrayVariable;
      }
    }
    return (NamedVariable) null;
  }

  public FsmFloat GetFsmFloat(string name)
  {
    foreach (FsmFloat floatVariable in this.FloatVariables)
    {
      if (floatVariable.Name == name)
        return floatVariable;
    }
    if (FsmVariables.GlobalVariables != null)
    {
      foreach (FsmFloat floatVariable in FsmVariables.GlobalVariables.FloatVariables)
      {
        if (floatVariable.Name == name)
          return floatVariable;
      }
    }
    this.LogMissingVariable(name);
    FsmFloat fsmFloat = new FsmFloat(name);
    fsmFloat.CastVariable = this.GetVariable(name);
    return fsmFloat;
  }

  public FsmObject GetFsmObject(string name)
  {
    foreach (FsmObject objectVariable in this.ObjectVariables)
    {
      if (objectVariable.Name == name)
        return objectVariable;
    }
    if (FsmVariables.GlobalVariables != null)
    {
      foreach (FsmObject objectVariable in FsmVariables.GlobalVariables.ObjectVariables)
      {
        if (objectVariable.Name == name)
          return objectVariable;
      }
    }
    this.LogMissingVariable(name);
    FsmObject fsmObject = new FsmObject(name);
    fsmObject.CastVariable = this.GetVariable(name);
    return fsmObject;
  }

  public FsmMaterial GetFsmMaterial(string name)
  {
    foreach (FsmMaterial materialVariable in this.MaterialVariables)
    {
      if (materialVariable.Name == name)
        return materialVariable;
    }
    if (FsmVariables.GlobalVariables != null)
    {
      foreach (FsmMaterial materialVariable in FsmVariables.GlobalVariables.MaterialVariables)
      {
        if (materialVariable.Name == name)
          return materialVariable;
      }
    }
    this.LogMissingVariable(name);
    FsmMaterial fsmMaterial = new FsmMaterial(name);
    fsmMaterial.CastVariable = this.GetVariable(name);
    return fsmMaterial;
  }

  public FsmTexture GetFsmTexture(string name)
  {
    foreach (FsmTexture textureVariable in this.TextureVariables)
    {
      if (textureVariable.Name == name)
        return textureVariable;
    }
    if (FsmVariables.GlobalVariables != null)
    {
      foreach (FsmTexture textureVariable in FsmVariables.GlobalVariables.TextureVariables)
      {
        if (textureVariable.Name == name)
          return textureVariable;
      }
    }
    this.LogMissingVariable(name);
    FsmTexture fsmTexture = new FsmTexture(name);
    fsmTexture.CastVariable = this.GetVariable(name);
    return fsmTexture;
  }

  public FsmInt GetFsmInt(string name)
  {
    foreach (FsmInt intVariable in this.IntVariables)
    {
      if (intVariable.Name == name)
        return intVariable;
    }
    if (FsmVariables.GlobalVariables != null)
    {
      foreach (FsmInt intVariable in FsmVariables.GlobalVariables.IntVariables)
      {
        if (intVariable.Name == name)
          return intVariable;
      }
    }
    this.LogMissingVariable(name);
    FsmInt fsmInt = new FsmInt(name);
    fsmInt.CastVariable = this.GetVariable(name);
    return fsmInt;
  }

  public FsmBool GetFsmBool(string name)
  {
    foreach (FsmBool boolVariable in this.BoolVariables)
    {
      if (boolVariable.Name == name)
        return boolVariable;
    }
    if (FsmVariables.GlobalVariables != null)
    {
      foreach (FsmBool boolVariable in FsmVariables.GlobalVariables.BoolVariables)
      {
        if (boolVariable.Name == name)
          return boolVariable;
      }
    }
    this.LogMissingVariable(name);
    FsmBool fsmBool = new FsmBool(name);
    fsmBool.CastVariable = this.GetVariable(name);
    return fsmBool;
  }

  public FsmString GetFsmString(string name)
  {
    foreach (FsmString stringVariable in this.StringVariables)
    {
      if (stringVariable.Name == name)
        return stringVariable;
    }
    if (FsmVariables.GlobalVariables != null)
    {
      foreach (FsmString stringVariable in FsmVariables.GlobalVariables.StringVariables)
      {
        if (stringVariable.Name == name)
          return stringVariable;
      }
    }
    this.LogMissingVariable(name);
    FsmString fsmString = new FsmString(name);
    fsmString.CastVariable = this.GetVariable(name);
    return fsmString;
  }

  public FsmVector2 GetFsmVector2(string name)
  {
    foreach (FsmVector2 vector2Variable in this.Vector2Variables)
    {
      if (vector2Variable.Name == name)
        return vector2Variable;
    }
    if (FsmVariables.GlobalVariables != null)
    {
      foreach (FsmVector2 vector2Variable in FsmVariables.GlobalVariables.Vector2Variables)
      {
        if (vector2Variable.Name == name)
          return vector2Variable;
      }
    }
    this.LogMissingVariable(name);
    return new FsmVector2(name);
  }

  public FsmVector3 GetFsmVector3(string name)
  {
    foreach (FsmVector3 vector3Variable in this.Vector3Variables)
    {
      if (vector3Variable.Name == name)
        return vector3Variable;
    }
    if (FsmVariables.GlobalVariables != null)
    {
      foreach (FsmVector3 vector3Variable in FsmVariables.GlobalVariables.Vector3Variables)
      {
        if (vector3Variable.Name == name)
          return vector3Variable;
      }
    }
    this.LogMissingVariable(name);
    FsmVector3 fsmVector3 = new FsmVector3(name);
    fsmVector3.CastVariable = this.GetVariable(name);
    return fsmVector3;
  }

  public FsmRect GetFsmRect(string name)
  {
    foreach (FsmRect rectVariable in this.RectVariables)
    {
      if (rectVariable.Name == name)
        return rectVariable;
    }
    if (FsmVariables.GlobalVariables != null)
    {
      foreach (FsmRect rectVariable in FsmVariables.GlobalVariables.RectVariables)
      {
        if (rectVariable.Name == name)
          return rectVariable;
      }
    }
    this.LogMissingVariable(name);
    return new FsmRect(name);
  }

  public FsmQuaternion GetFsmQuaternion(string name)
  {
    foreach (FsmQuaternion quaternionVariable in this.QuaternionVariables)
    {
      if (quaternionVariable.Name == name)
        return quaternionVariable;
    }
    if (FsmVariables.GlobalVariables != null)
    {
      foreach (FsmQuaternion quaternionVariable in FsmVariables.GlobalVariables.QuaternionVariables)
      {
        if (quaternionVariable.Name == name)
          return quaternionVariable;
      }
    }
    this.LogMissingVariable(name);
    return new FsmQuaternion(name);
  }

  public FsmColor GetFsmColor(string name)
  {
    foreach (FsmColor colorVariable in this.ColorVariables)
    {
      if (colorVariable.Name == name)
        return colorVariable;
    }
    if (FsmVariables.GlobalVariables != null)
    {
      foreach (FsmColor colorVariable in FsmVariables.GlobalVariables.ColorVariables)
      {
        if (colorVariable.Name == name)
          return colorVariable;
      }
    }
    this.LogMissingVariable(name);
    return new FsmColor(name);
  }

  public FsmGameObject GetFsmGameObject(string name)
  {
    foreach (FsmGameObject gameObjectVariable in this.GameObjectVariables)
    {
      if (gameObjectVariable.Name == name)
        return gameObjectVariable;
    }
    if (FsmVariables.GlobalVariables != null)
    {
      foreach (FsmGameObject gameObjectVariable in FsmVariables.GlobalVariables.GameObjectVariables)
      {
        if (gameObjectVariable.Name == name)
          return gameObjectVariable;
      }
    }
    this.LogMissingVariable(name);
    FsmGameObject fsmGameObject = new FsmGameObject(name);
    fsmGameObject.CastVariable = this.GetVariable(name);
    return fsmGameObject;
  }

  public FsmArray GetFsmArray(string name)
  {
    foreach (FsmArray arrayVariable in this.ArrayVariables)
    {
      if (arrayVariable.Name == name)
        return arrayVariable;
    }
    if (FsmVariables.GlobalVariables != null)
    {
      foreach (FsmArray arrayVariable in FsmVariables.GlobalVariables.ArrayVariables)
      {
        if (arrayVariable.Name == name)
          return arrayVariable;
      }
    }
    this.LogMissingVariable(name);
    return new FsmArray(name);
  }

  public FsmEnum GetFsmEnum(string name)
  {
    foreach (FsmEnum enumVariable in this.EnumVariables)
    {
      if (enumVariable.Name == name)
        return enumVariable;
    }
    if (FsmVariables.GlobalVariables != null)
    {
      foreach (FsmEnum enumVariable in FsmVariables.GlobalVariables.EnumVariables)
      {
        if (enumVariable.Name == name)
          return enumVariable;
      }
    }
    this.LogMissingVariable(name);
    FsmEnum fsmEnum = new FsmEnum(name);
    fsmEnum.CastVariable = this.GetVariable(name);
    return fsmEnum;
  }

  private void LogMissingVariable(string name)
  {
  }

  public NamedVariable FindVariable(string name)
  {
    foreach (FsmFloat floatVariable in this.FloatVariables)
    {
      if (floatVariable.Name == name)
        return (NamedVariable) floatVariable;
    }
    foreach (FsmInt intVariable in this.IntVariables)
    {
      if (intVariable.Name == name)
        return (NamedVariable) intVariable;
    }
    foreach (FsmBool boolVariable in this.BoolVariables)
    {
      if (boolVariable.Name == name)
        return (NamedVariable) boolVariable;
    }
    foreach (FsmVector2 vector2Variable in this.Vector2Variables)
    {
      if (vector2Variable.Name == name)
        return (NamedVariable) vector2Variable;
    }
    foreach (FsmVector3 vector3Variable in this.Vector3Variables)
    {
      if (vector3Variable.Name == name)
        return (NamedVariable) vector3Variable;
    }
    foreach (FsmString stringVariable in this.StringVariables)
    {
      if (stringVariable.Name == name)
        return (NamedVariable) stringVariable;
    }
    foreach (FsmRect rectVariable in this.RectVariables)
    {
      if (rectVariable.Name == name)
        return (NamedVariable) rectVariable;
    }
    foreach (FsmColor colorVariable in this.ColorVariables)
    {
      if (colorVariable.Name == name)
        return (NamedVariable) colorVariable;
    }
    foreach (FsmMaterial materialVariable in this.MaterialVariables)
    {
      if (materialVariable.Name == name)
        return (NamedVariable) materialVariable;
    }
    foreach (FsmTexture textureVariable in this.TextureVariables)
    {
      if (textureVariable.Name == name)
        return (NamedVariable) textureVariable;
    }
    foreach (FsmObject objectVariable in this.ObjectVariables)
    {
      if (objectVariable.Name == name)
        return (NamedVariable) objectVariable;
    }
    foreach (FsmGameObject gameObjectVariable in this.GameObjectVariables)
    {
      if (gameObjectVariable.Name == name)
        return (NamedVariable) gameObjectVariable;
    }
    foreach (FsmQuaternion quaternionVariable in this.QuaternionVariables)
    {
      if (quaternionVariable.Name == name)
        return (NamedVariable) quaternionVariable;
    }
    foreach (FsmEnum enumVariable in this.EnumVariables)
    {
      if (enumVariable.Name == name)
        return (NamedVariable) enumVariable;
    }
    foreach (FsmArray arrayVariable in this.ArrayVariables)
    {
      if (arrayVariable.Name == name)
        return (NamedVariable) arrayVariable;
    }
    return (NamedVariable) null;
  }

  public NamedVariable FindVariable(VariableType type, string name)
  {
    switch (type)
    {
      case VariableType.Unknown:
        return (NamedVariable) null;
      case VariableType.Float:
        foreach (FsmFloat floatVariable in this.FloatVariables)
        {
          if (floatVariable.Name == name)
            return (NamedVariable) floatVariable;
        }
        goto case VariableType.Unknown;
      case VariableType.Int:
        foreach (FsmInt intVariable in this.IntVariables)
        {
          if (intVariable.Name == name)
            return (NamedVariable) intVariable;
        }
        goto case VariableType.Unknown;
      case VariableType.Bool:
        foreach (FsmBool boolVariable in this.BoolVariables)
        {
          if (boolVariable.Name == name)
            return (NamedVariable) boolVariable;
        }
        goto case VariableType.Unknown;
      case VariableType.GameObject:
        foreach (FsmGameObject gameObjectVariable in this.GameObjectVariables)
        {
          if (gameObjectVariable.Name == name)
            return (NamedVariable) gameObjectVariable;
        }
        goto case VariableType.Unknown;
      case VariableType.String:
        foreach (FsmString stringVariable in this.StringVariables)
        {
          if (stringVariable.Name == name)
            return (NamedVariable) stringVariable;
        }
        goto case VariableType.Unknown;
      case VariableType.Vector2:
        foreach (FsmVector2 vector2Variable in this.Vector2Variables)
        {
          if (vector2Variable.Name == name)
            return (NamedVariable) vector2Variable;
        }
        goto case VariableType.Unknown;
      case VariableType.Vector3:
        foreach (FsmVector3 vector3Variable in this.Vector3Variables)
        {
          if (vector3Variable.Name == name)
            return (NamedVariable) vector3Variable;
        }
        goto case VariableType.Unknown;
      case VariableType.Color:
        foreach (FsmColor colorVariable in this.ColorVariables)
        {
          if (colorVariable.Name == name)
            return (NamedVariable) colorVariable;
        }
        goto case VariableType.Unknown;
      case VariableType.Rect:
        foreach (FsmRect rectVariable in this.RectVariables)
        {
          if (rectVariable.Name == name)
            return (NamedVariable) rectVariable;
        }
        goto case VariableType.Unknown;
      case VariableType.Material:
        foreach (FsmMaterial materialVariable in this.MaterialVariables)
        {
          if (materialVariable.Name == name)
            return (NamedVariable) materialVariable;
        }
        goto case VariableType.Unknown;
      case VariableType.Texture:
        foreach (FsmTexture textureVariable in this.TextureVariables)
        {
          if (textureVariable.Name == name)
            return (NamedVariable) textureVariable;
        }
        goto case VariableType.Unknown;
      case VariableType.Quaternion:
        foreach (FsmQuaternion quaternionVariable in this.QuaternionVariables)
        {
          if (quaternionVariable.Name == name)
            return (NamedVariable) quaternionVariable;
        }
        goto case VariableType.Unknown;
      case VariableType.Object:
        foreach (FsmObject objectVariable in this.ObjectVariables)
        {
          if (objectVariable.Name == name)
            return (NamedVariable) objectVariable;
        }
        goto case VariableType.Unknown;
      case VariableType.Array:
        foreach (FsmArray arrayVariable in this.ArrayVariables)
        {
          if (arrayVariable.Name == name)
            return (NamedVariable) arrayVariable;
        }
        goto case VariableType.Unknown;
      case VariableType.Enum:
        foreach (FsmEnum enumVariable in this.EnumVariables)
        {
          if (enumVariable.Name == name)
            return (NamedVariable) enumVariable;
        }
        goto case VariableType.Unknown;
      default:
        throw new ArgumentOutOfRangeException(nameof (type));
    }
  }

  public FsmFloat FindFsmFloat(string name)
  {
    foreach (FsmFloat floatVariable in this.FloatVariables)
    {
      if (floatVariable.Name == name)
        return floatVariable;
    }
    return (FsmFloat) null;
  }

  public FsmObject FindFsmObject(string name)
  {
    foreach (FsmObject objectVariable in this.ObjectVariables)
    {
      if (objectVariable.Name == name)
        return objectVariable;
    }
    return (FsmObject) null;
  }

  public FsmMaterial FindFsmMaterial(string name)
  {
    foreach (FsmMaterial materialVariable in this.MaterialVariables)
    {
      if (materialVariable.Name == name)
        return materialVariable;
    }
    return (FsmMaterial) null;
  }

  public FsmTexture FindFsmTexture(string name)
  {
    foreach (FsmTexture textureVariable in this.TextureVariables)
    {
      if (textureVariable.Name == name)
        return textureVariable;
    }
    return (FsmTexture) null;
  }

  public FsmInt FindFsmInt(string name)
  {
    foreach (FsmInt intVariable in this.IntVariables)
    {
      if (intVariable.Name == name)
        return intVariable;
    }
    return (FsmInt) null;
  }

  public FsmBool FindFsmBool(string name)
  {
    foreach (FsmBool boolVariable in this.BoolVariables)
    {
      if (boolVariable.Name == name)
        return boolVariable;
    }
    return (FsmBool) null;
  }

  public FsmString FindFsmString(string name)
  {
    foreach (FsmString stringVariable in this.StringVariables)
    {
      if (stringVariable.Name == name)
        return stringVariable;
    }
    return (FsmString) null;
  }

  public FsmVector2 FindFsmVector2(string name)
  {
    foreach (FsmVector2 vector2Variable in this.Vector2Variables)
    {
      if (vector2Variable.Name == name)
        return vector2Variable;
    }
    return (FsmVector2) null;
  }

  public FsmVector3 FindFsmVector3(string name)
  {
    foreach (FsmVector3 vector3Variable in this.Vector3Variables)
    {
      if (vector3Variable.Name == name)
        return vector3Variable;
    }
    return (FsmVector3) null;
  }

  public FsmRect FindFsmRect(string name)
  {
    foreach (FsmRect rectVariable in this.RectVariables)
    {
      if (rectVariable.Name == name)
        return rectVariable;
    }
    return (FsmRect) null;
  }

  public FsmQuaternion FindFsmQuaternion(string name)
  {
    foreach (FsmQuaternion quaternionVariable in this.QuaternionVariables)
    {
      if (quaternionVariable.Name == name)
        return quaternionVariable;
    }
    return (FsmQuaternion) null;
  }

  public FsmColor FindFsmColor(string name)
  {
    foreach (FsmColor colorVariable in this.ColorVariables)
    {
      if (colorVariable.Name == name)
        return colorVariable;
    }
    return (FsmColor) null;
  }

  public FsmGameObject FindFsmGameObject(string name)
  {
    foreach (FsmGameObject gameObjectVariable in this.GameObjectVariables)
    {
      if (gameObjectVariable.Name == name)
        return gameObjectVariable;
    }
    return (FsmGameObject) null;
  }

  public FsmEnum FindFsmEnum(string name)
  {
    foreach (FsmEnum enumVariable in this.EnumVariables)
    {
      if (enumVariable.Name == name)
        return enumVariable;
    }
    return (FsmEnum) null;
  }

  public FsmArray FindFsmArray(string name)
  {
    foreach (FsmArray arrayVariable in this.ArrayVariables)
    {
      if (arrayVariable.Name == name)
        return arrayVariable;
    }
    return (FsmArray) null;
  }
}
