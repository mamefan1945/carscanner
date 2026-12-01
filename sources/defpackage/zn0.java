package defpackage;

import com.google.gson.JsonArray;
import com.google.gson.JsonElement;
import com.google.gson.JsonNull;
import com.google.gson.JsonObject;
import com.google.gson.JsonPrimitive;
import com.google.gson.TypeAdapter;
import com.google.gson.stream.JsonReader;
import com.google.gson.stream.JsonToken;
import com.google.gson.stream.JsonWriter;
import java.io.IOException;
import java.util.ArrayDeque;
import java.util.Iterator;
import java.util.Map;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class zn0 extends TypeAdapter {
    public static final zn0 a = new zn0();

    private zn0() {
    }

    public static JsonElement a(JsonReader jsonReader, JsonToken jsonToken) throws IOException {
        int i = yn0.a[jsonToken.ordinal()];
        if (i == 3) {
            return new JsonPrimitive(jsonReader.nextString());
        }
        if (i == 4) {
            return new JsonPrimitive(new uq0(jsonReader.nextString()));
        }
        if (i == 5) {
            return new JsonPrimitive(Boolean.valueOf(jsonReader.nextBoolean()));
        }
        if (i == 6) {
            jsonReader.nextNull();
            return JsonNull.INSTANCE;
        }
        gi0.g(jsonToken, "Unexpected token: ");
        return null;
    }

    public static JsonElement b(JsonReader jsonReader, JsonToken jsonToken) throws IOException {
        int i = yn0.a[jsonToken.ordinal()];
        if (i == 1) {
            jsonReader.beginArray();
            return new JsonArray();
        }
        if (i != 2) {
            return null;
        }
        jsonReader.beginObject();
        return new JsonObject();
    }

    @Override // com.google.gson.TypeAdapter
    /* JADX INFO: renamed from: c, reason: merged with bridge method [inline-methods] */
    public final void write(JsonElement jsonElement, JsonWriter jsonWriter) throws IOException {
        if (jsonElement == null || jsonElement.isJsonNull()) {
            jsonWriter.nullValue();
            return;
        }
        if (jsonElement.isJsonPrimitive()) {
            JsonPrimitive asJsonPrimitive = jsonElement.getAsJsonPrimitive();
            if (asJsonPrimitive.isNumber()) {
                jsonWriter.value(asJsonPrimitive.getAsNumber());
                return;
            } else if (asJsonPrimitive.isBoolean()) {
                jsonWriter.value(asJsonPrimitive.getAsBoolean());
                return;
            } else {
                jsonWriter.value(asJsonPrimitive.getAsString());
                return;
            }
        }
        if (jsonElement.isJsonArray()) {
            jsonWriter.beginArray();
            Iterator<JsonElement> it = jsonElement.getAsJsonArray().iterator();
            while (it.hasNext()) {
                write(it.next(), jsonWriter);
            }
            jsonWriter.endArray();
            return;
        }
        if (!jsonElement.isJsonObject()) {
            cs.a(jsonElement.getClass(), "Couldn't write ");
            return;
        }
        jsonWriter.beginObject();
        for (Map.Entry<String, JsonElement> entry : jsonElement.getAsJsonObject().entrySet()) {
            jsonWriter.name(entry.getKey());
            write(entry.getValue(), jsonWriter);
        }
        jsonWriter.endObject();
    }

    @Override // com.google.gson.TypeAdapter
    public final Object read(JsonReader jsonReader) throws IOException {
        if (jsonReader instanceof go0) {
            go0 go0Var = (go0) jsonReader;
            JsonToken jsonTokenPeek = go0Var.peek();
            if (jsonTokenPeek == JsonToken.NAME || jsonTokenPeek == JsonToken.END_ARRAY || jsonTokenPeek == JsonToken.END_OBJECT || jsonTokenPeek == JsonToken.END_DOCUMENT) {
                t31.a(jsonTokenPeek, "Unexpected ", " when reading a JsonElement.");
                return null;
            }
            JsonElement jsonElement = (JsonElement) go0Var.Q();
            go0Var.skipValue();
            return jsonElement;
        }
        JsonToken jsonTokenPeek2 = jsonReader.peek();
        JsonElement jsonElementB = b(jsonReader, jsonTokenPeek2);
        if (jsonElementB == null) {
            return a(jsonReader, jsonTokenPeek2);
        }
        ArrayDeque arrayDeque = new ArrayDeque();
        while (true) {
            if (jsonReader.hasNext()) {
                String strNextName = jsonElementB instanceof JsonObject ? jsonReader.nextName() : null;
                JsonToken jsonTokenPeek3 = jsonReader.peek();
                JsonElement jsonElementB2 = b(jsonReader, jsonTokenPeek3);
                boolean z = jsonElementB2 != null;
                if (jsonElementB2 == null) {
                    jsonElementB2 = a(jsonReader, jsonTokenPeek3);
                }
                if (jsonElementB instanceof JsonArray) {
                    ((JsonArray) jsonElementB).add(jsonElementB2);
                } else {
                    ((JsonObject) jsonElementB).add(strNextName, jsonElementB2);
                }
                if (z) {
                    arrayDeque.addLast(jsonElementB);
                    jsonElementB = jsonElementB2;
                }
            } else {
                if (jsonElementB instanceof JsonArray) {
                    jsonReader.endArray();
                } else {
                    jsonReader.endObject();
                }
                if (arrayDeque.isEmpty()) {
                    return jsonElementB;
                }
                jsonElementB = (JsonElement) arrayDeque.removeLast();
            }
        }
    }
}
