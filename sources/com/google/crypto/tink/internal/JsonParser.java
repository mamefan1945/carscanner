package com.google.crypto.tink.internal;

import com.google.gson.JsonArray;
import com.google.gson.JsonElement;
import com.google.gson.JsonNull;
import com.google.gson.JsonObject;
import com.google.gson.JsonPrimitive;
import com.google.gson.Strictness;
import com.google.gson.TypeAdapter;
import com.google.gson.stream.JsonReader;
import com.google.gson.stream.JsonToken;
import com.google.gson.stream.JsonWriter;
import defpackage.ao0;
import defpackage.b2;
import defpackage.bo0;
import defpackage.gi0;
import defpackage.jj1;
import java.io.IOException;
import java.io.StringReader;
import java.util.ArrayDeque;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class JsonParser {
    public static final a a = new a(0);

    private JsonParser() {
    }

    public static long getParsedNumberAsLongOrThrow(Number number) {
        if (number instanceof bo0) {
            return Long.parseLong(number.toString());
        }
        jj1.h("does not contain a parsed number.");
        return 0L;
    }

    public static boolean isValidString(String str) {
        int length = str.length();
        int i = 0;
        while (i != length) {
            char cCharAt = str.charAt(i);
            int i2 = i + 1;
            if (!Character.isSurrogate(cCharAt)) {
                i = i2;
            } else {
                if (Character.isLowSurrogate(cCharAt) || i2 == length || !Character.isLowSurrogate(str.charAt(i2))) {
                    return false;
                }
                i += 2;
            }
        }
        return true;
    }

    public static JsonElement parse(String str) throws IOException {
        try {
            JsonReader jsonReader = new JsonReader(new StringReader(str));
            jsonReader.setStrictness(Strictness.LEGACY_STRICT);
            return a.read(jsonReader);
        } catch (NumberFormatException e) {
            throw new IOException(e);
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class a extends TypeAdapter {
        private a() {
        }

        public static JsonElement b(JsonReader jsonReader, JsonToken jsonToken) throws IOException {
            int i = ao0.a[jsonToken.ordinal()];
            if (i == 3) {
                String strNextString = jsonReader.nextString();
                if (JsonParser.isValidString(strNextString)) {
                    return new JsonPrimitive(strNextString);
                }
                gi0.l("illegal characters in string");
                return null;
            }
            if (i == 4) {
                return new JsonPrimitive(new bo0(jsonReader.nextString()));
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

        public static JsonElement c(JsonReader jsonReader, JsonToken jsonToken) throws IOException {
            int i = ao0.a[jsonToken.ordinal()];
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
        /* JADX INFO: renamed from: a, reason: merged with bridge method [inline-methods] */
        public final JsonElement read(JsonReader jsonReader) throws IOException {
            String strNextName;
            JsonToken jsonTokenPeek = jsonReader.peek();
            JsonElement jsonElementC = c(jsonReader, jsonTokenPeek);
            if (jsonElementC == null) {
                return b(jsonReader, jsonTokenPeek);
            }
            ArrayDeque arrayDeque = new ArrayDeque();
            while (true) {
                if (jsonReader.hasNext()) {
                    if (jsonElementC instanceof JsonObject) {
                        strNextName = jsonReader.nextName();
                        if (!JsonParser.isValidString(strNextName)) {
                            gi0.l("illegal characters in string");
                            return null;
                        }
                    } else {
                        strNextName = null;
                    }
                    JsonToken jsonTokenPeek2 = jsonReader.peek();
                    JsonElement jsonElementC2 = c(jsonReader, jsonTokenPeek2);
                    boolean z = jsonElementC2 != null;
                    if (jsonElementC2 == null) {
                        jsonElementC2 = b(jsonReader, jsonTokenPeek2);
                    }
                    if (jsonElementC instanceof JsonArray) {
                        ((JsonArray) jsonElementC).add(jsonElementC2);
                    } else {
                        JsonObject jsonObject = (JsonObject) jsonElementC;
                        if (jsonObject.has(strNextName)) {
                            gi0.l(b2.p("duplicate key: ", strNextName));
                            return null;
                        }
                        jsonObject.add(strNextName, jsonElementC2);
                    }
                    if (z) {
                        arrayDeque.addLast(jsonElementC);
                        if (arrayDeque.size() > 100) {
                            gi0.l("too many recursions");
                            return null;
                        }
                        jsonElementC = jsonElementC2;
                    } else {
                        continue;
                    }
                } else {
                    if (jsonElementC instanceof JsonArray) {
                        jsonReader.endArray();
                    } else {
                        jsonReader.endObject();
                    }
                    if (arrayDeque.isEmpty()) {
                        return jsonElementC;
                    }
                    jsonElementC = (JsonElement) arrayDeque.removeLast();
                }
            }
        }

        @Override // com.google.gson.TypeAdapter
        public final void write(JsonWriter jsonWriter, Object obj) {
            throw new UnsupportedOperationException("write is not supported");
        }

        public /* synthetic */ a(int i) {
            this();
        }
    }
}
