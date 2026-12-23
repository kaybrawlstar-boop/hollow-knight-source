// Decompiled with JetBrains decompiler
// Type: PlayFromRandomFrameMecanim
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using UnityEngine;

#nullable disable
[RequireComponent(typeof (Animator))]
public class PlayFromRandomFrameMecanim : MonoBehaviour
{
  private Animator animator;
  [Tooltip("The name of the Animator state to play randomly.")]
  public string stateToPlay;
  public bool onEnable;

  private void Awake() => this.animator = this.GetComponent<Animator>();

  private void Start()
  {
    if (this.onEnable)
      return;
    this.DoPlay();
  }

  private void OnEnable()
  {
    if (!this.onEnable)
      return;
    this.DoPlay();
  }

  private void DoPlay()
  {
    if (!string.IsNullOrEmpty(this.stateToPlay))
      this.StartCoroutine((IEnumerator) this.DelayStart());
    else
      Debug.LogError((object) ("PlayFromRandomFrameMecanim: No state name specified to play." + this.gameObject.name));
  }

  private IEnumerator DelayStart()
  {
    yield return (object) null;
    this.animator.Play(this.stateToPlay, 0, Random.Range(0.0f, 1f));
  }
}
