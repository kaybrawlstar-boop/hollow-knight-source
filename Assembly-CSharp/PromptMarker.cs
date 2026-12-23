// Decompiled with JetBrains decompiler
// Type: PromptMarker
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections;
using UnityEngine;

#nullable disable
public class PromptMarker : MonoBehaviour
{
  public GameObject labels;
  private FadeGroup fadeGroup;
  private tk2dSpriteAnimator anim;
  private GameObject owner;
  private bool isVisible;

  private void Awake()
  {
    this.anim = this.GetComponent<tk2dSpriteAnimator>();
    if (!(bool) (UnityEngine.Object) this.labels)
      return;
    this.fadeGroup = this.labels.GetComponent<FadeGroup>();
  }

  private void Start()
  {
    if (!(bool) (UnityEngine.Object) GameManager.instance)
      return;
    GameManager.instance.UnloadingLevel += new GameManager.UnloadLevel(this.RecycleOnLevelLoad);
  }

  private void OnDestroy()
  {
    if (!(bool) (UnityEngine.Object) GameManager.instance)
      return;
    GameManager.instance.UnloadingLevel -= new GameManager.UnloadLevel(this.RecycleOnLevelLoad);
  }

  private void RecycleOnLevelLoad()
  {
    if (!this.gameObject.activeSelf)
      return;
    this.gameObject.Recycle();
  }

  private void OnEnable() => this.anim.Play("Blank");

  private void Update()
  {
    if (!this.isVisible || (bool) (UnityEngine.Object) this.owner && this.owner.activeInHierarchy)
      return;
    this.Hide();
  }

  public void SetLabel(string labelName)
  {
    if (!(bool) (UnityEngine.Object) this.labels)
      return;
    IEnumerator enumerator = (IEnumerator) this.labels.transform.GetEnumerator();
    try
    {
      while (enumerator.MoveNext())
      {
        Transform current = (Transform) enumerator.Current;
        current.gameObject.SetActive(current.name == labelName);
      }
    }
    finally
    {
      if (enumerator is IDisposable disposable)
        disposable.Dispose();
    }
  }

  public void Show()
  {
    this.anim.Play("Up");
    this.transform.SetPositionZ(0.0f);
    this.fadeGroup.FadeUp();
    this.isVisible = true;
  }

  public void Hide()
  {
    this.anim.Play("Down");
    this.fadeGroup.FadeDown();
    this.owner = (GameObject) null;
    this.StartCoroutine((IEnumerator) this.RecycleDelayed(this.fadeGroup.fadeOutTime));
    this.isVisible = false;
  }

  private IEnumerator RecycleDelayed(float delay)
  {
    yield return (object) new WaitForSeconds(delay);
    this.gameObject.Recycle();
  }

  public void SetOwner(GameObject obj) => this.owner = obj;
}
