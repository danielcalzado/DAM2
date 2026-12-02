/*
 * Click nbfs://nbhost/SystemFileSystem/Templates/Licenses/license-default.txt to change this license
 * Click nbfs://nbhost/SystemFileSystem/Templates/Classes/Main.java to edit this template
 */
package simulacro;

import java.sql.*;
import java.time.LocalDate;
import java.util.InputMismatchException;
import java.util.Scanner;

/**
 *
 * @author profesor
 */
public class Simulacro {

    /**
     * @param args the command line arguments
     */
    public static void main(String[] args) {
        Scanner sc = new Scanner(System.in);
        Connection con = null;
        try {
            con = DriverManager.getConnection(
                    "jdbc:mysql://192.168.50.229/carreras", "root", "");
            Statement sentencia = con.createStatement();
            ResultSet resul = null;
           boolean continuar = true;
           while (continuar) {
               mostrarMenu();
               System.out.print("Introduce una opción: ");
               int op = sc.nextInt();
               String sql = "";
               switch (op) {
                   case 2:
                       sql = "SELECT * FROM carrera";
                       resul = sentencia.executeQuery(sql);
                       while (resul.next()) {
                           System.out.printf("%d, %s, %s %d, %d", resul.getInt(1), resul.getString(2), resul.getDate(3), resul.getInt(4), resul.getInt(5));
                           System.out.println("");
                       }
                       break;
                   case 3:
                       sql = "SELECT * FROM inscripcion";
                       resul = sentencia.executeQuery(sql);
                       while (resul.next()) {
                            System.out.printf("%d, %s, %d %s, %s, %d", resul.getInt(1), resul.getString(2).toUpperCase(), resul.getInt(3), resul.getDate(4), resul.getString(5).toUpperCase(), resul.getInt(6));
                            System.out.println("");
                       }
                       break;
                   case 0:
                       System.out.println("Saliendo...");
                       continuar = false;
                       break;
               }
           }
            
        } catch (SQLException e) {
            e.printStackTrace();
        } catch (InputMismatchException e) {
            System.out.println("Introduce una opción válida.");
        } 
    }
    
    public static void mostrarMenu() {
        System.out.println("MENÚ:");
        System.out.println("1. Mostrar información.");
        System.out.println("2. Mostrar registros de carreras.");
        System.out.println("3. Mostrar registros de inscripciones.");
        System.out.println("4. Mostrar info. de un participante inscrito.");
        System.out.println("5. Insertar una carrera.");
        System.out.println("6. Borrar una carrera.");
        System.out.println("7. Actualizar la fecha de una carrera.");
        System.out.println("0. Salir.");
    }
    
    // MÉTODOS A LLAMAR
    public static void mostrarInfoParticipante(Connection con, int cod) {
        try {
            Statement stmt = con.createStatement();
            String sql = "SELECT * FROM inscripcion";
            ResultSet rs = stmt.executeQuery(sql);
            while (rs.next()) {
                int idInscripcion = rs.getInt("id_inscripcion");
                String nombreUsuario = rs.getString("nom_usuario");
                int idCarrera = rs.getInt("id_carrera");
                LocalDate fechaNacimiento = rs.getDate("fecha_nacimiento").toLocalDate();
                String categoria = rs.getString("categoria");
                int dorsal = rs.getInt("dorsal");
            }
        } catch (SQLException e) {
            e.printStackTrace();
        }
    }
    
    public static void insertarCarrera(int id, String nombre, Date fecha, int kms, int maxParticipantes) {
        
    }
    
    public static void borrarCarrera(String nombre) {
        
    }
    
    public static void actualizarCarrera(String nombre) {
        
    }
    
}
