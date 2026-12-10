import java.math.BigDecimal;
import java.sql.*;
import java.time.LocalDate;
import java.util.Scanner;

public class Gimnasio {

    public static void main(String[] args) {
        try (Connection con = DriverManager.getConnection("jdbc:mysql://localhost/gimnasio", "root", "");
                Scanner sc = new Scanner(System.in)) {

            int opcion;
            do {
                System.out.println("\n-- Gimnasio --");
                System.out.println("1. Alta de socio");
                System.out.println("2. Resumen de un socio");
                System.out.println("3. Plazas libres de una actividad");
                System.out.println("4. Gestionar actividades");
                System.out.println("5. Describir una tabla");
                System.out.println("6. Consulta genérica");
                System.out.println("0. Salir");
                opcion = leerEntero(sc, "Opción: ");

                // Un error SQL en una opción no cierra el programa
                try {
                    switch (opcion) {
                        case 0 -> System.out.println("Saliendo...");
                        case 1 -> altaSocio(con, sc);
                        case 2 -> resumenSocio(con, leerEntero(sc, "Id del socio: "));
                        case 3 -> plazasLibres(con, leerEntero(sc, "Id de la actividad: "));
                        case 4 -> gestionarActividades(con, sc);
                        case 5 -> describirTabla(con, leerTexto(sc, "Nombre de la tabla: "));
                        case 6 -> consultaGenerica(con, sc);
                        default -> System.out.println("Introduce una opción entre 0 y 6.");
                    }
                } catch (SQLException e) {
                    mostrarError(e);
                }
            } while (opcion != 0);

        } catch (SQLException e) {
            mostrarError(e);
        }
    }

    // ---------- Entrada y errores ----------

    static String leerTexto(Scanner sc, String mensaje) {
        while (true) {
            System.out.print(mensaje);
            String texto = sc.nextLine().trim();
            if (!texto.isEmpty()) {
                return texto;
            }
            System.out.println("No puede estar vacío.");
        }
    }

    static int leerEntero(Scanner sc, String mensaje) {
        while (true) {
            try {
                return Integer.parseInt(leerTexto(sc, mensaje));
            } catch (NumberFormatException e) {
                System.out.println("Introduce un número entero.");
            }
        }
    }

    static BigDecimal leerImporte(Scanner sc, String mensaje) {
        while (true) {
            try {
                BigDecimal valor = new BigDecimal(leerTexto(sc, mensaje).replace(',', '.'));
                if (valor.signum() > 0) {
                    return valor;
                }
                System.out.println("Debe ser mayor que 0.");
            } catch (NumberFormatException e) {
                System.out.println("Introduce un importe válido.");
            }
        }
    }

    static void mostrarError(SQLException e) {
        System.out.println("Error SQL: " + e.getMessage());
        System.out.println("Código: " + e.getErrorCode() + " | SQLState: " + e.getSQLState());
    }

    // ---------- 1. setNull ----------

    static void altaSocio(Connection con, Scanner sc) throws SQLException {
        String nombre = leerTexto(sc, "Nombre: ");
        System.out.print("Teléfono (Intro si no tiene): ");
        String telefono = sc.nextLine().trim();

        String sql = "INSERT INTO socio(nombre, telefono, fecha_alta) VALUES(?, ?, ?)";
        try (PreparedStatement ps = con.prepareStatement(sql)) {
            ps.setString(1, nombre);
            if (telefono.isEmpty()) {
                ps.setNull(2, Types.VARCHAR);
            } else {
                ps.setString(2, telefono);
            }
            ps.setDate(3, Date.valueOf(LocalDate.now()));
            System.out.println("Filas insertadas: " + ps.executeUpdate());
        }
    }

    // ---------- 2. Procedimiento ----------

    static void resumenSocio(Connection con, int id) throws SQLException {
        try (PreparedStatement ps = con.prepareStatement("SELECT 1 FROM socio WHERE id_socio = ?")) {
            ps.setInt(1, id);
            try (ResultSet rs = ps.executeQuery()) {
                if (!rs.next()) {
                    System.out.println("No existe ese socio.");
                    return;
                }
            }
        }

        try (CallableStatement cs = con.prepareCall("{call resumen_socio(?, ?, ?)}")) {
            cs.setInt(1, id);                           // IN
            cs.registerOutParameter(2, Types.INTEGER);  // OUT
            cs.registerOutParameter(3, Types.DECIMAL);  // OUT
            cs.execute();
            System.out.println("Reservas: " + cs.getInt(2));
            System.out.println("Importe total: " + cs.getBigDecimal(3) + " €");
        }
    }

    // ---------- 3. Función ----------

    static void plazasLibres(Connection con, int id) throws SQLException {
        try (CallableStatement cs = con.prepareCall("{? = call plazas_libres(?)}")) {
            cs.registerOutParameter(1, Types.INTEGER);  // valor devuelto
            cs.setInt(2, id);
            cs.execute();
            int libres = cs.getInt(1);
            if (cs.wasNull()) {                         // getInt devuelve 0 si es NULL
                System.out.println("Esa actividad no existe.");
            } else {
                System.out.println("Plazas libres: " + libres);
            }
        }
    }

    // ---------- 4. ResultSet desplazable y actualizable ----------

    static void gestionarActividades(Connection con, Scanner sc) throws SQLException {
        String sql = "SELECT id_actividad, nombre, precio, plazas FROM actividad";
        try (Statement st = con.createStatement(ResultSet.TYPE_SCROLL_INSENSITIVE, ResultSet.CONCUR_UPDATABLE);
                ResultSet rs = st.executeQuery(sql)) {

            rs.first();
            int opcion;
            do {
                mostrarFila(rs);
                System.out.println("1. Ir a fila  2. Siguiente  3. Anterior  4. Subir precio  5. Añadir  6. Borrar  0. Volver");
                opcion = leerEntero(sc, "Opción: ");
                try {
                    switch (opcion) {
                        case 0 -> { }
                        case 1 -> irAFila(rs, leerEntero(sc, "Número de fila: "));
                        case 2 -> {
                            if (!rs.next()) {
                                System.out.println("Ya estás en la última.");
                                rs.last();
                            }
                        }
                        case 3 -> {
                            if (!rs.previous()) {
                                System.out.println("Ya estás en la primera.");
                                rs.first();
                            }
                        }
                        case 4 -> subirPrecio(rs, sc);
                        case 5 -> anadirActividad(rs, sc);
                        case 6 -> borrarActividad(rs);
                        default -> System.out.println("Opción no válida.");
                    }
                } catch (SQLException e) {
                    mostrarError(e);
                }
            } while (opcion != 0);
        }
    }

    static void mostrarFila(ResultSet rs) throws SQLException {
        if (rs.getRow() == 0) {
            System.out.println("\n(No hay fila actual)");
            return;
        }
        System.out.printf("%nFila %d -> id %d | %s | %s € | %d plazas%n", rs.getRow(),
                rs.getInt("id_actividad"), rs.getString("nombre"),
                rs.getBigDecimal("precio"), rs.getInt("plazas"));
    }

    static void irAFila(ResultSet rs, int fila) throws SQLException {
        int actual = rs.getRow();
        // absolute con negativos cuenta desde el final, por eso se filtran
        if (fila < 1 || !rs.absolute(fila)) {
            System.out.println("Esa fila no existe.");
            if (actual > 0) {
                rs.absolute(actual);
            }
        }
    }

    static void subirPrecio(ResultSet rs, Scanner sc) throws SQLException {
        if (rs.getRow() == 0) {
            return;
        }
        BigDecimal subida = leerImporte(sc, "Euros a subir: ");
        rs.updateBigDecimal("precio", rs.getBigDecimal("precio").add(subida));
        rs.updateRow();
        System.out.println("Precio actualizado.");
    }

    static void anadirActividad(ResultSet rs, Scanner sc) throws SQLException {
        String nombre = leerTexto(sc, "Nombre: ");
        BigDecimal precio = leerImporte(sc, "Precio: ");
        int plazas = leerEntero(sc, "Plazas: ");
        if (plazas <= 0) {
            System.out.println("Las plazas deben ser más de 0.");
            return;
        }
        rs.moveToInsertRow();
        try {
            rs.updateString("nombre", nombre);
            rs.updateBigDecimal("precio", precio);
            rs.updateInt("plazas", plazas);
            rs.insertRow();
            System.out.println("Actividad añadida.");
        } finally {
            rs.moveToCurrentRow(); // salir de la fila de inserción aunque falle
        }
    }

    static void borrarActividad(ResultSet rs) throws SQLException {
        int fila = rs.getRow();
        if (fila == 0) {
            return;
        }
        try {
            rs.deleteRow();
            System.out.println("Actividad borrada.");
        } catch (SQLIntegrityConstraintViolationException e) {
            System.out.println("No se puede borrar: tiene reservas.");
            mostrarError(e);
            return;
        }
        // Recolocar el cursor en una fila válida
        if (rs.last()) {
            rs.absolute(Math.min(fila, rs.getRow()));
        }
    }

    // ---------- 5. DatabaseMetaData ----------

    static void describirTabla(Connection con, String pedida) throws SQLException {
        DatabaseMetaData meta = con.getMetaData();
        String bd = con.getCatalog();

        // Buscar el nombre exacto ("%" y "_" son comodines en los patrones)
        String tabla = null;
        try (ResultSet rs = meta.getTables(bd, null, "%", new String[] { "TABLE" })) {
            while (rs.next()) {
                if (rs.getString("TABLE_NAME").equalsIgnoreCase(pedida)) {
                    tabla = rs.getString("TABLE_NAME");
                }
            }
        }
        if (tabla == null) {
            System.out.println("No existe esa tabla.");
            return;
        }

        System.out.println("\nCOLUMNAS");
        try (ResultSet rs = meta.getColumns(bd, null, tabla, "%")) {
            while (rs.next()) {
                System.out.printf("%s | %s(%d) | Nulos: %s%n", rs.getString("COLUMN_NAME"),
                        rs.getString("TYPE_NAME"), rs.getInt("COLUMN_SIZE"), rs.getString("IS_NULLABLE"));
            }
        }

        System.out.println("\nCLAVE PRIMARIA");
        try (ResultSet rs = meta.getPrimaryKeys(bd, null, tabla)) {
            while (rs.next()) {
                System.out.println(rs.getString("COLUMN_NAME"));
            }
        }

        System.out.println("\nCLAVES AJENAS QUE TIENE");
        try (ResultSet rs = meta.getImportedKeys(bd, null, tabla)) {
            mostrarClaves(rs);
        }

        System.out.println("\nCLAVES AJENAS QUE LA REFERENCIAN");
        try (ResultSet rs = meta.getExportedKeys(bd, null, tabla)) {
            mostrarClaves(rs);
        }
    }

    static void mostrarClaves(ResultSet rs) throws SQLException {
        boolean hay = false;
        while (rs.next()) {
            hay = true;
            System.out.printf("%s.%s -> %s.%s%n",
                    rs.getString("FKTABLE_NAME"), rs.getString("FKCOLUMN_NAME"),
                    rs.getString("PKTABLE_NAME"), rs.getString("PKCOLUMN_NAME"));
        }
        if (!hay) {
            System.out.println("Ninguna");
        }
    }

    // ---------- 6. ResultSetMetaData ----------

    static void consultaGenerica(Connection con, Scanner sc) throws SQLException {
        System.out.println("1. Socios  2. Reservas con socio y actividad");
        int opcion = leerEntero(sc, "Opción: ");
        String sql = switch (opcion) {
            case 1 -> "SELECT * FROM socio";
            case 2 -> "SELECT r.id_reserva, s.nombre AS socio, a.nombre AS actividad, r.fecha "
                    + "FROM reserva r "
                    + "JOIN socio s ON s.id_socio = r.id_socio "
                    + "JOIN actividad a ON a.id_actividad = r.id_actividad";
            default -> null;
        };
        if (sql == null) {
            System.out.println("Opción no válida.");
            return;
        }
        try (Statement st = con.createStatement();
                ResultSet rs = st.executeQuery(sql)) {
            imprimir(rs);
        }
    }

    static void imprimir(ResultSet rs) throws SQLException {
        ResultSetMetaData md = rs.getMetaData();
        int columnas = md.getColumnCount();

        for (int i = 1; i <= columnas; i++) {
            System.out.printf("%-20s", md.getColumnLabel(i)); // Label respeta los alias (AS)
        }
        System.out.println();

        while (rs.next()) {
            for (int i = 1; i <= columnas; i++) {
                System.out.printf("%-20s", rs.getString(i));
            }
            System.out.println();
        }
    }
}
