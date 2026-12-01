package defpackage;

import com.google.gson.JsonSyntaxException;
import com.google.gson.TypeAdapter;
import com.google.gson.stream.JsonReader;
import com.google.gson.stream.JsonToken;
import com.google.gson.stream.JsonWriter;
import java.io.IOException;
import java.util.Collection;
import java.util.Iterator;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class ro extends TypeAdapter {
    public final /* synthetic */ byte a = 1;
    public final Object b;
    public final Object c;

    public ro(x52 x52Var, i81 i81Var) {
        this.b = x52Var;
        this.c = i81Var;
    }

    @Override // com.google.gson.TypeAdapter
    public final Object read(JsonReader jsonReader) throws IOException {
        byte b = this.a;
        Object obj = this.c;
        Object obj2 = this.b;
        switch (b) {
            case 0:
                if (jsonReader.peek() == JsonToken.NULL) {
                    jsonReader.nextNull();
                    return null;
                }
                Collection collection = (Collection) ((i81) obj).g();
                jsonReader.beginArray();
                while (jsonReader.hasNext()) {
                    collection.add(((x52) obj2).b.read(jsonReader));
                }
                jsonReader.endArray();
                return collection;
            default:
                Class cls = (Class) obj2;
                Object obj3 = ((r62) obj).c.read(jsonReader);
                if (obj3 == null || cls.isInstance(obj3)) {
                    return obj3;
                }
                throw new JsonSyntaxException("Expected a " + cls.getName() + " but was " + obj3.getClass().getName() + "; at path " + jsonReader.getPreviousPath());
        }
    }

    @Override // com.google.gson.TypeAdapter
    public final void write(JsonWriter jsonWriter, Object obj) throws IOException {
        switch (this.a) {
            case 0:
                Collection collection = (Collection) obj;
                if (collection != null) {
                    jsonWriter.beginArray();
                    Iterator it = collection.iterator();
                    while (it.hasNext()) {
                        ((x52) this.b).write(jsonWriter, it.next());
                    }
                    jsonWriter.endArray();
                } else {
                    jsonWriter.nullValue();
                }
                break;
            default:
                ((r62) this.c).c.write(jsonWriter, obj);
                break;
        }
    }

    public ro(r62 r62Var, Class cls) {
        this.c = r62Var;
        this.b = cls;
    }
}
