// Decompiled with JetBrains decompiler
// Type: Inventor.MoldSplitResult
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>MoldSplitResult Object.</summary>
[Guid("CB5F8603-7F21-4B44-A5C1-CD471AB5EA08")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FHidden | TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface MoldSplitResult
{
  /// <summary>Gets the status of the mold analysis.</summary>
  [DispId(50427137)]
  int Status { [DispId(50427137), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets the number of notes associated with this result.</summary>
  [DispId(50427139)]
  int NoteCount { [DispId(50427139), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50427140)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void _GetNote([In] int NoteIndex, out int NoteType, [MarshalAs(UnmanagedType.Interface)] out ObjectsEnumerator Entities);

  /// <summary>Gets the information associated with a note.</summary>
  /// <param name="NoteIndex">
  ///     <summary />
  /// </param>
  /// <param name="NoteType">
  ///     <summary />
  /// </param>
  /// <param name="Entities">
  ///     <summary />
  /// </param>
  /// <param name="Value">
  ///     <summary />
  /// </param>
  /// <param name="ErrorMessage">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(50427141)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetNote(
    [In] int NoteIndex,
    out int NoteType,
    [MarshalAs(UnmanagedType.Interface)] out ObjectsEnumerator Entities,
    out double Value,
    [MarshalAs(UnmanagedType.BStr)] out string ErrorMessage);
}
