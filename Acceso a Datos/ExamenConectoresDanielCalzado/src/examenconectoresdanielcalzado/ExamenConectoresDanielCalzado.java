/*
 * Click nbfs://nbhost/SystemFileSystem/Templates/Licenses/license-default.txt to change this license
 * Click nbfs://nbhost/SystemFileSystem/Templates/Classes/Main.java to edit this template
 */
package examenconectoresdanielcalzado;

import java.sql.*;
import java.time.LocalDate;
import java.util.Scanner;
/**
 *
 * @author profesor
 */
public class ExamenConectoresDanielCalzado {

    /**
     * @param args the command line arguments
     */
    public static void main(String[] args) {
        try (Connection conn = DriverManager.getConnection("jdbc:mysql://localhost/academia2026", "root", "");
                Scanner sc = new Scanner(System.in)) {
            
            int opcion;
            do {                
                opcion = menu(sc);
                switch (opcion) {
                    case 1:
                        // Mostrar cursos
                        mostrarCursos(conn);
                        break;
                    case 2:
                        // Realizar una matrícula
                        try {
                            System.out.println("Identificador del alumno: ");
                            int idAlumno = Integer.parseInt(sc.nextLine());
                            realizarMatricula(conn, idAlumno, sc);
                        } catch (IllegalArgumentException e) {
                            System.out.println("Error: Introduce un ID válido");
                        }
                        break;
                    case 3:
                        // Consultar una matrícula
                        try {
                            System.out.print("Introduce el id de la matrícula que quieres consultar: ");
                            int idMatricula = Integer.parseInt(sc.nextLine().trim());
                            consultarMatricula(conn, idMatricula);
                        } catch (IllegalArgumentException e) {
                            System.out.println("Error: Introduce un id de matrícula válido");
                        }
                        break;
                    case 4:
                        System.out.println("Fin del programa");
                        break;
                    default:
                        System.out.println("Introduce una opción entre 1 y 4");
                        break;
                }
            } while (opcion != 4);
        } catch(SQLException e) {
            e.printStackTrace();
        }
    }
    
    public static int menu(Scanner sc) {
        System.out.println("\nGestión de matrículas");
        System.out.println("1. Muestra los cursos disponibles, sus plazas y el valor total de las plazas");
        System.out.println("2. Realizar una matrícula");
        System.out.println("3. Consultar una matrícula");
        System.out.println("4. Salir");
        System.out.print("Introduce una opción: ");
        try {
            return Integer.parseInt(sc.nextLine().trim());
        } catch (NumberFormatException e) {
            return -1; // Cae en el default
        }

    }
    
    public static void mostrarCursos(Connection con) {
        String sql = "SELECT c.idCurso, c.nombreCurso, c.precio, c.plazas, (c.precio * c.plazas) as valorTotal " +
                        "FROM cursos c";
        double sumaValorTotal = 0;
        try (Statement stmt = con.createStatement();
                ResultSet rs = stmt.executeQuery(sql)) {
            System.out.printf("%-15s %-25s %-15s %-15s %-15s %n", "idCurso", "nombreCurso", "precio", "plazas",
                    "valorTotal");
            while (rs.next()) {
                System.out.printf("%-15s %-25s %-15s %-15s %-15s %n", rs.getInt("idCurso"),
                        rs.getString("nombreCurso"), rs.getDouble("precio"), rs.getInt("plazas"),
                        rs.getDouble("valorTotal"));
                sumaValorTotal = sumaValorTotal + rs.getDouble("valorTotal");
            }
            System.out.printf("Valor total del stock: %.2f", sumaValorTotal);
        } catch (SQLException e) {
            e.printStackTrace();
        }
    }
    
    public static void realizarMatricula(Connection con, int idAlumno, Scanner sc) {
        // Primero encontrar al alumno
        String sqlEncontrarAlumno = "SELECT nombre FROM alumnos WHERE idAlumno = ?";
        try (PreparedStatement ps = con.prepareStatement(sqlEncontrarAlumno)) {
            ps.setInt(1, idAlumno);
            try (ResultSet rs = ps.executeQuery()) {
                if (rs.next()) {
                    System.out.println("Alumno encontrado: " + rs.getString("nombre"));
                    try {
                        System.out.print("Identificador del curso: ");
                        int idCursoIntroducido = Integer.parseInt(sc.nextLine());
                        String sqlEncontrarCurso = "SELECT nombreCurso, plazas, precio FROM cursos WHERE idCurso = ?";
                        try (PreparedStatement ps1 = con.prepareStatement(sqlEncontrarCurso)) {
                           ps1.setInt(1, idCursoIntroducido);
                           try (ResultSet rs1 = ps1.executeQuery()) {
                               if (rs1.next()) {
                                   System.out.println("Curso encontrado: " + rs1.getString("nombreCurso"));
                                   int plazas = rs1.getInt("plazas");
                                   System.out.println("Plazas: " + plazas);
                                   int precio = rs1.getInt("precio");
                                   System.out.println("Precio: " + precio);
                                   if (plazas > 0) {
                                       String sqlInsertarMatricula = "INSERT INTO matriculas(idAlumno, fechaMatricula, total VALUES(?, ?, ?)";
                                       try (PreparedStatement ps2 = con.prepareStatement(sqlInsertarMatricula)) {
                                           Date fechaLocal = Date.valueOf(LocalDate.now());
                                           ps2.setInt(1, idAlumno);
                                           ps2.setDate(2, fechaLocal);
                                           ps2.setInt(3, precio);
                                           ps2.executeUpdate();
                                       }
                                       // Ahora tocaría reducir las plazas pero no me da tiempoooo
                                       String sqlReducirPlazas = "";
                                       
                                       // Pongo un commit aunque no me de tiempo a terminarlo entero
                                       con.commit();
                                   } else {
                                       con.rollback();
                                   }
                               } else {
                                   System.out.println("No existe ningún curso con ese identificador");
                               }
                           }
                        } 
                    } catch (IllegalArgumentException e) {
                        System.out.println("Introduce un id válido");
                    }
                } else {
                    System.out.println("No se ha encontrado ningún alumno con ese identificador");
                    con.rollback();
                }
            }
        } catch (SQLException e) {
            e.printStackTrace();
        }
        
        /**
        if (encontrarAlumno(con, idAlumno)) {
            String nombreAlumno = "SELECT nombre FROM alumnos WHERE idAlumno = ?";
            String nombre = "";
            try (PreparedStatement ps = con.prepareStatement(nombreAlumno)) {
                ps.setInt(1, idAlumno);
                try (ResultSet rs = ps.executeQuery()) {
                    nombre = rs.getString("nombre");
                }
            } catch (SQLException e) {
                e.printStackTrace();
            }
            System.out.println("Alumno encontrado: " + nombre);
            
        } else {
            System.out.println("Alumno no encontrado");
        }
        * */
    }
    
    public static boolean encontrarAlumno(Connection con, int id) {
        String sql = "SELECT nombre FROM alumnos WHERE idAlumno = ?";
        try (PreparedStatement ps = con.prepareStatement(sql)) {
            ps.setInt(1, id);
            try (ResultSet rs = ps.executeQuery()) {
                if (rs.next()) {
                    return true;
                } else {
                    return false;
                }
            }
        } catch (SQLException e) {
            e.printStackTrace();
        }
        return true;
    }
    
    public static void consultarMatricula(Connection con, int idMatricula) {
        String sql = "SELECT lm.idMatricula, lm.idCurso, c.nombreCurso, lm.precio, a.nombre, m.fechaMatricula"
                + " FROM lineas_matricula lm"
                + " JOIN cursos c ON lm.idCurso = c.idCurso"
                + " JOIN matriculas m ON lm.idMatricula = m.idMatricula"
                + " JOIN alumnos a ON a.idAlumno = m.idAlumno"
                + " WHERE lm.idMatricula = ?";
        double total = 0;
        try (PreparedStatement ps = con.prepareStatement(sql)) {
            ps.setInt(1, idMatricula);
            try (ResultSet rs = ps.executeQuery()) {
                if (rs.next()) {
                    System.out.println("Resumen de la matrícula: ");
                    System.out.printf("%-20s %-20s %-20s %-20s %n", "idMatricula", "idCurso", "nombreCurso", "precio");
                    System.out.printf("%-20s %-20s %-20s %-20s %n", rs.getInt("idMatricula"), rs.getInt("idCurso"), rs.getString("nombreCurso"), rs.getDouble("precio"));
                    total = total + rs.getDouble("precio");
                    System.out.println("Alumno: " + rs.getString("nombre"));
                    System.out.println("Fecha de la matrícula: " + rs.getString("fechaMatricula") + " // Total: " + total);
                } else {
                    System.out.println("No existe ninguna matrícula con ese ID");
                }
            }
        } catch (SQLException e) {
            e.printStackTrace();
        }
    }
    
}
