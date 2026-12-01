package defpackage;

import com.google.gson.JsonIOException;
import com.google.gson.JsonSyntaxException;
import com.google.gson.TypeAdapter;
import com.google.gson.stream.JsonReader;
import com.google.gson.stream.JsonToken;
import com.google.gson.stream.JsonWriter;
import java.io.IOException;
import java.lang.reflect.Field;
import java.util.Iterator;
import java.util.Map;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public abstract class ak1 extends TypeAdapter {
    public final ck1 a;

    public ak1(ck1 ck1Var) {
        this.a = ck1Var;
    }

    public abstract Object a();

    public void c(Object obj, JsonReader jsonReader, zj1 zj1Var) throws IllegalAccessException {
        Field field = zj1Var.b;
        Object obj2 = zj1Var.g.read(jsonReader);
        if (obj2 == null && zj1Var.h) {
            return;
        }
        if (zj1Var.d) {
            ek1.b(obj, field);
        } else if (zj1Var.i) {
            throw new JsonIOException("Cannot set value of 'static final' ".concat(xj1.d(field, false)));
        }
        field.set(obj, obj2);
    }

    @Override // com.google.gson.TypeAdapter
    public final Object read(JsonReader jsonReader) throws IOException {
        if (jsonReader.peek() == JsonToken.NULL) {
            jsonReader.nextNull();
            return null;
        }
        Object objA = a();
        Map<String, zj1> map = this.a.deserializedFields;
        try {
            jsonReader.beginObject();
            while (jsonReader.hasNext()) {
                zj1 zj1Var = map.get(jsonReader.nextName());
                if (zj1Var == null) {
                    jsonReader.skipValue();
                } else {
                    c(objA, jsonReader, zj1Var);
                }
            }
            jsonReader.endObject();
            return b(objA);
        } catch (IllegalAccessException e) {
            gw gwVar = xj1.a;
            oc1.g("Unexpected IllegalAccessException occurred (Gson 2.13.1). Certain ReflectionAccessFilter features require Java >= 9 to work correctly. If you are not using ReflectionAccessFilter, report this to the Gson maintainers.", e);
            return null;
        } catch (IllegalStateException e2) {
            throw new JsonSyntaxException(e2);
        }
    }

    @Override // com.google.gson.TypeAdapter
    public final void write(JsonWriter jsonWriter, Object obj) throws IOException {
        if (obj == null) {
            jsonWriter.nullValue();
            return;
        }
        jsonWriter.beginObject();
        try {
            Iterator<zj1> it = this.a.serializedFields.iterator();
            while (it.hasNext()) {
                it.next().a(jsonWriter, obj);
            }
            jsonWriter.endObject();
        } catch (IllegalAccessException e) {
            gw gwVar = xj1.a;
            oc1.g("Unexpected IllegalAccessException occurred (Gson 2.13.1). Certain ReflectionAccessFilter features require Java >= 9 to work correctly. If you are not using ReflectionAccessFilter, report this to the Gson maintainers.", e);
        }
    }

    public Object b(Object obj) {
        return obj;
    }
}
