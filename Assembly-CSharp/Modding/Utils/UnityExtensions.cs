// Decompiled with JetBrains decompiler
// Type: Modding.Utils.UnityExtensions
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

#nullable disable
namespace Modding.Utils;

/// <summary>
/// Class containing extensions used by the Modding API for interacting with Unity types.
/// </summary>
public static class UnityExtensions
{
  /// <summary>
  /// Get the component of type T attached to GameObject go. If go does not have such a component, add
  /// that component (and return it).
  /// </summary>
  public static T GetOrAddComponent<T>(this GameObject go) where T : Component
  {
    T orAddComponent = go.GetComponent<T>();
    if ((UnityEngine.Object) orAddComponent == (UnityEngine.Object) null)
      orAddComponent = go.AddComponent<T>();
    return orAddComponent;
  }

  /// <summary>
  /// Find a game object by name in the scene. The object's name must be given in the hierarchy.
  /// </summary>
  /// <param name="scene">The scene to search.</param>
  /// <param name="objName">The name of the object in the hierarchy, with '/' separating parent GameObjects from child GameObjects.</param>
  /// <returns>The GameObject if found; null if not.</returns>
  /// <exception cref="T:System.ArgumentException">Thrown if the path to the game object is invalid.</exception>
  public static GameObject FindGameObject(this Scene scene, string objName)
  {
    return UnityExtensions.GetGameObjectFromArray(scene.GetRootGameObjects(), objName);
  }

  internal static GameObject GetGameObjectFromArray(GameObject[] objects, string objName)
  {
    string n = (string) null;
    int length = objName.IndexOf('/');
    string rootName;
    switch (length)
    {
      case -1:
        rootName = objName;
        break;
      case 0:
        throw new ArgumentException("Invalid GameObject path");
      default:
        if (length != objName.Length - 1)
        {
          rootName = objName.Substring(0, length);
          n = objName.Substring(length + 1);
          break;
        }
        goto case 0;
    }
    GameObject gameObjectFromArray = ((IEnumerable<GameObject>) objects).FirstOrDefault<GameObject>((Func<GameObject, bool>) (o => o.name == rootName));
    if ((UnityEngine.Object) gameObjectFromArray == (UnityEngine.Object) null)
      return (GameObject) null;
    if (n == null)
      return gameObjectFromArray;
    Transform transform = gameObjectFromArray.transform.Find(n);
    return !((UnityEngine.Object) transform == (UnityEngine.Object) null) ? transform.gameObject : (GameObject) null;
  }
}
