// Decompiled with JetBrains decompiler
// Type: ResolutionCountdownTimer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class ResolutionCountdownTimer : MonoBehaviour
{
  public int timerDuration;
  public Text timerText;
  private int currentTime;
  private bool running;
  private InputHandler ih;

  private void Start() => this.ih = GameManager.instance.inputHandler;

  public void StartTimer()
  {
    this.currentTime = this.timerDuration;
    this.timerText.text = this.currentTime.ToString() + "s";
    this.running = true;
    this.StartCoroutine("CountDown");
  }

  public void CancelTimer()
  {
    this.running = false;
    this.StopCoroutine("CountDown");
  }

  private void TickDown()
  {
    if (this.currentTime == 0)
    {
      this.timerText.text = "";
      this.running = false;
      this.CancelTimer();
      this.StartCoroutine((IEnumerator) this.RollbackRes());
    }
    else
    {
      this.timerText.text = this.currentTime.ToString() + "s";
      --this.currentTime;
    }
  }

  private IEnumerator CountDown()
  {
    for (int i = 0; i < 20; ++i)
    {
      if (this.running)
      {
        this.TickDown();
        yield return (object) this.StartCoroutine((IEnumerator) GameManager.instance.timeTool.TimeScaleIndependentWaitForSeconds(1f));
      }
    }
  }

  private IEnumerator RollbackRes()
  {
    this.ih.StopUIInput();
    yield return (object) null;
    UIManager.instance.UIGoToVideoMenu(true);
  }
}
