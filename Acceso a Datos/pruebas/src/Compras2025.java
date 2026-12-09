import java.sql.*;
import java.time.LocalDate;
import java.util.Scanner;

public class Compras2025 {
    public static void main(String[] args) {
        try (Connection conn = DriverManager.getConnection("jdbc:mysql://localhost/compras2025", "root", "");
                Scanner sc = new Scanner(System.in);) {

            int opcion;
            do {
                opcion = menu(sc);
                switch (opcion) {
                    case 0:
                        System.out.println("Saliendo...");
                        break;
                    case 1:
                        /**
                         * Mostrar artículos disponibles, stock y valoración
                         * (idArticulo, nombreArticulo, precio, stock, precioTotal)
                         **/
                        mostrarArticulos(conn);
                        break;
                    case 2:
                        /**
                         * Realizar un pedido con transacciones
                         */
                        try {
                            System.out.print("Introduce el id del artículo deseado: ");
                            int idArticulo = Integer.parseInt(sc.nextLine().trim());
                            System.out.print("Introduce la cantidad: ");
                            int cantidad = Integer.parseInt(sc.nextLine().trim());
                            if (idArticulo <= 0 || cantidad <= 0) {
                                System.out.println("Debe ser más de 0");
                                break;
                            }
                            Date fechaPedido = Date.valueOf(LocalDate.now());
                            Date fechaEnvio = Date.valueOf(LocalDate.now().plusDays(2));
                            String observaciones = null;
                            hacerPedido(conn, idArticulo, cantidad, fechaPedido, fechaEnvio, observaciones);
                        } catch (IllegalArgumentException e) {
                            System.out.println("Error: introduce un número.");
                        }
                        break;
                    case 3:
                        /**
                         * Consultar un pedido y su envío
                         */
                        try {
                            System.out.print("Introduce el id del pedido que desea consultar: ");
                            int idPedido = Integer.parseInt(sc.nextLine().trim());
                            consultarPedido(conn, idPedido);
                        } catch (IllegalArgumentException e) {
                            System.out.println("Error: Introduce un ID de pedido válido.");
                        }
                        break;
                    case 4:
                        /**
                         * Consultar los metadatos de la base de datos
                         */
                        consultarMetadatos(conn);
                        break;
                    default:
                        System.out.println("Introduce una opción entre 0-4.");
                        break;
                }

            } while (opcion != 0);

        } catch (SQLException e) {
            e.printStackTrace();
        }
    }

    public static int menu(Scanner sc) {
        System.out.println("\n-- Gestión de compras --");
        System.out.println("1. Muestra los articulos disponibles, su stock y el valor total del stock");
        System.out.println("2. Realizar un pedido");
        System.out.println("3. Consultar un pedido y su envío");
        System.out.println("4. Consultar los metadatos de la base de datos");
        System.out.println("0. Salir");
        System.out.print("Introduce una opción: ");
        try {
            return Integer.parseInt(sc.nextLine().trim());
        } catch (NumberFormatException e) {
            return -1; // Cae en el default
        }

    }

    public static void mostrarArticulos(Connection con) {
        String sql = "SELECT a.idArticulo, a.nombreArticulo, a.precio, i.stock, (a.precio * i.stock) as precioTotal " +
                "FROM articulos a " +
                "JOIN inventario i ON a.idArticulo = i.idArticulo";
        double valorTotal = 0;
        try (Statement stmt = con.createStatement();
                ResultSet rs = stmt.executeQuery(sql)) {
            System.out.printf("%-15s %-25s %-15s %-15s %-15s %n", "Id Artículo", "Nombre Articulo", "Precio", "Stock",
                    "Precio Total");
            while (rs.next()) {
                System.out.printf("%-15s %-25s %-15s %-15s %-15s %n", rs.getInt("idArticulo"),
                        rs.getString("nombreArticulo"), rs.getDouble("precio"), rs.getInt("stock"),
                        rs.getDouble("precioTotal"));
                valorTotal = valorTotal + rs.getDouble("precioTotal");
            }
            System.out.printf("Valor total del stock: %.2f", valorTotal);
        } catch (SQLException e) {
            e.printStackTrace();
        }
    }

    public static void hacerPedido(Connection con, int idArticulo, int cantidad, Date fechaPedido, Date fechaEnvio,
            String observaciones) {
        String sql = "SELECT i.stock, a.precio FROM inventario i JOIN articulos a ON a.idArticulo = i.idArticulo WHERE a.idArticulo = ?";
        try (PreparedStatement ps = con.prepareStatement(sql)) {
            ps.setInt(1, idArticulo);
            try (ResultSet rs = ps.executeQuery()) {
                if (rs.next()) {
                    int stock = rs.getInt(1);
                    double precio = rs.getDouble(2);
                    if (cantidad > stock) {
                        System.out.println("No hay suficiente stock para la cantidad deseada.");
                    } else {
                        // Cálculo del precioTotal
                        double precioTotal = precio * cantidad;
                        // Empezar la transacción

                        // Crear el pedido
                        con.setAutoCommit(false);
                        int idPedido = -1; // Declaro idPedido aqui para poder poner el mensaje de éxito después del commit
                        String crearPedido = "INSERT INTO pedidos(idArticulo, cantidad, fechaPedido) VALUES(?, ?, ?)";
                        String crearEnvio = "INSERT INTO envios(idPedido, fechaEnvio, precioTotal, observaciones) VALUES(?, ?, ?, ?)";
                        try (PreparedStatement ps1 = con.prepareStatement(crearPedido,
                                Statement.RETURN_GENERATED_KEYS)) { // Indicar que devuelva las claves generadas
                            ps1.setInt(1, idArticulo);
                            ps1.setInt(2, cantidad);
                            ps1.setDate(3, fechaPedido);
                            ps1.executeUpdate();
                            // Crear el envío con el nuevo idPedido que se ha generado
                            try (ResultSet rsKeys = ps1.getGeneratedKeys()) {
                                if (rsKeys.next()) {
                                    idPedido = rsKeys.getInt(1);
                                    try (PreparedStatement ps2 = con.prepareStatement(crearEnvio)) {
                                        ps2.setInt(1, idPedido);
                                        ps2.setDate(2, fechaEnvio);
                                        ps2.setDouble(3, precioTotal);
                                        ps2.setString(4, observaciones);
                                        ps2.executeUpdate();
                                    }
                                } else {
                                    // Por si no se retorna el id generado
                                    throw new SQLException("No se pudo obtener el id generado.");
                                }
                            }
                        }

                        // Reducir el stock
                        String reducirStock = "UPDATE inventario SET stock = ? WHERE idArticulo = ?";
                        try (PreparedStatement ps3 = con.prepareStatement(reducirStock)) {
                            ps3.setInt(2, idArticulo);
                            int nuevoStock = stock - cantidad;
                            ps3.setInt(1, nuevoStock);
                            ps3.executeUpdate();
                        }

                        con.commit();
                        System.out.println("Pedido registrado con éxito, ID: " + idPedido);
                    }
                } else {
                    System.out.println("El artículo no existe");
                }
            }

        } catch (SQLException e) {
            try {
                con.rollback();
            } catch (Exception ex) {
                e.printStackTrace();
            }
            e.printStackTrace();
        } finally {
            // Restaurar el autocommit a true
            try {
                con.setAutoCommit(true);
            } catch (Exception e) {
                e.printStackTrace();
            }
        }
    }

    public static void consultarPedido(Connection con, int idPedido) {
        String sql = "SELECT p.idPedido, a.nombreArticulo, p.cantidad, p.fechaPedido, e.fechaEnvio, e.precioTotal, e.observaciones\r\n" + //
                        "FROM pedidos p\r\n" + //
                        "JOIN articulos a ON p.idArticulo = a.idArticulo\r\n" + //
                        "JOIN envios e ON e.idPedido = p.idPedido " +
                        "WHERE p.idPedido = ?";
        try (PreparedStatement ps = con.prepareStatement(sql)) {
            ps.setInt(1, idPedido);
            try (ResultSet rs = ps.executeQuery()) {
                if (rs.next()) {
                    System.out.printf("%-7s %-25s %-15s %-15s %-15s %-15s %-35s %n", "ID", "Nombre", "Cantidad", "Fecha pedido", "Fecha envío", "Precio total", "Observaciones");
                    System.out.printf("%-7s %-25s %-15s %-15s %-15s %-15s %-35s %n", rs.getInt("idPedido"), rs.getString("nombreArticulo"), rs.getInt("cantidad"), rs.getDate("fechaPedido"), rs.getDate("fechaEnvio"), rs.getDouble("precioTotal"), rs.getString("observaciones"));
                } else {
                    System.out.println("No existe ningún pedido con ese ID");
                }
            }
        } catch (SQLException e) {
            e.printStackTrace();
        }
    }

    public static void consultarMetadatos(Connection con) {
        try {
            DatabaseMetaData meta = con.getMetaData();
            String[] tipos = {"TABLE", "VIEW"};
            try (ResultSet rs = meta.getTables(con.getCatalog(), con.getSchema(), "%", tipos)) {
                while (rs.next()) {
                    String tipo = "VIEW".equals(rs.getString("TABLE_TYPE")) ? "VISTA" : "TABLA";
                    String catalogo = rs.getString("TABLE_CAT");
                    String nombre = rs.getString("TABLE_NAME");

                    System.out.println("Tipo: " + tipo + " | Catálogo: " + catalogo + " | Nombre: " + nombre);
                }
            }
        } catch (SQLException e) {
            System.out.println("Error al leer los metadatos: " + e.getMessage());
        }
    }
}
