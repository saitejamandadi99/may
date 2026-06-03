namespace Middleware_mvc_Custom_middleware.Models
{
    public class VisitCounterService
    {

        private int _count = 0;

        public int IncrementAndGetCount()
        {
            _count++;
            return _count;
        }
    }
}
