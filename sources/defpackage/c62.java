package defpackage;

import com.google.gson.JsonSyntaxException;
import com.google.gson.TypeAdapter;
import com.google.gson.stream.JsonReader;
import com.google.gson.stream.JsonToken;
import com.google.gson.stream.JsonWriter;
import java.io.IOException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class c62 extends TypeAdapter {
    @Override // com.google.gson.TypeAdapter
    public final Object read(JsonReader jsonReader) throws IOException {
        if (jsonReader.peek() == JsonToken.NULL) {
            jsonReader.nextNull();
            return null;
        }
        String strNextString = jsonReader.nextString();
        if (strNextString.length() == 1) {
            return Character.valueOf(strNextString.charAt(0));
        }
        StringBuilder sbV = b2.v("Expecting character, got: ", strNextString, "; at ");
        sbV.append(jsonReader.getPreviousPath());
        throw new JsonSyntaxException(sbV.toString());
    }

    @Override // com.google.gson.TypeAdapter
    public final void write(JsonWriter jsonWriter, Object obj) throws IOException {
        Character ch = (Character) obj;
        jsonWriter.value(ch == null ? null : String.valueOf(ch));
    }
}
