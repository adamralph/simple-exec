using System.Reflection;
using Tests.Internal.Fixtures;
using Xunit;
using Xunit.Sdk;

namespace Tests.Internal;

public static class CancellationTokens
{
    public static TheoryData<Method> MethodsRequiringTokens => [.. Sut.MethodsRequiringTokens.Select(Method.From)];

    public static TheoryData<Token> Tokens => [.. Sut.Methods.ToTokens()];

    public static TheoryData<Token> TokensForExternalCalls => [.. Sut.MethodsForExternalCalls.ToTokens()];

    public static TheoryData<Token> TokensForInternalCalls => [.. Sut.MethodsForInternalCalls.ToTokens()];

    [Theory]
    [MemberData(nameof(MethodsRequiringTokens))]
    public static void MethodsRequiringTokensHaveOneToken(Method method) =>
        Assert.Single(method.ParamTypes, t => t == typeof(Ct).ToString());

    [Theory]
    [MemberData(nameof(Tokens))]
    public static void TokensAreNamedCorrectly(Token token) => Assert.Equal("ct", token.Name);

    [Theory]
    [MemberData(nameof(TokensForExternalCalls))]
    public static void TokensForExternalCallsAreOptional(Token token) => Assert.True(token.IsOptional);

    [Theory]
    [MemberData(nameof(TokensForInternalCalls))]
    public static void TokensForInternalCallsAreMandatory(Token token) => Assert.False(token.IsOptional);

    private static IEnumerable<Token> ToTokens(this IEnumerable<MethodInfo> source) =>
        source.SelectMany(m => m.GetParameters()
                .Where(p => p.ParameterType == typeof(Ct))
                .Select(p => (MethodInfo: m, ParameterInfo: p)))
            .Select(i => Token.From(i.MethodInfo, i.ParameterInfo));

    public sealed class Method : IXunitSerializable
    {
        public required Type DeclaringType { get; set; }
        public required string Name { get; set; }
        public required IReadOnlyCollection<string> ParamTypes { get; set; }

        public void Serialize(IXunitSerializationInfo info)
        {
            info.AddValue(nameof(DeclaringType), DeclaringType);
            info.AddValue(nameof(Name), Name);
            info.AddValue(nameof(ParamTypes), ParamTypes);
        }

        public void Deserialize(IXunitSerializationInfo info)
        {
            DeclaringType = info.GetValue<Type>(nameof(DeclaringType))!;
            Name = info.GetValue<string>(nameof(Name))!;
            ParamTypes = info.GetValue<string[]>(nameof(ParamTypes))!;
        }

        public override string ToString() =>
            $"{DeclaringType}.{Name}({string.Join(", ", ParamTypes.Select(p => p.ToString()))})";

        internal static Method From(MethodInfo info) => new()
        {
            DeclaringType = info.DeclaringType!,
            Name = info.Name,
            ParamTypes = [.. info.GetParameters().Select(p => p.ParameterType.ToString()),],
        };
    }

    public sealed class Token : IXunitSerializable
    {
        public required Type DeclaringType { get; set; }
        public required string MethodName { get; set; }
        public required IReadOnlyCollection<string> ParamTypes { get; set; }
        public required string Name { get; set; }
        public required bool IsOptional { get; set; }

        public void Serialize(IXunitSerializationInfo info)
        {
            info.AddValue(nameof(DeclaringType), DeclaringType);
            info.AddValue(nameof(MethodName), MethodName);
            info.AddValue(nameof(ParamTypes), ParamTypes);
            info.AddValue(nameof(Name), Name);
            info.AddValue(nameof(IsOptional), IsOptional);
        }

        public void Deserialize(IXunitSerializationInfo info)
        {
            DeclaringType = info.GetValue<Type>(nameof(DeclaringType))!;
            MethodName = info.GetValue<string>(nameof(MethodName))!;
            ParamTypes = info.GetValue<string[]>(nameof(ParamTypes))!;
            Name = info.GetValue<string>(nameof(Name))!;
            IsOptional = info.GetValue<bool>(nameof(IsOptional));
        }

        public override string ToString() =>
            $"{DeclaringType}.{MethodName}({string.Join(", ", ParamTypes.Select(p => p.ToString()))}) {Name}";

        internal static Token From(MethodInfo method, ParameterInfo param) => new()
        {
            DeclaringType = method.DeclaringType!,
            MethodName = method.Name,
            ParamTypes = [.. method.GetParameters().Select(p => p.ParameterType.ToString()),],
            Name = param.Name!,
            IsOptional = param.IsOptional,
        };
    }
}
