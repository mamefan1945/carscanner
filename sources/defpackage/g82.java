package defpackage;

import kotlinx.serialization.encoding.CompositeDecoder;
import kotlinx.serialization.encoding.CompositeEncoder;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class g82 extends fd1 {
    public static final g82 INSTANCE;

    static {
        d82.Companion.getClass();
        INSTANCE = new g82(h82.INSTANCE);
    }

    @Override // defpackage.fd1
    public final int a(Object obj) {
        return ((e82) obj).a.length;
    }

    @Override // defpackage.fd1
    public final Object b() {
        return new e82(new long[0]);
    }

    @Override // defpackage.fd1
    public final void c(CompositeDecoder compositeDecoder, int i, Object obj) {
        f82 f82Var = (f82) obj;
        f82Var.getClass();
        long jDecodeLong = compositeDecoder.decodeInlineElement(this.b, i).decodeLong();
        f82Var.l(f82Var.o() + 1);
        long[] jArr = f82Var.c;
        int i2 = f82Var.d;
        f82Var.d = i2 + 1;
        jArr[i2] = jDecodeLong;
    }

    @Override // defpackage.fd1
    public final Object d(Object obj) {
        long[] jArr = ((e82) obj).a;
        f82 f82Var = new f82();
        f82Var.c = jArr;
        f82Var.d = jArr.length;
        f82Var.l(10);
        return f82Var;
    }

    @Override // defpackage.fd1
    public final void e(CompositeEncoder compositeEncoder, Object obj, int i) {
        long[] jArr = ((e82) obj).a;
        compositeEncoder.getClass();
        for (int i2 = 0; i2 < i; i2++) {
            compositeEncoder.encodeInlineElement(this.b, i2).encodeLong(jArr[i2]);
        }
    }
}
