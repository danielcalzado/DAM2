# UT2 - Tienda online
def ut2():
    productos = ["Camiseta", "Pantalón", "Zapatillas", "Chaqueta"]
    precios = [15, 25, 50, 40]

    carrito = []
    total = 0

    while True:
        print("\n--- TIENDA ---")
        for i in range(len(productos)):
            print(f"{i + 1}. {productos[i]} - {precios[i]} €")

        opcion = input("Número de producto (o 'salir'): ").strip().lower()

        if opcion == "salir":
            break

        try:
            numero = int(opcion)
            if numero < 1:
                raise IndexError
            producto = productos[numero - 1]
            precio = precios[numero - 1]
        except ValueError:
            print("Error: escribe un número o 'salir'.")
        except IndexError:
            print("Error: ese producto no existe.")
        else:
            carrito.append(producto)
            total += precio
            print(f"Añadido: {producto}. Subtotal: {total} €")

    print("\n--- RESUMEN ---")
    print("Productos:", ", ".join(carrito) if carrito else "ninguno")
    print(f"Subtotal: {total:.2f} €")

    if total > 100:
        descuento = total * 0.10
        total -= descuento
        print(f"Descuento 10%: -{descuento:.2f} €")

    print(f"Total a pagar: {total:.2f} €")

# UT3.1. Función con parámetros y retorno múltiple
def estadisticas(lista):

    if not lista:
        return 0, None

    # Media
    media = sum(lista) / len(lista)

    # Mayor
    maximo = max(lista)

    return media, maximo

print(estadisticas([3, 7, 2, 9]))
print(estadisticas([]))

# UT3.2. Iteración y recursividad

def contar_vocales(cadena):
    cadena = cadena.lower
    vocales = "aeiou"
    cont = 0
    for c in cadena:
        if c in vocales:
            cont += cont
        return cont
def contar_vocales_recursiva(cadena):
    cadena = cadena.lower()
    if len(cadena) <= 0:
        return 0
    vocales = ["a", "e", "i", "o", "u"]
    cont = 0
    if cadena[0] in vocales:
        cont = 1
    return cont + contar_vocales_recursiva(cadena[1:])

print(contar_vocales("hola"))
print(contar_vocales_recursiva("hola"))


