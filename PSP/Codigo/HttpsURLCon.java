import java.net.MalformedURLException;
import java.net.URL;
import java.security.cert.Certificate;
import java.io.*;
import javax.net.ssl.HttpsURLConnection;
import javax.net.ssl.SSLPeerUnverifiedException;

public class HttpsURLCon{
	String sHost = "localhost";
	String sPagina = "dam2.html";
	
   public static void main(String[] args)
   {
	   HttpsURLCon miCon = new HttpsURLCon();	 
	   miCon.ConfHostNameVer ();				
	   miCon.probarConexion();				// Prueba de la conexion https
   }
   
   private void probarConexion(){
      String https_url = "https://" + sHost + "/" + sPagina;
      URL url;
      try {
    	  	url = new URL(https_url);
    	  	HttpsURLConnection con = (HttpsURLConnection)url.openConnection();
			
    	  	// Muestra la informacion del certificado
    	  	mostrarCertificadoHttps(con);
	     	// Mostrar la pagina
	     	mostrarPagina(con);
      	} catch (MalformedURLException e) {
      		e.printStackTrace();
      	} catch (IOException e) {
      		e.printStackTrace();
      	}
   }
	
   // Muestra la informacion del certifcado
   private void mostrarCertificadoHttps(HttpsURLConnection con){
       if(con!=null){
	      try {
	    	  System.out.println("Codigo de respuesta : " + con.getResponseCode());
	    	  System.out.println("Cipher Suite : " + con.getCipherSuite());
	    	  System.out.println("\n");
				
	    	  Certificate[] certs = con.getServerCertificates();
	    	  for(Certificate cert : certs){
	    		  System.out.println("Tipo Cert : " + cert.getType());
	    		  System.out.println("Hash Code Cert : " + cert.hashCode());
	    		  System.out.println("Algoritmo Cert Public Key : " 
                                   + cert.getPublicKey().getAlgorithm());
	    		  System.out.println("Formato Cert Public Key : " 
                                    + cert.getPublicKey().getFormat());
	    		  System.out.println("\n");
	    	  }		
	      } catch (SSLPeerUnverifiedException e) {
	    	  e.printStackTrace();
	      } catch (IOException e){
	    	  e.printStackTrace();
	      }
     }
   }
	
   // Mostrar la pagina. Aqui se podria hacer el procesamiento que nos pida el ejercicio
   	private void mostrarPagina(HttpsURLConnection con){
	   if(con!=null){
		   try {
			   System.out.println("****** Contenido de la pagina ********");			
			   BufferedReader br = new BufferedReader(new InputStreamReader(con.getInputStream()));
				
			   String input;
				
			   while ((input = br.readLine()) != null){
				   System.out.println(input);
			   }
			   br.close();
		   } catch (IOException e) {
			   e.printStackTrace();
		   }
       }
   }
	
   // Desactiva la comprobacion de nombre 
   private void ConfHostNameVer ()
   {
	   javax.net.ssl.HttpsURLConnection.setDefaultHostnameVerifier(
	   new javax.net.ssl.HostnameVerifier(){

	   public boolean verify(String hostname,
			   javax.net.ssl.SSLSession sslSession) {
	           	return hostname.equals(sHost); // or return true
	       	}
	   });
   }
}
