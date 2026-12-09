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

public class T7A1Cliente {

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
		String sInfoTec = "";
		do
		{
			System.out.print("Introduce el texto a enviar al servidor o fin para terminar ");
			sInfoTec = miScan.nextLine();
			// Envia al servidor la informacion leída
			try {
	
				wr.write(sInfoTec + "\n");
				wr.flush();
			} catch (IOException e) {

				e.printStackTrace();
			}
			
			// Recupera y muestra desde el servidor la informacion de respuesta
			String sLinea = "";
			// Desde el servidor recibe una primera cadena con el numero de letras del texto recibido
			try {
				sLinea = briStr.readLine();
			} catch (IOException e) {
				e.printStackTrace();
			}
			System.out.println("\t\t" + sLinea);

			// Desde el servidor recibe una primera cadena con el texto enviado en mayusculas
			try {
				sLinea = briStr.readLine();
			} catch (IOException e) {
				e.printStackTrace();
			}
			System.out.println("\t\t" + sLinea);
		}
		while(! sInfoTec.equalsIgnoreCase("Fin"));
		
		try {
			cliente.close();
		} catch (IOException e) {
			e.printStackTrace();
		}
	}
}
