// Decompiled with JetBrains decompiler
// Type: tk2dUtil
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public static class tk2dUtil
{
  private static string label = "";
  private static bool undoEnabled = false;

  public static bool UndoEnabled
  {
    get => tk2dUtil.undoEnabled;
    set => tk2dUtil.undoEnabled = value;
  }

  public static void BeginGroup(string name)
  {
    tk2dUtil.undoEnabled = true;
    tk2dUtil.label = name;
  }

  public static void EndGroup() => tk2dUtil.label = "";

  public static void DestroyImmediate(Object obj)
  {
    if (obj == (Object) null)
      return;
    Object.DestroyImmediate(obj);
  }

  public static GameObject CreateGameObject(string name) => new GameObject(name);

  public static Mesh CreateMesh()
  {
    Mesh mesh = new Mesh();
    mesh.MarkDynamic();
    return mesh;
  }

  public static T AddComponent<T>(GameObject go) where T : Component => go.AddComponent<T>();

  public static void SetActive(GameObject go, bool active)
  {
    if (active == go.activeSelf)
      return;
    go.SetActive(active);
  }

  public static void SetTransformParent(Transform t, Transform parent) => t.parent = parent;

  public static void SetDirty(Object @object)
  {
  }
}
