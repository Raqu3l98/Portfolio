package com.rsl.saiz.ui.alta

import android.os.Bundle
import android.widget.Toast
import androidx.activity.viewModels
import androidx.appcompat.app.AppCompatActivity
import com.google.android.material.snackbar.Snackbar
import com.rsl.saiz.R
import com.rsl.saiz.databinding.ActivityAltaBinding
import com.rsl.saiz.datos.AppDatabase
import com.rsl.saiz.datos.entities.Ejercicios
import com.rsl.saiz.ui.consulta.ConsultaViewModelFactory
import com.rsl.saiz.ui.consulta.viewModels.ConsultaEjerViewModel



class AltaEjercicioActivity: AppCompatActivity() {
    private lateinit var binding: ActivityAltaBinding
    private var rutinaId: Long = 0
    private val ejerciciosViewModel: ConsultaEjerViewModel by viewModels {
        val bbdd = AppDatabase.getDatabase(this)
        ConsultaViewModelFactory(bbdd.FitDAO())
    }

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        binding = ActivityAltaBinding.inflate(layoutInflater)
        setContentView(binding.root)
        supportActionBar?.setDisplayUseLogoEnabled(true)
        supportActionBar?.setLogo(R.drawable.img_gym)
        supportActionBar?.setDisplayUseLogoEnabled(true)
        binding.toolbarLibros.setNavigationOnClickListener {
            finish()
        }
        setupObservers()
        rutinaId = intent.getLongExtra("rutinaId", 0)
        binding.btnGuardar.setOnClickListener {
            val nombre = binding.txtNombreEj.text.toString()
            val repeticiones = binding.txtRepEj.text.toString()
            if (nombre.isNotEmpty()) {
                if (repeticiones.isNotEmpty()) {
                    val ejercicio = Ejercicios(null, nombre, rutinaId, repeticiones.toInt())
                ejerciciosViewModel.insertEjercicio(ejercicio)
                }
            }
        }
        binding.btnBorrarCampos.setOnClickListener {
            binding.txtRepEj.setText("")
            binding.txtNombreEj.setText("")
        }


    }

    private fun setupObservers() {
        ejerciciosViewModel.operacionExistosa.observe(this){exito->
            when {
                exito >= 0 -> {
                    Toast.makeText(this, "Ejercicio guardado correctamente", Toast.LENGTH_SHORT).show()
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


                else -> {
                    Snackbar.make(binding.root, "Error al guardar el ejercicio", Snackbar.LENGTH_LONG)
                        .show()
                }
            }
        }
    }
}
