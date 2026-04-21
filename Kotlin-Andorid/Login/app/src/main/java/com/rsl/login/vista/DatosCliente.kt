package com.rsl.login.vista

import android.app.Activity
import android.content.Intent
import android.os.Bundle
import androidx.activity.enableEdgeToEdge
import androidx.appcompat.app.AppCompatActivity
import com.rsl.login.databinding.ActivityDatosClienteBinding
import com.rsl.login.datos.Caso
import com.rsl.login.datos.Cliente

class DatosCliente : AppCompatActivity() {
    private lateinit var binding: ActivityDatosClienteBinding
    lateinit var caso:Caso
    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        enableEdgeToEdge()
        binding = ActivityDatosClienteBinding.inflate(layoutInflater)
        setContentView(binding.root)

       caso = intent.getParcelableExtra("caso", Caso::class.java)!!
       // val cliente=intent.getParcelableExtra("cliente", Cliente::class.java)
        if (caso != null) {
            mostrarDatos()
            binding.btGuardar.setOnClickListener {
                guardar()
            }
            binding.btCancelar.setOnClickListener { mostrarDatos() }
        }

        binding.btRegresar.setOnClickListener {
            regresar()
        }
    }

    private fun mostrarDatos() {
        with(binding) {
            txtCodigo.setText(caso.codigo)
            txtDenominacion.setText(caso.denominacion)
            txtFecha.setText(caso.fecha)
            txtObservaciones.setText(caso.observaciones)
        }
    }

    private fun guardar(){
        with(binding){
            caso.denominacion=binding.txtDenominacion.text.toString()
            caso.fecha=binding.txtFecha.text.toString()
            caso.observaciones=binding.txtObservaciones.text.toString()
        }

    }

    private fun regresar() {
        val intentResultado= Intent().apply {
            putExtra("caso",caso)
        }
        setResult(Activity.RESULT_OK,intentResultado) //Manda que ha sido correcto ademas de los datos que tiene que tener en cuenta en la otra actividad
        finish();
    }
}
