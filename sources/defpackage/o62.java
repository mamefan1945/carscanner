package defpackage;

import com.google.gson.JsonSyntaxException;
import com.google.gson.TypeAdapter;
import com.google.gson.stream.JsonReader;
import com.google.gson.stream.JsonWriter;
import java.io.IOException;
import java.util.Currency;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class o62 extends TypeAdapter {
    @Override // com.google.gson.TypeAdapter
    public final Object read(JsonReader jsonReader) throws IOException {
        String strNextString = jsonReader.nextString();
        try {
            return Currency.getInstance(strNextString);
        } catch (IllegalArgumentException e) {
            StringBuilder sbV = b2.v("Failed parsing '", strNextString, "' as Currency; at path ");
            sbV.append(jsonReader.getPreviousPath());
            throw new JsonSyntaxException(sbV.toString(), e);
        }
    }

    @Override // com.google.gson.TypeAdapter
    public final void write(JsonWriter jsonWriter, Object obj) throws IOException {
        jsonWriter.value(((Currency) obj).getCurrencyCode());
    }
}
