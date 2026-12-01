package defpackage;

import com.google.gson.Gson;
import com.google.gson.TypeAdapter;
import com.google.gson.reflect.TypeToken;
import com.google.gson.stream.JsonReader;
import com.google.gson.stream.JsonWriter;
import java.io.IOException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class x60 extends TypeAdapter {
    public volatile TypeAdapter a;
    public final /* synthetic */ boolean b;
    public final /* synthetic */ boolean c;
    public final /* synthetic */ Gson d;
    public final /* synthetic */ TypeToken e;
    public final /* synthetic */ y60 f;

    public x60(y60 y60Var, boolean z, boolean z2, Gson gson, TypeToken typeToken) {
        this.f = y60Var;
        this.b = z;
        this.c = z2;
        this.d = gson;
        this.e = typeToken;
    }

    @Override // com.google.gson.TypeAdapter
    public final Object read(JsonReader jsonReader) throws IOException {
        if (this.b) {
            jsonReader.skipValue();
            return null;
        }
        TypeAdapter delegateAdapter = this.a;
        if (delegateAdapter == null) {
            delegateAdapter = this.d.getDelegateAdapter(this.f, this.e);
            this.a = delegateAdapter;
        }
        return delegateAdapter.read(jsonReader);
    }

    @Override // com.google.gson.TypeAdapter
    public final void write(JsonWriter jsonWriter, Object obj) throws IOException {
        if (this.c) {
            jsonWriter.nullValue();
            return;
        }
        TypeAdapter delegateAdapter = this.a;
        if (delegateAdapter == null) {
            delegateAdapter = this.d.getDelegateAdapter(this.f, this.e);
            this.a = delegateAdapter;
        }
        delegateAdapter.write(jsonWriter, obj);
    }
}
