import java.io.BufferedReader;
import java.io.IOException;
import java.io.InputStream;
import java.io.InputStreamReader;
import java.io.OutputStreamWriter;
import java.io.Writer;
import java.net.ServerSocket;
import java.net.Socket;
import java.util.Scanner;

public class T7A4Server {
	static ServerSocket servidor;
	static Socket conexion;
	static int iPuerto = 20000;
	static Writer wr = null;
	static InputStream iStr = null;
	static InputStreamReader riStr = null;
	static BufferedReader briStr = null;
	
	public static void main (String [] args)
	{
		int iNumAdiv = 0;
		int iNumIntentos = 0;
		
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
		
		// Conexion establecida y flujos creados
		
		iNumAdiv = (int)(Math.random() * 100);
		System.out.println("El numero que debera adivinar es: " + iNumAdiv);
		
		int iNumDesdeCli = -1;
		String sRespCli = "";
		String sMens = "";
		
		try {
			wr.write("Intenta adivinar mi numero. Entreo 0 y 100"  + "\n");
			wr.flush();
		} catch (IOException e) {
			e.printStackTrace();
		}

		while(iNumDesdeCli != iNumAdiv)
		{
			try {
				while(!briStr.ready())
				{
						Thread.sleep(0);
				}
			} catch (IOException e) {
				// TODO Auto-generated catch block
				e.printStackTrace();
			} catch (InterruptedException e) {
				// TODO Auto-generated catch block
				e.printStackTrace();
			}
			
			try {
				sRespCli = briStr.readLine();
			} catch (IOException e) {
				e.printStackTrace();
			}

			iNumIntentos++;
			
			System.out.println(sRespCli);
			iNumDesdeCli = Integer.parseInt(sRespCli);
			
			if (iNumDesdeCli > iNumAdiv)
			{
				sMens = "Intenta con un numero menor";
			}
			else if (iNumDesdeCli < iNumAdiv)
			{
				sMens = "Intenta con un numero mayor";
			}
			else
			{
				sMens = "Acierto !!!!";				
			}
			
			try {
				wr.write(sMens + "\n");
				wr.flush();
			} catch (IOException e) {
				e.printStackTrace();
			}
		}

		try {
			wr.write("Lo has conseguido despues de " + iNumIntentos + " aciertos\n");
			wr.flush();
		} catch (IOException e) {
			e.printStackTrace();
		}
		
		System.out.println("Conseguido despues de " + iNumIntentos + " aciertos\n");
		
		try {
			servidor.close();
			conexion.close();
		} catch (IOException e) {
			e.printStackTrace();
		}

	}

}
