// Decompiled with JetBrains decompiler
// Type: Inventor.ButtonTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Button Types.</summary>
[Guid("E7578752-9922-40C6-956E-CEEA41C1127C")]
public enum ButtonTypeEnum
{
  /// <summary>Implies that the user does not want to continue. Any partial success during the execution is to be aborted. The command would have thus behaved like a no-op.</summary>
  kCancelButtonType = 1,
  /// <summary>Implies that the user would like to continue despite the errors/warnings. The entire operation should return success, with the partially successful results committed to the document(s).</summary>
  kAcceptButtonType = 2,
  /// <summary>Implies that the user would like to go back into the command to correct the situation. The entire operation should be aborted, including any partial success and control should be returned back to the command.</summary>
  kEditButtonType = 4,
}
