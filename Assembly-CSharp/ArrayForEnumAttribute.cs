// Decompiled with JetBrains decompiler
// Type: ArrayForEnumAttribute
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;

#nullable disable
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false, Inherited = true)]
public class ArrayForEnumAttribute : PropertyAttribute
{
  public readonly System.Type EnumType;
  public readonly int EnumLength;

  public bool IsValid
  {
    get => this.EnumType != (System.Type) null && this.EnumType.IsEnum && this.EnumLength > 0;
  }

  public ArrayForEnumAttribute(System.Type enumType)
  {
    this.EnumType = enumType;
    if (enumType != (System.Type) null && enumType.IsEnum)
    {
      int num1 = 0;
      Array values = Enum.GetValues(enumType);
      for (int index = 0; index < values.Length; ++index)
      {
        int num2 = (int) values.GetValue(index);
        if (num2 >= 0 && num1 < num2)
          num1 = num2 + 1;
      }
      this.EnumLength = num1;
    }
    else
      this.EnumLength = 0;
  }

  public static void EnsureArraySize<T>(ref T[] array, System.Type enumType)
  {
    int length = Enum.GetNames(enumType).Length;
    if (array != null)
    {
      if (array.Length == length)
        return;
      T[] objArray = array;
      array = new T[length];
      for (int index = 0; index < Mathf.Min(length, objArray.Length); ++index)
        array[index] = objArray[index];
    }
    else
      array = new T[length];
  }
}
