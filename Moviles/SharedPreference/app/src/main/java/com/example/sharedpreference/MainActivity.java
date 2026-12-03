package com.example.sharedpreference;

import android.content.Context;
import android.content.SharedPreferences;
import android.os.Bundle;
import android.widget.EditText;
import android.widget.Toast;

import androidx.activity.EdgeToEdge;
import androidx.appcompat.app.AppCompatActivity;
import androidx.core.graphics.Insets;
import androidx.core.view.ViewCompat;
import androidx.core.view.WindowInsetsCompat;

public class MainActivity extends AppCompatActivity {

    private EditText etNombre;
    SharedPreferences preferences;


    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        EdgeToEdge.enable(this);
        setContentView(R.layout.activity_main);
        ViewCompat.setOnApplyWindowInsetsListener(findViewById(R.id.main), (v, insets) -> {
            Insets systemBars = insets.getInsets(WindowInsetsCompat.Type.systemBars());
            v.setPadding(systemBars.left, systemBars.top, systemBars.right, systemBars.bottom);
            return insets;
        });


        etNombre = (EditText) findViewById(R.id.etNombre);
        preferences = this.getSharedPreferences("datos", Context.MODE_PRIVATE); //creamos fichero intermo en la aplicacion
        String nombreAlmacenado = preferences.getString("nombre", "Aun no ha especificado el nombre");
        etNombre.setHint(nombreAlmacenado);

        // es importante conocer el ciclo de vida de las actividades

    }
    @Override
    protected void onDestroy() {
        super.onDestroy();
        SharedPreferences.Editor editor = preferences.edit();
        editor.putString("nombre", etNombre.getText().toString());
        editor.commit();
        Toast.makeText(getApplicationContext(), "Se ha guardado el nombre " + etNombre.getText().toString(), Toast.LENGTH_SHORT).show();
    }

}