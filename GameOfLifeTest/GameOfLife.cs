namespace GameOfLifeTest;

public class GameOfLife
{
    private const int _dimensionFilas = 0;
    private const int _dimensionColumnas = 1;
    private bool[,] _board;

    public GameOfLife(bool[,] board)
    {
        _board = board;
    }

    public bool TieneDimension(int fila, int columna)
    {
        return _board.GetLength(_dimensionFilas) == fila && _board.GetLength(_dimensionColumnas) == columna;
    }


    public bool EstaViva(int fila, int columna)
    {
        return _board[fila,columna];
    }

    public void nextGeneration()
    {
        _board[0, 0] = false;
    }
}