import java.io.BufferedReader;
import java.io.IOException;
import java.io.InputStream;
import java.io.InputStreamReader;
import java.io.OutputStreamWriter;
import java.io.Writer;
import java.net.ServerSocket;
import java.net.Socket;
import java.util.Scanner;

public class T7A3Server {
	static ServerSocket servidor;
	static Socket conexion;
	static int iPuerto = 20000;
	static Writer wr = null;
	static InputStream iStr = null;
	static InputStreamReader riStr = null;
	static BufferedReader briStr = null;
	
	public static void main (String [] args)
	{
		Scanner miScan = new Scanner(System.in);
		
		String [] sArrPreg = {
				"¿Numero de dias de la semana?",
				"¿Numero de meses del anio?",
				"¿Dia anterior al domingo?", 
				"¿Dia entre el martes y el jueves?"};
		
		String [] sArrRes = {
				"siete",
				"doce", 
				"sabado", 
				"miercoles"};
		
		int iTamanoArr = sArrPreg.length;
		boolean [] bYaPreg =  new boolean[iTamanoArr]; 
		
		int iPregReal = 0;
		int iPregCorrectas = 0;
	
		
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

		String sOpcion = "";
		String sRespCli  = "";
		
		while (iPregReal < iTamanoArr)
		{
			System.out.println("Fin para terminar. Cualquier otra cosa para hacer una nueva pregunta: ");
			sOpcion = miScan.nextLine();
			
			if(sOpcion.equalsIgnoreCase("Fin"))
			{
				try {
					wr.write("Fin");
					wr.flush();
				} catch (IOException e) {
					e.printStackTrace();
				}
				
				break;
			}
			
			iPregReal++;
			
			// Pregunta aleatoria a hacer
			int iPregInd = (int)(Math.random() * iTamanoArr);
			
			while(bYaPreg[iPregInd])
			{
				iPregInd = (int)(Math.random() * iTamanoArr);
			}
			
			System.out.println("Pregunta: " + sArrPreg[iPregInd]);
			bYaPreg[iPregInd] = true;
			
			try {
				wr.write(sArrPreg[iPregInd] + "\n");
				wr.flush();
			} catch (IOException e) {
				e.printStackTrace();
			}
			
			try {
				sRespCli = briStr.readLine();
			} catch (IOException e) {
				e.printStackTrace();
			}

			System.out.println(sRespCli);
			
			if(sRespCli.equalsIgnoreCase(sArrRes[iPregInd]))
			{
				iPregCorrectas++;
			}
		}
		System.out.println("Aciertos: " + iPregCorrectas + " de " + iPregReal + " preguntas realizadas");
		
		try {
			servidor.close();
			conexion.close();
		} catch (IOException e) {
			e.printStackTrace();
		}
	}
}
