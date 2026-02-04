namespace ProductLibrary
{
    public class IdChangedEventArgs : EventArgs
    {
        public int OldId { get; set; } // Старый ID
        public int NewId { get; set; } // Новый ID
    }
}
