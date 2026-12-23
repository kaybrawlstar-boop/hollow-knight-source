// Decompiled with JetBrains decompiler
// Type: LookAnimNPC
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class LookAnimNPC : MonoBehaviour
{
  public string leftAnim;
  public string rightAnim;
  public bool defaultLeft = true;
  public float centreOffset;
  [Tooltip("Limit's behaviour if further than this from the hero's Z. Leave 0 for no limit.")]
  public float limitZ;
  public TriggerEnterEvent enterDetector;
  public TriggerEnterEvent exitDetector;
  private Transform target;
  private LookAnimNPC.AnimState state;
  private float turnFinishTime;
  private bool isTurning;
  private tk2dSpriteAnimator anim;

  private void Awake()
  {
    this.anim = this.GetComponent<tk2dSpriteAnimator>();
    if ((bool) (Object) this.anim)
      return;
    Debug.LogError((object) $"LookAnimNPC on {this.gameObject.name} could not find a tk2dSpriteAnimator!", (Object) this);
  }

  private void Start()
  {
    if ((double) this.limitZ > 0.0 && (double) Mathf.Abs(this.transform.position.z - 0.004f) > (double) this.limitZ)
    {
      Object.Destroy((Object) this);
    }
    else
    {
      this.state = this.defaultLeft ? LookAnimNPC.AnimState.Left : LookAnimNPC.AnimState.Right;
      if ((bool) (Object) this.anim)
      {
        tk2dSpriteAnimationClip clipByName = this.anim.GetClipByName(this.defaultLeft ? this.leftAnim : this.rightAnim);
        this.anim.PlayFromFrame(clipByName, clipByName.frames.Length - 1);
      }
      if ((bool) (Object) this.enterDetector)
        this.enterDetector.OnTriggerEntered += (TriggerEnterEvent.CollisionEvent) ((collider, sender) => this.target = collider.transform);
      if (!(bool) (Object) this.exitDetector)
        return;
      this.exitDetector.OnTriggerExited += (TriggerEnterEvent.CollisionEvent) ((collider, sender) => this.target = (Transform) null);
    }
  }

  private void OnDrawGizmosSelected()
  {
    Gizmos.DrawWireSphere(this.transform.position + new Vector3(this.centreOffset, 0.0f, 0.0f), 0.25f);
  }

  private void Update()
  {
    if (!(bool) (Object) this.anim)
      return;
    if (!this.isTurning)
    {
      bool flag = (bool) (Object) this.target ? ((double) this.target.transform.position.x - ((double) this.transform.position.x + (double) this.centreOffset)) * (double) this.transform.localScale.x < 0.0 : this.defaultLeft;
      switch (this.state)
      {
        case LookAnimNPC.AnimState.Left:
          if (!flag)
          {
            float time = this.anim.PlayAnimGetTime(this.rightAnim);
            this.state = LookAnimNPC.AnimState.TurningRight;
            this.isTurning = true;
            this.turnFinishTime = Time.time + time;
            break;
          }
          break;
        case LookAnimNPC.AnimState.Right:
          if (flag)
          {
            float time = this.anim.PlayAnimGetTime(this.leftAnim);
            this.state = LookAnimNPC.AnimState.TurningLeft;
            this.isTurning = true;
            this.turnFinishTime = Time.time + time;
            break;
          }
          break;
      }
    }
    if (!this.isTurning || (double) Time.time < (double) this.turnFinishTime)
      return;
    this.isTurning = false;
    switch (this.state)
    {
      case LookAnimNPC.AnimState.TurningLeft:
        this.state = LookAnimNPC.AnimState.Left;
        break;
      case LookAnimNPC.AnimState.TurningRight:
        this.state = LookAnimNPC.AnimState.Right;
        break;
    }
  }

  private enum AnimState
  {
    Left,
    TurningLeft,
    Right,
    TurningRight,
  }
}
