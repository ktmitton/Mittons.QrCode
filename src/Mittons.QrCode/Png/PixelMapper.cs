using System;

public class PixelMapper
{
    public void Map(bool[][] source, int x, int y)
    {
    }

    public void Test(bool[][] source, Dimensions target)
    {
        decimal widthScaleFactor = Convert.ToDecimal(source.Length) / Convert.ToDecimal(target.Width);
        decimal heightScaleFactor = Convert.ToDecimal(source.Height) / Convert.ToDecimal(target.Height);

        for (int targetX = 0; targetX < target.Width; ++targetX)
        {
            for (int targetY = 0; targetY < target.Height; ++targetY)
            {
                decimal x = targetX * widthScaleFactor;
                decimal y = targetY * heightScaleFactor;

                int xFloor = Convert.ToInt32(Math.Floor(x));
                int xCeiling = Convert.ToInt32(Math.Ceiling(x));
                int yFloor = Convert.ToInt32(Math.Floor(y));
                int yCeiling = Convert.ToInt32(Math.Ceiling(y));

                decimal color = 0;

                if (xCeiling == xFloor && yCeiling == yFloor)
                {
                    color = source[xFloor][yFloor] ? 0 : 1;
                }
                else if (xCeiling == xFloor)
                {
                    decimal color1 = source[xFloor][yFloor] ? 0 : 1;
                    decimal color2 = source[xFloor][yCeiling] ? 0 : 1;
                    color = color1 * (yCeiling - y) + color2 * (y - yFloor);
                }
                else if (yCeiling == yFloor)
                {
                    decimal color1 = source[xFloor][yFloor] ? 0 : 1;
                    decimal color2 = source[xCeiling][yFloor] ? 0 : 1;
                    color = color1 * (xCeiling - x) + color2 * (x - xFloor);
                }
                else
                {
                    decimal v1 = source[xFloor][yFloor] ? 0 : 1;
                    decimal v2 = source[xCeiling][yFloor] ? 0 : 1;
                    decimal v3 = source[xFloor][yCeiling] ? 0 : 1;
                    decimal v4 = source[xCeiling][yCeiling] ? 0 : 1;

                    decimal color1 = v1 * (xCeiling - x) + v2 * (x - xFloor);
                    decimal color2 = v3 * (xCeiling - x) + v4 * (x - xFloor);
                    color = color1 * (yCeiling - y) + color2 * (y - yFloor);
                }
            }
        }
    }
}

public class Dimensions
{
    public int Width { get; set; }

    public int Height { get; set; }
}
