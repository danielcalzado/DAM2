import java.io.BufferedReader;
import java.io.IOException;
import java.io.InputStream;
import java.io.InputStreamReader;
import java.io.OutputStreamWriter;
import java.io.Writer;
import java.net.ServerSocket;
import java.net.Socket;

public class T7A5Server {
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
		double dSumaImp = 0;
		String sInfoLe = "";
		String [] sArrInfo;
		double dPrec = 0;
		String sNom = "";
		
		// Recibe cinco mensajes
		for(int i=0;i<5;i++)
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
			
			sArrInfo = sInfoLe.split(" ");
			sNom = sArrInfo [0];
			dPrec = Double.parseDouble(sArrInfo [1]); 
			
			if(sNom.charAt(0) == 'A')
			{
				dSumaImp += (dPrec * 1.10);
			}
			else
			{
				dSumaImp += (dPrec * 1.21);
			}
		}
		
		System.out.println("El precio total es: " + dSumaImp);
		
		try {
			wr.write("El precio total es: " + dSumaImp + "\n");
			wr.flush();
		} catch (IOException e) {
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
