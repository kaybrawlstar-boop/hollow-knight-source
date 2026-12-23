// Decompiled with JetBrains decompiler
// Type: StopAnimatorsAtPoint
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
[RequireComponent(typeof (Animator))]
public class StopAnimatorsAtPoint : MonoBehaviour
{
  public EventRegister stopEvent;
  public EventRegister stopInstantEvent;
  private bool canStop;
  private bool shouldStop;
  public float stopInstantHeight = 1.75f;
  private Animator animator;

  private void Awake() => this.animator = this.GetComponent<Animator>();

  private void Start()
  {
    if ((bool) (Object) this.stopEvent)
      this.stopEvent.OnReceivedEvent += (EventRegister.RegisteredEvent) (() =>
      {
        this.shouldStop = true;
        this.animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
      });
    if (!(bool) (Object) this.stopInstantEvent)
      return;
    this.stopInstantEvent.OnReceivedEvent += (EventRegister.RegisteredEvent) (() =>
    {
      this.animator.enabled = false;
      this.transform.localPosition = this.transform.localPosition with
      {
        y = this.stopInstantHeight
      };
    });
  }

  public void SetCanStop() => this.canStop = true;

  public void SetCannotStop() => this.canStop = false;

  private void Update()
  {
    if (!this.shouldStop || !this.canStop || !this.animator.enabled)
      return;
    this.animator.enabled = false;
    this.canStop = false;
    this.shouldStop = false;
  }
}
