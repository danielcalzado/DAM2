import java.io.BufferedReader;
import java.io.IOException;
import java.io.InputStream;
import java.io.InputStreamReader;
import java.io.OutputStreamWriter;
import java.io.Writer;
import java.net.ServerSocket;
import java.net.Socket;

public class T7A2Server {

	static ServerSocket servidor;
	static Socket conexion;
	static int iPuerto = 20000;
	static Writer wr = null;
	static InputStream iStr = null;
	static InputStreamReader riStr = null;
	static BufferedReader briStr = null;
	
	public static void main (String [] args)
	{
		String [] sFrutas = {"Manzana","Fresa","Naranja", "Uva", "Sandia"}; 
		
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

		// Recibe del cliente tres frutas
		String sFruta = "";
		String sResp = "";
		boolean bAcierto;
		int iNumAciertos = 0;
		
		for (int i=0 ; i<3;i++)
		{
			try {
				sFruta = briStr.readLine();
			} catch (IOException e) {
				e.printStackTrace();
			}
			
			System.out.println("Recibido desde el cliente: " + sFruta);
			
			bAcierto = false;
			for (int j=0; j< sFrutas.length;j++)
			{
				if(sFruta.equalsIgnoreCase(sFrutas[j]))
				{
					bAcierto = true;
					break;
				}
			}
			
			if(bAcierto)
			{
				sResp = "Acertaste !!!\n";
				iNumAciertos++;
			}
			else
			{
				sResp = "Fallaste !!!\n";
			}
			
			try {
				wr.write(sResp);
				wr.flush();
			} catch (IOException e) {
				e.printStackTrace();
			}
		}
		
		try {
			wr.write("Has tenido " + iNumAciertos + " aciertos\n");
			wr.flush();
		} catch (IOException e) {
			e.printStackTrace();
		}
		
		try {
			Thread.sleep(100);
		} catch (InterruptedException e) {
			e.printStackTrace();
		}

		try {
			servidor.close();
			conexion.close();
		} catch (IOException e) {
			e.printStackTrace();
		}
	}
}
