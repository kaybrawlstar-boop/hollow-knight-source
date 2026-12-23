// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.FsmUtility
// Assembly: PlayMaker, Version=1.6.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 29EB59FA-5C99-43CD-8F33-6DB074533D31
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\PlayMaker.dll

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker;

public static class FsmUtility
{
  private static UTF8Encoding encoding;

  public static UTF8Encoding Encoding
  {
    get => FsmUtility.encoding ?? (FsmUtility.encoding = new UTF8Encoding());
  }

  [Obsolete("Use VariableType property in NamedVariable")]
  public static VariableType GetVariableType(INamedVariable variable)
  {
    if (variable == null)
      return VariableType.Unknown;
    System.Type type = variable.GetType();
    if (type == typeof (FsmMaterial))
      return VariableType.Material;
    if (type == typeof (FsmTexture))
      return VariableType.Texture;
    if (type == typeof (FsmFloat))
      return VariableType.Float;
    if (type == typeof (FsmInt))
      return VariableType.Int;
    if (type == typeof (FsmBool))
      return VariableType.Bool;
    if (type == typeof (FsmString))
      return VariableType.String;
    if (type == typeof (FsmGameObject))
      return VariableType.GameObject;
    if (type == typeof (FsmVector2))
      return VariableType.Vector2;
    if (type == typeof (FsmVector3))
      return VariableType.Vector3;
    if (type == typeof (FsmRect))
      return VariableType.Rect;
    if (type == typeof (FsmQuaternion))
      return VariableType.Quaternion;
    if (type == typeof (FsmColor))
      return VariableType.Color;
    if (type == typeof (FsmObject))
      return VariableType.Object;
    if (type == typeof (FsmEnum))
      return VariableType.Enum;
    return type == typeof (FsmArray) ? VariableType.Array : VariableType.Unknown;
  }

  public static System.Type GetVariableRealType(VariableType variableType)
  {
    switch (variableType)
    {
      case VariableType.Unknown:
        return (System.Type) null;
      case VariableType.Float:
        return typeof (float);
      case VariableType.Int:
        return typeof (int);
      case VariableType.Bool:
        return typeof (bool);
      case VariableType.GameObject:
        return typeof (GameObject);
      case VariableType.String:
        return typeof (string);
      case VariableType.Vector2:
        return typeof (Vector2);
      case VariableType.Vector3:
        return typeof (Vector3);
      case VariableType.Color:
        return typeof (Color);
      case VariableType.Rect:
        return typeof (Rect);
      case VariableType.Material:
        return typeof (Material);
      case VariableType.Texture:
        return typeof (Texture);
      case VariableType.Quaternion:
        return typeof (Quaternion);
      case VariableType.Object:
        return typeof (UnityEngine.Object);
      case VariableType.Array:
        return typeof (Array);
      case VariableType.Enum:
        return typeof (Enum);
      default:
        throw new ArgumentOutOfRangeException(nameof (variableType));
    }
  }

  public static object GetEnum(System.Type enumType, int enumValue)
  {
    return Enum.ToObject(enumType, (object) enumValue);
  }

  public static ICollection<byte> FsmEventToByteArray(FsmEvent fsmEvent)
  {
    if (fsmEvent == null)
      return (ICollection<byte>) null;
    List<byte> byteArray = new List<byte>();
    byteArray.AddRange((IEnumerable<byte>) FsmUtility.StringToByteArray(fsmEvent.Name));
    return (ICollection<byte>) byteArray;
  }

  public static ICollection<byte> FsmFloatToByteArray(FsmFloat fsmFloat)
  {
    if (fsmFloat == null)
      fsmFloat = new FsmFloat();
    List<byte> byteArray = new List<byte>();
    byteArray.AddRange((IEnumerable<byte>) FsmUtility.BitConverter.GetBytes(fsmFloat.Value));
    byteArray.AddRange((IEnumerable<byte>) FsmUtility.BitConverter.GetBytes(fsmFloat.UseVariable));
    byteArray.AddRange((IEnumerable<byte>) FsmUtility.StringToByteArray(fsmFloat.Name));
    return (ICollection<byte>) byteArray;
  }

  public static ICollection<byte> FsmIntToByteArray(FsmInt fsmInt)
  {
    if (fsmInt == null)
      fsmInt = new FsmInt();
    List<byte> byteArray = new List<byte>();
    byteArray.AddRange((IEnumerable<byte>) FsmUtility.BitConverter.GetBytes(fsmInt.Value));
    byteArray.AddRange((IEnumerable<byte>) FsmUtility.BitConverter.GetBytes(fsmInt.UseVariable));
    byteArray.AddRange((IEnumerable<byte>) FsmUtility.StringToByteArray(fsmInt.Name));
    return (ICollection<byte>) byteArray;
  }

  public static ICollection<byte> FsmBoolToByteArray(FsmBool fsmBool)
  {
    if (fsmBool == null)
      fsmBool = new FsmBool();
    List<byte> byteArray = new List<byte>();
    byteArray.AddRange((IEnumerable<byte>) FsmUtility.BitConverter.GetBytes(fsmBool.Value));
    byteArray.AddRange((IEnumerable<byte>) FsmUtility.BitConverter.GetBytes(fsmBool.UseVariable));
    byteArray.AddRange((IEnumerable<byte>) FsmUtility.StringToByteArray(fsmBool.Name));
    return (ICollection<byte>) byteArray;
  }

  public static ICollection<byte> FsmVector2ToByteArray(FsmVector2 fsmVector2)
  {
    if (fsmVector2 == null)
      fsmVector2 = new FsmVector2();
    List<byte> byteArray = new List<byte>();
    byteArray.AddRange((IEnumerable<byte>) FsmUtility.Vector2ToByteArray(fsmVector2.Value));
    byteArray.AddRange((IEnumerable<byte>) FsmUtility.BitConverter.GetBytes(fsmVector2.UseVariable));
    byteArray.AddRange((IEnumerable<byte>) FsmUtility.StringToByteArray(fsmVector2.Name));
    return (ICollection<byte>) byteArray;
  }

  public static ICollection<byte> FsmVector3ToByteArray(FsmVector3 fsmVector3)
  {
    if (fsmVector3 == null)
      fsmVector3 = new FsmVector3();
    List<byte> byteArray = new List<byte>();
    byteArray.AddRange((IEnumerable<byte>) FsmUtility.Vector3ToByteArray(fsmVector3.Value));
    byteArray.AddRange((IEnumerable<byte>) FsmUtility.BitConverter.GetBytes(fsmVector3.UseVariable));
    byteArray.AddRange((IEnumerable<byte>) FsmUtility.StringToByteArray(fsmVector3.Name));
    return (ICollection<byte>) byteArray;
  }

  public static ICollection<byte> FsmRectToByteArray(FsmRect fsmRect)
  {
    if (fsmRect == null)
      fsmRect = new FsmRect();
    List<byte> byteArray = new List<byte>();
    byteArray.AddRange((IEnumerable<byte>) FsmUtility.RectToByteArray(fsmRect.Value));
    byteArray.AddRange((IEnumerable<byte>) FsmUtility.BitConverter.GetBytes(fsmRect.UseVariable));
    byteArray.AddRange((IEnumerable<byte>) FsmUtility.StringToByteArray(fsmRect.Name));
    return (ICollection<byte>) byteArray;
  }

  public static ICollection<byte> FsmQuaternionToByteArray(FsmQuaternion fsmQuaternion)
  {
    if (fsmQuaternion == null)
      fsmQuaternion = new FsmQuaternion();
    List<byte> byteArray = new List<byte>();
    byteArray.AddRange((IEnumerable<byte>) FsmUtility.QuaternionToByteArray(fsmQuaternion.Value));
    byteArray.AddRange((IEnumerable<byte>) FsmUtility.BitConverter.GetBytes(fsmQuaternion.UseVariable));
    byteArray.AddRange((IEnumerable<byte>) FsmUtility.StringToByteArray(fsmQuaternion.Name));
    return (ICollection<byte>) byteArray;
  }

  public static ICollection<byte> FsmColorToByteArray(FsmColor fsmColor)
  {
    if (fsmColor == null)
      fsmColor = new FsmColor();
    List<byte> byteArray = new List<byte>();
    byteArray.AddRange((IEnumerable<byte>) FsmUtility.ColorToByteArray(fsmColor.Value));
    byteArray.AddRange((IEnumerable<byte>) FsmUtility.BitConverter.GetBytes(fsmColor.UseVariable));
    byteArray.AddRange((IEnumerable<byte>) FsmUtility.StringToByteArray(fsmColor.Name));
    return (ICollection<byte>) byteArray;
  }

  public static ICollection<byte> ColorToByteArray(Color color)
  {
    List<byte> byteArray = new List<byte>();
    byteArray.AddRange((IEnumerable<byte>) FsmUtility.BitConverter.GetBytes(color.r));
    byteArray.AddRange((IEnumerable<byte>) FsmUtility.BitConverter.GetBytes(color.g));
    byteArray.AddRange((IEnumerable<byte>) FsmUtility.BitConverter.GetBytes(color.b));
    byteArray.AddRange((IEnumerable<byte>) FsmUtility.BitConverter.GetBytes(color.a));
    return (ICollection<byte>) byteArray;
  }

  public static ICollection<byte> Vector2ToByteArray(Vector2 vector2)
  {
    List<byte> byteArray = new List<byte>();
    byteArray.AddRange((IEnumerable<byte>) FsmUtility.BitConverter.GetBytes(vector2[0]));
    byteArray.AddRange((IEnumerable<byte>) FsmUtility.BitConverter.GetBytes(vector2[1]));
    return (ICollection<byte>) byteArray;
  }

  public static ICollection<byte> Vector3ToByteArray(Vector3 vector3)
  {
    List<byte> byteArray = new List<byte>();
    byteArray.AddRange((IEnumerable<byte>) FsmUtility.BitConverter.GetBytes(vector3[0]));
    byteArray.AddRange((IEnumerable<byte>) FsmUtility.BitConverter.GetBytes(vector3[1]));
    byteArray.AddRange((IEnumerable<byte>) FsmUtility.BitConverter.GetBytes(vector3[2]));
    return (ICollection<byte>) byteArray;
  }

  public static ICollection<byte> Vector4ToByteArray(Vector4 vector4)
  {
    List<byte> byteArray = new List<byte>();
    byteArray.AddRange((IEnumerable<byte>) FsmUtility.BitConverter.GetBytes(vector4[0]));
    byteArray.AddRange((IEnumerable<byte>) FsmUtility.BitConverter.GetBytes(vector4[1]));
    byteArray.AddRange((IEnumerable<byte>) FsmUtility.BitConverter.GetBytes(vector4[2]));
    byteArray.AddRange((IEnumerable<byte>) FsmUtility.BitConverter.GetBytes(vector4[3]));
    return (ICollection<byte>) byteArray;
  }

  public static ICollection<byte> RectToByteArray(Rect rect)
  {
    List<byte> byteArray = new List<byte>();
    byteArray.AddRange((IEnumerable<byte>) FsmUtility.BitConverter.GetBytes(rect.x));
    byteArray.AddRange((IEnumerable<byte>) FsmUtility.BitConverter.GetBytes(rect.y));
    byteArray.AddRange((IEnumerable<byte>) FsmUtility.BitConverter.GetBytes(rect.width));
    byteArray.AddRange((IEnumerable<byte>) FsmUtility.BitConverter.GetBytes(rect.height));
    return (ICollection<byte>) byteArray;
  }

  public static ICollection<byte> QuaternionToByteArray(Quaternion quaternion)
  {
    List<byte> byteArray = new List<byte>();
    byteArray.AddRange((IEnumerable<byte>) FsmUtility.BitConverter.GetBytes(quaternion.x));
    byteArray.AddRange((IEnumerable<byte>) FsmUtility.BitConverter.GetBytes(quaternion.y));
    byteArray.AddRange((IEnumerable<byte>) FsmUtility.BitConverter.GetBytes(quaternion.z));
    byteArray.AddRange((IEnumerable<byte>) FsmUtility.BitConverter.GetBytes(quaternion.w));
    return (ICollection<byte>) byteArray;
  }

  public static byte[] StringToByteArray(string str)
  {
    if (str == null)
      str = "";
    return FsmUtility.Encoding.GetBytes(str);
  }

  public static string ByteArrayToString(byte[] bytes)
  {
    return bytes.Length == 0 ? "" : FsmUtility.Encoding.GetString(bytes);
  }

  public static string ByteArrayToString(byte[] bytes, int startIndex, int count)
  {
    return count == 0 ? string.Empty : FsmUtility.Encoding.GetString(bytes, startIndex, count);
  }

  public static FsmEvent ByteArrayToFsmEvent(byte[] bytes, int startIndex, int size)
  {
    string eventName = FsmUtility.ByteArrayToString(bytes, startIndex, size);
    return !string.IsNullOrEmpty(eventName) ? FsmEvent.GetFsmEvent(eventName) : (FsmEvent) null;
  }

  public static FsmFloat ByteArrayToFsmFloat(
    Fsm fsm,
    byte[] bytes,
    int startIndex,
    int totalLength)
  {
    string varName = FsmUtility.Encoding.GetString(bytes, startIndex + 5, totalLength - 5);
    if (varName != string.Empty)
      return fsm.GetFsmFloat(varName);
    FsmFloat fsmFloat = new FsmFloat();
    fsmFloat.Value = FsmUtility.BitConverter.ToSingle(bytes, startIndex);
    fsmFloat.UseVariable = FsmUtility.BitConverter.ToBoolean(bytes, startIndex + 4);
    return fsmFloat;
  }

  public static FsmInt ByteArrayToFsmInt(Fsm fsm, byte[] bytes, int startIndex, int totalLength)
  {
    string varName = FsmUtility.Encoding.GetString(bytes, startIndex + 5, totalLength - 5);
    if (varName != string.Empty)
      return fsm.GetFsmInt(varName);
    FsmInt fsmInt = new FsmInt();
    fsmInt.Value = FsmUtility.BitConverter.ToInt32(bytes, startIndex);
    fsmInt.UseVariable = FsmUtility.BitConverter.ToBoolean(bytes, startIndex + 4);
    return fsmInt;
  }

  public static FsmBool ByteArrayToFsmBool(Fsm fsm, byte[] bytes, int startIndex, int totalLength)
  {
    string varName = FsmUtility.Encoding.GetString(bytes, startIndex + 2, totalLength - 2);
    if (varName != string.Empty)
      return fsm.GetFsmBool(varName);
    FsmBool fsmBool = new FsmBool();
    fsmBool.Value = FsmUtility.BitConverter.ToBoolean(bytes, startIndex);
    fsmBool.UseVariable = FsmUtility.BitConverter.ToBoolean(bytes, startIndex + 1);
    return fsmBool;
  }

  public static Color ByteArrayToColor(byte[] bytes, int startIndex)
  {
    double single1 = (double) FsmUtility.BitConverter.ToSingle(bytes, startIndex);
    float single2 = FsmUtility.BitConverter.ToSingle(bytes, startIndex + 4);
    float single3 = FsmUtility.BitConverter.ToSingle(bytes, startIndex + 8);
    float single4 = FsmUtility.BitConverter.ToSingle(bytes, startIndex + 12);
    double g = (double) single2;
    double b = (double) single3;
    double a = (double) single4;
    return new Color((float) single1, (float) g, (float) b, (float) a);
  }

  public static Vector2 ByteArrayToVector2(byte[] bytes, int startIndex)
  {
    return new Vector2(FsmUtility.BitConverter.ToSingle(bytes, startIndex), FsmUtility.BitConverter.ToSingle(bytes, startIndex + 4));
  }

  public static FsmVector2 ByteArrayToFsmVector2(
    Fsm fsm,
    byte[] bytes,
    int startIndex,
    int totalLength)
  {
    string varName = FsmUtility.Encoding.GetString(bytes, startIndex + 9, totalLength - 9);
    if (varName != string.Empty)
      return fsm.GetFsmVector2(varName);
    FsmVector2 fsmVector2 = new FsmVector2();
    fsmVector2.Value = FsmUtility.ByteArrayToVector2(bytes, startIndex);
    fsmVector2.UseVariable = FsmUtility.BitConverter.ToBoolean(bytes, startIndex + 8);
    return fsmVector2;
  }

  public static Vector3 ByteArrayToVector3(byte[] bytes, int startIndex)
  {
    double single1 = (double) FsmUtility.BitConverter.ToSingle(bytes, startIndex);
    float single2 = FsmUtility.BitConverter.ToSingle(bytes, startIndex + 4);
    float single3 = FsmUtility.BitConverter.ToSingle(bytes, startIndex + 8);
    double y = (double) single2;
    double z = (double) single3;
    return new Vector3((float) single1, (float) y, (float) z);
  }

  public static FsmVector3 ByteArrayToFsmVector3(
    Fsm fsm,
    byte[] bytes,
    int startIndex,
    int totalLength)
  {
    string varName = FsmUtility.Encoding.GetString(bytes, startIndex + 13, totalLength - 13);
    if (varName != string.Empty)
      return fsm.GetFsmVector3(varName);
    FsmVector3 fsmVector3 = new FsmVector3();
    fsmVector3.Value = FsmUtility.ByteArrayToVector3(bytes, startIndex);
    fsmVector3.UseVariable = FsmUtility.BitConverter.ToBoolean(bytes, startIndex + 12);
    return fsmVector3;
  }

  public static FsmRect ByteArrayToFsmRect(Fsm fsm, byte[] bytes, int startIndex, int totalLength)
  {
    string varName = FsmUtility.Encoding.GetString(bytes, startIndex + 17, totalLength - 17);
    if (varName != string.Empty)
      return fsm.GetFsmRect(varName);
    FsmRect fsmRect = new FsmRect();
    fsmRect.Value = FsmUtility.ByteArrayToRect(bytes, startIndex);
    fsmRect.UseVariable = FsmUtility.BitConverter.ToBoolean(bytes, startIndex + 16 /*0x10*/);
    return fsmRect;
  }

  public static FsmQuaternion ByteArrayToFsmQuaternion(
    Fsm fsm,
    byte[] bytes,
    int startIndex,
    int totalLength)
  {
    string varName = FsmUtility.Encoding.GetString(bytes, startIndex + 17, totalLength - 17);
    if (varName != string.Empty)
      return fsm.GetFsmQuaternion(varName);
    FsmQuaternion fsmQuaternion = new FsmQuaternion();
    fsmQuaternion.Value = FsmUtility.ByteArrayToQuaternion(bytes, startIndex);
    fsmQuaternion.UseVariable = FsmUtility.BitConverter.ToBoolean(bytes, startIndex + 16 /*0x10*/);
    return fsmQuaternion;
  }

  public static FsmColor ByteArrayToFsmColor(
    Fsm fsm,
    byte[] bytes,
    int startIndex,
    int totalLength)
  {
    string varName = FsmUtility.Encoding.GetString(bytes, startIndex + 17, totalLength - 17);
    if (varName != string.Empty)
      return fsm.GetFsmColor(varName);
    FsmColor fsmColor = new FsmColor();
    fsmColor.Value = FsmUtility.ByteArrayToColor(bytes, startIndex);
    fsmColor.UseVariable = FsmUtility.BitConverter.ToBoolean(bytes, startIndex + 16 /*0x10*/);
    return fsmColor;
  }

  public static Vector4 ByteArrayToVector4(byte[] bytes, int startIndex)
  {
    double single1 = (double) FsmUtility.BitConverter.ToSingle(bytes, startIndex);
    float single2 = FsmUtility.BitConverter.ToSingle(bytes, startIndex + 4);
    float single3 = FsmUtility.BitConverter.ToSingle(bytes, startIndex + 8);
    float single4 = FsmUtility.BitConverter.ToSingle(bytes, startIndex + 12);
    double y = (double) single2;
    double z = (double) single3;
    double w = (double) single4;
    return new Vector4((float) single1, (float) y, (float) z, (float) w);
  }

  public static Rect ByteArrayToRect(byte[] bytes, int startIndex)
  {
    double single1 = (double) FsmUtility.BitConverter.ToSingle(bytes, startIndex);
    float single2 = FsmUtility.BitConverter.ToSingle(bytes, startIndex + 4);
    float single3 = FsmUtility.BitConverter.ToSingle(bytes, startIndex + 8);
    float single4 = FsmUtility.BitConverter.ToSingle(bytes, startIndex + 12);
    double y = (double) single2;
    double width = (double) single3;
    double height = (double) single4;
    return new Rect((float) single1, (float) y, (float) width, (float) height);
  }

  public static Quaternion ByteArrayToQuaternion(byte[] bytes, int startIndex)
  {
    double single1 = (double) FsmUtility.BitConverter.ToSingle(bytes, startIndex);
    float single2 = FsmUtility.BitConverter.ToSingle(bytes, startIndex + 4);
    float single3 = FsmUtility.BitConverter.ToSingle(bytes, startIndex + 8);
    float single4 = FsmUtility.BitConverter.ToSingle(bytes, startIndex + 12);
    double y = (double) single2;
    double z = (double) single3;
    double w = (double) single4;
    return new Quaternion((float) single1, (float) y, (float) z, (float) w);
  }

  private static byte[] ReadToEnd(Stream stream)
  {
    long position = stream.Position;
    stream.Position = 0L;
    try
    {
      byte[] numArray = new byte[4096 /*0x1000*/];
      int length = 0;
      int num1;
      while ((num1 = stream.Read(numArray, length, numArray.Length - length)) > 0)
      {
        length += num1;
        if (length == numArray.Length)
        {
          int num2 = stream.ReadByte();
          if (num2 != -1)
          {
            byte[] dst = new byte[numArray.Length * 2];
            Buffer.BlockCopy((Array) numArray, 0, (Array) dst, 0, numArray.Length);
            Buffer.SetByte((Array) dst, length, (byte) num2);
            numArray = dst;
            ++length;
          }
        }
      }
      byte[] dst1 = numArray;
      if (numArray.Length != length)
      {
        dst1 = new byte[length];
        Buffer.BlockCopy((Array) numArray, 0, (Array) dst1, 0, length);
      }
      return dst1;
    }
    finally
    {
      stream.Position = position;
    }
  }

  public static string StripNamespace(string name)
  {
    return name == null ? "[missing name]" : name.Substring(name.LastIndexOf(".", StringComparison.Ordinal) + 1);
  }

  public static string GetPath(FsmState state)
  {
    return state == null ? "[missing state]" : $"{(state.Fsm != null ? $"{state.Fsm.OwnerDebugName}: {state.Fsm.Name}" : "[missing FSM]")}: {state.Name}: ";
  }

  public static string GetPath(FsmState state, FsmStateAction action)
  {
    return action == null ? FsmUtility.GetPath(state) + "[missing action] " : $"{FsmUtility.GetPath(state)}{action.GetType().Name}: ";
  }

  public static string GetPath(FsmState state, FsmStateAction action, string parameter)
  {
    return $"{FsmUtility.GetPath(state, action)}{parameter}: ";
  }

  public static string GetFullFsmLabel(Fsm fsm)
  {
    if (fsm == null)
      return "None (FSM)";
    if ((UnityEngine.Object) fsm.UsedInTemplate != (UnityEngine.Object) null)
      return "Template: " + fsm.UsedInTemplate.name;
    return (UnityEngine.Object) fsm.Owner == (UnityEngine.Object) null ? "FSM Missing Owner" : $"{fsm.OwnerName} : {FsmUtility.GetFsmLabel(fsm)}";
  }

  public static string GetFullFsmLabel(PlayMakerFSM fsm)
  {
    if ((UnityEngine.Object) fsm == (UnityEngine.Object) null)
      return "None (PlayMakerFSM)";
    return fsm.Fsm == null ? "None (Fsm)" : $"{fsm.gameObject.name} : {fsm.FsmName}";
  }

  public static string GetFsmLabel(Fsm fsm) => fsm != null ? fsm.Name : "None (Fsm)";

  public static UnityEngine.Object GetOwner(Fsm fsm)
  {
    if (fsm == null)
      return (UnityEngine.Object) null;
    return (bool) (UnityEngine.Object) fsm.UsedInTemplate ? (UnityEngine.Object) fsm.UsedInTemplate : (UnityEngine.Object) fsm.Owner;
  }

  public static string GetFullPath(Fsm fsm)
  {
    string fullPath = fsm.Name;
    if ((UnityEngine.Object) fsm.GameObject != (UnityEngine.Object) null)
    {
      fullPath = $"{fsm.GameObject.name}/{fullPath}";
      for (Transform parent = fsm.GameObject.transform.parent; (UnityEngine.Object) parent != (UnityEngine.Object) null; parent = parent.parent)
        fullPath = $"{parent.name}/{fullPath}";
    }
    return fullPath;
  }

  public static string GetFullPath(GameObject go, string seperator = "/")
  {
    if ((UnityEngine.Object) go == (UnityEngine.Object) null)
      return string.Empty;
    string fullPath = go.name + " ";
    for (Transform parent = go.transform.parent; (UnityEngine.Object) parent != (UnityEngine.Object) null; parent = parent.parent)
      fullPath = $"{parent.name} {seperator}{fullPath}";
    return fullPath;
  }

  public static class BitConverter
  {
    public static int ToInt32(byte[] value, int startIndex)
    {
      if (System.BitConverter.IsLittleEndian)
        return System.BitConverter.ToInt32(value, startIndex);
      Array.Reverse((Array) value, startIndex, 4);
      return System.BitConverter.ToInt32(value, startIndex);
    }

    public static float ToSingle(byte[] value, int startIndex)
    {
      if (System.BitConverter.IsLittleEndian)
        return System.BitConverter.ToSingle(value, startIndex);
      Array.Reverse((Array) value, startIndex, 4);
      return System.BitConverter.ToSingle(value, startIndex);
    }

    public static bool ToBoolean(byte[] value, int startIndex)
    {
      return System.BitConverter.ToBoolean(value, startIndex);
    }

    public static byte[] GetBytes(bool value)
    {
      if (System.BitConverter.IsLittleEndian)
        return System.BitConverter.GetBytes(value);
      byte[] bytes = System.BitConverter.GetBytes(value);
      Array.Reverse((Array) bytes);
      return bytes;
    }

    public static byte[] GetBytes(int value)
    {
      if (System.BitConverter.IsLittleEndian)
        return System.BitConverter.GetBytes(value);
      byte[] bytes = System.BitConverter.GetBytes(value);
      Array.Reverse((Array) bytes);
      return bytes;
    }

    public static byte[] GetBytes(float value)
    {
      if (System.BitConverter.IsLittleEndian)
        return System.BitConverter.GetBytes(value);
      byte[] bytes = System.BitConverter.GetBytes(value);
      Array.Reverse((Array) bytes);
      return bytes;
    }
  }
}
