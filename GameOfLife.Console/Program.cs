// See https://aka.ms/new-console-template for more information

using GameOfLifeTest;




//Oscilador();
Glider();

void Oscilador()
{
    var board = new[,]
    {
        { false, true, false },
        { false, true, false },
        { false, true, false }
    };
    var juego = new GameOfLife(board);
    Imprimir(juego);
}

void Glider()
{

    // bool[,] board = new bool[10, 10]
    // {
    //     { false, false, false, false, false, false, false, false, false, false },
    //     { false, false, true, false, false, false, false, true, false, false },
    //     { false, false, false, true, false, false, true, false, false, false },
    //     { false, true, true, true, false, false, true, true, true, false },
    //     { false, false, false, false, false, false, false, false, false, false },
    //     { false, false, false, false, false, false, false, false, false, false },
    //     { false, true, true, true, false, false, true, true, true, false },
    //     { false, false, false, true, false, false, true, false, false, false },
    //     { false, false, true, false, false, false, false, true, false, false },
    //     { false, false, false, false, false, false, false, false, false, false }
    // };
    bool[,] tablero = new bool[30,60 ];
    var rnd = new Random();

// ~25% de las celdas vivas
    for (int f = 0; f <30; f++)
    {
        for (int c = 0; c < 60; c++)
        {
            tablero[f, c] = rnd.NextDouble() < 0.25;
        }
    }

    var juego = new GameOfLife(tablero);
    Imprimir(juego);
}

void Imprimir(GameOfLife gameOfLife)
{
    Console.Clear(); 
    int generacion = 0;
    while(true)
    {
        var tablero = gameOfLife.ObtenerTablero();
        int _dimensionFilas = tablero.GetLength((0));
        int _dimensionColumnas = tablero.GetLength((1));
        
        
        for (int fila = 0; fila < _dimensionFilas; fila++)
        {
            for (int columna = 0; columna < _dimensionColumnas; columna++)
            {
                Console.SetCursorPosition(columna * 2, fila); // x=columna, y=fila
                Console.Write(gameOfLife.EstaViva(fila, columna) ? "🟢" : "⚫");
            }
        }
        Console.SetCursorPosition(0, _dimensionFilas); // x=columna, y=fila
        Console.WriteLine($"Generacion {generacion}");
        gameOfLife.NextGeneration();
        generacion++;
        Thread.Sleep(1000);
    }
}

