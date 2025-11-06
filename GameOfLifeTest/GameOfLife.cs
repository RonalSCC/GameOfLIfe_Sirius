using System.ComponentModel.Design;
using AwesomeAssertions.Execution;

namespace GameOfLifeTest;

public class GameOfLife
{
    private bool[,] _tableroActual;
    private bool[,] _tableroSiguienteGeneracion;
    private readonly int _dimensionFilas;
    private readonly int _dimensionColumnas;

    public GameOfLife(bool[,] tableroActual)
    {
        _tableroActual = tableroActual;
        _tableroSiguienteGeneracion = (bool[,])tableroActual.Clone();
        _dimensionFilas = _tableroActual.GetLength(0);
        _dimensionColumnas = _tableroActual.GetLength(1);
    }

    public bool TieneDimension(int fila, int columna)
    {
        return _dimensionFilas == fila && _dimensionColumnas == columna;
    }

    public bool EstaViva(int fila, int columna)
    {
        if (EstaEnRangoFilas(fila) && EstaEnRangoColumnas(columna))
            return _tableroActual[fila, columna];
        return false;
    }

    private bool EstaEnRangoFilas(int fila) => fila >= 0 && fila < _dimensionFilas;

    private bool EstaEnRangoColumnas(int columna)
    {
        return (columna >= 0 && columna < _dimensionColumnas);
    }

    public void NextGeneration()
    {
        for (int columna = 0; columna < _dimensionColumnas; columna++)
        {
            if (ContarVecinosVivos(0, columna) is 0 or 1)
            {
                MatarCelula(0, columna);
            }
            else if ((ContarVecinosVivos(0, columna) == 3))
            {
                RevivirCelula(0, columna);
            }
        }

        for (int fila = 0; fila < _dimensionFilas; fila++)
        {
            if (ContarVecinosVivos(fila, 0) is 0 or 1)
            {
                MatarCelula(fila, 0);
            }
            else if ((ContarVecinosVivos(fila, 0) == 3))
            {
                RevivirCelula(fila, 0);
            }
        }

        if (_dimensionFilas > 1 && _dimensionColumnas > 1)
        {
            if (ContarVecinosVivos(1, 0) == 0)
            {
                MatarCelula(1, 0);
            }

            if (ContarVecinosVivos(1, 0) == 3)
            {
                RevivirCelula(1, 0);
            }

            if (ContarVecinosVivos(1, 1) == 0)
            {
                MatarCelula(1, 1);
            }

            if (ContarVecinosVivos(1, 1) == 3)
            {
                RevivirCelula(1, 1);
            }
        }

        SobreEscribirTablero();
    }

    private void SobreEscribirTablero()
    {
        _tableroActual = (bool[,])_tableroSiguienteGeneracion.Clone();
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
        if (EstaViva(fila + 1, columna - 1))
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

    private void RevivirCelula(int x, int y)
    {
        _tableroSiguienteGeneracion[x, y] = true;
    }

    private void MatarCelula(int x, int y)
    {
        _tableroSiguienteGeneracion[x, y] = false;
    }
}