package defpackage;

import kotlinx.serialization.encoding.CompositeDecoder;
import kotlinx.serialization.encoding.CompositeEncoder;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class zh extends fd1 {
    public static final zh INSTANCE;

    static {
        gi.INSTANCE.getClass();
        INSTANCE = new zh(hi.INSTANCE);
    }

    @Override // defpackage.fd1
    public final int a(Object obj) {
        byte[] bArr = (byte[]) obj;
        bArr.getClass();
        return bArr.length;
    }

    @Override // defpackage.fd1
    public final Object b() {
        return new byte[0];
    }

    @Override // defpackage.fd1
    public final void c(CompositeDecoder compositeDecoder, int i, Object obj) {
        yh yhVar = (yh) obj;
        yhVar.getClass();
        byte bDecodeByteElement = compositeDecoder.decodeByteElement(this.b, i);
        yhVar.l(yhVar.o() + 1);
        byte[] bArr = yhVar.c;
        int i2 = yhVar.d;
        yhVar.d = i2 + 1;
        bArr[i2] = bDecodeByteElement;
    }

    @Override // defpackage.fd1
    public final Object d(Object obj) {
        byte[] bArr = (byte[]) obj;
        bArr.getClass();
        yh yhVar = new yh();
        yhVar.c = bArr;
        yhVar.d = bArr.length;
        yhVar.l(10);
        return yhVar;
    }

    @Override // defpackage.fd1
    public final void e(CompositeEncoder compositeEncoder, Object obj, int i) {
        byte[] bArr = (byte[]) obj;
        compositeEncoder.getClass();
        bArr.getClass();
        for (int i2 = 0; i2 < i; i2++) {
            compositeEncoder.encodeByteElement(this.b, i2, bArr[i2]);
        }
    }
}
