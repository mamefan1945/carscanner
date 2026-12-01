package defpackage;

import com.google.gson.JsonSyntaxException;
import com.google.gson.TypeAdapter;
import com.google.gson.stream.JsonReader;
import com.google.gson.stream.JsonToken;
import com.google.gson.stream.JsonWriter;
import java.io.IOException;
import java.util.BitSet;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class s62 extends TypeAdapter {
    @Override // com.google.gson.TypeAdapter
    public final Object read(JsonReader jsonReader) throws IOException {
        BitSet bitSet = new BitSet();
        jsonReader.beginArray();
        JsonToken jsonTokenPeek = jsonReader.peek();
        int i = 0;
        while (jsonTokenPeek != JsonToken.END_ARRAY) {
            int i2 = u62.a[jsonTokenPeek.ordinal()];
            boolean zNextBoolean = true;
            if (i2 == 1 || i2 == 2) {
                int iNextInt = jsonReader.nextInt();
                if (iNextInt == 0) {
                    zNextBoolean = false;
                } else if (iNextInt != 1) {
                    StringBuilder sbT = b2.t(iNextInt, "Invalid bitset value ", ", expected 0 or 1; at path ");
                    sbT.append(jsonReader.getPreviousPath());
                    throw new JsonSyntaxException(sbT.toString());
                }
            } else {
                if (i2 != 3) {
                    StringBuilder sb = new StringBuilder("Invalid bitset value type: ");
                    sb.append(jsonTokenPeek);
                    String path = jsonReader.getPath();
                    sb.append("; at path ");
                    sb.append(path);
                    throw new JsonSyntaxException(sb.toString());
                }
                zNextBoolean = jsonReader.nextBoolean();
            }
            if (zNextBoolean) {
                bitSet.set(i);
            }
            i++;
            jsonTokenPeek = jsonReader.peek();
        }
        jsonReader.endArray();
        return bitSet;
    }

    @Override // com.google.gson.TypeAdapter
    public final void write(JsonWriter jsonWriter, Object obj) throws IOException {
        BitSet bitSet = (BitSet) obj;
        jsonWriter.beginArray();
        int length = bitSet.length();
        for (int i = 0; i < length; i++) {
            jsonWriter.value(bitSet.get(i) ? 1L : 0L);
        }
        jsonWriter.endArray();
    }
}
