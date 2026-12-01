package com.google.gson;

import com.google.gson.JsonParseException;
import com.google.gson.stream.JsonReader;
import com.google.gson.stream.MalformedJsonException;
import java.io.IOException;

/* JADX WARN: Enum visitor error
java.lang.NullPointerException: Cannot invoke "java.util.List.iterator()" because the return value of "jadx.core.dex.nodes.MethodNode.getBasicBlocks()" is null
	at jadx.core.dex.visitors.EnumVisitor.searchEnumSuperCtrInsn(EnumVisitor.java:495)
	at jadx.core.dex.visitors.EnumVisitor.createEnumFieldByConstructor(EnumVisitor.java:473)
	at jadx.core.dex.visitors.EnumVisitor.processEnumFieldByRegister(EnumVisitor.java:422)
	at jadx.core.dex.visitors.EnumVisitor.extractEnumFieldsFromFilledArray(EnumVisitor.java:351)
	at jadx.core.dex.visitors.EnumVisitor.extractEnumFieldsFromInsn(EnumVisitor.java:284)
	at jadx.core.dex.visitors.EnumVisitor.convertToEnum(EnumVisitor.java:153)
	at jadx.core.dex.visitors.EnumVisitor.visit(EnumVisitor.java:102)
 */
/* JADX WARN: Failed to restore enum class, 'enum' modifier and super class removed */
/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class ToNumberPolicy implements ToNumberStrategy {
    public static final ToNumberPolicy BIG_DECIMAL;
    public static final ToNumberPolicy DOUBLE;
    public static final ToNumberPolicy LAZILY_PARSED_NUMBER;
    public static final ToNumberPolicy LONG_OR_DOUBLE;
    public static final /* synthetic */ ToNumberPolicy[] a;

    static {
        ToNumberPolicy toNumberPolicy = new ToNumberPolicy() { // from class: e32
            @Override // com.google.gson.ToNumberPolicy, com.google.gson.ToNumberStrategy
            public final Number readNumber(JsonReader jsonReader) {
                return Double.valueOf(jsonReader.nextDouble());
            }
        };
        DOUBLE = toNumberPolicy;
        ToNumberPolicy toNumberPolicy2 = new ToNumberPolicy() { // from class: f32
            @Override // com.google.gson.ToNumberPolicy, com.google.gson.ToNumberStrategy
            public final Number readNumber(JsonReader jsonReader) {
                return new uq0(jsonReader.nextString());
            }
        };
        LAZILY_PARSED_NUMBER = toNumberPolicy2;
        ToNumberPolicy toNumberPolicy3 = new ToNumberPolicy() { // from class: g32
            public static Double b(String str, JsonReader jsonReader) throws MalformedJsonException {
                try {
                    Double dValueOf = Double.valueOf(str);
                    if (dValueOf.isInfinite() || dValueOf.isNaN()) {
                        if (!jsonReader.isLenient()) {
                            throw new MalformedJsonException("JSON forbids NaN and infinities: " + dValueOf + "; at path " + jsonReader.getPreviousPath());
                        }
                    }
                    return dValueOf;
                } catch (NumberFormatException e) {
                    StringBuilder sbV = b2.v("Cannot parse ", str, "; at path ");
                    sbV.append(jsonReader.getPreviousPath());
                    throw new JsonParseException(sbV.toString(), e);
                }
            }

            @Override // com.google.gson.ToNumberPolicy, com.google.gson.ToNumberStrategy
            public final Number readNumber(JsonReader jsonReader) throws IOException {
                String strNextString = jsonReader.nextString();
                if (strNextString.indexOf(46) >= 0) {
                    return b(strNextString, jsonReader);
                }
                try {
                    return Long.valueOf(Long.parseLong(strNextString));
                } catch (NumberFormatException unused) {
                    return b(strNextString, jsonReader);
                }
            }
        };
        LONG_OR_DOUBLE = toNumberPolicy3;
        ToNumberPolicy toNumberPolicy4 = new ToNumberPolicy() { // from class: h32
            @Override // com.google.gson.ToNumberPolicy, com.google.gson.ToNumberStrategy
            public final Number readNumber(JsonReader jsonReader) throws IOException {
                String strNextString = jsonReader.nextString();
                try {
                    return pl0.B(strNextString);
                } catch (NumberFormatException e) {
                    StringBuilder sbV = b2.v("Cannot parse ", strNextString, "; at path ");
                    sbV.append(jsonReader.getPreviousPath());
                    throw new JsonParseException(sbV.toString(), e);
                }
            }
        };
        BIG_DECIMAL = toNumberPolicy4;
        a = new ToNumberPolicy[]{toNumberPolicy, toNumberPolicy2, toNumberPolicy3, toNumberPolicy4};
    }

    public static ToNumberPolicy valueOf(String str) {
        return (ToNumberPolicy) Enum.valueOf(ToNumberPolicy.class, str);
    }

    public static ToNumberPolicy[] values() {
        return (ToNumberPolicy[]) a.clone();
    }

    @Override // com.google.gson.ToNumberStrategy
    public abstract /* synthetic */ Number readNumber(JsonReader jsonReader);
}
