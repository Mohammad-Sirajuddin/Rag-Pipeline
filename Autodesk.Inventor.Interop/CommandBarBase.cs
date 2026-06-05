// Decompiled with JetBrains decompiler
// Type: Inventor.CommandBarBase
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Use F1 key to display help topic.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("582865AB-F113-4939-8796-336EA266F8B2")]
[TypeLibType(TypeLibTypeFlags.FHidden | TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface CommandBarBase
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns Controls collection.</summary>
  [DispId(50375682)]
  CommandBarControls Controls { [DispId(50375682), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets/Sets Display Name.</summary>
  [DispId(50375684)]
  string DisplayName { [DispId(50375684), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Gets/Sets Name of Command Bar.</summary>
  [DispId(50375691)]
  string InternalName { [DispId(50375691), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Makes a copy of this command bar base object.</summary>
  /// <param name="DisplayName">
  ///     <summary />
  /// </param>
  /// <param name="InternalName">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(50375696)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  CommandBarBase Copy([MarshalAs(UnmanagedType.BStr), In] string DisplayName, [MarshalAs(UnmanagedType.Struct), In, Optional] object InternalName);

  [DispId(50375697)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void _Remove([MarshalAs(UnmanagedType.BStr), In] string InternalName);
}
