namespace ProTools.SaveCore
{
    public interface ISavePather
    {
        string FilePath { get; set; }
        string FileName { get; set; }
        string FileExtension { get; set; }
        int SaveFileNum { get; set; }
        string FullSaveFileName { get; }
        string FullSaveFilePath { get; }

        string EncryptionKeyPath  { get; set; } 
        string EncryptionKeyFileName  { get; set; } 
        string EncryptionKeyFileExtension  { get; set; }
        string FullEncryptionKeyFileName { get; }
        string FullEncryptionKeyFilePath { get; }

        bool FilePathExists();
        bool EncryptionKeyPathExists();
    }
}