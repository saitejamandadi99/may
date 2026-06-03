namespace Movie_Genre_MVC_code_First.Repository
{
    public class VisitorCount : IVisitorCount
    {
        public int Count { get; set; } = 0;
        public int GetCount()
        {
            Count++;
            return Count;
        }
    }
}
