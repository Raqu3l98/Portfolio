class Persona {
    var nombre: String=""
        set(value) { field = if (value.isEmpty()) " sin Nombre" else value
        }
        get() = "Nombre:$field"
    var apellido:String =""
        get() {return "Apellido:"+ field.uppercase()}
        set(value) {
            field=if(value.isEmpty())" Sin apellido" else value }
}