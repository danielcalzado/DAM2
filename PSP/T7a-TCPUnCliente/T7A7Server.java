import java.io.BufferedReader;
import java.io.IOException;
import java.io.InputStream;
import java.io.InputStreamReader;
import java.io.OutputStreamWriter;
import java.io.Writer;
import java.net.ServerSocket;
import java.net.Socket;

public class T7A7Server {
	static ServerSocket servidorA;
	static ServerSocket servidorB;

	static Socket conexionA;
	static int iPuertoA = 20000;
	static Socket conexionB;
	static int iPuertoB = 20001;

	static Writer wr = null;
	static InputStream iStr = null;
	static InputStreamReader riStr = null;
	static BufferedReader briStr = null;
	
	public static void main (String [] args)
	{
		// Conexion Cliente A
		try {
			servidorA = new ServerSocket(iPuertoA);
		} 
		catch (IOException e) {
			e.printStackTrace();
		}
	
		System.out.println("Esperando conexion desde cliente A");
	
		try {
			conexionA = servidorA.accept();
		} 
		catch (IOException e) {
			e.printStackTrace();
		}
		
		// Conexion Cliente B
		try {
			servidorB = new ServerSocket(iPuertoB);
		} 
		catch (IOException e) {
			e.printStackTrace();
		}
	
		System.out.println("Esperando conexion desde cliente B");
	
		try 
		{
			conexionB = servidorB.accept();
		} 
		catch (IOException e) {
			e.printStackTrace();
		}
		
		System.out.println("Conexiones establecidas");
		// Flujo de entrada desde el cliente A
		try {
			// Activa flujo para lectura de informacion
			iStr = conexionA.getInputStream();
			riStr = new InputStreamReader(iStr);
			briStr = new BufferedReader(riStr);
		} 
		catch (IOException e) {
			e.printStackTrace();
		}
		
		// Flujo de salida al cliente B
		try {
			wr = new OutputStreamWriter (conexionB.getOutputStream(), "UTF-8");
		} 
		catch (IOException e) {
			e.printStackTrace();
		}
		
		/******** Conexion establecida y flujos creados ****/
		System.out.println("Conexiones y flujos establecidos");
		String sInfoRec = "";
		String sInfoRecMod = "";
		
		while(! sInfoRec.equalsIgnoreCase("FIN"))
		{
			sInfoRec = "";
			sInfoRecMod = "";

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
				sInfoRec = briStr.readLine();
			} catch (IOException e) {
				e.printStackTrace();
			}

			System.out.println("Recibido de A: " + sInfoRec);
			if (! sInfoRec.equalsIgnoreCase("Fin"))
			{
				String [] sPalabras = sInfoRec.split(" ");
				
				for (int i=0;i<sPalabras.length;i++)
				{
					if(sPalabras[i].length() == 1)
					{
						sPalabras[i] = "*";
					}
					else if(sPalabras[i].length() == 2)
					{
						sPalabras[i] = "**";
					}
					else if(sPalabras[i].length() == 3)
					{
						sPalabras[i] = "***";
					}
					
					sInfoRecMod = sInfoRecMod + sPalabras[i] + " ";
				}			
			}
			else
			{
				sInfoRecMod="Fin";
			}
			
		
			
			try {
				wr.write(sInfoRecMod + "\n");
				wr.flush();
			} catch (IOException e) {
				e.printStackTrace();
			}
		}
		
		try {
			servidorA.close();
			conexionA.close();
			servidorB.close();
			conexionB.close();
		} catch (IOException e) {
			e.printStackTrace();
		}

	}
}
