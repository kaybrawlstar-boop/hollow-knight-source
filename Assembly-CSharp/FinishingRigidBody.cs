// Decompiled with JetBrains decompiler
// Type: FinishingRigidBody
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
[RequireComponent(typeof (Rigidbody2D))]
public class FinishingRigidBody : MonoBehaviour
{
  [SerializeField]
  private float waitDuration;
  [SerializeField]
  private float shrinkDuration;
  [SerializeField]
  private FinishingRigidBody.Conclusions conclusion;
  [SerializeField]
  private bool persistOffScreen;
  private Renderer rend;
  private Rigidbody2D body;
  private FinishingRigidBody.States state;
  private Vector3 shrinkStartScale;
  private float timer;
  private int framesEnabled;

  protected void Reset()
  {
    this.waitDuration = 8f;
    this.shrinkDuration = 1f;
    this.conclusion = FinishingRigidBody.Conclusions.Disable;
  }

  protected void Awake()
  {
    this.rend = this.GetComponent<Renderer>();
    this.body = this.GetComponent<Rigidbody2D>();
  }

  protected void OnEnable()
  {
    this.state = FinishingRigidBody.States.Ready;
    this.timer = 0.0f;
    this.framesEnabled = 0;
  }

  protected void Update()
  {
    if (this.state == FinishingRigidBody.States.Ready && !this.body.IsAwake())
    {
      this.timer += Time.deltaTime;
      if ((double) this.timer > (double) this.waitDuration)
      {
        this.timer = 0.0f;
        this.state = FinishingRigidBody.States.Shrinking;
        this.shrinkStartScale = this.transform.localScale;
      }
    }
    if (this.state == FinishingRigidBody.States.Shrinking)
    {
      this.timer += Time.deltaTime;
      if ((double) this.timer > (double) this.shrinkDuration)
      {
        this.Conclude();
        return;
      }
      this.transform.localScale = (1f - Mathf.Clamp01(this.timer / this.shrinkDuration)) * this.shrinkStartScale;
    }
    if (!this.persistOffScreen && (Object) this.rend != (Object) null && !this.rend.isVisible && this.framesEnabled > 10)
      this.Conclude();
    else
      ++this.framesEnabled;
  }

  private void Conclude()
  {
    if (this.state == FinishingRigidBody.States.Shrinking)
      this.transform.localScale = this.shrinkStartScale;
    this.state = FinishingRigidBody.States.Concluded;
    if (this.conclusion == FinishingRigidBody.Conclusions.Disable)
      this.gameObject.SetActive(false);
    else if (this.conclusion == FinishingRigidBody.Conclusions.Recycle)
    {
      this.gameObject.Recycle();
    }
    else
    {
      if (this.conclusion != FinishingRigidBody.Conclusions.Destroy)
        return;
      Object.Destroy((Object) this.gameObject);
    }
  }

  private enum Conclusions
  {
    Disable,
    Recycle,
    Destroy,
  }

  private enum States
  {
    Ready,
    Concluded,
    Shrinking,
  }
}
