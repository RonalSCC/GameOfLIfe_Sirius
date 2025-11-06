using System.ComponentModel.Design;
using System.Diagnostics;
using AwesomeAssertions.Execution;

namespace GameOfLifeTest;

public class GameOfLife
{
    private bool[,] _tableroActual;
    private readonly bool[,] _tableroSiguienteGeneracion;
    private readonly int _dimensionFilas;
    private readonly int _dimensionColumnas;

    public GameOfLife(bool[,] tableroActual)
    {
        _tableroActual = tableroActual;
        _dimensionFilas = _tableroActual.GetLength(0);
        _dimensionColumnas = _tableroActual.GetLength(1);
        _tableroSiguienteGeneracion = new bool[_dimensionFilas, _dimensionColumnas];
    }

    public bool TieneDimension(int fila, int columna) => _dimensionFilas == fila && _dimensionColumnas == columna;

    public bool EstaViva(int fila, int columna)
    {
        if (EstaEnRangoFilas(fila) && EstaEnRangoColumnas(columna))
            return _tableroActual[fila, columna];
        return false;
    }

    private bool EstaEnRangoFilas(int fila) => fila >= 0 && fila < _dimensionFilas;

    private bool EstaEnRangoColumnas(int columna) => (columna >= 0 && columna < _dimensionColumnas);

    public void NextGeneration()
    {
        for (int fila = 0; fila < _dimensionFilas; fila++)
        {
            for (int columna = 0; columna < _dimensionColumnas; columna++)
            {
                int cantidadVecinosVivos = ContarVecinosVivos(fila, columna);
                if (DebeMorirEnSiguienteGeneracion(cantidadVecinosVivos))
                    MatarCelula(fila, columna);
                if (DebeVivirEnSiguienteGeneracion(cantidadVecinosVivos, fila, columna))
                    RevivirCelula(fila, columna);
            }
        }

        SobreEscribirTablero();
        //ImprimirTablero();
    }

    public string ImprimirTablero()
    {
        string str = string.Empty;
        
        for (int fila = 0; fila < _dimensionFilas; fila++)
        {
           
            for (int columna = 0; columna < _dimensionColumnas; columna++)
            {
                if (EstaViva(fila, columna))
                    str += "🟢";
                else
                {
                    str += "⭕";
                }
            }

            str += "\n";
        }
        return str;
    }

    public bool[,] CopiaTablero() => (bool[,])_tableroActual.Clone();

    private static bool DebeMorirEnSiguienteGeneracion(int cantidadVecinosVivos) =>
        cantidadVecinosVivos is 0 or 1 or > 3;

    private bool DebeVivirEnSiguienteGeneracion(int cantidadVecinosVivos, int fila, int columna)
    {
        return (cantidadVecinosVivos is 3) || cantidadVecinosVivos == 2 && EstaViva(fila, columna);
    }

    private void SobreEscribirTablero() => _tableroActual = (bool[,])_tableroSiguienteGeneracion.Clone();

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

    private bool EstaVecinoVivoEnDiagonalInferiorIzquierda(int fila, int columna) => EstaViva(fila + 1, columna - 1);

    private bool EstaVecinoVivoEnDiagonalInferiorDerecha(int fila, int columna) => EstaViva(fila + 1, columna + 1);
    private bool EstaVecinoVivoaAbajo(int fila, int columna) => EstaViva(fila + 1, columna);
    private bool EstaVecinoVivoEnDerecha(int fila, int columna) => EstaViva(fila, columna + 1);
    private bool EstaVecinoVivoEnDiagonalDerechaSuperior(int fila, int columna) => EstaViva(fila - 1, columna + 1);
    private bool EstaVecinoVivoArriba(int fila, int columna) => EstaViva(fila - 1, columna);
    private bool EstaVecinoVivoEnDiagonalIzquierdaSuperior(int fila, int columna) => EstaViva(fila - 1, columna - 1);
    private bool EstaVecinoVivoEnIzquierda(int fila, int columna) => EstaViva(fila, columna - 1);
    private void RevivirCelula(int x, int y) => _tableroSiguienteGeneracion[x, y] = true;
    private void MatarCelula(int x, int y) => _tableroSiguienteGeneracion[x, y] = false;
}