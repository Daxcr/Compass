using NLua;
using NLua.Exceptions;

namespace Compass.Scripting;

public static class State
{
    public static readonly Lua LuaState = new();
}
