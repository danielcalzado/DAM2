import java.sql.*;
import java.util.Scanner;

public class App {
    public static void main(String[] args) throws Exception {

        try (Connection con = DriverManager.getConnection("jdbc:mysql://10.189.138.232/carreras", "root", "");
            Scanner sc = new Scanner(System.in)) {
                
            int opcion;
            do {
                opcion = menu(sc);
                switch (opcion) {
                    case 0 -> System.out.println("Saliendo...");
                    case 1 -> databaseInfo(con);
                    case 2 -> mostrarRegistrosCarreras(con);
                    case 3 -> mostrarParticipantesInscritos(con);
                    case 4 -> {
                        try {
                            System.out.print("Introduce un identificador: ");
                            int idInscripcion = Integer.parseInt(sc.nextLine().trim());
                            mostrarInfoParticipante(con, idInscripcion);
                        } catch (NumberFormatException e) {
                            System.out.println("El identificador debe ser un número.");
                        }
                        
                    }
                    case 5 -> {
                        try {
                            System.out.print("Nombre: ");
                            String nombre = sc.nextLine();
                            System.out.print("Fecha (aaaa-mm-dd): ");
                            Date fecha = Date.valueOf(sc.nextLine());
                            System.out.print("Kilómetros: ");
                            int kilometros = Integer.parseInt(sc.nextLine().trim());
                            System.out.print("Participantes máximos: ");
                            int participantesMaximos = Integer.parseInt(sc.nextLine().trim());
                            insertarCarrera(con, nombre, fecha, kilometros, participantesMaximos);
                        } catch (IllegalArgumentException e) {
                            e.printStackTrace();
                        }

                    }
                    case 6 -> {
                        try {
                            System.out.print("Introduce el nombre de la carrera que desea borrar: ");
                            String carrera = sc.nextLine();
                            borrarCarrera(con, carrera);
                        } catch (IllegalArgumentException e) {
                            System.out.println("Introduce un nombre válido: " + e.getMessage());
                        }
                    }
                    case 7 -> {
                        try {
                            System.out.print("Introduce el id de la carrera de la que deseas cambiar la fecha: ");
                            int id = Integer.parseInt(sc.nextLine());
                            System.out.print("Introduce la nueva fecha: ");
                            Date nuevaFecha = Date.valueOf(sc.nextLine());
                        } catch (IllegalArgumentException e) {
                            e.printStackTrace();
                        }
                    }
                    default -> System.out.println("Introduce una opción entre 0 y 7");
                }
            } while (opcion != 0); 
        }
        
        
        
    }

    public static int menu(Scanner sc) {
        System.out.println("\n0. Salir");
        System.out.println("1. Mostrar información sobre la base de datos");
        System.out.println("2. Mostrar registros de carreras");
        System.out.println("3. Mostrar participantes inscritos en carreras (todo el mayus)");
        System.out.println("4. Mostrar información de un participante inscrito (parámetro)");
        System.out.println("5. Insertar una carrera");
        System.out.println("6. Borrar una carrera");
        System.out.println("7. Actualizar la fecha de una carrera");
        System.out.print("Introduce una opción: ");
        try {
            return Integer.parseInt(sc.nextLine().trim());
        } catch (NumberFormatException e) {
            return -1; // Cae en el default
        }
    }

    public static void databaseInfo(Connection con) {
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

    public static void mostrarRegistrosCarreras(Connection con) {
        String sql = "SELECT id_carrera, nom_carrera, fecha_carrera, kilometros, max_participantes FROM carrera";
        try (Statement stmt = con.createStatement();
                ResultSet rs = stmt.executeQuery(sql);) {
            System.out.printf("%-18s %-25s %-15s %-17s %-25s %n", "Identificador", "Nombre", "Fecha", "Kilómetros", "Participantes máximos");
            while (rs.next()) {
                System.out.printf("%-18d %-25s %-15s %-17d %-25d %n" , rs.getInt("id_carrera"), rs.getString("nom_carrera"), rs.getString("fecha_carrera"), rs.getInt("kilometros"), rs.getInt("max_participantes"));
            }
        } catch (SQLException e) {
            e.printStackTrace();
        }
    }

    public static void mostrarParticipantesInscritos(Connection con) {
        String sql = "SELECT i.id_inscripcion, UPPER(i.nom_usuario) as nombre_usuario, i.fecha_nacimiento, UPPER(i.categoria) as categoria, i.dorsal, UPPER(c.nom_carrera) as nombre_carrera " + 
                        "FROM inscripcion i " +
                        "JOIN carrera c ON i.id_carrera = c.id_carrera";
        try (Statement stmt = con.createStatement();
                ResultSet rs = stmt.executeQuery(sql)) 
        {

            System.out.printf("%-18s %-25s %-25s %-17s %-25s %-25s %n", "ID", "Nombre usuario", "Fecha nacimiento", "Categoria", "Dorsal", "Nombre carrera");
            while (rs.next()) {
                System.out.printf("%-18s %-25s %-25s %-17s %-25s %-25s %n", rs.getInt("id_inscripcion"), rs.getString("nombre_usuario"), rs.getDate("fecha_nacimiento"), rs.getString("categoria"), rs.getInt("dorsal"), rs.getString("nombre_carrera"));
            }
        } catch (SQLException e) {
            e.printStackTrace();
        }
    }

    public static void mostrarInfoParticipante(Connection con, int idInscripcion) {
        String sql = "SELECT i.id_inscripcion, UPPER(i.nom_usuario) as nombre_usuario, i.fecha_nacimiento, UPPER(i.categoria) as categoria, i.dorsal, UPPER(c.nom_carrera) as nombre_carrera " + 
                        "FROM inscripcion i " +
                        "JOIN carrera c ON i.id_carrera = c.id_carrera " + 
                        "WHERE i.id_inscripcion = ?";
        try (PreparedStatement ps = con.prepareStatement(sql)) {
            ps.setInt(1, idInscripcion);
            try (ResultSet rs = ps.executeQuery()) {
                if (rs.next()) {
                    System.out.printf("%-18s %-25s %-25s %-17s %-25s %-25s %n", "ID", "Nombre usuario", "Fecha nacimiento", "Categoria", "Dorsal", "Nombre carrera");
                    System.out.printf("%-18s %-25s %-25s %-17s %-25s %-25s %n", rs.getInt("id_inscripcion"), rs.getString("nombre_usuario"), rs.getDate("fecha_nacimiento"), rs.getString("categoria"), rs.getInt("dorsal"), rs.getString("nombre_carrera"));  
                } else {
                    System.out.println("No existe un usuario con ese identificador.");
                }
            }
        } catch (SQLException e) {
            e.printStackTrace();
        }                  
    }

    public static void insertarCarrera(Connection con, String nombre, Date fecha, int kilometros, int participantesMaximos) {
        String sql = "INSERT INTO carrera(nom_carrera, fecha_carrera, kilometros, max_participantes) VALUES(?, ?, ?, ?)";
        try (PreparedStatement ps = con.prepareStatement(sql)) {
            ps.setString(1, nombre);
            ps.setDate(2, fecha);
            ps.setInt(3, kilometros);
            ps.setInt(4, participantesMaximos);
            int filasInsertadas = ps.executeUpdate();
            System.out.println("Se han insertado " + filasInsertadas + " filas.");
        } catch (SQLException e) {
            e.printStackTrace();
        }
    }

    public static void borrarCarrera(Connection con, String carrera) {
        String sql = "SELECT COUNT(*) " + 
                        "FROM carrera c " + 
                        "JOIN inscripcion i on i.id_carrera = c.id_carrera " +
                        "WHERE c.nom_carrera = ?";
        try (PreparedStatement ps = con.prepareStatement(sql)) {
            ps.setString(1, carrera);
            try (ResultSet rs = ps.executeQuery()) {
                rs.next();
                int inscritos = rs.getInt(1);
                if (inscritos > 0) {
                    System.out.println("Hay personas inscritas en esa carrera, no se puede borrar.");
                } else {
                    sql = "DELETE FROM carrera WHERE nom_carrera = ?";
                    try (PreparedStatement ps2 = con.prepareStatement(sql)) {
                        ps2.setString(1, carrera);
                        int filasBorradas = ps2.executeUpdate();
                        if (filasBorradas > 0) {
                            System.out.println("Filas borradas: " + filasBorradas);
                        } else {
                            System.out.println("No existe ninguna carrera con ese nombre.");
                        }
                        
                    }
                    
                }
            }
        } catch (SQLException e) {
            e.printStackTrace();
        }
    }

    public static void actualizarFechaCarrera(Connection con, int id, Date nuevaFecha) {
        String sql = "UPDATE carrera SET fecha_carrera = ? WHERE id_carrera = ?";
        try (PreparedStatement ps = con.prepareStatement(sql)) {
            ps.setDate(1, nuevaFecha);
            ps.setInt(2, id);
            ps.executeUpdate();
        } catch (SQLException e) {
            e.printStackTrace();
        }
    }

}
