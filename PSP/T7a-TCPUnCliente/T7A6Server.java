import java.io.BufferedReader;
import java.io.IOException;
import java.io.InputStream;
import java.io.InputStreamReader;
import java.io.OutputStreamWriter;
import java.io.Writer;
import java.net.ServerSocket;
import java.net.Socket;
import java.util.ArrayList;
import java.util.Iterator;

public class T7A6Server {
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
		
		/******** Conexion establecida y flujos creados ****/
		ArrayList <String> menValidos = new ArrayList <> (); 
		ArrayList <String> menFalsos = new ArrayList <> (); 
		String sInfoLe="";
		
		for (int i=0; i<10;i++)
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
				sInfoLe = briStr.readLine();
			} catch (IOException e) {
				e.printStackTrace();
			}
			
			if(sInfoLe.contains("m"))
			{
				menValidos.add(sInfoLe);
			}	
			else
			{
				menFalsos.add(sInfoLe);
			}	
		}
		
		System.out.println("Mostrando los mensajes Validos: ");
		Iterator <String> iter = menValidos.iterator();
		
		while(iter.hasNext())
		{
			System.out.println("\t* " + iter.next());
		}
		
		System.out.println("\nMostrando los mensajes Erroneos: ");
		iter = menFalsos.iterator();
		
		while(iter.hasNext())
		{
			System.out.println("\t *" + iter.next());
		}
		
		try {
			servidor.close();
			conexion.close();
		} catch (IOException e) {
			e.printStackTrace();
		}

	}
}
