using System;

namespace _Project.Scripts.Core
{
    public class PackingBoard
    {
        public int Width { get; private set; }
        public int Height { get; private set; }
        private readonly bool[,] _packed;

        public PackingBoard(int width, int height)
        {
            if (width <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(width), "Width must be greater than zero.");
            }

            if (height <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(height), "Height must be greater than zero.");
            }
            
            this.Width = width;
            this.Height = height;
            this._packed = new bool[width, height];
        }
        
        public bool IsOccupied(int x, int y)
        {
            if (x < 0 || x >= Width || y < 0 || y >= Height)
            {
                return false;
            }
            return _packed[x,y];
        }
        
        public bool IsOccupied(CellPos pos)
        {
            if (pos.x < 0 || pos.x >= Width || pos.y < 0 || pos.y >= Height)
            {
                return false;
            }
            return _packed[pos.x,pos.y];
        }

        public bool CanPlace(CellPos startPos, bool[,] shape)
        {
           
            if (shape == null) return false;
            
            int shapeWidth = shape.GetLength(1);
            int shapeHeight = shape.GetLength(0);
            
            if (shapeWidth == 0 || shapeHeight == 0) return false;
            
            
            for (int i = 0; i < shapeWidth; i++)
            {
                for (int j = 0; j < shapeHeight; j++)
                {
                    if (shape[j,i])
                    {
                        int xPos = startPos.x + i;
                        int yPos = startPos.y + j;
                        
                        if (xPos < 0 || xPos >= Width || yPos < 0 || yPos >= Height) return false;
                        
                        if (_packed[xPos, yPos]) return false;
                    }
                }
            }

            return true;
        }

        public bool Place(CellPos startPos, bool[,] shape)
        {

            if (!CanPlace(startPos, shape)) return false;
            int shapeWidth = shape.GetLength(1);
            int shapeHeight = shape.GetLength(0);

            for (int i = 0; i < shapeWidth; i++)
            {
                for (int j = 0; j < shapeHeight; j++)
                {
                    if (shape[j, i])
                    {
                        int xPos = startPos.x + i;
                        int yPox = startPos.y + j;
                        _packed[xPos, yPox] = true;
                    }
                }
            }

            return true;
        }

        public void Remove(CellPos startPos, bool[,] shape)
        {
            if (shape == null) return;
            int shapeWidth = shape.GetLength(1);
            int shapeHeight = shape.GetLength(0);
            
            for (int i = 0; i < shapeWidth; i++)
            {
                for (int j = 0; j < shapeHeight; j++)
                {
                    if (shape[j, i])
                    {
                        int xPos = startPos.x + i;
                        int yPos = startPos.y + j;
                        
                        if (xPos < 0 || xPos >= Width || yPos < 0 || yPos >= Height) continue;
                        
                        _packed[xPos, yPos] = false;
                    }
                }
            }
        }
    }
}