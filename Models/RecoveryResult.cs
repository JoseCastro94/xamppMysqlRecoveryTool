namespace XamppMysqlRecoveryTool.Models;

public sealed record RecoveryResult(
    string MysqlPath,
    int DatabasesRestored,
    int FilesCopied,
    TimeSpan Elapsed,
    string PreviousDataPath);
