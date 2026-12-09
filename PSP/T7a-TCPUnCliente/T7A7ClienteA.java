import java.io.IOException;
import java.io.OutputStreamWriter;
import java.io.UnsupportedEncodingException;
import java.io.Writer;
import java.net.Socket;
import java.net.UnknownHostException;
import java.util.Scanner;

public class T7A7ClienteA {

	static Socket cliente;
	static int iPuerto = 20000;
	static Writer wr = null;
	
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
	
		try {
				wr = new OutputStreamWriter (cliente.getOutputStream(), "UTF-8");
		} catch (UnsupportedEncodingException e) {
			e.printStackTrace();
		} catch (IOException e) {
			e.printStackTrace();
		}

		// Conexion establecida y flujo de salida creado en el cliente A
		String sLinea = "";
		do
		{
			System.out.print("Escribe el men. a enviar. Termina con Fin: ");
			sLinea = miScan.nextLine();
			try {
				wr.write(sLinea + "\n");
				wr.flush();
			} catch (IOException e) {
				e.printStackTrace();
			}
		}
		while(!sLinea.equalsIgnoreCase("Fin"));		
		
		miScan.close();
		
		try {
			cliente.close();
		} catch (IOException e) {
			e.printStackTrace();
		}
	}
}
