// Decompiled with JetBrains decompiler
// Type: Inventor.IRxTranslatorAddInServer2
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
[Guid("863741CF-1A34-11D5-8DEC-0010B541CAA8")]
[ComImport]
public interface IRxTranslatorAddInServer2 : IRxTranslatorAddInServer
{
  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  new void Activate([MarshalAs(UnmanagedType.Interface), In] IRxApplicationAddInSite pAddInSite, [ComAliasName("Inventor.BooleanType"), In] sbyte FirstTime);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  new void Deactivate();

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  new void ExecuteCommand(int CommandID);

  [DispId(50336420)]
  new object Automation { [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IUnknown)] get; }

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  new sbyte get_HasOpenOptions(
    [MarshalAs(UnmanagedType.Interface), In] DataMedium SourceData,
    [MarshalAs(UnmanagedType.Interface), In] TranslationContext Context,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap DefaultOptions);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  new void ShowOpenOptions(
    [MarshalAs(UnmanagedType.Interface), In] DataMedium SourceData,
    [MarshalAs(UnmanagedType.Interface), In] TranslationContext Context,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap ChosenOptions);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  new void Open(
    [MarshalAs(UnmanagedType.Interface), In] DataMedium SourceData,
    [MarshalAs(UnmanagedType.Interface), In] TranslationContext Context,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Options,
    [MarshalAs(UnmanagedType.IUnknown)] out object TargetObject);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  new sbyte get_HasSaveCopyAsOptions(
    [MarshalAs(UnmanagedType.IUnknown), In] object SourceObject,
    [MarshalAs(UnmanagedType.Interface), In] TranslationContext Context,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap DefaultOptions);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  new void ShowSaveCopyAsOptions(
    [MarshalAs(UnmanagedType.IUnknown), In] object SourceObject,
    [MarshalAs(UnmanagedType.Interface), In] TranslationContext Context,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap ChosenOptions);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  new void SaveCopyAs(
    [MarshalAs(UnmanagedType.IUnknown), In] object SourceObject,
    [MarshalAs(UnmanagedType.Interface), In] TranslationContext Context,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Options,
    [MarshalAs(UnmanagedType.Interface), In] DataMedium TargetData);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Struct)]
  object GetThumbnail([MarshalAs(UnmanagedType.Interface), In] DataMedium SourceData);
}
