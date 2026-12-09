import java.io.BufferedReader;
import java.io.IOException;
import java.io.InputStream;
import java.io.InputStreamReader;
import java.io.OutputStreamWriter;
import java.io.UnsupportedEncodingException;
import java.io.Writer;
import java.net.Socket;
import java.net.UnknownHostException;
import java.util.Scanner;

public class T7A2Cliente {

	static Socket cliente;
	static int iPuerto = 20000;
	static Writer wr = null;
	static InputStream iStr = null;
	static InputStreamReader riStr = null;
	static BufferedReader briStr = null;
	
	public static void main (String [] args)
 		{
		Scanner miScan = new Scanner(System.in);
		
		try {
				cliente = new Socket("127.0.0.1",20000);
		} catch (UnknownHostException e) {
				e.printStackTrace();
		} catch (IOException e) {
			e.printStackTrace();
		}
	
		// Activa flujo para lectura de informacion
		try {
			iStr = cliente.getInputStream();
		} catch (IOException e) {
			e.printStackTrace();
		}
		
		riStr = new InputStreamReader(iStr);
		briStr = new BufferedReader(riStr);
		try {
				wr = new OutputStreamWriter (cliente.getOutputStream(), "UTF-8");
		} catch (UnsupportedEncodingException e) {
			e.printStackTrace();
		} catch (IOException e) {
			e.printStackTrace();
		}

		// Conexion establecida y flujos de entrada y salida creados con el servidor
		System.out.println("Introduce el nombre de tres frutas. ");
			
		String sFrutaUno;
		String sFrutaDos;
		String sFrutaTres;
		String sLinea = ""; 

		// Envia la fruta uno
		System.out.println("Fruta Uno: ");
		sFrutaUno = miScan.nextLine();
		try {
			wr.write(sFrutaUno + "\n");
			wr.flush();
		} catch (IOException e) {
			e.printStackTrace();
		}

		try {
			sLinea = briStr.readLine();
		} catch (IOException e) {
			e.printStackTrace();
		}
		System.out.println(sLinea +  "\n");
		
		// Envia la fruta dos
		do
		{
			System.out.println("Fruta dos: ");
			sFrutaDos = miScan.nextLine();
		}
		while(sFrutaDos.equalsIgnoreCase(sFrutaUno));
		
		try {
			wr.write(sFrutaDos + "\n");
			wr.flush();
		} catch (IOException e) {
		}

		try {
			sLinea = briStr.readLine();
		} catch (IOException e) {
			e.printStackTrace();
		}
		
		System.out.println(sLinea +  "\n");
		
		// Envia la fruta tres
		do
		{
			System.out.println("Fruta tres: ");
			sFrutaTres = miScan.nextLine();
		}
		while(sFrutaTres.equalsIgnoreCase(sFrutaUno) || sFrutaTres.equalsIgnoreCase(sFrutaDos));

		try {
			wr.write(sFrutaTres + "\n");
			wr.flush();
		} catch (IOException e) {
		}

		try {
			sLinea = briStr.readLine();
		} catch (IOException e) {
			e.printStackTrace();
		}
		
		System.out.println(sLinea +  "\n");
		
		// Lectura del resumen de aciertos
		try {
			sLinea = briStr.readLine();
		} catch (IOException e) {
			e.printStackTrace();
		}
		
		System.out.println(sLinea +  "\n");
		
		try {
			cliente.close();
		} catch (IOException e) {
			e.printStackTrace();
		}
	}
}
