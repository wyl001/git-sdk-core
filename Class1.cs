using git_sdk_core.core;

namespace git_sdk_core;

public class Class1
{
    private readonly string _repo = "/Users/wyl/Documents/Csharp/csharp-report-tool";
    private readonly string _args = "status";
    
    public void Test()
    {
        var commandDemo = new CommandDemo();
        
        commandDemo.Command(_repo, _args);
    }
}