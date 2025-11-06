// See https://aka.ms/new-console-template for more information

using GameOfLifeTest;


void Oscilador()
{
    var board = new[,]
    {
        { false, true, false },
        { false, true, false },
        { false, true, false }
    };
    var juego = new GameOfLife(board);
    var generaciones = 8;
    Console.Clear();
    foreach (int generacion in Enumerable.Range(0, generaciones))
    {
        Console.Clear();
        juego.NextGeneration();
        Console.WriteLine(juego.ImprimirTablero());
        Thread.Sleep(700);
    }
}

Test();

void Test()
{
    var board = new[,]
    {
        { false, true, false },
        { false, true, false },
        { false, true, false }
    };
    var juego = new GameOfLife(board);
    var generaciones = 8;
   
    Console.Clear();
    foreach (int generacion in Enumerable.Range(0, generaciones))
    {
        var tablero = juego.CopiaTablero();
        int _dimensionFilas = tablero.GetLength((0));
        int _dimensionColumnas = tablero.GetLength((1));
        
        
        for (int fila = 0; fila < _dimensionFilas; fila++)
        {
            //Console.SetCursorPosition(fila, columna);
            for (int columna = 0; columna < _dimensionColumnas; columna++)
            {
                Console.SetCursorPosition(columna * 2, fila); // x=columna, y=fila
                Console.Write(juego.EstaViva(fila, columna) ? "🟢" : "⭕");
            }
        }
        juego.NextGeneration();
        Thread.Sleep(1000);
    }
    
    // while (true)
    // {
    //     var tablero = juego.CopiaTablero();
    //     int _dimensionFilas = tablero.GetLength((0));
    //     int _dimensionColumnas = tablero.GetLength((1));
    //     for (int fila = 0; fila < _dimensionFilas; fila++)
    //     {
    //         for (int columna = 0; columna < _dimensionColumnas; columna++)
    //         {
    //             Console.SetCursorPosition(columna * 2, fila);
    //             Console.Write(juego.EstaViva(fila, columna) ? "🟢" : "  "); // usa espacio doble en lugar de ⭕ para suavizar
    //         }
    //     }
    //
    //     juego.NextGeneration(); // o como se avance el estado
    //     Thread.Sleep(1000); // ajusta entre 30–150ms según fluidez deseada
    // }
}

void Glider()
{
    bool[,] board = new bool[10, 10]
    {
        { false, false, false, false, false, false, false, false, false, false },
        { false, false, true,  false, false, false, false, true,  false, false },
        { false, false, false, true,  false, false, true,  false, false, false },
        { false, true,  true,  true,  false, false, true,  true,  true,  false },
        { false, false, false, false, false, false, false, false, false, false },
        { false, false, false, false, false, false, false, false, false, false },
        { false, true,  true,  true,  false, false, true,  true,  true,  false },
        { false, false, false, true,  false, false, true,  false, false, false },
        { false, false, true,  false, false, false, false, true,  false, false },
        { false, false, false, false, false, false, false, false, false, false }
    };
    
    var juego = new GameOfLife(board);
    var generaciones = 20;

    foreach (int generacion in Enumerable.Range(0, generaciones))
    {
        Console.Clear();
        juego.NextGeneration();
        Console.WriteLine(juego.ImprimirTablero());
        Thread.Sleep(700);
    }
}


