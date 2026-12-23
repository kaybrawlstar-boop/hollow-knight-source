// Decompiled with JetBrains decompiler
// Type: DebrisPiece
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
[RequireComponent(typeof (Rigidbody2D))]
public class DebrisPiece : MonoBehaviour
{
  [SerializeField]
  private bool resetOnDisable;
  private bool didLaunch;
  private bool didSpin;
  [Header("'set_z' Functionality")]
  [SerializeField]
  private bool forceZ;
  [SerializeField]
  private float forcedZ;
  [Header("'spin_self' Functionality")]
  [SerializeField]
  private bool randomStartRotation;
  [SerializeField]
  private float zRandomRadius;
  [SerializeField]
  private float spinFactor;
  private Rigidbody2D body;

  protected void Reset()
  {
    this.resetOnDisable = true;
    this.forceZ = true;
    this.forcedZ = 0.015f;
    this.randomStartRotation = false;
    this.zRandomRadius = 0.000999f;
    this.spinFactor = 10f;
  }

  protected void Awake()
  {
    this.body = this.GetComponent<Rigidbody2D>();
    if (!((Object) this.body == (Object) null))
      return;
    Debug.LogErrorFormat((Object) this, "Missing Rigidbody2D on {0}", (object) this.name);
  }

  protected void OnEnable()
  {
    if (this.didLaunch)
      return;
    this.Launch();
  }

  protected void OnDisable()
  {
    if (!this.resetOnDisable)
      return;
    this.didLaunch = false;
    this.didSpin = false;
  }

  private void Launch()
  {
    this.didLaunch = true;
    if (this.forceZ)
      this.transform.position = this.transform.position with
      {
        z = this.forcedZ
      };
    if (!this.randomStartRotation)
      return;
    this.transform.localEulerAngles = this.transform.localEulerAngles with
    {
      z = Random.Range(0.0f, 360f)
    };
  }

  protected void FixedUpdate()
  {
    if (this.didSpin)
      return;
    this.Spin();
  }

  private void Spin()
  {
    this.didSpin = true;
    if ((double) this.spinFactor == 0.0)
      return;
    if ((double) this.zRandomRadius != 0.0)
    {
      Vector3 position = this.transform.position;
      position.z += Random.Range(-this.zRandomRadius, this.zRandomRadius);
      this.transform.position = position;
    }
    this.body.AddTorque(-this.body.velocity.x * this.spinFactor);
  }
}
