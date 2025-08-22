// See https://aka.ms/new-console-template for more information
// Console.WriteLine("Hello, World!");
// aprendiendo estructura de datos
string[] dias_semana = {"lunes","martes","miercoles","jueves"};
Console.WriteLine(dias_semana);
// recorrer toda la lista
for (int i = 0; i < dias_semana.Length; i++)
{
    Console.WriteLine($"el día es: {i} - {dias_semana[i]} ");
}
// recorriendo con foreach
foreach (var x in dias_semana)
{
    Console.WriteLine($"desde foreach: {x}");
}
// imprimiento solo un dato
Console.WriteLine($"solo un dato: {dias_semana[1]}");
Console.WriteLine($"solo un dato: {dias_semana[3]}");

// un array vacío
int[] vacio = { };

// usando metodos en array
decimal[] precios = { 4.5m, 3.3m, 2.0m, 4.6m };
// ordenar de forma ascendente
Array.Sort(precios);
Console.Write($"ordenando: {string.Join(", ", precios)}");

//revertir el array (de mayor a menor)
Array.Reverse(precios);
Console.Write($"revertido: {string.Join(", ", precios)}");

// listas en C#
List<decimal> notas = new List<decimal>();
foreach (var item in notas)
{
    Console.Write($"mis notas: {item}");
}
// agregando notas
notas.Add(6.8m);
notas.Add(4.5m);
notas.Add(5.0m);
Console.Write($"\n mis notas: {string.Join(" - ", notas)} \n");
// promedio de notas
decimal promedio = notas.Average();
Console.WriteLine($"El promedio de notas es: {promedio:F2}");

// aprendiendo diccionarios
Dictionary<string, int> estudiante = new Dictionary<string, int>();
// agregando datos
estudiante["Julio"] = 16;
estudiante["Lucia"] = 19;
estudiante["Jhon"] = 18;
//recorrer todo el diccionario
foreach (var item in estudiante)
{
    Console.WriteLine($" estudiantes: {item.Key} - {item.Value} años ");
}

// buascar en base a la clave
if (estudiante.ContainsKey("Jhon"))
{
    Console.WriteLine("Si existe");
}
else
{
    Console.WriteLine("No existe en la data");
}

// elinar un dato
estudiante.Remove("Jhon");
foreach (var item in estudiante)
{
    Console.WriteLine($" estudiantes: {item.Key} - {item.Value} años ");
}

// actualizar datos
estudiante["Julio"] = 21;
foreach (var item in estudiante)
{
    Console.WriteLine($" estudiantes: {item.Key} - {item.Value} años ");
}

// creando un CRUD básico
List<Dictionary<string, object>> productos = new List<Dictionary<string, object>>();
while (true)
{
    Console.WriteLine("Programa para productos");
    Console.WriteLine("1. Agregar producto");
    Console.WriteLine("2. Obtener todos los productos");
    Console.WriteLine("3. Actualizar un dato");
    Console.WriteLine("4. Eliminar un dato");
    Console.WriteLine("5. Salir");
    string opcion = Console.ReadLine()!;
    if (opcion == "1")
    {
        Console.WriteLine("Bienvenido a Agregar Producto");
        Console.WriteLine("Agregar producto: ");
        string nombre = Console.ReadLine()!;
        Console.WriteLine("Agregar precio");
        decimal precio = decimal.Parse(Console.ReadLine()!);
        Console.WriteLine("Agregar cantidad");
        int cantidad = int.Parse(Console.ReadLine()!);
        var producto = new Dictionary<string, object>();
        producto["nombre"] = nombre;
        producto["precio"] = precio;
        producto["cantidad"] = cantidad;
        productos.Add(producto);
        Console.WriteLine("Producto agregado");
    }
    else if (opcion == "2")
    {
        Console.WriteLine("Bienvenido a Obtener Producto");
        foreach (var item in productos)
        {
            Console.WriteLine($"nombre: {item["nombre"]} - {item["precio"]} - {item["cantidad"]}");
        }
    }
    else if (opcion == "3")
    {
        Console.WriteLine("Bienvenido a Actualizar un Dato");
    }
    else if (opcion == "4")
    {
        Console.WriteLine("Bienvenido a Eliminar Dato");
    }
    else if (opcion == "5")
    {
        Console.WriteLine("Saliendo...");
        break;
    }
    else
    {
        Console.WriteLine("Dato invalido, elige uno correcto");
    }
}
