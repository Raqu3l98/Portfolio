package com.rsl.booktracer.ui.persona

import android.os.Bundle
import android.view.Menu
import android.view.MenuItem
import android.widget.Toast
import androidx.activity.viewModels
import androidx.appcompat.app.AppCompatActivity
import com.google.android.material.snackbar.Snackbar
import com.rsl.booktracer.R
import com.rsl.booktracer.databinding.ActivityAltaPersonaBinding
import com.rsl.booktracer.datos.local.AppDatabase
import com.rsl.booktracer.datos.local.entities.Persona
import com.rsl.booktracer.ui.consulta.LibrosViewModel
import com.rsl.booktracer.ui.consulta.ConsultaViewModelFactory
import com.rsl.booktracer.ui.consulta.PersonaViewModel

class AltaPersonaActivity : AppCompatActivity() {
    private lateinit var binding: ActivityAltaPersonaBinding
    private val personaViewModel: PersonaViewModel by viewModels {
        val bbdd = AppDatabase.getDatabase(this)
        ConsultaViewModelFactory(bbdd.libroDAO(), bbdd.personaDAO(), bbdd.prestamoDAO())
    }

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        binding = ActivityAltaPersonaBinding.inflate(layoutInflater)
        setContentView(binding.root)
        setSupportActionBar(binding.toolbarPersonas)
        supportActionBar?.setDisplayUseLogoEnabled(true)
        supportActionBar?.setLogo(R.drawable.img_biblio)
        supportActionBar?.setDisplayUseLogoEnabled(true)
        binding.toolbarPersonas.setNavigationOnClickListener {
            finish()
        }
        setupObservers()
        binding.btnAltaPersona.setOnClickListener {
            val dni = binding.txtDniAlta.text.toString()
            if (dni.isNotEmpty()) {
                val nombre = binding.txtNombrePersonaAlta.text.toString()
                if (nombre.isNotEmpty()) {
                    val telefono = binding.txtTelAlta.text.toString()
                    val persona = Persona(dni, nombre, telefono)
                    val resultado = personaViewModel.insertPersona(persona)
                }
            }
        }
        binding.btnLimpiarPersona.setOnClickListener{
            binding.txtDniAlta.setText("")
            binding.txtTelAlta.setText("")
            binding.txtNombrePersonaAlta.setText("")
        }
    }
    override fun onCreateOptionsMenu(menu: Menu?): Boolean {
        menuInflater.inflate(R.menu.toolbar_menu, menu)
        return true
    }

    override fun onOptionsItemSelected(item: MenuItem): Boolean {
        return when (item.itemId) {
            R.id.toolbar -> {
                finishAffinity()
                System.exit(0)
                true
            }

            else -> super.onOptionsItemSelected(item)
        }
    }

    private fun setupObservers() {
        personaViewModel.operacionExistosa.observe(this) { exito ->
            when {
                exito >= 0 -> {
                    Toast.makeText(this, "Persona guardada correctamente", Toast.LENGTH_SHORT)
                        .show()
                    setResult(RESULT_OK)
                    finish()
                }

                exito == -2L -> {
                    Snackbar.make(
                        binding.root,
                        "Todos los campos son obligatorios",
                        Snackbar.LENGTH_LONG
                    ).show()
                }
                /*
                               exito == -7L -> {
                                   Snackbar.make(
                                       binding.root,
                                       "No existe el curso del alumno",
                                       Snackbar.LENGTH_LONG
                                   )
                                       .show()
                               }*/

                else -> {
                    Snackbar.make(binding.root, "Error al guardar el libro", Snackbar.LENGTH_LONG)
                        .show()
                }
            }
        }
    }
}