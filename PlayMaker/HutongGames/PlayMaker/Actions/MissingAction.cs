// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.MissingAction
// Assembly: PlayMaker, Version=1.6.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 29EB59FA-5C99-43CD-8F33-6DB074533D31
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\PlayMaker.dll

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Debug)]
[Tooltip("Placeholder for a missing action.\n\nUsually generated when the editor can't load an action, e.g., if the script was deleted, but can also be used as a TODO note.")]
public class MissingAction : FsmStateAction
{
  [Tooltip("The name of the missing action.")]
  public string actionName;
}
