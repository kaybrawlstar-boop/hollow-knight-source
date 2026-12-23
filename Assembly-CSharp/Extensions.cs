// Decompiled with JetBrains decompiler
// Type: Extensions
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
public static class Extensions
{
  public static Selectable GetFirstInteractable(this Selectable start)
  {
    if ((Object) start == (Object) null)
      return (Selectable) null;
    return start.interactable ? start : start.navigation.selectOnDown.GetFirstInteractable();
  }

  public static void PlayOnSource(
    this AudioClip self,
    AudioSource source,
    float pitchMin = 1f,
    float pitchMax = 1f)
  {
    if (!(bool) (Object) self || !(bool) (Object) source)
      return;
    source.pitch = Random.Range(pitchMin, pitchMax);
    source.PlayOneShot(self);
  }

  public static void SetActiveChildren(this GameObject self, bool value)
  {
    int childCount = self.transform.childCount;
    for (int index = 0; index < childCount; ++index)
      self.transform.GetChild(index).gameObject.SetActive(value);
  }

  public static void SetActiveWithChildren(this MeshRenderer self, bool value)
  {
    if (self.transform.childCount > 0)
    {
      foreach (Renderer componentsInChild in self.GetComponentsInChildren<MeshRenderer>())
        componentsInChild.enabled = value;
    }
    else
      self.enabled = value;
  }

  public static bool HasParameter(
    this Animator self,
    string paramName,
    AnimatorControllerParameterType? type = null)
  {
    foreach (AnimatorControllerParameter parameter in self.parameters)
    {
      if (parameter.name == paramName)
      {
        if (type.HasValue)
        {
          int type1 = (int) parameter.type;
          AnimatorControllerParameterType? nullable = type;
          int valueOrDefault = (int) nullable.GetValueOrDefault();
          if (!(type1 == valueOrDefault & nullable.HasValue))
            continue;
        }
        return true;
      }
    }
    return false;
  }

  public static IEnumerator PlayAnimWait(this tk2dSpriteAnimator self, string anim)
  {
    tk2dSpriteAnimationClip clipByName = self.GetClipByName(anim);
    self.Play(clipByName);
    yield return (object) new WaitForSeconds(clipByName.Duration);
    yield return (object) new WaitForEndOfFrame();
  }

  public static float PlayAnimGetTime(this tk2dSpriteAnimator self, string anim)
  {
    tk2dSpriteAnimationClip clipByName = self.GetClipByName(anim);
    self.Play(clipByName);
    return clipByName.Duration;
  }

  public static Vector3 MultiplyElements(this Vector3 self, Vector3 other)
  {
    Vector3 vector3 = self;
    vector3.x *= other.x;
    vector3.y *= other.y;
    vector3.z *= other.z;
    return vector3;
  }

  public static Vector2 MultiplyElements(this Vector2 self, Vector2 other)
  {
    Vector2 vector2 = self;
    vector2.x *= other.x;
    vector2.y *= other.y;
    return vector2;
  }

  public static void SetPositionX(this Transform t, float newX)
  {
    t.position = new Vector3(newX, t.position.y, t.position.z);
  }

  public static void SetPositionY(this Transform t, float newY)
  {
    t.position = new Vector3(t.position.x, newY, t.position.z);
  }

  public static void SetPositionZ(this Transform t, float newZ)
  {
    t.position = new Vector3(t.position.x, t.position.y, newZ);
  }

  public static void SetPosition2D(this Transform t, float x, float y)
  {
    t.position = new Vector3(x, y, t.position.z);
  }

  public static void SetPosition2D(this Transform t, Vector2 position)
  {
    t.position = new Vector3(position.x, position.y, t.position.z);
  }

  public static void SetPosition3D(this Transform t, float x, float y, float z)
  {
    t.position = new Vector3(x, y, z);
  }

  public static void SetScaleX(this Transform t, float newXScale)
  {
    t.localScale = new Vector3(newXScale, t.localScale.y, t.localScale.z);
  }

  public static void SetScaleY(this Transform t, float newYScale)
  {
    t.localScale = new Vector3(t.localScale.x, newYScale, t.localScale.z);
  }

  public static void SetScaleZ(this Transform t, float newZScale)
  {
    t.localScale = new Vector3(t.localScale.x, t.localScale.y, newZScale);
  }

  public static void SetRotationZ(this Transform t, float newZRotation)
  {
    t.localEulerAngles = new Vector3(t.localEulerAngles.x, t.localEulerAngles.y, newZRotation);
  }

  public static void SetScaleMatching(this Transform t, float newScale)
  {
    t.localScale = new Vector3(newScale, newScale, newScale);
  }

  public static float GetPositionX(this Transform t) => t.position.x;

  public static float GetPositionY(this Transform t) => t.position.y;

  public static float GetPositionZ(this Transform t) => t.position.z;

  public static float GetScaleX(this Transform t) => t.localScale.x;

  public static float GetScaleY(this Transform t) => t.localScale.y;

  public static float GetScaleZ(this Transform t) => t.localScale.z;

  public static float GetRotation2D(this Transform t) => t.localEulerAngles.z;

  public static void SetRotation2D(this Transform t, float rotation)
  {
    Vector3 eulerAngles = t.eulerAngles with
    {
      z = rotation
    };
    t.eulerAngles = eulerAngles;
  }

  public static bool IsAny(this string value, params string[] others)
  {
    foreach (string other in others)
    {
      if (value == other)
        return true;
    }
    return false;
  }
}
