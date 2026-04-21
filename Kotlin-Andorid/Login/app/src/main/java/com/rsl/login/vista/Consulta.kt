package com.rsl.login.vista

import android.app.Activity
import android.content.Intent
import android.os.Bundle
import android.widget.LinearLayout
import android.widget.Toast
import androidx.activity.enableEdgeToEdge
import androidx.activity.result.contract.ActivityResultContracts
import androidx.appcompat.app.AppCompatActivity
import androidx.core.view.ViewCompat
import androidx.core.view.WindowInsetsCompat
import androidx.recyclerview.widget.LinearLayoutManager
import com.rsl.login.R
import com.rsl.login.databinding.ActivityConsulta2Binding
import com.rsl.login.datos.Caso
import com.rsl.login.datos.Empresa
import com.rsl.login.datos.Evento

class Consulta : AppCompatActivity(), Evento {
    private var empresa= Empresa()
    private lateinit var linearLayout: LinearLayoutManager
    private var tipo = 0
    private lateinit var binding: ActivityConsulta2Binding
    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        enableEdgeToEdge()
        binding = ActivityConsulta2Binding.inflate(layoutInflater)
        setContentView(binding.root)
        tipo = intent.getIntExtra("permisos", 0)
        configurarRecycler()
        binding.btAnyadir.setOnClickListener {
            altaCasos()
        }
    }

    private fun configurarRecycler() {
        linearLayout = LinearLayoutManager(this)
        binding.recycler.layoutManager = linearLayout //IMPORTANTE
        binding.recycler.adapter = CasoAdapter(empresa.getCasos(), this, tipo) //IMPORTANTE
        binding.recycler.setHasFixedSize(true) //Todas las tarjetas tendrán el mismo tamaño
    }



    override fun pulsacionCorta(caso: Caso) {
        intent =
            Intent(this, DatosCliente::class.java)//intent nos pone en comunicacion 2 actividades
        intent.putExtra("caso", caso)
        resultadoActivity.launch(intent)
        // startActivity(intent)
        //Toast.makeText(this, "Has pulsado en el caso " + caso.codigo, Toast.LENGTH_LONG).show()
    }

    override fun pulsacionLarga(caso: Caso) {
        if (tipo == 1) {
            empresa.cerrarCaso(caso)
        }
    }

    var resultadoActivity =
        registerForActivityResult(ActivityResultContracts.StartActivityForResult()) {
        result->
            if(result.resultCode==Activity.RESULT_OK){
                val dato:Intent?=result.data
                if(dato!=null){
                    val caso=dato.getParcelableExtra("caso",Caso::class.java)
                    val pos=empresa.actualizarCaso(caso!!)
                    binding.recycler.adapter!!.notifyItemChanged(pos)
                }
            }
        // Toast.makeText(this,"He regresado",Toast.LENGTH_LONG).show()
        }
    private fun altaCasos(){
        intent= Intent(this,Alta::class.java)
        resultadoAlta.launch(intent)
    }
    var resultadoAlta=registerForActivityResult(ActivityResultContracts.StartActivityForResult()){

    }
}