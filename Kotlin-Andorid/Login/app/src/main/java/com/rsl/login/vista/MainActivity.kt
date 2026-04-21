package com.rsl.login.vista

import android.content.Intent
import android.os.Bundle
import android.widget.Toast
import androidx.activity.enableEdgeToEdge
import androidx.appcompat.app.AppCompatActivity
import com.google.android.material.snackbar.Snackbar
import com.rsl.login.databinding.ActivityMainBinding
import com.rsl.login.datos.Usuario

class MainActivity : AppCompatActivity() {
    private lateinit var binding: ActivityMainBinding //Nose que valor tiene la variable(lateinit) se le pondra mas tarde
    private val usuarios = listOf(
        Usuario("usu1", "123", 0),
        Usuario("usu2", "456", 1)
    )

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        enableEdgeToEdge()
        binding = ActivityMainBinding.inflate(layoutInflater) //Infla el xml con el que trabajaremos
        setContentView(binding.root) //Muestra el diseño en la aplicación
        binding.boton.setOnClickListener { //Se prepara a escuchar el evento de cuando pulse clic en el botón
            iniciar()
        }
    }

    private fun comprobar(usuario: String, contra: String) =
        usuarios.indexOf(Usuario(usuario, contra))

    private fun iniciar() {
        val pos = comprobar(binding.usuario.text.toString(), binding.contra.text.toString())
        if (pos != -1) {
            intent = Intent(
                this,
                Consulta::class.java
            )// Establece el canal de comunicacion entre la actividad main y la actividad Consulta
            intent.putExtra("permisos", usuarios[pos].tipo)
            startActivity(intent)
            finish() //Vuelve a inicio mainActivity ya no está cargado en segundo plano
        } else {
            // Snackbar hace que el mensaje este solamente mientras se ejecuta la actividad
            Snackbar.make(binding.rootview, "Usuario inexistente", Snackbar.LENGTH_LONG).apply {
                setAction("REGISTRATE") {
                    startActivity(Intent(this@MainActivity, Alta::class.java))
                    Toast.makeText(
                        context,
                        "Estoy llendo otra actividad/ventana",
                        Toast.LENGTH_LONG
                    ).show()
                }
                show()
            }
            //Toast permite mostrar el mensaje todo el rato ya que no está asociado a la vista
            //Toast.makeText(this,"Usuario inexistente", Toast.LENGTH_LONG).show()
        }
    }
}