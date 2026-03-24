using RG15.Api.Features.Shared.Interfaces;

namespace RG15.Api.Util;

///<summary>
/// Helper class for readability.
/// Do Types.N instead of nameof(N),
/// where N is the class you need the name of.
///</summary>
public static class Types
{
    internal static readonly Type IBaseEndpoint = typeof(IBaseEndpoint);
    internal static readonly Type IBaseMapper = typeof(IBaseMapper<,,>);
    internal static readonly Type Program = typeof(Program);
}
