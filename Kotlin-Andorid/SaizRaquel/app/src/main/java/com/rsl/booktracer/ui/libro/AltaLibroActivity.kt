package com.rsl.booktracer.ui.libro

import android.os.Bundle
import android.view.Menu
import android.view.MenuItem
import android.widget.Toast
import androidx.activity.viewModels
import androidx.appcompat.app.AppCompatActivity
import com.google.android.material.snackbar.Snackbar
import com.rsl.booktracer.R
import com.rsl.booktracer.databinding.ActivityAltaBinding
import com.rsl.booktracer.datos.local.AppDatabase
import com.rsl.booktracer.datos.local.entities.Libro
import com.rsl.booktracer.ui.consulta.LibrosViewModel
import com.rsl.booktracer.ui.consulta.ConsultaViewModelFactory


class AltaLibroActivity : AppCompatActivity() {
    private lateinit var binding: ActivityAltaBinding
    private val libroViewModel: LibrosViewModel by viewModels {
        val bbdd = AppDatabase.getDatabase(this)
        ConsultaViewModelFactory(bbdd.libroDAO(), bbdd.personaDAO(), bbdd.prestamoDAO())
    }

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        binding = ActivityAltaBinding.inflate(layoutInflater)
        setContentView(binding.root)
        setSupportActionBar(binding.toolbarLibros)
        supportActionBar?.setDisplayUseLogoEnabled(true)
        supportActionBar?.setLogo(R.drawable.img_biblio)
        supportActionBar?.setDisplayUseLogoEnabled(true)
        binding.toolbarLibros.setNavigationOnClickListener {
            finish()
        }
        setupObservers()
        binding.btnGuardar.setOnClickListener {
            val isbn = binding.txtIsbnAlta.text.toString()
            if (isbn.isNotEmpty()) {
                val titulo = binding.txtTituloAlta.text.toString()
                var autor = binding.txtAutorAlta.text.toString()
                if (autor.isNullOrEmpty()) {
                    autor = "Desconocido"
                }
                val libro = Libro(isbn, titulo, autor)
                val resultado = libroViewModel.insertLibro(libro)
            }
        }
        binding.btnBorrarCampos.setOnClickListener{
            binding.txtIsbnAlta.setText("")
            binding.txtAutorAlta.setText("")
            binding.txtTituloAlta.setText("")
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
        libroViewModel.operacionExistosa.observe(this) { exito ->
            when {
                exito >= 0 -> {
                    Toast.makeText(this, "Libro guardado correctamente", Toast.LENGTH_SHORT).show()
                    setResult(RESULT_OK) // Opcional, por si la pantalla anterior espera confirmación
                    finish() // Cerramos la pantalla solo si tuvo éxito
                }

                exito == -2L -> {
                    Snackbar.make(
                        binding.root,
                        "Todos los campos son obligatorios",
                        Snackbar.LENGTH_LONG
                    ).show()
                }


                else -> {
                    Snackbar.make(binding.root, "Error al guardar el libro", Snackbar.LENGTH_LONG)
                        .show()
                }
            }
        }
    }
}