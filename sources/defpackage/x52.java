package defpackage;

import com.google.gson.Gson;
import com.google.gson.TypeAdapter;
import com.google.gson.reflect.TypeToken;
import com.google.gson.stream.JsonReader;
import com.google.gson.stream.JsonWriter;
import java.lang.reflect.Type;
import java.lang.reflect.TypeVariable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class x52 extends TypeAdapter {
    public final Gson a;
    public final TypeAdapter b;
    public final Type c;

    public x52(Gson gson, TypeAdapter typeAdapter, Type type) {
        this.a = gson;
        this.b = typeAdapter;
        this.c = type;
    }

    @Override // com.google.gson.TypeAdapter
    public final Object read(JsonReader jsonReader) {
        return this.b.read(jsonReader);
    }

    /* JADX WARN: Code duplicated, block: B:25:0x003b  */
    @Override // com.google.gson.TypeAdapter
    public final void write(JsonWriter jsonWriter, Object obj) {
        TypeAdapter typeAdapterA;
        Type type = this.c;
        Type type2 = (obj == null || !((type instanceof Class) || (type instanceof TypeVariable))) ? type : obj.getClass();
        TypeAdapter typeAdapter = this.b;
        if (type2 != type) {
            TypeAdapter adapter = this.a.getAdapter(TypeToken.get(type2));
            if (adapter instanceof ak1) {
                TypeAdapter typeAdapter2 = typeAdapter;
                while ((typeAdapter2 instanceof bt1) && (typeAdapterA = ((bt1) typeAdapter2).a()) != typeAdapter2) {
                    typeAdapter2 = typeAdapterA;
                }
                if (typeAdapter2 instanceof ak1) {
                    typeAdapter = adapter;
                }
            } else {
                typeAdapter = adapter;
            }
        }
        typeAdapter.write(jsonWriter, obj);
    }
}
