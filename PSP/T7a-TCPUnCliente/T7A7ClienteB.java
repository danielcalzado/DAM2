import java.io.BufferedReader;
import java.io.IOException;
import java.io.InputStream;
import java.io.InputStreamReader;
import java.io.OutputStreamWriter;
import java.io.UnsupportedEncodingException;
import java.net.Socket;
import java.net.UnknownHostException;
import java.util.Scanner;

public class T7A7ClienteB {

	static Socket cliente;
	static int iPuerto = 20001;
	static InputStream iStr = null;
	static InputStreamReader riStr = null;
	static BufferedReader briStr = null;
	
	public static void main (String [] args)
 		{
		Scanner miScan = new Scanner(System.in);
		
		try {
				cliente = new Socket("127.0.0.1",iPuerto);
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

		// Conexion establecida y flujo de entrada creada con el servidor
		String sInfo = "";
		while (!sInfo.equalsIgnoreCase("Fin"))
		{
			try {
				while(! briStr.ready())
				{
					Thread.sleep(0);
				}
			} catch (IOException e) {
				e.printStackTrace();
			} catch (InterruptedException e) {
				e.printStackTrace();
			}

			try {
				sInfo = briStr.readLine();
			} catch (IOException e) {
				e.printStackTrace();
			}
			
			System.out.println("Recibido: " + sInfo);
		}
		
		try {
			cliente.close();
		} catch (IOException e) {
			e.printStackTrace();
		}
	}
}
