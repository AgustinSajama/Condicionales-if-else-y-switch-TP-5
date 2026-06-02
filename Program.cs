using System;

class EjerciciosCondicionales
{
    static void Main()
    {
        // 21. Verificar si un numero es par o impar con if.
        int numero = 10;
        if (numero % 2 == 0)
            Console.WriteLine($"{numero} es par");
        else
            Console.WriteLine($"{numero} es impar");

        // 22. Clasificar un numero como positivo, negativo o cero.
        int valor = -5;
        if (valor > 0)
            Console.WriteLine("Positivo");
        else if (valor < 0)
            Console.WriteLine("Negativo");
        else
            Console.WriteLine("Cero");

        // 23. Validar mayoria de edad (>= 18) con mensaje descriptivo.
        int edad = 20;
        if (edad >= 18)
            Console.WriteLine("Sos mayor de edad");
        else
            Console.WriteLine("Sos menor de edad");

        // 24. Usar && para verificar que un numero esta entre 1 y 100.
        int num = 50;
        if (num >= 1 && num <= 100)
            Console.WriteLine($"El número {num} está entre 1 y 100");
        else
            Console.WriteLine($"El número {num} está fuera del rango");

        // 25. Usar || para verificar si es fin de semana (sabado o domingo).
        string diaSemana = "sabado";
        if (diaSemana == "sabado" || diaSemana == "domingo")
            Console.WriteLine("Es fin de semana");
        else
            Console.WriteLine("Es día de semana");

        // 26. Usar el operador ternario para asignar 'mayor'/'menor' segun edad.
        int edadPersona = 16;
        string estado = edadPersona >= 18 ? "mayor" : "menor";
        Console.WriteLine($"La persona es {estado} de edad");

        // 27. Crear switch para dias de la semana.
        int diaNumero = 4;
        switch (diaNumero)
        {
            case 1: Console.WriteLine("Lunes"); break;
            case 2: Console.WriteLine("Martes"); break;
            case 3: Console.WriteLine("Miércoles"); break;
            case 4: Console.WriteLine("Jueves"); break;
            case 5: Console.WriteLine("Viernes"); break;
            case 6: Console.WriteLine("Sábado"); break;
            case 7: Console.WriteLine("Domingo"); break;
            default: Console.WriteLine("Número de día inválido"); break;
        }

        // 28. Crear switch expression para categorias de producto.
        int codigoProducto = 2;
        string categoria = codigoProducto switch
        {
            1 => "Electrónica",
            2 => "Ropa",
            3 => "Hogar",
            4 => "Juguetes",
            _ => "Otros"
        };
        Console.WriteLine($"Categoría: {categoria}");

        // 29. Usar if anidado: mayor de edad Y tiene licencia.
        int edadConductor = 25;
        bool tieneLicencia = true;
        if (edadConductor >= 18)
        {
            if (tieneLicencia)
                Console.WriteLine("Puede conducir legalmente");
            else
                Console.WriteLine("Es mayor de edad pero no tiene licencia");
        }
        else
        {
            Console.WriteLine("Es menor de edad, no puede conducir");
        }
    }
}