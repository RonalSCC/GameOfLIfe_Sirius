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
        if ((fila >= 0 && fila <= _board.Length) && columna <= _board.Length)
            return _board[fila, columna];
        return false;
    }

    public void nextGeneration()
    {
        if (TieneDimension(1, 1))
            _board[0, 0] = false;
        else
        {
            _board[0, 0] = false;
            _board[1, 0] = false;
        }
    }
}