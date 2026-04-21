package com.rsl.ejercicio1.vista

import android.content.Intent
import android.os.Build
import android.os.Bundle
import android.widget.Toast
import androidx.activity.enableEdgeToEdge
import androidx.appcompat.app.AppCompatActivity
import androidx.core.view.ViewCompat
import androidx.core.view.WindowInsetsCompat
import com.google.android.material.snackbar.Snackbar
import com.rsl.ejercicio1.R
import com.rsl.ejercicio1.databinding.ActivityAltaBinding
import com.rsl.ejercicio1.datos.Empresa
import com.rsl.ejercicio1.datos.Vehiculo

class Alta: AppCompatActivity(){
    private val empresa = Empresa.getInstance()
    private lateinit var binding: ActivityAltaBinding
    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        enableEdgeToEdge()
        binding= ActivityAltaBinding.inflate(layoutInflater)
        setContentView(binding.root)
        binding.btnAlta.setOnClickListener {
            darAltaVehiculo(empresa)
        }
    }
    private fun darAltaVehiculo(empresa: Empresa) {
        var nombre: String=binding.txtNombreAlta.text.toString()
        var apellidos: String=binding.txtApellidos.text.toString()
        var dni: String=binding.txtDniAlta.text.toString()
        var email: String=binding.txtEmail.text.toString()
        var matricula: String=binding.txtAltaMatricula.text.toString()
        var modelo: String=binding.txtAltaModelo.text.toString()
        var observaciones: String=binding.txtObservaciones.text.toString()
        var fecha: String=binding.txtFecha.text.toString()
        var estado: Boolean=false
        when{
            nombre.isEmpty()->{
                binding.txtNombreAlta.error="Introduzca el nombre del cliente"
                binding.txtNombreAlta.requestFocus()
                return
            }
            dni.isEmpty()->{
                binding.txtDniAlta.error="Introduzca el DNI del cliente"
                binding.txtDniAlta.requestFocus()
                return
            }
            matricula.isEmpty()->{ //Comprobacion tambien en mayusculas
                binding.txtAltaMatricula.error="Introduzca la matrícula del vehículo"
                binding.txtAltaMatricula.requestFocus()
                return
            }
            modelo.isEmpty()->{
                binding.txtAltaModelo.error="Introduzca el modelo del vehículo"
                binding.txtAltaModelo.requestFocus()
                return
            }
            email.isEmpty()||!email.contains("@")->{
                binding.txtEmail.error="Introduzca el email del cliente"
                binding.txtEmail.requestFocus()
                return
            }
            else->{
                empresa.altaVehiculos(Vehiculo(dni,nombre,apellidos,email,matricula,modelo,fecha,observaciones,estado))
                Toast.makeText(this,"Vehículo registrado con éxito", Toast.LENGTH_LONG).show()
               val resultadoIntent= Intent().apply {
                   putExtra("empresa",empresa)
               }
                setResult(RESULT_OK,resultadoIntent)
                finish()
            }
        }

    }
}
