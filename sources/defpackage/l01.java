package defpackage;

import java.io.IOException;
import java.io.InputStream;
import java.nio.ByteBuffer;
import java.nio.ByteOrder;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class l01 implements n01 {
    public final byte[] a;
    public final ByteBuffer b;
    public final InputStream c;
    public long d = 0;

    public l01(InputStream inputStream) {
        this.c = inputStream;
        byte[] bArr = new byte[4];
        this.a = bArr;
        ByteBuffer byteBufferWrap = ByteBuffer.wrap(bArr);
        this.b = byteBufferWrap;
        byteBufferWrap.order(ByteOrder.BIG_ENDIAN);
    }

    @Override // defpackage.n01
    public final int a() throws IOException {
        ByteBuffer byteBuffer = this.b;
        byteBuffer.position(0);
        d(4);
        return byteBuffer.getInt();
    }

    @Override // defpackage.n01
    public final void b(int i) throws IOException {
        while (i > 0) {
            int iSkip = (int) this.c.skip(i);
            if (iSkip < 1) {
                gi0.l("Skip didn't move at least 1 byte forward");
                return;
            } else {
                i -= iSkip;
                this.d += (long) iSkip;
            }
        }
    }

    @Override // defpackage.n01
    public final long c() throws IOException {
        ByteBuffer byteBuffer = this.b;
        byteBuffer.position(0);
        d(4);
        return ((long) byteBuffer.getInt()) & 4294967295L;
    }

    public final void d(int i) throws IOException {
        if (this.c.read(this.a, 0, i) == i) {
            this.d += (long) i;
        } else {
            gi0.l("read failed");
        }
    }

    @Override // defpackage.n01
    public final long getPosition() {
        return this.d;
    }

    @Override // defpackage.n01
    public final int readUnsignedShort() throws IOException {
        ByteBuffer byteBuffer = this.b;
        byteBuffer.position(0);
        d(2);
        return byteBuffer.getShort() & k82.MAX_VALUE;
    }
}
