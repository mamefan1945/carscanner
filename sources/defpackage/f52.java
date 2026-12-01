package defpackage;

import com.google.gson.Gson;
import com.google.gson.JsonDeserializer;
import com.google.gson.JsonElement;
import com.google.gson.JsonSerializer;
import com.google.gson.TypeAdapter;
import com.google.gson.TypeAdapterFactory;
import com.google.gson.reflect.TypeToken;
import com.google.gson.stream.JsonReader;
import com.google.gson.stream.JsonWriter;
import java.io.IOException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class f52 extends bt1 {
    public final JsonSerializer a;
    public final JsonDeserializer b;
    public final Gson c;
    public final TypeToken d;
    public final TypeAdapterFactory e;
    public final boolean f;
    public volatile TypeAdapter g;

    public f52(JsonSerializer jsonSerializer, JsonDeserializer jsonDeserializer, Gson gson, TypeToken typeToken, TypeAdapterFactory typeAdapterFactory, boolean z) {
        this.a = jsonSerializer;
        this.b = jsonDeserializer;
        this.c = gson;
        this.d = typeToken;
        this.e = typeAdapterFactory;
        this.f = z;
    }

    @Override // defpackage.bt1
    public final TypeAdapter a() {
        if (this.a != null) {
            return this;
        }
        TypeAdapter typeAdapter = this.g;
        if (typeAdapter != null) {
            return typeAdapter;
        }
        TypeAdapter delegateAdapter = this.c.getDelegateAdapter(this.e, this.d);
        this.g = delegateAdapter;
        return delegateAdapter;
    }

    @Override // com.google.gson.TypeAdapter
    public final Object read(JsonReader jsonReader) {
        JsonDeserializer jsonDeserializer = this.b;
        if (jsonDeserializer == null) {
            TypeAdapter delegateAdapter = this.g;
            if (delegateAdapter == null) {
                delegateAdapter = this.c.getDelegateAdapter(this.e, this.d);
                this.g = delegateAdapter;
            }
            return delegateAdapter.read(jsonReader);
        }
        JsonElement jsonElementJ = aj2.j(jsonReader);
        if (this.f && jsonElementJ.isJsonNull()) {
            return null;
        }
        this.d.getType();
        return jsonDeserializer.deserialize();
    }

    @Override // com.google.gson.TypeAdapter
    public final void write(JsonWriter jsonWriter, Object obj) throws IOException {
        JsonSerializer jsonSerializer = this.a;
        if (jsonSerializer == null) {
            TypeAdapter delegateAdapter = this.g;
            if (delegateAdapter == null) {
                delegateAdapter = this.c.getDelegateAdapter(this.e, this.d);
                this.g = delegateAdapter;
            }
            delegateAdapter.write(jsonWriter, obj);
            return;
        }
        if (this.f && obj == null) {
            jsonWriter.nullValue();
            return;
        }
        this.d.getType();
        c72.JSON_ELEMENT.write(jsonWriter, jsonSerializer.serialize());
    }
}
