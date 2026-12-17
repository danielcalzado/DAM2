import java.io.BufferedReader;
import java.io.IOException;
import java.io.InputStream;
import java.io.InputStreamReader;
import java.io.OutputStreamWriter;
import java.io.Writer;
import java.net.Socket;

public class HTTPTcp {
	static String sIp = "";
	static String sUsu = "";
	static String sPass = "";
	static Socket cliente;
	static int iPuerto = 80;
	static Writer wr = null;
	static InputStream iStr = null;
	static InputStreamReader riStr = null;
	static BufferedReader briStr = null;
	
	public static void main (String [] args)
	{
		// IP del servidor. Suponemos servidor en el mismo equipo
		sIp = "127.0.0.1";		 
		
		// Estableciendo las conexiones con el servidor http
		EstabCon();			
		LeerListado("dam2.html");	// Pide la pagina pasada por parametro
	}

	// Establece conexion con el servidor http
	static public void EstabCon()
	{
		try {
			cliente = new Socket(sIp,iPuerto);
			iStr = cliente.getInputStream();
			riStr = new InputStreamReader(iStr);
			briStr = new BufferedReader(riStr);
			wr = new OutputStreamWriter (cliente.getOutputStream(), "UTF-8");
		} catch (IOException e) {
			System.out.println("Servidor http " + sIp + " no accesible");
		}
	}
	
	// Lectura del listado en el servidor
	static public void LeerListado(String sPagina)
	{
		String sInfo = "";
		try {
			wr.write("GET /" + sPagina + " HTTP/1.1\r\nHost:127.0.0.1\r\n\r\n");
			wr.flush();

			while(!briStr.ready())
			{
				Thread.sleep(0);
			}
			while(briStr.ready())
			{
				sInfo = briStr.readLine();
				System.out.println(sInfo);
			}
		} catch (IOException | InterruptedException e) {
			e.printStackTrace();
		}
	}	
}
