// Decompiled with JetBrains decompiler
// Type: tk2dSpriteAttachPoint
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
[ExecuteInEditMode]
[AddComponentMenu("2D Toolkit/Sprite/tk2dSpriteAttachPoint")]
public class tk2dSpriteAttachPoint : MonoBehaviour
{
  private tk2dBaseSprite sprite;
  public List<Transform> attachPoints = new List<Transform>();
  private static bool[] attachPointUpdated = new bool[32 /*0x20*/];
  public bool deactivateUnusedAttachPoints;
  private Dictionary<Transform, string> cachedInstanceNames = new Dictionary<Transform, string>();

  private void Awake()
  {
    if (!((UnityEngine.Object) this.sprite == (UnityEngine.Object) null))
      return;
    this.sprite = this.GetComponent<tk2dBaseSprite>();
    if (!((UnityEngine.Object) this.sprite != (UnityEngine.Object) null))
      return;
    this.HandleSpriteChanged(this.sprite);
  }

  private void OnEnable()
  {
    if (!((UnityEngine.Object) this.sprite != (UnityEngine.Object) null))
      return;
    this.sprite.SpriteChanged += new Action<tk2dBaseSprite>(this.HandleSpriteChanged);
  }

  private void OnDisable()
  {
    if (!((UnityEngine.Object) this.sprite != (UnityEngine.Object) null))
      return;
    this.sprite.SpriteChanged -= new Action<tk2dBaseSprite>(this.HandleSpriteChanged);
  }

  private void UpdateAttachPointTransform(tk2dSpriteDefinition.AttachPoint attachPoint, Transform t)
  {
    t.localPosition = Vector3.Scale(attachPoint.position, this.sprite.scale);
    t.localScale = this.sprite.scale;
    float num = Mathf.Sign(this.sprite.scale.x) * Mathf.Sign(this.sprite.scale.y);
    t.localEulerAngles = new Vector3(0.0f, 0.0f, attachPoint.angle * num);
  }

  private string GetInstanceName(Transform t)
  {
    string instanceName = "";
    if (this.cachedInstanceNames.TryGetValue(t, out instanceName))
      return instanceName;
    this.cachedInstanceNames[t] = t.name;
    return t.name;
  }

  private void HandleSpriteChanged(tk2dBaseSprite spr)
  {
    tk2dSpriteDefinition currentSprite = spr.CurrentSprite;
    int length = Mathf.Max(currentSprite.attachPoints.Length, this.attachPoints.Count);
    if (length > tk2dSpriteAttachPoint.attachPointUpdated.Length)
      tk2dSpriteAttachPoint.attachPointUpdated = new bool[length];
    foreach (tk2dSpriteDefinition.AttachPoint attachPoint1 in currentSprite.attachPoints)
    {
      bool flag = false;
      int index1 = 0;
      for (int index2 = 0; index2 < this.attachPoints.Count; ++index2)
      {
        Transform attachPoint2 = this.attachPoints[index2];
        if ((UnityEngine.Object) attachPoint2 != (UnityEngine.Object) null && this.GetInstanceName(attachPoint2) == attachPoint1.name)
        {
          tk2dSpriteAttachPoint.attachPointUpdated[index1] = true;
          this.UpdateAttachPointTransform(attachPoint1, attachPoint2);
          flag = true;
        }
        ++index1;
      }
      if (!flag)
      {
        Transform transform = new GameObject(attachPoint1.name).transform;
        transform.parent = this.transform;
        this.UpdateAttachPointTransform(attachPoint1, transform);
        tk2dSpriteAttachPoint.attachPointUpdated[this.attachPoints.Count] = true;
        this.attachPoints.Add(transform);
      }
    }
    if (!this.deactivateUnusedAttachPoints)
      return;
    for (int index = 0; index < this.attachPoints.Count; ++index)
    {
      if ((UnityEngine.Object) this.attachPoints[index] != (UnityEngine.Object) null)
      {
        GameObject gameObject = this.attachPoints[index].gameObject;
        if (tk2dSpriteAttachPoint.attachPointUpdated[index] && !gameObject.activeSelf)
          gameObject.SetActive(true);
        else if (!tk2dSpriteAttachPoint.attachPointUpdated[index] && gameObject.activeSelf)
          gameObject.SetActive(false);
      }
      tk2dSpriteAttachPoint.attachPointUpdated[index] = false;
    }
  }
}
