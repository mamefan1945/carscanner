package defpackage;

import java.nio.ByteBuffer;
import java.nio.ByteOrder;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class xw implements zw, n01 {
    public final ByteBuffer a;

    public xw(ByteBuffer byteBuffer, byte b) {
        switch (b) {
            case 1:
                this.a = byteBuffer;
                byteBuffer.order(ByteOrder.BIG_ENDIAN);
                break;
            default:
                this.a = byteBuffer;
                byteBuffer.order(ByteOrder.BIG_ENDIAN);
                break;
        }
    }

    @Override // defpackage.n01
    public int a() {
        return this.a.getInt();
    }

    @Override // defpackage.n01
    public void b(int i) {
        ByteBuffer byteBuffer = this.a;
        byteBuffer.position(byteBuffer.position() + i);
    }

    @Override // defpackage.n01
    public long c() {
        return ((long) this.a.getInt()) & 4294967295L;
    }

    @Override // defpackage.zw
    public int f() {
        return l() | (l() << 8);
    }

    @Override // defpackage.n01
    public long getPosition() {
        return this.a.position();
    }

    @Override // defpackage.zw
    public short l() throws yw {
        ByteBuffer byteBuffer = this.a;
        if (byteBuffer.remaining() >= 1) {
            return (short) (byteBuffer.get() & r72.MAX_VALUE);
        }
        throw new yw();
    }

    @Override // defpackage.zw
    public int m(int i, byte[] bArr) {
        ByteBuffer byteBuffer = this.a;
        int iMin = Math.min(i, byteBuffer.remaining());
        if (iMin == 0) {
            return -1;
        }
        byteBuffer.get(bArr, 0, iMin);
        return iMin;
    }

    @Override // defpackage.n01
    public int readUnsignedShort() {
        return this.a.getShort() & k82.MAX_VALUE;
    }

    @Override // defpackage.zw
    public long skip(long j) {
        ByteBuffer byteBuffer = this.a;
        int iMin = (int) Math.min(byteBuffer.remaining(), j);
        byteBuffer.position(byteBuffer.position() + iMin);
        return iMin;
    }
}
