// Decompiled with JetBrains decompiler
// Type: PushableRubble
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
[RequireComponent(typeof (Rigidbody2D))]
public class PushableRubble : MonoBehaviour
{
  private Rigidbody2D body;

  protected void Awake() => this.body = this.GetComponent<Rigidbody2D>();

  protected void OnTriggerEnter2D(Collider2D collider) => this.Push();

  private void Push()
  {
    this.body.AddForce(new Vector2((float) Random.Range(-100, 100), (float) Random.Range(0, 40)), ForceMode2D.Force);
    this.body.AddTorque((float) Random.Range(-50, 50), ForceMode2D.Force);
  }

  public void EndRubble() => this.Invoke("EndRubbleContinuation", 5f);

  private void EndRubbleContinuation()
  {
    this.body.isKinematic = true;
    this.body.velocity = Vector2.zero;
    Collider2D component = this.GetComponent<Collider2D>();
    if (!((Object) component != (Object) null))
      return;
    component.enabled = false;
  }
}
