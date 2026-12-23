// Decompiled with JetBrains decompiler
// Type: TinkEffect
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class TinkEffect : MonoBehaviour
{
  public GameObject blockEffect;
  public bool useNailPosition;
  public bool sendFSMEvent;
  public string FSMEvent;
  public PlayMakerFSM fsm;
  public bool sendDirectionalFSMEvents;
  private BoxCollider2D boxCollider;
  private bool hasBoxCollider;
  private HeroController heroController;
  private GameCameras gameCam;
  private Vector2 centre;
  private float halfWidth;
  private float halfHeight;
  private const float repeatDelay = 0.25f;
  private float nextTinkTime;

  private void Awake() => this.boxCollider = this.gameObject.GetComponent<BoxCollider2D>();

  private void Start() => this.gameCam = GameCameras.instance;

  private void OnTriggerEnter2D(Collider2D collision)
  {
    if (!(collision.tag == "Nail Attack") || (double) Time.time < (double) this.nextTinkTime)
      return;
    this.nextTinkTime = Time.time + 0.25f;
    PlayMakerFSM fsmOnGameObject = PlayMakerFSM.FindFsmOnGameObject(collision.gameObject, "damages_enemy");
    double degrees = (Object) fsmOnGameObject != (Object) null ? (double) fsmOnGameObject.FsmVariables.FindFsmFloat("direction").Value : 0.0;
    if ((bool) (Object) this.gameCam)
      this.gameCam.cameraShakeFSM.SendEvent("EnemyKillShake");
    Vector3 position1 = new Vector3(0.0f, 0.0f, 0.0f);
    Vector3 euler = new Vector3(0.0f, 0.0f, 0.0f);
    Vector3 position2 = HeroController.instance.transform.position;
    Vector3 position3 = collision.gameObject.transform.position;
    bool flag = (Object) this.boxCollider != (Object) null;
    if (this.useNailPosition)
      flag = false;
    Vector2 vector2 = Vector2.zero;
    float num1 = 0.0f;
    float num2 = 0.0f;
    if (flag)
    {
      vector2 = (Vector2) this.transform.TransformPoint((Vector3) this.boxCollider.offset);
      num1 = this.boxCollider.bounds.size.x * 0.5f;
      num2 = this.boxCollider.bounds.size.y * 0.5f;
    }
    switch (DirectionUtils.GetCardinalDirection((float) degrees))
    {
      case 0:
        HeroController.instance.RecoilLeft();
        if (this.sendDirectionalFSMEvents)
          this.fsm.SendEvent("TINK RIGHT");
        position1 = !flag ? new Vector3(position2.x + 2f, position2.y, 1f / 500f) : new Vector3(vector2.x - num1, position3.y, 1f / 500f);
        break;
      case 1:
        HeroController.instance.RecoilDown();
        if (this.sendDirectionalFSMEvents)
          this.fsm.SendEvent("TINK UP");
        position1 = !flag ? new Vector3(position2.x, position2.y + 2f, 1f / 500f) : new Vector3(position3.x, Mathf.Max(vector2.y - num2, position3.y), 1f / 500f);
        euler = new Vector3(0.0f, 0.0f, 90f);
        break;
      case 2:
        HeroController.instance.RecoilRight();
        if (this.sendDirectionalFSMEvents)
          this.fsm.SendEvent("TINK LEFT");
        position1 = !flag ? new Vector3(position2.x - 2f, position2.y, 1f / 500f) : new Vector3(vector2.x + num1, position3.y, 1f / 500f);
        euler = new Vector3(0.0f, 0.0f, 180f);
        break;
      default:
        if (this.sendDirectionalFSMEvents)
          this.fsm.SendEvent("TINK DOWN");
        position1 = !flag ? new Vector3(position2.x, position2.y - 2f, 1f / 500f) : new Vector3(position3.x, Mathf.Min(vector2.y + num2, position3.y), 1f / 500f);
        euler = new Vector3(0.0f, 0.0f, 270f);
        break;
    }
    this.blockEffect.Spawn(position1, Quaternion.Euler(euler)).GetComponent<AudioSource>().pitch = Random.Range(0.85f, 1.15f);
    if (!this.sendFSMEvent)
      return;
    this.fsm.SendEvent(this.FSMEvent);
  }
}
