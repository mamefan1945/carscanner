package androidx.emoji2.text.flatbuffer;

import java.nio.ByteBuffer;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class Utf8 {
    public static Utf8 a;

    public static Utf8 getDefault() {
        Utf8 utf8 = a;
        if (utf8 != null) {
            return utf8;
        }
        Utf8Safe utf8Safe = new Utf8Safe();
        a = utf8Safe;
        return utf8Safe;
    }

    public static void setDefault(Utf8 utf8) {
        a = utf8;
    }

    public abstract String decodeUtf8(ByteBuffer byteBuffer, int i, int i2);

    public abstract void encodeUtf8(CharSequence charSequence, ByteBuffer byteBuffer);

    public abstract int encodedLength(CharSequence charSequence);
}
