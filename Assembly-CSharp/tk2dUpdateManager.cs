// Decompiled with JetBrains decompiler
// Type: tk2dUpdateManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
[AddComponentMenu("")]
public class tk2dUpdateManager : MonoBehaviour
{
  private static tk2dUpdateManager inst;
  [SerializeField]
  private List<tk2dTextMesh> textMeshes = new List<tk2dTextMesh>(64 /*0x40*/);

  private static tk2dUpdateManager Instance
  {
    get
    {
      if ((UnityEngine.Object) tk2dUpdateManager.inst == (UnityEngine.Object) null)
      {
        tk2dUpdateManager.inst = UnityEngine.Object.FindObjectOfType((System.Type) typeof (tk2dUpdateManager)) as tk2dUpdateManager;
        if ((UnityEngine.Object) tk2dUpdateManager.inst == (UnityEngine.Object) null)
        {
          GameObject target = new GameObject("@tk2dUpdateManager");
          target.hideFlags = HideFlags.HideInHierarchy | HideFlags.HideInInspector;
          tk2dUpdateManager.inst = target.AddComponent<tk2dUpdateManager>();
          UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) target);
        }
      }
      return tk2dUpdateManager.inst;
    }
  }

  public static void QueueCommit(tk2dTextMesh textMesh)
  {
    tk2dUpdateManager.Instance.QueueCommitInternal(textMesh);
  }

  public static void FlushQueues() => tk2dUpdateManager.Instance.FlushQueuesInternal();

  private void OnEnable() => this.StartCoroutine((IEnumerator) this.coSuperLateUpdate());

  private void LateUpdate() => this.FlushQueuesInternal();

  private IEnumerator coSuperLateUpdate()
  {
    this.FlushQueuesInternal();
    yield break;
  }

  private void QueueCommitInternal(tk2dTextMesh textMesh) => this.textMeshes.Add(textMesh);

  private void FlushQueuesInternal()
  {
    int count = this.textMeshes.Count;
    for (int index = 0; index < count; ++index)
    {
      tk2dTextMesh textMesh = this.textMeshes[index];
      if ((UnityEngine.Object) textMesh != (UnityEngine.Object) null)
        textMesh.DoNotUse__CommitInternal();
    }
    this.textMeshes.Clear();
  }
}
