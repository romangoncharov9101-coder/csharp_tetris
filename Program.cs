/*
 1 -    [][]
        [][]

 2 -    [][][][]

 3 -    [][][]
        []

 4 -    [][][]
            []

 5 -    [][][]
          []

 7 -    [][]
          [][]

 6 -      [][]
        [][]
 */

//int sq = 0;

using Tetris;

List<char> figures = new List<char>();
Random random = new Random();
int countFigure = 20;

char[] Ids = { 'O', 'I', 'L', 'J', 'T', 'Z', 'S' };

for (int i = 0; i < countFigure; i++)
{
    figures.Add(Ids[random.Next(1, 8)-1]);
}

List<Tetramino> tetraminos = GameSetup.PrepareFigure(figures);

int minCube = (int)Math.Ceiling(Math.Sqrt(countFigure * 4));

while (true)
{
    int[,] cube = new int[minCube, minCube];

    if (TryPaste(cube, tetraminos, minCube, 0, 0))
    {
        Console.WriteLine("Answer: " + minCube + "x" + minCube);
        return;
    }

    minCube++;
}

bool TryPaste(int[,] cube, List<Tetramino> avaliblePieces, int size, int row, int col)
{
    if (avaliblePieces.Count <= 0) return true;

    if(col >= size)
    {
        row++;
        col = 0;
    }

    if(row >= size)
    {
        return false;
    }

    if (cube[row, col] != 0) return TryPaste(cube, avaliblePieces, size, row, col + 1);

    for (int i = 0; i < avaliblePieces.Count; i++)
    {
        Tetramino piece = avaliblePieces[i];

        foreach(Point[] rotations in piece.Rotations)
        {
            if (CanPaste(cube, rotations, size, row, col))
            {
                PastePiece(cube, rotations, row, col, piece.Id);
                Console.WriteLine("Place: " + piece.Id);
                avaliblePieces.RemoveAt(i);

                if (TryPaste(cube, avaliblePieces, size, row, col + 1))
                {
                    return true;
                }

                RemovePiece(cube, rotations, row, col);
                Console.WriteLine("Remove: " + piece.Id);
                avaliblePieces.Insert(i, piece);
            }
        }
    }

    return false;
}

void RemovePiece(int[,] cube, Point[] rotations, int row, int col)
{
    foreach (Point offset in rotations)
    {
        cube[row + offset.Y, col + offset.X] = 0;
    }
}

void PastePiece(int[,] cube, Point[] rotations, int row, int col, int id)
{
    foreach(Point offset in rotations)
    {
        cube[row + offset.Y, col + offset.X] = id;
    }
}

bool CanPaste(int[,] cube, Point[] rotations, int size, int row, int col)
{
    foreach(Point offset in rotations)
    {
        int ExtraY = row + offset.Y;
        int ExtraX = col + offset.X;

        if (ExtraX >= size || ExtraX < 0 || ExtraY >= size || ExtraY < 0) return false;

        if (cube[ExtraY, ExtraX] != 0) return false;
    }

    return true;
}


//List<int> countFigures = new List<int>();

//for (int i = 1; i <= 7; i++)
//{
//    countFigures.Add(figures.Where(num => num == i).Count());
//}

////1 + 2
//sq += (countFigures[0] + countFigures[1]) * 4;
////3
//sq += (int)Math.Floor((decimal)(countFigures[2] / 2)) * 8 + countFigures[2] % 2 * 6;
////4
//sq += (int)Math.Floor((decimal)(countFigures[3] / 2)) * 8 + countFigures[3] % 2 * 6;
////5
//sq += (int)Math.Floor((decimal)countFigures[4] / 4) * 16;
//if (countFigures[4] % 4 == 1) sq += 6;
//else if (countFigures[4] % 4 == 2) sq += 12;
//else if (countFigures[4] % 4 == 3) sq += 16;
////6 + 7
//sq += (countFigures[5] + countFigures[6]) * 6;

//int cubeSide = (int)Math.Ceiling(Math.Sqrt(sq));
//if (cubeSide % 2 == 1) cubeSide++;

//Console.WriteLine(cubeSide + "x" + cubeSide);





