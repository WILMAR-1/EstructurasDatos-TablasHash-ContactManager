using System;

ContactManager contactManager = new ContactManager();

// Agregar algunos contactos de ejemplo
contactManager.AddContact("Juan", "1234567890");
contactManager.AddContact("María", "9876543210");
contactManager.AddContact("Pedro", "4567890123");

// Buscar un contacto
Console.WriteLine("\nBuscando contacto:");
contactManager.SearchContact("María");
contactManager.SearchContact("Carlos"); // Intentar buscar un contacto que no existe

// Eliminar un contacto
Console.WriteLine("\nEliminando contacto:");
contactManager.RemoveContact("María");
contactManager.RemoveContact("Ana"); // Intentar eliminar un contacto que no existe

// Menú interactivo
Console.WriteLine("\n--- Gestor de Contactos ---");
bool salir = false;

while (!salir)
{
    Console.WriteLine("\n1. Agregar contacto");
    Console.WriteLine("2. Buscar contacto");
    Console.WriteLine("3. Eliminar contacto");
    Console.WriteLine("4. Salir");
    Console.Write("Selecciona una opción: ");

    string opcion = Console.ReadLine();

    switch (opcion)
    {
        case "1":
            Console.Write("Nombre: ");
            string nombre = Console.ReadLine();
            Console.Write("Teléfono: ");
            string telefono = Console.ReadLine();
            contactManager.AddContact(nombre, telefono);
            break;

        case "2":
            Console.Write("Nombre a buscar: ");
            string nombreBuscar = Console.ReadLine();
            contactManager.SearchContact(nombreBuscar);
            break;

        case "3":
            Console.Write("Nombre a eliminar: ");
            string nombreEliminar = Console.ReadLine();
            contactManager.RemoveContact(nombreEliminar);
            break;

        case "4":
            salir = true;
            Console.WriteLine("Saliendo...");
            break;

        default:
            Console.WriteLine("Opción no válida. Intenta de nuevo.");
            break;
    }
}
