//Una empresa tiene 3 tiendas (Filas) y vende 4
//productos distintos (Columnas). Se tiene una
//matriz con las ventas del día.
//a- Calcular la venta total de la empresa.
//b- Calcular la venta total por cada tienda (suma
//por filas).
//c- Indicar cuál es el producto más vendido (suma
//por columnas y hallar el mayor)

float[,] ventas = new float[3, 4];
int nroTiendas = ventas.GetLength(0);
int nroProductos = ventas.GetLength(1);
//float montoVenta = 0; //Inicializando variable

//Ingreso de Ventas del Día
for (int i = 0; i < nroTiendas; i++)
{
    Console.WriteLine("----------------------------");
    Console.WriteLine("-----TIENDA {0}------", (i + 1));
    Console.WriteLine("----------------------------");

    for (int j = 0; j < nroProductos; j++)
    {
        Console.WriteLine($"Ingrese Ventas del Producto{j + 1} de la Tienda{i + 1}: ");
        ventas[i, j] = float.Parse(Console.ReadLine());
    }
}

//Calcular la venta total de la empresa.
float acumVentas = 0;

for (int i = 0; i < nroTiendas; i++)
{
    for (int j = 0; j < nroProductos; j++)
    {
        acumVentas = acumVentas + ventas[i, j];
    }
}
Console.WriteLine($"Las Ventas totales de Empresa: {acumVentas}");

//Calcular la venta total por cada tienda (suma por filas).
float acumTienda = 0;

for (int i = 0; i < nroTiendas; i++)
{
    acumTienda = 0;

    for (int j = 0; j < nroProductos; j++)
    {
        acumTienda += ventas[i, j];
    }

    Console.WriteLine($"Total Ventas en Tienda{i}: {acumTienda}");
}

// Indicar cuál es el producto más vendido (suma por columnas y hallar el mayor)
float[] ventaProducto = new float[nroProductos];
float AcumProductos = 0;
for(int j = 0;j<nroProductos ; j++)
{
    AcumProductos = 0;
    for (int i=0; i<nroTiendas; i++)
    {
        AcumProductos +=ventas[i,j];
    }
    //Console.WriteLine($"total ventas en productos {j}:: {acumprodcutos}");
    ventaProducto[j] = AcumProductos; //guardando venta de array
}
//impriendo array de suma de productos
for (int i = 0; i< nroProductos; i++)
{
    Console.WriteLine(ventaProducto[i]);

}
//selecciona mayor venta de producto