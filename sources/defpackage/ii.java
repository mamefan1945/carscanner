package defpackage;

import com.google.crypto.tink.shaded.protobuf.ByteString;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ii extends ki {
    public final int d;
    public final int e;

    public ii(byte[] bArr, int i, int i2) {
        super(bArr);
        ByteString.f(i, i + i2, bArr.length);
        this.d = i;
        this.e = i2;
    }

    @Override // defpackage.ki, com.google.crypto.tink.shaded.protobuf.ByteString
    public final byte byteAt(int i) {
        ByteString.e(i, this.e);
        return this.bytes[this.d + i];
    }

    @Override // defpackage.ki, com.google.crypto.tink.shaded.protobuf.ByteString
    public final void copyToInternal(byte[] bArr, int i, int i2, int i3) {
        System.arraycopy(this.bytes, this.d + i, bArr, i2, i3);
    }

    @Override // defpackage.ki, com.google.crypto.tink.shaded.protobuf.k, com.google.crypto.tink.shaded.protobuf.ByteString
    public final byte h(int i) {
        return this.bytes[this.d + i];
    }

    @Override // defpackage.ki
    public final int l() {
        return this.d;
    }

    @Override // defpackage.ki, com.google.crypto.tink.shaded.protobuf.ByteString
    public final int size() {
        return this.e;
    }
}
