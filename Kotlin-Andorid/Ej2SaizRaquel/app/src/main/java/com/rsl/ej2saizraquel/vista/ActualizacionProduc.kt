package com.rsl.ej2saizraquel.vista


import android.content.Intent
import android.os.Build
import android.os.Bundle
import android.widget.Toast
import androidx.activity.enableEdgeToEdge
import androidx.appcompat.app.AppCompatActivity
import com.rsl.ej2saizraquel.R
import com.rsl.ej2saizraquel.databinding.ActivityActuprodBinding
import com.rsl.ej2saizraquel.databinding.ActivityConsultaCatBinding
import com.rsl.ej2saizraquel.databinding.ActivityConsultaProdBinding
import com.rsl.ej2saizraquel.datos.Empresa
import com.rsl.ej2saizraquel.datos.Producto

class ActualizacionProduc : AppCompatActivity() {
    private lateinit var binding: ActivityActuprodBinding
    private lateinit var producto: Producto
    private val empresa = Empresa.getInstance()
    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        enableEdgeToEdge()
        binding = ActivityActuprodBinding.inflate(layoutInflater)
        setContentView(binding.root)
        setSupportActionBar(binding.toolbar)
        supportActionBar?.setDisplayUseLogoEnabled(true)
        binding.toolbar.setNavigationOnClickListener {
            finish()
        }
        binding.toolbar.setOnMenuItemClickListener { menuItem ->
            when (menuItem.itemId) {
                R.id.casa -> {
                    volverInicio()
                    true
                }

                else -> false
            }
        }

        val productoRecb = if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.TIRAMISU) {
            intent.getParcelableExtra("producto", Producto::class.java)!!
        } else {
            @Suppress("DEPRECATION")
            intent.getParcelableExtra("producto")!!
        }
        if (productoRecb != null) {
            producto = empresa.getCategoria(productoRecb.cod_categoria)
                ?.buscarProducto(productoRecb.cod_producto)!!
        }
        mostrarDatos()
        binding.btnGuardar.setOnClickListener() {
            guardar()
        }
    }

    private fun volverInicio() {
        val intent = Intent(this, ConsultaCategoria::class.java)
        startActivity(intent)
        finish()
    }

    private fun guardar() {
        when {
            binding.txtPrecio.text.toString().isEmpty() || binding.txtPrecio.text.toString()
                .equals("0.0") -> {
                binding.txtPrecio.error =
                    "Por favor, introduza un precio para el producto " + producto.cod_producto
                binding.txtPrecio.requestFocus()
                binding.txtPrecio.setText("0.0")
                return
            }

            binding.txtExistencias.text.toString().isEmpty() -> {
                binding.txtExistencias.error =
                    "Por favor, introduza las existencias para el producto " + producto.cod_producto
                binding.txtExistencias.requestFocus()
                binding.txtExistencias.setText("0")
                return
            }

            else -> {
                producto.precio = binding.txtPrecio.text.toString().toFloat()
                producto.existencias = binding.txtExistencias.text.toString().toInt()
                Toast.makeText(
                    this,
                    "Producto actualizado con éxito",
                    Toast.LENGTH_LONG
                ).show()
                val resultadoIntent = Intent().apply {
                    putExtra("producto", producto)
                }
                setResult(RESULT_OK, resultadoIntent)
                finish()
            }
        }

    }

    private fun mostrarDatos() {
        with(binding) {
            txtCodProducto.setText(producto.cod_producto)
            txtCodCategoria.setText(producto.cod_categoria)
            txtDenomProd.setText(producto.denom_producto)
            txtColor.setText(producto.color)
            txtExistencias.setText(producto.existencias.toString())
            txtPrecio.setText(producto.precio.toString())
        }
    }

}