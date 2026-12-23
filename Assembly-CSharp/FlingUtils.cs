// Decompiled with JetBrains decompiler
// Type: FlingUtils
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;

#nullable disable
public static class FlingUtils
{
  public static GameObject[] SpawnAndFling(
    FlingUtils.Config config,
    Transform spawnPoint,
    Vector3 positionOffset)
  {
    if ((UnityEngine.Object) config.Prefab == (UnityEngine.Object) null)
      return (GameObject[]) null;
    int length = UnityEngine.Random.Range(config.AmountMin, config.AmountMax + 1);
    Vector3 vector3 = (UnityEngine.Object) spawnPoint != (UnityEngine.Object) null ? spawnPoint.TransformPoint(positionOffset) : positionOffset;
    GameObject[] gameObjectArray = new GameObject[length];
    for (int index = 0; index < length; ++index)
    {
      Vector3 position = vector3 + new Vector3(UnityEngine.Random.Range(-config.OriginVariationX, config.OriginVariationX), UnityEngine.Random.Range(-config.OriginVariationY, config.OriginVariationY), 0.0f);
      GameObject gameObject = config.Prefab.Spawn(position);
      Rigidbody2D component = gameObject.GetComponent<Rigidbody2D>();
      if ((UnityEngine.Object) component != (UnityEngine.Object) null)
      {
        float num1 = UnityEngine.Random.Range(config.SpeedMin, config.SpeedMax);
        float num2 = UnityEngine.Random.Range(config.AngleMin, config.AngleMax);
        component.velocity = new Vector2(Mathf.Cos(num2 * ((float) Math.PI / 180f)), Mathf.Sin(num2 * ((float) Math.PI / 180f))) * num1;
      }
      gameObjectArray[index] = gameObject;
    }
    return gameObjectArray;
  }

  public static void FlingChildren(
    FlingUtils.ChildrenConfig config,
    Transform spawnPoint,
    Vector3 positionOffset)
  {
    if ((UnityEngine.Object) config.Parent == (UnityEngine.Object) null)
      return;
    Vector3 vector3_1 = (UnityEngine.Object) spawnPoint != (UnityEngine.Object) null ? spawnPoint.TransformPoint(positionOffset) : positionOffset;
    int num1 = config.AmountMax > 0 ? UnityEngine.Random.Range(config.AmountMin, config.AmountMax) : config.Parent.transform.childCount;
    for (int index = 0; index < num1; ++index)
    {
      Transform child = config.Parent.transform.GetChild(index);
      child.gameObject.SetActive(true);
      Vector3 vector3_2 = vector3_1 + new Vector3(UnityEngine.Random.Range(-config.OriginVariationX, config.OriginVariationX), UnityEngine.Random.Range(-config.OriginVariationY, config.OriginVariationY), 0.0f);
      Rigidbody2D component = child.GetComponent<Rigidbody2D>();
      if ((UnityEngine.Object) component != (UnityEngine.Object) null)
      {
        float num2 = UnityEngine.Random.Range(config.SpeedMin, config.SpeedMax);
        float num3 = UnityEngine.Random.Range(config.AngleMin, config.AngleMax);
        component.velocity = new Vector2(Mathf.Cos(num3 * ((float) Math.PI / 180f)), Mathf.Sin(num3 * ((float) Math.PI / 180f))) * num2;
      }
    }
  }

  public static void FlingObject(
    FlingUtils.SelfConfig config,
    Transform spawnPoint,
    Vector3 positionOffset)
  {
    if ((UnityEngine.Object) config.Object == (UnityEngine.Object) null)
      return;
    if ((UnityEngine.Object) spawnPoint != (UnityEngine.Object) null)
      spawnPoint.TransformPoint(positionOffset);
    Rigidbody2D component = config.Object.GetComponent<Rigidbody2D>();
    if (!((UnityEngine.Object) component != (UnityEngine.Object) null))
      return;
    float num1 = UnityEngine.Random.Range(config.SpeedMin, config.SpeedMax);
    float num2 = UnityEngine.Random.Range(config.AngleMin, config.AngleMax);
    component.velocity = new Vector2(Mathf.Cos(num2 * ((float) Math.PI / 180f)), Mathf.Sin(num2 * ((float) Math.PI / 180f))) * num1;
  }

  [Serializable]
  public struct Config
  {
    public GameObject Prefab;
    public float SpeedMin;
    public float SpeedMax;
    public float AngleMin;
    public float AngleMax;
    public float OriginVariationX;
    public float OriginVariationY;
    public int AmountMin;
    public int AmountMax;
  }

  public struct ChildrenConfig
  {
    public GameObject Parent;
    public int AmountMin;
    public int AmountMax;
    public float SpeedMin;
    public float SpeedMax;
    public float AngleMin;
    public float AngleMax;
    public float OriginVariationX;
    public float OriginVariationY;
  }

  public struct SelfConfig
  {
    public GameObject Object;
    public float SpeedMin;
    public float SpeedMax;
    public float AngleMin;
    public float AngleMax;
  }
}
