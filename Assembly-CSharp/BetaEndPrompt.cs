// Decompiled with JetBrains decompiler
// Type: BetaEndPrompt
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using UnityEngine;

#nullable disable
public class BetaEndPrompt : MonoBehaviour
{
  private AudioSource audioSource;
  [SerializeField]
  private float delayDuration;
  [SerializeField]
  private SimpleSpriteFade blackFade;
  private bool canEnd;

  protected void Awake() => this.audioSource = this.GetComponent<AudioSource>();

  protected IEnumerator Start()
  {
    yield return (object) new WaitForSeconds(this.delayDuration);
    this.canEnd = true;
  }

  protected void Update()
  {
    if (!this.canEnd || !GameManager.instance.inputHandler.inputActions.menuSubmit.IsPressed && !GameManager.instance.inputHandler.inputActions.menuCancel.IsPressed)
      return;
    this.canEnd = false;
    this.StartCoroutine((IEnumerator) this.BeginEnd());
  }

  protected IEnumerator BeginEnd()
  {
    if ((Object) this.audioSource != (Object) null)
      this.audioSource.Play();
    this.blackFade.FadeIn();
    yield return (object) new WaitForSeconds(this.blackFade.fadeDuration);
    GameManager.instance.StartCoroutine((IEnumerator) GameManager.instance.ReturnToMainMenu(GameManager.ReturnToMainMenuSaveModes.SaveAndContinueOnFail));
  }
}
