// Decompiled with JetBrains decompiler
// Type: Inventor.ThreadTableQuery
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The ThreadTableQuery object has methods to query the thread table data contained in the Thread.xls spreadsheet.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("5A0B6FAA-1405-4AB1-AFE9-786462FADF33")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface ThreadTableQuery
{
  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that returns all the available thread types (families).</summary>
  /// <returns />
  [DispId(50411521)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR)]
  string[] GetAvailableThreadTypes();

  /// <summary>Method that returns all the available thread sizes for a given thread type.</summary>
  /// <param name="Internal">
  ///     <summary>Input Boolean that indicates if the thread is an internal or external thread.  A value of True indicates an Internal thread.</summary>
  /// </param>
  /// <param name="ThreadType">
  ///     <summary>Thread type identifier string.</summary>
  /// </param>
  /// <returns />
  [DispId(50411522)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR)]
  string[] GetAvailableThreadSizes([In] bool Internal, [MarshalAs(UnmanagedType.BStr), In] string ThreadType);

  /// <summary>Method that returns all the available thread designations for a thread type of a given size.</summary>
  /// <param name="Internal">
  ///     <summary>Input Boolean that indicates if the thread is an internal or external thread.  A value of True indicates an Internal thread.</summary>
  /// </param>
  /// <param name="ThreadType">
  ///     <summary>Thread type identifier string.</summary>
  /// </param>
  /// <param name="NominalSize">
  ///     <summary>The description of the nominal size.</summary>
  /// </param>
  /// <returns />
  [DispId(50411523)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR)]
  string[] GetAvailableDesignations([In] bool Internal, [MarshalAs(UnmanagedType.BStr), In] string ThreadType, [MarshalAs(UnmanagedType.BStr), In] string NominalSize);

  /// <summary>Method that returns all the available classes for a thread type of a given thread designation.</summary>
  /// <param name="Internal">
  ///     <summary>Input Boolean that indicates if the thread is an internal or external thread.  A value of True indicates an Internal thread.</summary>
  /// </param>
  /// <param name="ThreadType">
  ///     <summary>Thread type identifier string.</summary>
  /// </param>
  /// <param name="ThreadDesignation">
  ///     <summary>A string that contains the thread designation. This is the full thread designation that is used in a drawing for the thread callout.</summary>
  /// </param>
  /// <returns />
  [DispId(50411524)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR)]
  string[] GetAvailableClasses([In] bool Internal, [MarshalAs(UnmanagedType.BStr), In] string ThreadType, [MarshalAs(UnmanagedType.BStr), In] string ThreadDesignation);

  /// <summary>Method that returns the non-localized thread type identifier given the localized thread type name</summary>
  /// <param name="ThreadTypeName">
  ///     <summary>Thread type identifier string.</summary>
  /// </param>
  /// <returns />
  [DispId(50411525)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.BStr)]
  string GetThreadTypeIdentifier([MarshalAs(UnmanagedType.BStr), In] string ThreadTypeName);

  /// <summary>Method that returns the localized thread type name given the non-localized thread type identifier</summary>
  /// <param name="ThreadTypeIdentifier">
  ///     <summary>The thread type identifier.</summary>
  /// </param>
  /// <returns />
  [DispId(50411526)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.BStr)]
  string GetThreadTypeName([MarshalAs(UnmanagedType.BStr), In] string ThreadTypeIdentifier);

  /// <summary>Method that creates a new ThreadInfo object that can be used in creating thread features. The object returned is a StandardThreadInfo for parallel threads and TaperedThreadInfo for tapered threads. See the Thread.xls file that is delivered with Autodesk Inventor for examples of valid input for these arguments.</summary>
  /// <param name="Internal">
  ///     <summary>Input Boolean that indicates if the thread is an internal or external thread.  A value of True indicates an Internal thread.</summary>
  /// </param>
  /// <param name="RightHanded">
  ///     <summary>Input Boolean that indicates if the thread is right or left\-handed thread. A value of True indicates a right\-handed thread.</summary>
  /// </param>
  /// <param name="ThreadType">
  ///     <summary>Input String that specifies the thread type. The thread type is the name of the sheet in the Thread.xls file that is used by the Thread command to define valid thread definitions.</summary>
  /// </param>
  /// <param name="ThreadDesignation">
  ///     <summary>Input String that contains the thread designation. This is input as the full thread designation that will be used in a drawing for the thread callout. The nominal size and pitch information are extracted from the designation. For \example valid inch thread designations are '10\-24 UNC' and '7/16\-20 UNF'. Examples of valid metric designations are 'M16x1.5' and 'M55x1.5'.</summary>
  /// </param>
  /// <param name="Class">
  ///     <summary>Optional input String that defines the thread class. For example a valid class for an inch internal thread is '2B'. A valid class for a metric external thread is '6g'. Null strings are valid for some thread types.</summary>
  /// </param>
  /// <returns />
  [DispId(50411527)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ThreadInfo CreateThreadInfo(
    [In] bool Internal,
    [In] bool RightHanded,
    [MarshalAs(UnmanagedType.BStr), In] string ThreadType,
    [MarshalAs(UnmanagedType.BStr), In] string ThreadDesignation,
    [MarshalAs(UnmanagedType.BStr), In] string Class = "");
}
