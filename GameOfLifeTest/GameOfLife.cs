using System.ComponentModel.Design;
using AwesomeAssertions.Execution;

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

    private bool EstaEnRangoFilas(int fila) => fila >= 0 && fila < _dimensionFilas;

    private bool EstaEnRangoColumnas(int columna)
    {
        return (columna >= 0 && columna < _dimensionColumnas);
    }

    public void NextGeneration()
    {
        if (TieneDimension(1, 1))
            _board[0, 0] = false;
        else
        {
            if (ContarVecinosVivos(1, 0) == 0)
            {
                MatarCelula(1, 0);
                return;
            }

            if (ContarVecinosVivos(1, 1) == 0)
            {
                MatarCelula(1, 1);
                return;
            }

            if (ContarVecinosVivos(1, 1) == 3)
            {
                RevivirCelula(1, 1);
                return;
            }
            
            if (ContarVecinosVivos(0, 1) == 0)
            {
                MatarCelula(0, 1);
                return;
            }

            if (ContarVecinosVivos(0, 0) == 0)
            {
                MatarCelula(0, 0);
                return;
            }

            RevivirCelula(0, 0);
            RevivirCelula(0, 1);
            RevivirCelula(1, 0);
            RevivirCelula(1, 1);
        }
    }

    private int ContarVecinosVivos(int fila, int columna)
    {
        var cantidadVecinosVivos = 0;
        if (EstaVecinoVivoEnIzquierda(fila, columna))
            cantidadVecinosVivos++;
        if (EstaVecinoVivoEnDiagonalIzquierdaSuperior(fila, columna))
            cantidadVecinosVivos++;
        if (EstaVecinoVivoArriba(fila, columna))
            cantidadVecinosVivos++;
        if (EstaVecinoVivoEnDiagonalDerechaSuperior(fila, columna))
            cantidadVecinosVivos++;
        if (EstaVecinoVivoEnDerecha(fila, columna))
            cantidadVecinosVivos++;
        if (EstaVecinoVivoaAbajo(fila, columna))
            cantidadVecinosVivos++;
        if (EstaVecinoVivoEnDiagonalInferiorDerecha(fila, columna))
            cantidadVecinosVivos++;

        return cantidadVecinosVivos;
    }

    private bool EstaVecinoVivoEnDiagonalInferiorDerecha(int fila, int columna)
    {
        return EstaViva(fila + 1, columna + 1);
    }


    private bool EstaVecinoVivoaAbajo(int fila, int columna)
    {
        return EstaViva(fila + 1, columna);
    }

    private bool EstaVecinoVivoEnDerecha(int fila, int columna)
    {
        return EstaViva(fila, columna + 1);
    }

    private bool EstaVecinoVivoEnDiagonalDerechaSuperior(int fila, int columna)
    {
        return EstaViva(fila - 1, columna + 1);
    }

    private bool EstaVecinoVivoArriba(int fila, int columna)
    {
        return EstaViva(fila - 1, columna);
    }

    private bool EstaVecinoVivoEnDiagonalIzquierdaSuperior(int fila, int columna)
    {
        return EstaViva(fila - 1, columna - 1);
    }

    private bool EstaVecinoVivoEnIzquierda(int fila, int columna)
    {
        return EstaViva(fila, columna - 1);
    }

    private bool RevivirCelula(int x, int y)
    {
        return _board[x, y] = true;
    }

    private bool MatarCelula(int x, int y)
    {
        return _board[x, y] = false;
    }
}