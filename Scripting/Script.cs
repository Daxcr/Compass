using NLua;
using NLua.Exceptions;

namespace Compass.Scripting;

public class Script
{
    public static Dictionary<string, Script> Scripts = new();
    public string RawLua;

    public Script(string rawLua)
    {
        RawLua = rawLua;

        if (Valid())
            Scripts.Add(Guid.NewGuid().ToString(), this);
    }

    private bool Valid()
    {
        try
        {
            using LuaFunction compiledChunk = State.LuaState.LoadString(RawLua, string.Empty);
            Console.WriteLine("VALID");
            return true;
        }
        catch (LuaScriptException)
        {
            Console.WriteLine("INVALID");
            return false;
        }
    }
}
