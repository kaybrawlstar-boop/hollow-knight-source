// Decompiled with JetBrains decompiler
// Type: CharmVibrations
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using UnityEngine;

#nullable disable
public class CharmVibrations : MonoBehaviour
{
  [SerializeField]
  private VibrationData regularPlace;
  [SerializeField]
  private VibrationData failedPlace;
  [SerializeField]
  private VibrationData overcharmPlace;
  [SerializeField]
  private VibrationData overcharmHit;
  [SerializeField]
  private VibrationData overcharmFinalHit;

  public void PlayRegularPlace() => this.PlayDelayedVibration(this.regularPlace);

  public void PlayFailedPlace() => this.PlayDelayedVibration(this.failedPlace);

  public void PlayOvercharmPlace() => this.PlayDelayedVibration(this.overcharmPlace);

  public void PlayOvercharmHit() => this.PlayDelayedVibration(this.overcharmHit);

  public void PlayOvercharmFinalHit() => this.PlayDelayedVibration(this.overcharmFinalHit);

  protected void PlayDelayedVibration(VibrationData vibrationData)
  {
    this.StartCoroutine((IEnumerator) this.PlayDelayedVibrationRoutine(vibrationData));
  }

  protected IEnumerator PlayDelayedVibrationRoutine(VibrationData vibrationData)
  {
    yield return (object) null;
    VibrationManager.PlayVibrationClipOneShot(vibrationData, new VibrationTarget?(new VibrationTarget(VibrationMotors.All)));
  }
}
