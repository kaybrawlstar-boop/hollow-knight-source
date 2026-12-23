// Decompiled with JetBrains decompiler
// Type: CursorHighlight
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class CursorHighlight : MonoBehaviour
{
  private RectTransform myRect;
  private Vector2 startPos;
  private Vector2 targetPos;
  [Tooltip("The time it takes for the cursor to move from one option to another.")]
  public float lerpTime = 1f;
  [Tooltip("The wait period between the cursor moving from one option to another.")]
  public float cursorCooldown = 0.1f;
  private float lerpTimer;
  private float cooldownTimer;
  private bool coolingDown;

  public void Awake() => this.myRect = this.GetComponent<RectTransform>();

  private void Start()
  {
    this.lerpTimer = this.lerpTime;
    this.cooldownTimer = 0.0f;
    this.startPos = this.myRect.anchoredPosition;
    this.targetPos = this.startPos;
    this.coolingDown = false;
  }

  private void Update()
  {
    if (this.coolingDown)
    {
      if ((double) this.cooldownTimer > (double) this.cursorCooldown)
      {
        this.coolingDown = false;
        this.cooldownTimer = 0.0f;
      }
      else
        this.cooldownTimer += Time.deltaTime;
    }
    else
    {
      if ((double) this.lerpTimer > (double) this.lerpTime)
      {
        this.lerpTimer = this.lerpTime;
        this.coolingDown = true;
      }
      else if ((double) this.lerpTimer < (double) this.lerpTime)
        this.lerpTimer += Time.deltaTime;
      float num = this.lerpTimer / this.lerpTime;
      this.myRect.anchoredPosition = Vector2.Lerp(this.startPos, this.targetPos, (float) ((double) num * (double) num * (3.0 - 2.0 * (double) num)));
    }
  }

  public void MoveCursor(RectTransform buttonRect)
  {
    if (this.coolingDown)
      return;
    this.startPos = this.myRect.anchoredPosition;
    this.targetPos = buttonRect.anchoredPosition;
    this.lerpTimer = 0.0f;
  }
}
