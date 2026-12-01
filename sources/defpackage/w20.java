package defpackage;

import com.google.crypto.tink.internal.Curve25519;
import com.google.crypto.tink.internal.Ed25519;
import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class w20 {
    public final long[] a;
    public final long[] b;
    public final long[] c;

    public w20() {
        w20 w20Var = Ed25519.a;
        this.a = Arrays.copyOf(w20Var.a, 10);
        this.b = Arrays.copyOf(w20Var.b, 10);
        this.c = Arrays.copyOf(w20Var.c, 10);
    }

    public final void a(w20 w20Var, int i) {
        Curve25519.a(this.a, w20Var.a, i);
        Curve25519.a(this.b, w20Var.b, i);
        Curve25519.a(this.c, w20Var.c, i);
    }

    public void b(long[] jArr, long[] jArr2) {
        System.arraycopy(jArr2, 0, jArr, 0, 10);
    }

    public w20(long[] jArr, long[] jArr2, long[] jArr3) {
        this.a = jArr;
        this.b = jArr2;
        this.c = jArr3;
    }
}
