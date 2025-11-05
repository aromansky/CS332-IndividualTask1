using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace CS332_IndividualTask1
{
    public class PolygonTriangulator
    {
        public enum ChainType
        {
            Upper,
            Lower
        }

        public class VertexInfo
        {
            public PointF Point { get; set; }
            public int Index { get; set; }
            public ChainType Chain { get; set; }
            public bool IsProcessed { get; set; }

            public VertexInfo(PointF point, int index, ChainType chain)
            {
                Point = point;
                Index = index;
                Chain = chain;
                IsProcessed = false;
            }
        }

        public static List<PointF[]> TriangulateMonotonePolygon(MyPolygon polygon)
        {
            if (polygon.CountPoints() < 3)
                throw new ArgumentException("Полигон должен иметь как минимум 3 вершины");

            var triangles = new List<PointF[]>();

            var (upperChain, lowerChain) = IdentifyChains(polygon);

            var sortedVertices = MergeAndSortChains(upperChain, lowerChain);

            TriangulateWithStack(sortedVertices, polygon, triangles);

            return triangles;
        }

        private static (List<VertexInfo> upperChain, List<VertexInfo> lowerChain) IdentifyChains(MyPolygon polygon)
        {
            var points = polygon.Points;

            int leftIndex = 0, rightIndex = 0;
            for (int i = 1; i < points.Count; i++)
            {
                if (points[i].X < points[leftIndex].X ||
                   (Math.Abs(points[i].X - points[leftIndex].X) < float.Epsilon && points[i].Y > points[leftIndex].Y))
                    leftIndex = i;

                if (points[i].X > points[rightIndex].X ||
                   (Math.Abs(points[i].X - points[rightIndex].X) < float.Epsilon && points[i].Y < points[rightIndex].Y))
                    rightIndex = i;
            }

            var upperChain = new List<VertexInfo>();
            var lowerChain = new List<VertexInfo>();

            int current = leftIndex;
            while (current != rightIndex)
            {
                upperChain.Add(new VertexInfo(points[current], current, ChainType.Upper));
                current = (current + 1) % points.Count;
            }
            upperChain.Add(new VertexInfo(points[rightIndex], rightIndex, ChainType.Upper));

            current = rightIndex;
            while (current != leftIndex)
            {
                lowerChain.Add(new VertexInfo(points[current], current, ChainType.Lower));
                current = (current + 1) % points.Count;
            }
            lowerChain.Add(new VertexInfo(points[leftIndex], leftIndex, ChainType.Lower));

            return (upperChain, lowerChain);
        }

        private static List<VertexInfo> MergeAndSortChains(List<VertexInfo> upperChain, List<VertexInfo> lowerChain)
        {
            var allVertices = new List<VertexInfo>();

            allVertices.AddRange(upperChain);
            allVertices.AddRange(lowerChain);

            var uniqueVertices = allVertices
                .GroupBy(v => new { v.Point.X, v.Point.Y, v.Index })
                .Select(g => g.First())
                .ToList();

            return uniqueVertices
                .OrderBy(v => v.Point.X)
                .ThenBy(v => v.Point.Y)
                .ToList();
        }

        private static void TriangulateWithStack(List<VertexInfo> sortedVertices, MyPolygon polygon, List<PointF[]> triangles)
        {
            var stack = new Stack<VertexInfo>();
            var points = polygon.Points;
            int n = points.Count;

            stack.Push(sortedVertices[0]);
            stack.Push(sortedVertices[1]); 

            for (int i = 2; i < sortedVertices.Count; i++)
            {
                var currentVertex = sortedVertices[i];
                var top = stack.Peek();
                var first = GetFirstStackVertex(stack);

                bool adjacentToTop = AreAdjacent(currentVertex.Index, top.Index, n);
                bool adjacentToFirst = AreAdjacent(currentVertex.Index, first.Index, n);

                if (adjacentToTop && !adjacentToFirst)
                {
                    ProcessSituation1(stack, currentVertex, polygon, triangles);
                }
                else if (adjacentToFirst && !adjacentToTop)
                {
                    ProcessSituation2(stack, currentVertex, polygon, triangles);
                }
                else if (adjacentToTop && adjacentToFirst)
                {
                    ProcessSituation3(stack, currentVertex, polygon, triangles);
                }
                else
                {
                    stack.Push(currentVertex);
                }
            }
        }

        private static void ProcessSituation1(Stack<VertexInfo> stack, VertexInfo currentVertex,
                                            MyPolygon polygon, List<PointF[]> triangles)
        {
            if (stack.Count < 2)
            {
                stack.Push(currentVertex);
                return;
            }

            var top = stack.Pop();
            var secondTop = stack.Peek();

            if (IsConvexAngle(secondTop.Point, top.Point, currentVertex.Point))
            {
                triangles.Add(new PointF[] { secondTop.Point, top.Point, currentVertex.Point });

                if (stack.Count > 1)
                {
                    ProcessSituation1(stack, currentVertex, polygon, triangles);
                }
                else
                {
                    stack.Push(currentVertex);
                }
            }
            else
            {
                stack.Push(top);
                stack.Push(currentVertex);
            }
        }

        private static void ProcessSituation2(Stack<VertexInfo> stack, VertexInfo currentVertex,
                                            MyPolygon polygon, List<PointF[]> triangles)
        {
            var firstVertex = GetFirstStackVertex(stack);

            var stackList = stack.ToList();
            stackList.Reverse();

            for (int j = 0; j < stackList.Count - 1; j++)
            {
                triangles.Add(new PointF[] {
                    currentVertex.Point,
                    stackList[j].Point,
                    stackList[j + 1].Point
                });
            }

            stack.Clear();
            stack.Push(stackList[stackList.Count - 1]);
            stack.Push(currentVertex);
        }

        private static void ProcessSituation3(Stack<VertexInfo> stack, VertexInfo currentVertex,
                                    MyPolygon polygon, List<PointF[]> triangles)
        {
            var stackList = stack.ToList();
            stackList.Reverse();

            for (int j = 1; j < stackList.Count - 1; j++)
            {
                triangles.Add(new PointF[] {
                currentVertex.Point,
                stackList[j].Point,
                stackList[j + 1].Point
            });
            }

            if (stackList.Count > 2)
            {
                triangles.Add(new PointF[] {
                currentVertex.Point,
                stackList[stackList.Count - 2].Point,
                stackList[stackList.Count - 1].Point
            });
            }
        }

        private static bool AreAdjacent(int index1, int index2, int totalPoints)
        {
            return Math.Abs(index1 - index2) == 1 ||
                   Math.Abs(index1 - index2) == totalPoints - 1;
        }

        private static bool IsConvexAngle(PointF a, PointF b, PointF c)
        {
            float crossProduct = (b.X - a.X) * (c.Y - b.Y) - (b.Y - a.Y) * (c.X - b.X);

            return crossProduct > 0;
        }

        private static VertexInfo GetFirstStackVertex(Stack<VertexInfo> stack)
        {
            return stack.Last();
        }
    }
}