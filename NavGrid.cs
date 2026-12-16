using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using CollisionExample.Collisions;

namespace game_project_3
{
    /// <summary>
    /// Walkable grid plus a BFS distance field toward the player.
    /// Each body size gets its own grid, so big enemies avoid gaps they can't fit through.
    /// </summary>
    public class NavGrid
    {
        private class Field
        {
            public bool[] Walkable;
            public int[] Distance;      // steps to the player, -1 = unreachable
            public int TargetCell = -1; // cell the BFS was last run from
        }

        private static readonly Point[] Neighbors =
        {
            new Point(1, 0), new Point(-1, 0), new Point(0, 1), new Point(0, -1),
            new Point(1, 1), new Point(1, -1), new Point(-1, 1), new Point(-1, -1)
        };

        private readonly List<BoundingRectangle> solids;
        private readonly int mapWidth, mapHeight, cellSize, columns, rows;
        private readonly Dictionary<Vector2, Field> fields = new Dictionary<Vector2, Field>();
        private readonly Queue<int> queue = new Queue<int>();

        /// <param name="solids">Collision rectangles from the Tiled map, in world pixels</param>
        /// <param name="mapWidth">Map width in world pixels</param>
        /// <param name="mapHeight">Map height in world pixels</param>
        /// <param name="cellSize">Grid cell size in world pixels (half a tile works well)</param>
        public NavGrid(List<BoundingRectangle> solids, int mapWidth, int mapHeight, int cellSize)
        {
            this.solids = solids;
            this.mapWidth = mapWidth;
            this.mapHeight = mapHeight;
            this.cellSize = cellSize;
            columns = mapWidth / cellSize;
            rows = mapHeight / cellSize;
        }

        /// <summary>
        /// Gets the unit direction an enemy should move to reach the target.
        /// Returns false if there is no path.
        /// </summary>
        public bool TryGetDirection(Vector2 from, Vector2 target, Vector2 bodySize, out Vector2 direction)
        {
            direction = Vector2.Zero;
            Field field = GetField(bodySize);

            Point goal = ToCell(target);
            int goalIndex = goal.Y * columns + goal.X;
            if (goalIndex != field.TargetCell) RunBfs(field, goal);

            Point cell = ToCell(from);
            int own = field.Distance[cell.Y * columns + cell.X];

            Vector2 waypoint = target;
            if (own != 0)
            {
                int best = own < 0 ? int.MaxValue : own;
                float bestTie = float.MaxValue;
                bool found = false;

                foreach (Point step in Neighbors)
                {
                    if (!CanStep(field, cell, step)) continue;

                    Point next = cell + step;
                    int d = field.Distance[next.Y * columns + next.X];
                    if (d < 0) continue;

                    Vector2 center = CellCenter(next.X, next.Y);
                    float tie = Vector2.DistanceSquared(center, target);
                    if (d < best || (found && d == best && tie < bestTie))
                    {
                        best = d;
                        bestTie = tie;
                        waypoint = center;
                        found = true;
                    }
                }
                if (!found) return false;
            }

            Vector2 offset = waypoint - from;
            if (offset != Vector2.Zero) direction = Vector2.Normalize(offset);
            return true;
        }

        private Field GetField(Vector2 bodySize)
        {
            if (fields.TryGetValue(bodySize, out Field field)) return field;

            field = new Field
            {
                Walkable = new bool[columns * rows],
                Distance = new int[columns * rows]
            };
            for (int y = 0; y < rows; y++)
                for (int x = 0; x < columns; x++)
                    field.Walkable[y * columns + x] = Fits(CellCenter(x, y), bodySize);

            fields[bodySize] = field;
            return field;
        }

        /// <summary>True if a body centered here overlaps no solid and stays on the map</summary>
        private bool Fits(Vector2 center, Vector2 size)
        {
            float left = center.X - size.X / 2f, right = center.X + size.X / 2f;
            float top = center.Y - size.Y / 2f, bottom = center.Y + size.Y / 2f;

            if (left < 0 || top < 0 || right > mapWidth || bottom > mapHeight) return false;

            foreach (var s in solids)
                if (left < s.Right && right > s.Left && top < s.Bottom && bottom > s.Top)
                    return false;
            return true;
        }

        private void RunBfs(Field field, Point goal)
        {
            field.TargetCell = goal.Y * columns + goal.X;
            Array.Fill(field.Distance, -1);
            queue.Clear();

            // A big enemy may not fit on the player's cell (player hugging a wall),
            // so start from the closest ring of cells it does fit on.
            for (int ring = 0; ring <= 3 && queue.Count == 0; ring++)
                for (int y = goal.Y - ring; y <= goal.Y + ring; y++)
                    for (int x = goal.X - ring; x <= goal.X + ring; x++)
                    {
                        if (!IsWalkable(field, x, y)) continue;
                        field.Distance[y * columns + x] = 0;
                        queue.Enqueue(y * columns + x);
                    }

            while (queue.Count > 0)
            {
                int index = queue.Dequeue();
                Point cell = new Point(index % columns, index / columns);

                foreach (Point step in Neighbors)
                {
                    if (!CanStep(field, cell, step)) continue;

                    int next = (cell.Y + step.Y) * columns + cell.X + step.X;
                    if (field.Distance[next] >= 0) continue;

                    field.Distance[next] = field.Distance[index] + 1;
                    queue.Enqueue(next);
                }
            }
        }

        private bool CanStep(Field field, Point from, Point step)
        {
            if (!IsWalkable(field, from.X + step.X, from.Y + step.Y)) return false;

            // no corner cutting: a diagonal needs both side cells open
            if (step.X != 0 && step.Y != 0)
                return IsWalkable(field, from.X + step.X, from.Y)
                    && IsWalkable(field, from.X, from.Y + step.Y);
            return true;
        }

        private bool IsWalkable(Field field, int x, int y) =>
            x >= 0 && y >= 0 && x < columns && y < rows && field.Walkable[y * columns + x];

        private Point ToCell(Vector2 position) => new Point(
            Math.Clamp((int)(position.X / cellSize), 0, columns - 1),
            Math.Clamp((int)(position.Y / cellSize), 0, rows - 1));

        private Vector2 CellCenter(int x, int y) => new Vector2((x + 0.5f) * cellSize, (y + 0.5f) * cellSize);
    }
}
