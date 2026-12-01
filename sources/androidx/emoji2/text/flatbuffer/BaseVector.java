package androidx.emoji2.text.flatbuffer;

import java.nio.ByteBuffer;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class BaseVector {
    public int a;
    public int b;
    protected ByteBuffer bb;
    public int c;

    public int __element(int i) {
        return (i * this.c) + this.a;
    }

    public void __reset(int i, int i2, ByteBuffer byteBuffer) {
        this.bb = byteBuffer;
        if (byteBuffer != null) {
            this.a = i;
            this.b = byteBuffer.getInt(i - 4);
            this.c = i2;
        } else {
            this.a = 0;
            this.b = 0;
            this.c = 0;
        }
    }

    public int __vector() {
        return this.a;
    }

    public int length() {
        return this.b;
    }

    public void reset() {
        __reset(0, 0, null);
    }
}
