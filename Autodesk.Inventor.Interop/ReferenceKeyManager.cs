// Decompiled with JetBrains decompiler
// Type: Inventor.ReferenceKeyManager
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Reference key manager object. This object provides methods to create and save reference key contexts as well as bind reference keys to their targets.</summary>
[Guid("1405C19D-F8AC-41AD-AAB2-D0923BD45C15")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface ReferenceKeyManager
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the parent object from whom this object can logically be reached.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  object Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Method to bind a reference key to the persistent object within the document.&amp;nbsp;Returns a specific object, if there is a unique solution.</summary>
  /// <param name="ReferenceKey">
  ///     <summary>Input array of Bytes that contains the reference key to bind back.</summary>
  /// </param>
  /// <param name="KeyContext">
  ///     <summary>Input Long that specifies the key context to use. This must reference the same context data that was used when the key was originally generated.  The key context must be supplied when working with any B-Rep entities (SurfaceBody, Face, Edge, etc.).  For other entity types it is ignored.</summary>
  /// </param>
  /// <param name="MatchType">
  ///     <summary>Output SolutionNatureEnum that returns the nature of the solution that was found.</summary>
  /// </param>
  /// <returns />
  [DispId(67128577)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.IDispatch)]
  object BindKeyToObject([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_UI1), In, Out] ref byte[] ReferenceKey, [In] int KeyContext = 0, [MarshalAs(UnmanagedType.Struct), Optional] out object MatchType);

  /// <summary>Method to create a key context to use in the creation of reference keys.</summary>
  /// <returns />
  [DispId(67128578)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  int CreateKeyContext();

  /// <summary>Method to save a key context out as an array of data.</summary>
  /// <param name="KeyContext">
  ///     <summary>Input Long that specifies the key context. The key context must be supplied when working with any B-Rep entities ( , FaceShell, Face and so on).</summary>
  /// </param>
  /// <param name="Result">
  ///     <summary>Output Byte array that returns the context data.</summary>
  /// </param>
  /// <returns />
  [DispId(67128579)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SaveContextToArray([In] int KeyContext, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_UI1), In, Out] ref byte[] Result);

  /// <summary>Method to load a previously saved key context from an array of data.</summary>
  /// <param name="ContextData">
  ///     <summary>Input Byte array that specifies the context data as written out by a call to SaveContextToArray.</summary>
  /// </param>
  /// <returns />
  [DispId(67128580)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  int LoadContextFromArray([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_UI1), In, Out] ref byte[] ContextData);

  /// <summary>Converts a ReferenceKey byte array to a Base64 encoded string.</summary>
  /// <param name="ReferenceKey">
  ///     <summary>The reference key to convert.</summary>
  /// </param>
  /// <returns />
  [DispId(67128581)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.BStr)]
  string KeyToString([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_UI1), In, Out] ref byte[] ReferenceKey);

  /// <summary>Converts a string to a reference key byte array.</summary>
  /// <param name="ReferenceKeyString">
  ///     <summary>The string to convert that represents a reference key.  The string is a Base64 encoding of the original byte data representing the reference key.  Typically it is created by calling the ReferenceKeyManager.KeyToString method.</summary>
  /// </param>
  /// <param name="ReferenceKey">
  ///     <summary>The resultant reference key.</summary>
  /// </param>
  /// <returns />
  [DispId(67128582)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void StringToKey([MarshalAs(UnmanagedType.BStr), In] string ReferenceKeyString, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_UI1), In, Out] ref byte[] ReferenceKey);

  /// <summary>Method that returns whether the key can be bound to an entity or not.</summary>
  /// <param name="ReferenceKey">
  ///     <summary>Array of bytes that contains a reference key.</summary>
  /// </param>
  /// <param name="KeyContext">
  ///     <summary>Input Long that specifies the key context to use. This must reference the same context data that was used when the key was originally generated.  The key context must be supplied when working with any B-Rep entities (SurfaceBody, Face, Edge, etc.).  For other entity types it is ignored.</summary>
  /// </param>
  /// <param name="Object">
  ///     <summary>Optional output object that returns the object if the bind was successful. An ObjectCollection is returned if multiple matches are found. Returns Nothing if the method returns False.</summary>
  /// </param>
  /// <param name="Context">
  ///                 <summary>Optional output NameValueMap object that returns information about the binding process.
  /// Possible values:
  /// ObjectSuppressed As Boolean. Indicates whether the bind failed because the object is in a suppressed occurrence.
  /// ObjectMissing As Boolean. Indicates whether the bind failed because the object is in a missing (unresolved) occurrence.
  /// ObjectDeleted As Boolean. Indicates whether the bind failed because the object is in a deleted occurrence.
  /// KnownOccurrencePath As ComponentOccurrence. Contains the known occurrence path in which the object lives.
  /// MatchType As SolutionNatureEnum. Contains the nature of the solution if found.</summary>
  ///             </param>
  /// <returns />
  [DispId(67128583)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool CanBindKeyToObject(
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_UI1), In, Out] ref byte[] ReferenceKey,
    [In] int KeyContext = 0,
    [MarshalAs(UnmanagedType.Struct), Optional] out object Object,
    [MarshalAs(UnmanagedType.Struct), Optional] out object Context);

  /// <summary>Specifies a key context to release.</summary>
  /// <param name="KeyContext">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(67128584)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ReleaseKeyContext([In] int KeyContext);
}
