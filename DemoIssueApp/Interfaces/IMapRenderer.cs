namespace DemoIssueApp.Interfaces;

public interface IMapRenderer : IDisposable
{
    ITheMap TheMap { get; }
    int Height { get; }
    int Width { get; }
    int InstanceId { get; }
    int NumberOfInstances { get; }
}
