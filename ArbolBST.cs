using System;

public class ArbolBST
{
    public Nodo Raiz;

    // INSERTAR
    public void Insertar(int valor)
    {
        Raiz = InsertarRec(Raiz, valor);
        Console.WriteLine("Valor insertado correctamente");
    }

    private Nodo InsertarRec(Nodo nodo, int valor)
    {
        if (nodo == null)
            return new Nodo(valor);

        if (valor < nodo.Valor)
            nodo.Izquierdo = InsertarRec(nodo.Izquierdo, valor);
        else if (valor > nodo.Valor)
            nodo.Derecho = InsertarRec(nodo.Derecho, valor);
        else
            Console.WriteLine("El valor ya existe, no se permiten duplicados");

        return nodo;
    }

    // BUSCAR
    public bool Buscar(int valor)
    {
        return BuscarRec(Raiz, valor);
    }

    private bool BuscarRec(Nodo nodo, int valor)
    {
        if (nodo == null) return false;
        if (nodo.Valor == valor) return true;

        if (valor < nodo.Valor)
            return BuscarRec(nodo.Izquierdo, valor);
        else
            return BuscarRec(nodo.Derecho, valor);
    }

    // ELIMINAR
    public Nodo Eliminar(Nodo nodo, int valor)
    {
        if (nodo == null)
        {
            Console.WriteLine("Valor no encontrado");
            return nodo;
        }

        if (valor < nodo.Valor)
            nodo.Izquierdo = Eliminar(nodo.Izquierdo, valor);
        else if (valor > nodo.Valor)
            nodo.Derecho = Eliminar(nodo.Derecho, valor);
        else
        {
            Console.WriteLine("Valor eliminado");

            // Caso 1: sin hijo izquierdo
            if (nodo.Izquierdo == null)
                return nodo.Derecho;

            // Caso 2: sin hijo derecho
            if (nodo.Derecho == null)
                return nodo.Izquierdo;

            // Caso 3: dos hijos
            nodo.Valor = Minimo(nodo.Derecho);
            nodo.Derecho = Eliminar(nodo.Derecho, nodo.Valor);
        }

        return nodo;
    }

    // RECORRIDOS
    public void Inorden(Nodo nodo)
    {
        if (nodo != null)
        {
            Inorden(nodo.Izquierdo);
            Console.Write(nodo.Valor + " ");
            Inorden(nodo.Derecho);
        }
    }

    public void Preorden(Nodo nodo)
    {
        if (nodo != null)
        {
            Console.Write(nodo.Valor + " ");
            Preorden(nodo.Izquierdo);
            Preorden(nodo.Derecho);
        }
    }

    public void Postorden(Nodo nodo)
    {
        if (nodo != null)
        {
            Postorden(nodo.Izquierdo);
            Postorden(nodo.Derecho);
            Console.Write(nodo.Valor + " ");
        }
    }

    // MÍNIMO Y MÁXIMO
    public int Minimo(Nodo nodo)
    {
        if (nodo == null) throw new Exception("El árbol está vacío");

        while (nodo.Izquierdo != null)
            nodo = nodo.Izquierdo;

        return nodo.Valor;
    }

    public int Maximo(Nodo nodo)
    {
        if (nodo == null) throw new Exception("El árbol está vacío");

        while (nodo.Derecho != null)
            nodo = nodo.Derecho;

        return nodo.Valor;
    }

    // ALTURA
    public int Altura(Nodo nodo)
    {
        if (nodo == null) return -1;

        int izq = Altura(nodo.Izquierdo);
        int der = Altura(nodo.Derecho);

        return Math.Max(izq, der) + 1;
    }

    // LIMPIAR
    public void Limpiar()
    {
        Raiz = null;
        Console.WriteLine("Árbol limpiado correctamente");
    }
}