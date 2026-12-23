// Decompiled with JetBrains decompiler
// Type: CheckpointSprite
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class CheckpointSprite : MonoBehaviour
{
  private Image image;
  private AudioSource audioSource;
  [SerializeField]
  private Sprite[] startSprites;
  [SerializeField]
  private Sprite[] loopSprites;
  [SerializeField]
  private Sprite[] endSprites;
  [SerializeField]
  private float framesPerSecond;
  private bool isShowing;
  private CheckpointSprite.States state;
  private float frameTimer;

  protected void Awake()
  {
    this.image = this.GetComponent<Image>();
    this.audioSource = this.GetComponent<AudioSource>();
  }

  protected void OnEnable()
  {
    this.state = CheckpointSprite.States.NotStarted;
    this.image.enabled = false;
    this.Update(0.0f);
  }

  protected void Start()
  {
  }

  public void Show()
  {
    this.isShowing = true;
    if (!this.isActiveAndEnabled)
      return;
    this.Update(0.0f);
  }

  public void Hide() => this.isShowing = false;

  protected void Update() => this.Update(Mathf.Min(0.0166666675f, Time.unscaledDeltaTime));

  private void Update(float deltaTime)
  {
    bool flag = false;
    this.frameTimer += deltaTime * this.framesPerSecond;
    if (this.state == CheckpointSprite.States.NotStarted && this.isShowing)
    {
      this.frameTimer = 0.0f;
      this.state = CheckpointSprite.States.Starting;
      this.audioSource.Play();
      this.image.enabled = true;
    }
    if (this.state == CheckpointSprite.States.Starting)
    {
      int frameTimer = (int) this.frameTimer;
      if (frameTimer < this.startSprites.Length)
      {
        this.image.sprite = this.startSprites[frameTimer];
      }
      else
      {
        this.frameTimer -= (float) this.startSprites.Length;
        this.state = !(this.isShowing | flag) ? CheckpointSprite.States.Ending : CheckpointSprite.States.Looping;
      }
    }
    if (this.state == CheckpointSprite.States.Looping)
    {
      int frameTimer = (int) this.frameTimer;
      if (frameTimer >= this.loopSprites.Length)
      {
        this.frameTimer -= (float) (this.loopSprites.Length * (frameTimer / this.loopSprites.Length));
        if (!this.isShowing && !flag)
          this.state = CheckpointSprite.States.Ending;
        else
          this.image.sprite = this.loopSprites[frameTimer % this.loopSprites.Length];
      }
      else
        this.image.sprite = this.loopSprites[frameTimer];
    }
    if (this.state != CheckpointSprite.States.Ending)
      return;
    int frameTimer1 = (int) this.frameTimer;
    if (frameTimer1 < this.endSprites.Length)
    {
      this.image.sprite = this.endSprites[frameTimer1];
    }
    else
    {
      this.image.enabled = false;
      this.state = CheckpointSprite.States.NotStarted;
    }
  }

  private enum States
  {
    NotStarted,
    Starting,
    Looping,
    Ending,
  }
}
