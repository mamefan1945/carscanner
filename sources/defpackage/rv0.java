package defpackage;

import com.google.gson.JsonElement;
import com.google.gson.JsonPrimitive;
import com.google.gson.JsonSyntaxException;
import com.google.gson.TypeAdapter;
import com.google.gson.stream.JsonReader;
import com.google.gson.stream.JsonToken;
import com.google.gson.stream.JsonWriter;
import java.io.IOException;
import java.util.ArrayList;
import java.util.Iterator;
import java.util.Map;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class rv0 extends TypeAdapter {
    public final x52 a;
    public final x52 b;
    public final i81 c;
    public final /* synthetic */ sv0 d;

    public rv0(sv0 sv0Var, x52 x52Var, x52 x52Var2, i81 i81Var) {
        this.d = sv0Var;
        this.a = x52Var;
        this.b = x52Var2;
        this.c = i81Var;
    }

    @Override // com.google.gson.TypeAdapter
    public final Object read(JsonReader jsonReader) throws IOException {
        JsonToken jsonTokenPeek = jsonReader.peek();
        if (jsonTokenPeek == JsonToken.NULL) {
            jsonReader.nextNull();
            return null;
        }
        Map map = (Map) this.c.g();
        if (jsonTokenPeek == JsonToken.BEGIN_ARRAY) {
            jsonReader.beginArray();
            while (jsonReader.hasNext()) {
                jsonReader.beginArray();
                Object obj = this.a.b.read(jsonReader);
                if (map.put(obj, this.b.b.read(jsonReader)) != null) {
                    throw new JsonSyntaxException("duplicate key: " + obj);
                }
                jsonReader.endArray();
            }
            jsonReader.endArray();
            return map;
        }
        jsonReader.beginObject();
        while (jsonReader.hasNext()) {
            ((co0) do0.INSTANCE).getClass();
            if (jsonReader instanceof go0) {
                go0 go0Var = (go0) jsonReader;
                go0Var.N(JsonToken.NAME);
                Map.Entry entry = (Map.Entry) ((Iterator) go0Var.Q()).next();
                go0Var.S(entry.getValue());
                go0Var.S(new JsonPrimitive((String) entry.getKey()));
            } else {
                int iC = jsonReader.i;
                if (iC == 0) {
                    iC = jsonReader.c();
                }
                if (iC == 13) {
                    jsonReader.i = 9;
                } else if (iC == 12) {
                    jsonReader.i = 8;
                } else {
                    if (iC != 14) {
                        throw jsonReader.M("a name");
                    }
                    jsonReader.i = 10;
                }
            }
            Object obj2 = this.a.b.read(jsonReader);
            if (map.put(obj2, this.b.b.read(jsonReader)) != null) {
                throw new JsonSyntaxException("duplicate key: " + obj2);
            }
        }
        jsonReader.endObject();
        return map;
    }

    @Override // com.google.gson.TypeAdapter
    public final void write(JsonWriter jsonWriter, Object obj) throws IOException {
        String asString;
        Map map = (Map) obj;
        if (map == null) {
            jsonWriter.nullValue();
            return;
        }
        boolean z = this.d.b;
        x52 x52Var = this.b;
        if (!z) {
            jsonWriter.beginObject();
            for (Map.Entry entry : map.entrySet()) {
                jsonWriter.name(String.valueOf(entry.getKey()));
                x52Var.write(jsonWriter, entry.getValue());
            }
            jsonWriter.endObject();
            return;
        }
        ArrayList arrayList = new ArrayList(map.size());
        ArrayList arrayList2 = new ArrayList(map.size());
        int i = 0;
        boolean z2 = false;
        for (Map.Entry entry2 : map.entrySet()) {
            JsonElement jsonTree = this.a.toJsonTree(entry2.getKey());
            arrayList.add(jsonTree);
            arrayList2.add(entry2.getValue());
            z2 |= jsonTree.isJsonArray() || jsonTree.isJsonObject();
        }
        if (z2) {
            jsonWriter.beginArray();
            int size = arrayList.size();
            while (i < size) {
                jsonWriter.beginArray();
                c72.JSON_ELEMENT.write(jsonWriter, (JsonElement) arrayList.get(i));
                x52Var.write(jsonWriter, arrayList2.get(i));
                jsonWriter.endArray();
                i++;
            }
            jsonWriter.endArray();
            return;
        }
        jsonWriter.beginObject();
        int size2 = arrayList.size();
        while (i < size2) {
            JsonElement jsonElement = (JsonElement) arrayList.get(i);
            if (jsonElement.isJsonPrimitive()) {
                JsonPrimitive asJsonPrimitive = jsonElement.getAsJsonPrimitive();
                if (asJsonPrimitive.isNumber()) {
                    asString = String.valueOf(asJsonPrimitive.getAsNumber());
                } else if (asJsonPrimitive.isBoolean()) {
                    asString = Boolean.toString(asJsonPrimitive.getAsBoolean());
                } else {
                    if (!asJsonPrimitive.isString()) {
                        throw new AssertionError();
                    }
                    asString = asJsonPrimitive.getAsString();
                }
            } else {
                if (!jsonElement.isJsonNull()) {
                    throw new AssertionError();
                }
                asString = "null";
            }
            jsonWriter.name(asString);
            x52Var.write(jsonWriter, arrayList2.get(i));
            i++;
        }
        jsonWriter.endObject();
    }
}
