package com.rsl.ejercicio1.vista

import android.content.Intent
import android.os.Bundle
import android.widget.Toast
import androidx.activity.enableEdgeToEdge
import androidx.annotation.ColorInt
import androidx.appcompat.app.AppCompatActivity
import com.google.android.material.snackbar.Snackbar
import com.rsl.ejercicio1.databinding.ActivityMainBinding
import com.rsl.ejercicio1.datos.Usuario
import org.jetbrains.annotations.Contract

class MainActivity : AppCompatActivity() {
    private lateinit var binding: ActivityMainBinding
    private val usuarios = listOf(
        Usuario("Raquel", "123", 1),
        Usuario("Manuel", "456", 0),
        Usuario("Daniel", "789", 1),
        Usuario("Bea", "956", 0)
    )

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        enableEdgeToEdge()
        binding = ActivityMainBinding.inflate(layoutInflater)
        setContentView(binding.root)
        setSupportActionBar(binding.toolbar2)
        binding.toolbar2.setNavigationOnClickListener {
            finish()
        }
        binding.boton.setOnClickListener {
            iniciar()
        }
    }

    private fun comprobar(usuario: String, contrasenna: String): Int {
        val usuarioLog = usuario.trim()
        val contraLog = contrasenna.trim()
        return usuarios.indexOf(Usuario(login = usuarioLog, contra = contraLog))
    }

    private fun iniciar() {
        val pos = comprobar(binding.usuario.text.toString(), binding.contra.text.toString())
        if (pos != -1) {
            intent = Intent(this, Consulta::class.java)
            intent.putExtra("permisos", usuarios[pos].tipo)
            startActivity(intent)
            finish()
        } else {
            Toast.makeText(this,"El usuario introducido no existe", Toast.LENGTH_LONG).show()
        }
    }


}