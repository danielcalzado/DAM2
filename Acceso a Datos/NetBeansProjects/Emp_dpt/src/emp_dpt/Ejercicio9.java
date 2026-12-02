/*
 * Click nbfs://nbhost/SystemFileSystem/Templates/Licenses/license-default.txt to change this license
 * Click nbfs://nbhost/SystemFileSystem/Templates/Classes/Class.java to edit this template
 */
package emp_dpt;

import java.util.Scanner;
import java.sql.*;
import java.time.LocalDate;

/**
 *
 * @author profesor
 */
public class Ejercicio9 {
    
    public static void main(String[] args) {
        Scanner sc = new Scanner(System.in);
        
        try (Connection con = DriverManager.getConnection("jdbc:mysql://localhost/emp_dept", "root", "")) {
            
            // Pedir los datos
            System.out.print("EMP_NO: ");
            int empNo = Integer.parseInt(sc.nextLine());
            System.out.print("APELLIDO: ");
            String apellido = sc.nextLine().trim();
            System.out.print("OFICIO: ");
            String oficio = sc.nextLine().trim();
            System.out.print("DIR: ");
            String dirTxt = sc.nextLine().trim();
            Integer dir = dirTxt.isEmpty() ? null : Integer.parseInt(dirTxt);
            System.out.print("SALARIO: ");
            double salario = Double.parseDouble(sc.nextLine());
            System.out.print("COMISION: ");
            String comTxt = sc.nextLine().trim();
            Double comision = comTxt.isEmpty() ? null : Double.parseDouble(comTxt);
            System.out.print("DEPT_NO: ");
            int deptNo = Integer.parseInt(sc.nextLine());
            
            // Comprobaciones 
            if (apellido.isEmpty()) {
                System.out.println("No insertado: el apellido no puede ser nulo.");
                return;
            }
            if (oficio.isEmpty()) {
                System.out.println("No insertado: el oficio no puede ser nulo.");
                return;
            }
            if (salario <= 0) {
                System.out.println("No insertado: el salario debe ser positivo.");
                return;
            }
            if (existe(con, "SELECT * FROM empleados WHERE emp_no = ?", empNo)) {
                System.out.println("No insertado: número de empleado duplicado.");
                return;
            }
            if (!existe(con, "SELECT * FROM departamentos WHERE dept_no = ?", deptNo)) {
                System.out.print("El departamento no existe. Nombre: ");
                String dnombre = sc.nextLine();
                System.out.print("Localidad: ");
                String loc = sc.nextLine();

                PreparedStatement psDept = con.prepareStatement(
                        "INSERT INTO departamentos (dept_no, dnombre, loc) VALUES (?, ?, ?)");
                psDept.setInt(1, deptNo);
                psDept.setString(2, dnombre);
                psDept.setString(3, loc);
                psDept.executeUpdate();
                System.out.println("Departamento insertado.");
            }
            
            // Insertar el empleado
            PreparedStatement ps = con.prepareStatement(
                    "INSERT INTO empleados (emp_no, apellido, oficio, dir, fecha_alt, salario, comision, dept_no) "
                  + "VALUES (?, ?, ?, ?, ?, ?, ?, ?)");
            ps.setInt(1, empNo);
            ps.setString(2, apellido);
            ps.setString(3, oficio);
            ps.setObject(4, dir);                                // null si no hay director
            ps.setDate(5, Date.valueOf(LocalDate.now()));        // fecha actual
            ps.setDouble(6, salario);
            ps.setObject(7, comision);                           // null si no hay comisión
            ps.setInt(8, deptNo);
            ps.executeUpdate();

            System.out.println("Empleado insertado correctamente.");
        } catch (SQLException e) {
            System.out.println("No insertado por error de BD: " + e.getMessage());
        } catch (NumberFormatException e) {
            System.out.println("No insertado: has escrito un número incorrecto.");
        }
    }
    
    static boolean existe(Connection con, String sql, int valor) throws SQLException {
        PreparedStatement ps = con.prepareStatement(sql);
        ps.setInt(1, valor);
        ResultSet rs = ps.executeQuery();
        return rs.next();
    }
    
}
