using System;
using System.Collections.Generic;
using _Project.Scripts.Core;
using NUnit.Framework;

namespace _Project.Tests.EditMode
{
    [TestFixture]
    public class PackingBoardTests
    {
        private static bool[,] CreateFilledShape(int rows, int cols)
        {
            var shape = new bool[rows, cols];
            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    shape[r, c] = true;
                }
            }
            return shape;
        }

        // --- CellPos Equality & HashSet ---

        [Test]
        public void CellPos_SameCoordinates_AreEqualAndWorkInHashSet()
        {
            // Arrange
            var a = new CellPos(2, 3);
            var b = new CellPos(2, 3);
            var c = new CellPos(3, 2);
            var set = new HashSet<CellPos> { a };

            // Act & Assert
            Assert.IsTrue(a == b);
            Assert.IsTrue(a != c);
            Assert.AreEqual(a, b);
            Assert.AreEqual(a.GetHashCode(), b.GetHashCode());
            Assert.IsTrue(set.Contains(b));
            Assert.IsFalse(set.Contains(c));
        }

        // --- Constructor Validation ---

        [Test]
        public void Constructor_ZeroWidth_ThrowsArgumentOutOfRangeException()
        {
            // Act & Assert (User-authored test #1)
            Assert.Throws<ArgumentOutOfRangeException>(() => new PackingBoard(0, 5));
        }

        [Test]
        public void Constructor_NegativeHeight_ThrowsArgumentOutOfRangeException()
        {
            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => new PackingBoard(4, -1));
        }

        // --- Happy Path & Boundary ---

        [Test]
        public void Place_2x3ShapeAtOriginOn4x4_SucceedsAndMarksCorrectCells()
        {
            // Arrange
            var board = new PackingBoard(4, 4);
            bool[,] shape = CreateFilledShape(rows: 3, cols: 2);

            // Act
            bool placed = board.Place(new CellPos(0, 0), shape);

            // Assert
            Assert.IsTrue(placed);
            Assert.IsTrue(board.IsOccupied(0, 0));
            Assert.IsTrue(board.IsOccupied(1, 2));
            Assert.IsFalse(board.IsOccupied(2, 0));
            Assert.IsFalse(board.IsOccupied(0, 3));
        }

        [Test]
        public void Place_ExactFit4x4On4x4_SucceedsAndFillsAllCells()
        {
            // Arrange
            var board = new PackingBoard(4, 4);
            bool[,] shape = CreateFilledShape(4, 4);

            // Act
            bool placed = board.Place(new CellPos(0, 0), shape);

            // Assert
            Assert.IsTrue(placed);
            Assert.IsTrue(board.IsOccupied(new CellPos(3, 3)));
        }

        [Test]
        public void CanPlace_2x2At3x3On4x4_ReturnsFalseDueToBoundaryOverflow()
        {
            // Arrange
            var board = new PackingBoard(4, 4);
            bool[,] shape = CreateFilledShape(2, 2);

            // Act
            bool canPlace = board.CanPlace(new CellPos(3, 3), shape);

            // Assert
            Assert.IsFalse(canPlace);
            Assert.IsFalse(board.IsOccupied(3, 3));
        }

        // --- Invalid Input ---

        [Test]
        public void CanPlace_NullShape_ReturnsFalse()
        {
            // Arrange
            var board = new PackingBoard(4, 4);

            // Act & Assert
            Assert.IsFalse(board.CanPlace(new CellPos(0, 0), null));
            Assert.IsFalse(board.Place(new CellPos(0, 0), null));
        }

        [Test]
        public void CanPlace_EmptyShape_ReturnsFalse()
        {
            // Arrange
            var board = new PackingBoard(4, 4);
            bool[,] emptyShape = new bool[0, 0];

            // Act & Assert
            Assert.IsFalse(board.CanPlace(new CellPos(0, 0), emptyShape));
        }

        [Test]
        public void CanPlace_NegativeCoordinates_ReturnsFalse()
        {
            // Arrange
            var board = new PackingBoard(4, 4);
            bool[,] shape = CreateFilledShape(2, 2);

            // Act & Assert
            Assert.IsFalse(board.CanPlace(new CellPos(-1, 0), shape));
            Assert.IsFalse(board.CanPlace(new CellPos(0, -1), shape));
        }

        // --- State, Atomicity & Non-Rectangular Shapes ---

        [Test]
        public void PlaceAndRemove_Overlapping2x3After2x2_PreservesThenClearsBoard()
        {
            // Arrange (User-authored test #2)
            var board = new PackingBoard(4, 4);
            bool[,] shape1 = CreateFilledShape(2, 2);
            bool[,] shape2 = CreateFilledShape(3, 2);

            // Act 1: Place first shape
            bool firstPlaced = board.Place(new CellPos(0, 0), shape1);
            Assert.IsTrue(firstPlaced);

            // Act 2: Attempt overlapping placement
            bool secondPlaced = board.Place(new CellPos(0, 0), shape2);
            Assert.IsFalse(secondPlaced);

            // Act 3: Remove first shape
            board.Remove(new CellPos(0, 0), shape1);

            // Assert: All 4 cells are cleared
            Assert.IsFalse(board.IsOccupied(0, 0));
            Assert.IsFalse(board.IsOccupied(0, 1));
            Assert.IsFalse(board.IsOccupied(1, 0));
            Assert.IsFalse(board.IsOccupied(1, 1));
        }

        [Test]
        public void Place_Partial1x3Overlap_IsAtomicAndLeavesFirstTwoCellsFree()
        {
            // Arrange: Occupy (2, 0), then try placing 1x3 at (0, 0)
            var board = new PackingBoard(4, 4);
            board.Place(new CellPos(2, 0), CreateFilledShape(1, 1));
            bool[,] bar1x3 = CreateFilledShape(rows: 1, cols: 3);

            // Act
            bool placed = board.Place(new CellPos(0, 0), bar1x3);

            // Assert: Must fail atomically without mutating (0,0) or (1,0)
            Assert.IsFalse(placed);
            Assert.IsFalse(board.IsOccupied(0, 0));
            Assert.IsFalse(board.IsOccupied(1, 0));
            Assert.IsTrue(board.IsOccupied(2, 0));
        }

        [Test]
        public void PlaceAndRemove_LShapeAroundOccupiedCorner_DoesNotOverlapOrClearNeighbor()
        {
            // Arrange: Occupy (1, 1) first, then place a 2x2 L-shape with [1, 1] == false
            var board = new PackingBoard(4, 4);
            board.Place(new CellPos(1, 1), CreateFilledShape(1, 1));
            bool[,] lShape = new bool[,]
            {
                { true, true },
                { true, false }
            };

            // Act & Assert Place
            bool placed = board.Place(new CellPos(0, 0), lShape);
            Assert.IsTrue(placed);
            Assert.IsTrue(board.IsOccupied(0, 0));
            Assert.IsTrue(board.IsOccupied(1, 0));
            Assert.IsTrue(board.IsOccupied(0, 1));
            Assert.IsTrue(board.IsOccupied(1, 1));

            // Act & Assert Remove: Must NOT clear (1, 1)
            board.Remove(new CellPos(0, 0), lShape);
            Assert.IsFalse(board.IsOccupied(0, 0));
            Assert.IsFalse(board.IsOccupied(1, 0));
            Assert.IsFalse(board.IsOccupied(0, 1));
            Assert.IsTrue(board.IsOccupied(1, 1));
        }
    }
}
