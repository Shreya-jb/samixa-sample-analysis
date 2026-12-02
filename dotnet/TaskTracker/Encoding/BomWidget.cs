namespace TaskTracker.Encoding
{
    public static class BomWidget
    {
        public static int BomCompute(int x)
        {
            return LatinWidget.LatinCompute(x) + 1;
        }
    }
}
