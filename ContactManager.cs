using System;
using System.Collections.Generic;

class ContactManager
{
    Dictionary<string, string> contactDictionary;

    public ContactManager()
    {
        contactDictionary = new Dictionary<string, string>();
    }

    // Agregar un contacto al diccionario
    public void AddContact(string name, string phoneNumber)
    {
        // Verificar si el contacto ya existe en el diccionario
        if (contactDictionary.ContainsKey(name))
        {
            Console.WriteLine($"El contacto '{name}' ya existe en la agenda.");
        }
        else
        {
            contactDictionary.Add(name, phoneNumber);
            Console.WriteLine($"Contacto '{name}' agregado correctamente.");
        }
    }

    // Buscar contactos por nombre parcial/insensible a mayúsculas o por número parcial
    public void SearchContact(string query)
    {
        string queryLower = query.ToLower();
        var resultados = new List<KeyValuePair<string, string>>();

        foreach (var contacto in contactDictionary)
        {
            if (contacto.Key.ToLower().Contains(queryLower) || contacto.Value.Contains(query))
                resultados.Add(contacto);
        }

        if (resultados.Count > 0)
        {
            foreach (var contacto in resultados)
                Console.WriteLine($"Nombre: {contacto.Key}, Teléfono: {contacto.Value}");
        }
        else
        {
            Console.WriteLine($"No se encontraron contactos para '{query}'.");
        }
    }

    // Eliminar un contacto por nombre
    public void RemoveContact(string name)
    {
        if (contactDictionary.ContainsKey(name))
        {
            contactDictionary.Remove(name);
            Console.WriteLine($"Contacto '{name}' eliminado correctamente.");
        }
        else
        {
            Console.WriteLine($"El contacto '{name}' no se encuentra en la agenda.");
        }
    }
}
