namespace InventorExport.Engines
{
    public sealed class InventorProjectStatus
    {
        public bool IsActive { get; set; }
        public string ProjectName { get; set; } = string.Empty;
        public string ProjectFilePath { get; set; } = string.Empty;
        public string WorkspacePath { get; set; } = string.Empty;
        public int ProjectPathCount { get; set; }
        public bool IsNetworkWorkspace { get; set; }
        public string Message { get; set; } = string.Empty;
    }

    public interface IActiveProjectStatusProvider
    {
        InventorProjectStatus GetActiveProjectStatus();
    }
}
