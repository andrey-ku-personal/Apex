using System.Text.Json;

namespace Apex.Shared.Core.Helpers;

public static class HashHelper
{
    public static int GetHash(object origin) => JsonSerializer.Serialize(origin).GetHashCode();
}