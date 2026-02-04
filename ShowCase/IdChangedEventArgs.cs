namespace ShowCase
{
    public sealed class IdChangedEventArgs : EventArgs
    {
        public int OldId { get; set; }
        public int NewId { get; set; }
        public object Cntnr { get; set; }
    }
}
