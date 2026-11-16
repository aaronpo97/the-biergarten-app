namespace Biergarten.Pipeline.Generation;

public interface IPromptDirectory
{
    string Load(string name);
}
