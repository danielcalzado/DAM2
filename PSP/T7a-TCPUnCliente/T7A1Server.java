import java.io.BufferedReader;
import java.io.IOException;
import java.io.InputStream;
import java.io.InputStreamReader;
import java.io.OutputStreamWriter;
import java.io.Writer;
import java.net.ServerSocket;
import java.net.Socket;
public class T7A1Server {

	static ServerSocket servidor;
	static Socket conexion;
	static int iPuerto = 20000;
	static Writer wr = null;
	static InputStream iStr = null;
	static InputStreamReader riStr = null;
	static BufferedReader briStr = null;
	
	public static void main (String [] args)
	{
		try {
			servidor = new ServerSocket(iPuerto);
		} 
		catch (IOException e) {
			e.printStackTrace();
		}
	
		System.out.println("Esperando conexion desde cliente");
	
		try {
			conexion = servidor.accept();
		} 
		catch (IOException e) {
			e.printStackTrace();
		}
	
		System.out.println("Cliente conectado en " + conexion.getInetAddress());
		//	System.out.println("Cliente	conectado en" + conexion.getInetAddress().getHostName());
	
		try {
			// Activa flujo para lectura de informacion
			iStr = conexion.getInputStream();
			riStr = new InputStreamReader(iStr);
			briStr = new BufferedReader(riStr);
			wr = new OutputStreamWriter (conexion.getOutputStream(), "UTF-8");
		} 
		catch (IOException e) {
			e.printStackTrace();
		}

		String sLinea = "";
		do
		{
			try {
				sLinea = briStr.readLine();
			} catch (IOException e) {
				e.printStackTrace();
			}
			System.out.println("\t\tRecibido: " + sLinea);
			
			
			
			try {
				wr.write(sLinea + " tiene " + sLinea.length() + " letras \n");
				//wr.flush();
				wr.write("La cadena recibida en mayusculas es " + sLinea.toUpperCase() + "\n");
				wr.flush();				
			} catch (IOException e) {
				e.printStackTrace();
			}
		}
		while(! sLinea.equalsIgnoreCase("Fin"));

		try {
			servidor.close();
			conexion.close();
		} catch (IOException e) {
			e.printStackTrace();
		}
	}
}
