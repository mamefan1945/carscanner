package defpackage;

import kotlinx.serialization.encoding.CompositeDecoder;
import kotlinx.serialization.encoding.CompositeEncoder;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class u72 extends fd1 {
    public static final u72 INSTANCE;

    static {
        r72.Companion.getClass();
        INSTANCE = new u72(v72.INSTANCE);
    }

    @Override // defpackage.fd1
    public final int a(Object obj) {
        return ((s72) obj).a.length;
    }

    @Override // defpackage.fd1
    public final Object b() {
        return new s72(new byte[0]);
    }

    @Override // defpackage.fd1
    public final void c(CompositeDecoder compositeDecoder, int i, Object obj) {
        t72 t72Var = (t72) obj;
        t72Var.getClass();
        byte bDecodeByte = compositeDecoder.decodeInlineElement(this.b, i).decodeByte();
        t72Var.l(t72Var.o() + 1);
        byte[] bArr = t72Var.c;
        int i2 = t72Var.d;
        t72Var.d = i2 + 1;
        bArr[i2] = bDecodeByte;
    }

    @Override // defpackage.fd1
    public final Object d(Object obj) {
        byte[] bArr = ((s72) obj).a;
        t72 t72Var = new t72();
        t72Var.c = bArr;
        t72Var.d = bArr.length;
        t72Var.l(10);
        return t72Var;
    }

    @Override // defpackage.fd1
    public final void e(CompositeEncoder compositeEncoder, Object obj, int i) {
        byte[] bArr = ((s72) obj).a;
        compositeEncoder.getClass();
        for (int i2 = 0; i2 < i; i2++) {
            compositeEncoder.encodeInlineElement(this.b, i2).encodeByte(bArr[i2]);
        }
    }
}
