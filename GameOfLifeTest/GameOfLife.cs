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
        for (var fila = 0; fila < _dimensionFilas; fila++)
        {
            for (var columna = 0; columna < _dimensionColumnas; columna++)
            {
                if (ContarVecinosVivos(fila, columna) == 0)
                    MatarCelula(fila, columna);
                else if (ContarVecinosVivos(fila, columna) == 3)
                    RevivirCelula(fila, columna);
            }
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
        if (EstaVecinoVivoEnDiagonalInferiorIzquierda(fila, columna))
            cantidadVecinosVivos++;

        return cantidadVecinosVivos;
    }

    private bool EstaVecinoVivoEnDiagonalInferiorIzquierda(int fila, int columna)
    {
        return EstaViva(fila + 1, columna - 1);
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