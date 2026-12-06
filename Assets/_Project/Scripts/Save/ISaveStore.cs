namespace CastleRPG.Save
{
    /// <summary>Where save text is stored. Local file now; a cloud store is added in roadmap step 5.</summary>
    public interface ISaveStore
    {
        bool TryRead(string slot, out string json);
        void Write(string slot, string json);
        void Delete(string slot);
    }
}
