// Decompiled with JetBrains decompiler
// Type: Inventor.MessageSection
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>A MessageSection object can be used to clear, adopt or retain error/warning messages created during the section.</summary>
[Guid("C7CECA91-B8BD-4C0E-A998-FBFD9BE85416")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface MessageSection
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns the parent ErrorManager object.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  ErrorManager Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that adopts all messages within this section under the specified message and terminates the section.</summary>
  /// <param name="Message">
  ///     <summary>Input String that specifies the error or warning message to be used as the parent of existing messages.</summary>
  /// </param>
  /// <param name="Error">
  ///     <summary>Input Boolean that specifies whether this is an error or a warning. True indicates error.</summary>
  /// </param>
  /// <param name="Reserved">
  ///     <summary>Optional input Variant reserved for future use. Currently unused.</summary>
  /// </param>
  /// <returns />
  [DispId(50420993)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void AdoptMessages([MarshalAs(UnmanagedType.BStr), In] string Message, [In] bool Error, [MarshalAs(UnmanagedType.Struct), In, Optional] object Reserved);

  /// <summary>Method that clears all messages within this section and terminates the section.</summary>
  /// <returns />
  [DispId(50420994)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ClearMessages();

  /// <summary>Property that returns whether this message section has any errors reported in it.</summary>
  [DispId(50420995)]
  bool HasErrors { [DispId(50420995), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns whether this message section has any warnings reported in it.</summary>
  [DispId(50420996)]
  bool HasWarnings { [DispId(50420996), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that retains all the messages within this section as is and terminates the section. Calling this method is not required if either the ClearMessages or the AdoptMessages method has been called.</summary>
  /// <returns />
  [DispId(50420997)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void End();
}
