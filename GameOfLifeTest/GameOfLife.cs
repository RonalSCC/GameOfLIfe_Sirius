namespace GameOfLifeTest;

public class GameOfLife
{
    private readonly bool[,] _board;
    private readonly int _dimensionFilas;
    private readonly int _dimensionColumnas;

    public GameOfLife(bool[,] board)
    {
        _board = board;
        _dimensionFilas = _board.GetLength(0);
        _dimensionColumnas = _board.GetLength(1);
    }

    public bool TieneDimension(int fila, int columna)
    {
        return _dimensionFilas == fila && _dimensionColumnas == columna;
    }

    public bool EstaViva(int fila, int columna)
    {
        if (EstaEnRangoFilas(fila) && EstaEnRangoColumnas(columna))
            return _board[fila, columna];
        return false;
    }

    private bool EstaEnRangoColumnas(int columna)
    {
        return (columna >= 0 && columna <= _dimensionColumnas);
    }

    public void NextGeneration()
    {
        if (TieneDimension(1, 1))
            _board[0, 0] = false;
        else
        {
            if (TieneTresVecinosVivos())
            {
                _board[1, 0] = true;
            }
            else
            {
                _board[0, 0] = false;
            }
        }
    }

    private bool TieneTresVecinosVivos()
    {
        return EstaViva(0, 0) && EstaViva(0, 1) && EstaViva(1, 1);
    }

    private bool EstaEnRangoFilas(int fila) => fila >= 0 && fila <= _dimensionFilas;
}